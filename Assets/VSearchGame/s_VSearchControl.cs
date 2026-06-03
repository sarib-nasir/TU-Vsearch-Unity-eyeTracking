using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SocialPlatforms.Impl;

public class s_VSearchControl : MonoBehaviour
{

    public delegate void GameStateDelegateInGame (GameStatesInGame _gameStateInGame);
    public event GameStateDelegateInGame GameStateInGameCallable;
    public enum GameStatesInGame {inExplain, betweenTrials, inGame, inSurvey}
    private GameStatesInGame _gameStateInGame;
    public GameStatesInGame GameStateInGame {get => _gameStateInGame; private set {
        if(_gameStateInGame != value){
            _gameStateInGame = value;
            InGameStateChanged(_gameStateInGame);
            GameStateInGameCallable?.Invoke(value);
        }
        else{Debug.LogError("Game state in game was already the same");}}
    }
    [SerializeField] List<AudioClip> rewardSounds = new List<AudioClip>(); 
    public static s_VSearchControl con;
    [SerializeField] GameObject StaticConfigPrefabRef;
    public List<s_DeskLogic> deskRefs = new List<s_DeskLogic>();
    public List<s_SelectPlate> watchedPlates = new List<s_SelectPlate>();
    public s_SelectPlate actualWatchedPlate;
    public bool isTesting = false;
    public bool GetIsTraining() { return isTesting; }

//SaveAreaThings
    private int [] _didEnterAreaThisTrial = {0,0,0};
    private int _actualArea = -1;


    [Header("LogicCounters")]
    private int _actualTrialCounter = 0;
    public int ActualTrialCounter { get => _actualTrialCounter; private set { _actualTrialCounter = value; } }
    private int _actualBlockCounter = 0;
    public int ActualBlockCounter { get => _actualBlockCounter; private set { _actualBlockCounter = value; } }
    private int _totalTrialsCounter = 0;
    public int TotalTrialsCounter { get => _totalTrialsCounter; private set { _totalTrialsCounter = value; } }


    public delegate void GameStateDelegate (GameStates _gameState);
    public event GameStateDelegate GameStateCallable;

    private s_SaveOneBlock actualSaveRef;
    public s_SaveOneBlock GetActualSaveBlock () {return actualSaveRef;}

    private GameStates _gameState = GameStates.InLookEnv;
    public GameStates GameState { get { return _gameState; } set { 
            if (value != _gameState) { 
                SetGameState(value); _gameState = value; 
            }}} 
    float _gameTimeCounter = 0;

    //Disappearing
    bool disappearingTargets = false;
    float disappearingAfter = 0f;

    bool wasDown = false;
    bool isDown = false;

    public int amountTargetHitInTraining = 0;

    //Assigned to the RightHand Controller
    public XRController controller = null;
    InputDevice device;


        
      //  device = UnityEngine.XR.InputDevice GetDeviceAtXRNode(controller.controllerNode);

    public float GetGameTimeCounter () { return _gameTimeCounter; }
    public enum GameStates 
    {
        InLookEnv, InStartPos, InRobotsSayHello, InTraining, InExperiment, InBreakInExp, AfterExperiment, tempState 
    }

    private void SetGameState (GameStates _newState)        // Do ALL game state specific stuff
    {
        if(GameState != _newState) // Allow training trigger twice
        {
            Debug.Log("GameStateSet " + _newState.ToString());

            switch (_newState)
            {
                case GameStates.InExperiment:
                    if(s_RoomController.room.GetOverallGameState() == s_RoomController.OverallGameStates.InGame)
                        ActualBlockCounter++;
                    ActualTrialCounter = 0;
                    s_VSearchScoreHandler.sco.ResetScoreAfterBlock(s_RoomController.room.GetOverallGameState() == s_RoomController.OverallGameStates.InTraining);
                    StartGameLoop();
                    break;
                case GameStates.InBreakInExp:
                    deskRefs.ForEach(p => { p.BreakControllerRef.StartBreak();});
                    break;

                case GameStates.AfterExperiment:
                    break;

            }
            //Call StateChanged 
            GameStateCallable?.Invoke(_newState);  // Questiomark check if after it is null - if so not checks it
        }
    }

    [SerializeField] bool isNonVR = false;

    void Awake ()
    {
        if (con == null)
        {
            con = this;
            Inizialise();
        }
        else 
        {
            Destroy(this.gameObject);
        }
    }
    void Inizialise ()
    {
        var desks = GetComponentsInChildren<s_DeskLogic>();
        foreach (var desk in desks)
        {
            deskRefs.Add(desk);
        }
    }
    void Start ()
    {
        var _con = AllManager.man.Config();
        disappearingTargets = _con.hasDisappearingTargets;
        disappearingAfter = _con.disappearingAfter;

        //  GameState = GameStates.InExperiment;
    }
    void InGameStateChanged (GameStatesInGame _gs)
    {
        foreach (var i in deskRefs)
        {
            i.wasFistClickTimeTracked = false;
        }
    }

    void Update()
    {
        s_SelectPlate _plate;

        if (GameState == GameStates.InExperiment && _gameStateInGame == GameStatesInGame.inGame)    //When in experiment
        {
            _gameTimeCounter += Time.deltaTime; // set Game time Counter
        } else { _gameTimeCounter = 0; }

        if (isNonVR)
        {
#region non vr
            if(CastSelectPlate(out _plate))
            {
                // s_SelectPlate _plate = _temp.GetComponentInParent<s_SelectPlate>(); 
                if(!watchedPlates.Contains(_plate))
                {
                    watchedPlates.Add(_plate);
                    _plate.ChangeBeeingWatched(true);
                }
            }
            else
            {
                while (watchedPlates.Count > 0)
                {
                    if(watchedPlates[0] == null)
                    {
                        watchedPlates.RemoveAt(0);
                        Debug.Log("WHY NULL");
                    }
                    else
                    {
                        Debug.Log("No NULL");
                        watchedPlates[0].ChangeBeeingWatched(false);
                        watchedPlates.Clear();
                    }
                }
            }

            if(Input.GetMouseButtonDown(0))
            {
                if(watchedPlates.Count>0)
                {
                    foreach (var plate in watchedPlates)
                    {
                        plate.PlateClicked();
                    }
                }
            }
            if(GameState == GameStates.InExperiment && _gameStateInGame == GameStatesInGame.inGame)    //When in experiment
            {
                var _trialSave = SaveManager.sm.actualTrialSave;
                if (_trialSave != null)
                {
           //     _gameTimeCounter += Time.deltaTime; // set Game time Counter  // Is done before
                int _area = CastForArea();
                if(Input.GetMouseButtonDown(0) && _area >= 0) // Count mouse clicks
                {
                    switch (_area)  
                    {
                        case 0:
                            actualSaveRef.MouseClicks_0 ++;
                            _trialSave.Mouse_Clicks_P++;
                            break;
                        case 1:
                            actualSaveRef.MouseClicks_1 ++;
                            _trialSave.Mouse_Clicks_A1++;
                            break;
                        case 2:
                            actualSaveRef.MouseClicks_2 ++;
                            _trialSave.Mouse_Clicks_A2++;
                            break;
                        case 3:
                            actualSaveRef.MouseClicks_3++;
                            _trialSave.Mouse_Clicks_A3++;
                            break;
                    }
                }
                    
                //new area?
                bool _newArea = false;
                if(_actualArea != _area)
                {
                    _newArea = true;
                    _actualArea = _area;
                }
                //counter area enter
                if(_newArea && _area >= 0)
                {
                    switch (_area)
                    {
                        case 0:
                            actualSaveRef.amountMovementInArea0 ++;
                            _trialSave.Mouse_Move_P++;
                            break;
                        case 1:
                            actualSaveRef.amountMovementInArea1 ++;
                            _trialSave.Mouse_Move_A1++;
                            break;
                        case 2:
                            actualSaveRef.amountMovementInArea2 ++;
                            _trialSave.Mouse_Move_A2++;
                            break;
                        case 3:
                            actualSaveRef.amountMovementInArea3++;
                            _trialSave.Mouse_Move_A3++;
                            break;
                    }
                }
                //Area once per trial
                if(_newArea && _area >= 0 && _didEnterAreaThisTrial[_area] == 0)
                {
                    _didEnterAreaThisTrial[_area] = 1;
                    switch (_area)
                    {
                        case 0:
                            actualSaveRef.amountWasMovementInArea0 ++;
                            _trialSave.Mouse_MoveOnce_P++;
                            break;
                        case 1:
                            actualSaveRef.amountWasMovementInArea1 ++;
                            _trialSave.Mouse_MoveOnce_A1++;
                            break;
                        case 2:
                            actualSaveRef.amountWasMovementInArea2 ++;
                            _trialSave.Mouse_MoveOnce_A2++;
                            break;
                        case 3:
                            actualSaveRef.amountWasMovementInArea3++;
                            _trialSave.Mouse_MoveOnce_A3++;
                            break;
                    }
                }

                switch (_area)
                {
                    case 0:
                        actualSaveRef.durationArea0 += Time.deltaTime;
                        _trialSave.Time_in_P += Time.deltaTime;
                        break;
                    case 1:
                        actualSaveRef.durationArea1 += Time.deltaTime;
                        _trialSave.Time_in_A1 += Time.deltaTime;
                        break;
                    case 2:
                        actualSaveRef.durationArea2 += Time.deltaTime;
                        _trialSave.Time_in_A2 += Time.deltaTime;
                        break;
                    case 3:
                        actualSaveRef.durationArea3 += Time.deltaTime;
                        _trialSave.Time_in_A3 += Time.deltaTime;
                        break;
                }
                }
            }
            else
            {
               // _gameTimeCounter = 0;  //  Is done before!
            }


#endregion
        }
    }

    bool CastSelectPlate (out s_SelectPlate selectedObj)       // For mouse tracking only
    {
        selectedObj = null;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); // Erstelle einen Raycast von der Mausposition

            RaycastHit hit;
            if (Physics.Raycast(ray, out hit)) // Führe den Raycast aus und überprüfe auf Kollisionen
            {
                s_SelectPlate _sp;
                if (hit.collider.gameObject.transform.parent.TryGetComponent<s_SelectPlate>(out _sp))
                {
                    selectedObj = _sp;
                    return true;
                }
            }

        return false;
    }
    
    int CastForArea ()       // return -1 if no area found
    {
        var _objIndex = -1;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        var _arr = Physics.RaycastAll(ray, 100f); // Führe den Raycast aus und überprüfe auf Kollisionen
        foreach (var i in _arr)
        {
            s_ColliderArea_Index _hitComp;
            if (i.collider.gameObject.TryGetComponent<s_ColliderArea_Index>(out _hitComp))
            {
                return _hitComp.GetIndex();
            }
        }
        return _objIndex;
    }

    public void StartGameLoop ()
    {
       actualSaveRef = gameObject.AddComponent<s_SaveOneBlock>();        // FromWeb

        actualSaveRef.reliabilityAgent1 = AllManager.man.Config().reliabilitiesPerPerson0IsPlayer[1];
        actualSaveRef.reliabilityAgent2 = AllManager.man.Config().reliabilitiesPerPerson0IsPlayer[2];
        actualSaveRef.reliabilityAgent3 = AllManager.man.Config().reliabilitiesPerPerson0IsPlayer[3];
        /*var _autArr = FindObjectsOfType<s_DeskAutomaticSelector>();
        foreach (var i in _autArr)      // Get Right reliabilities for right position
        {
            switch (i.GetPlayerIndex())
            { 
                case 1:
                    actualSaveRef.reliabilityAgent1 = i.GetReliability();
                    break;
                case 2:
                    actualSaveRef.reliabilityAgent2 = i.GetReliability();
                    break;
            }
        }*/

        StartCoroutine(WaitAfterPause());
    }

    IEnumerator WaitAfterPause ()
    {
        //GameStateInGame = GameStatesInGame.betweenTrials;

        //scr_expConfig _con = AllManager.man.Config();
        //int _distractors = _con.amountDistractorsPerPerson;
        //int _targets = _con.amountTargetsPerPerson;

        //foreach (var i in deskRefs)
        //{
        //    i.progressRef.SetActive(true);
        //    i.progressRef.GetComponentInChildren<s_ProgressControl>().StartProgress();
        //}
        //yield return new WaitForSecondsRealtime (_con.waitDurationBetweenTrials);      //watit for dur definied in ExpConfig

        //ActualTrialCounter++;  // Do this before saving!
        //TotalTrialsCounter++;

        //foreach (var desk in deskRefs)
        //{
        //    var _plates = new List<s_SelectPlate>(desk.selectPlates);
        //    Helpers.ShuffleList<s_SelectPlate>(_plates);
        //    for (int i = 0; i < _plates.Count; i++)
        //    {
        //        if(i <_targets)
        //        {
        //            _plates[i].SetState(s_SelectPlate.PlateStates.target);
        //        }
        //        else if (i <_distractors + _targets)
        //        {
        //            _plates[i].SetState(s_SelectPlate.PlateStates.distractor, i%3);
        //        }
        //        else
        //        {
        //            _plates[i].SetState(s_SelectPlate.PlateStates.empty);
        //        }
        //    }
        //}
        GameStateInGame = GameStatesInGame.betweenTrials;

        scr_expConfig _con = AllManager.man.Config();
        int _distractors = _con.amountDistractorsPerPerson;
        int _targets = _con.amountTargetsPerPerson;
        yield return new WaitForSecondsRealtime(_con.waitDurationBetweenTrials);      //watit for dur definied in ExpConfig

        ActualTrialCounter++;  // Do this before saving!
        TotalTrialsCounter++;

        var _disappearing = new List<int>();
        if (disappearingTargets)
        {
            var _list = new List<int>();
            foreach (var desk in deskRefs)
            {
                _list.Add(desk.playerID);
            }
            Helpers.ShuffleList(_list);
            float maxDur = AllManager.man.Config().trialsDuration;
            float disTime = AllManager.man.Config().disappearingAfter;
            while (maxDur - disTime > 0 && _list.Count > 0)
            {
                _disappearing.Add(_list[0]);
                _list.RemoveAt(0);
                maxDur -= disTime;
            }
            Debug.Log(_disappearing.Count + " AmountDisappear");
        }

        foreach (var desk in deskRefs)
        {
            foreach (var i in deskRefs)     // Reset Already Select for DisappearingTarget logic
            {
                i.gameObject.GetComponent<s_DeskAutomaticSelector>().ResetAlreadySelected();
            }

            var _plates = new List<s_SelectPlate>(desk.selectPlates);
            Helpers.ShuffleList<s_SelectPlate>(_plates);
            for (int i = 0; i < _plates.Count; i++)
            {
                if(i <_targets)
                {
                    _plates[i].SetState(s_SelectPlate.PlateStates.target);
                    if (_disappearing.Count > 0)
                    {
                        if (i == 0 && _disappearing.Contains(desk.playerID))
                        {
                            int _index = 0;
                            foreach (var val in _disappearing)
                            {
                                _index++;
                                if (val == desk.playerID)
                                    break;
                            }
                            _plates[i].StartCoroutine(_plates[i].DissappearTarget(_index * AllManager.man.Config().disappearingAfter + UnityEngine.Random.Range(-.1f,.1f)));
                        }
                    }
                }
                else if (i < _distractors + _targets)
                {
                    _plates[i].SetState(s_SelectPlate.PlateStates.distractor, i % 3);
                }
                else
                {
                    _plates[i].SetState(s_SelectPlate.PlateStates.empty);
                }
            }
        }

        StartCoroutine (GameTime());
    }
    IEnumerator GameTime()
    {
        // Add Trial Logic
        SaveManager.sm.StartTrial();

        GameStateInGame = GameStatesInGame.inGame;

        yield return new WaitForSecondsRealtime (AllManager.man.Config().trialsDuration);

        foreach (var desk in deskRefs)      // reset TargetDistractorImages
        {
            foreach (var plates in desk.selectPlates)
            {
                plates.SetState(s_SelectPlate.PlateStates.betweenTrials);
            }
        }

        FinishedOneTrial();
    }
    void FinishedOneTrial ()
    {
        SaveManager.sm.EndTrial();
        //Do after every trial
        _actualArea = -1;
        _didEnterAreaThisTrial = new int [] {0,0,0};


        if(s_RoomController.room.GetOverallGameState() == s_RoomController.OverallGameStates.InTraining ? ActualTrialCounter < AllManager.man.Config().amountTrialsInTraining : ActualTrialCounter < AllManager.man.Config().amountTrialsPerBlocks)        // Trialsamount to finish after add here
        {
            StartCoroutine (WaitAfterPause());
        }
        else
        {
            var _ani = FindObjectsOfType<s_start_animation>();
            foreach (var i in _ani)
            {
                i.TriggerToBreake();
            }

            if (s_RoomController.room.GetOverallGameState() == s_RoomController.OverallGameStates.InTraining)
            {
                s_RoomController.room.waitForTrainingFinished = true;
            }
            else
            {
                if (ActualBlockCounter < AllManager.man.Config().amountBlocks)  // is block count lower than max blocks
                {
                    GameState = GameStates.InBreakInExp;
                }
                else    // exp finished
                {
                    SaveManager.sm.AddEntryToAllSaveData(new Dictionary<string, string>{{"Score_Total", s_VSearchScoreHandler.sco.TotalScore.ToString()}});

                    var _saveList = GetComponents<s_SaveOneBlock>();
                    int _c = -1;
                    foreach (var save in _saveList)
                    {
                        _c++;
                        SaveManager.sm.AddEntryToAllSaveData(save.GetResultAsString(_c));   // Add save data to the save manager at the end of the game
                    }

                    SaveManager.sm.WriteCSVFile(false);
                    GameState = GameStates.AfterExperiment;

                    var objects = FindObjectsOfType<s_ShowEndScoreDisplay>();
                    foreach (var obj in objects)
                    {
                        obj.FinishAll();
                    }
                }
            }
        }
    }
}
