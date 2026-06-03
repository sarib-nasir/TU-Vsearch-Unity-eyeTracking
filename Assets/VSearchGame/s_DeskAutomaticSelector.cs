using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_DeskAutomaticSelector : MonoBehaviour
{
    private s_DeskLogic _oneDeskRef; 
    [SerializeField] bool _isPlayerDesk = false;
    public bool GetIsPlayerDesk() {  return _isPlayerDesk; }
    [Header("player index is the index that is loaded from the config file")]
    [SerializeField] int _playerIndex = 0; // 0 is player
    public int GetPlayerIndex () { return _playerIndex; }
    // is loaded
    private float _reliability;
    public float GetReliability () { return _reliability; }
    int _amountTrialsPerBlock;
    int _amountTrialsTraining;
    float _oneTrialDuration;

    private List <bool> FindNextTarget = new List<bool>();
    private void Awake() {
        _oneDeskRef = GetComponent<s_DeskLogic>();
    }
    void Start()
    {
        s_VSearchControl.con.GameStateInGameCallable += GameStateInGameChanged;
        s_VSearchControl.con.GameStateCallable += StateOfExperimentChanged;
        
        //Do config stuff
        var _config = AllManager.man.Config();
        _reliability = _config.reliabilitiesPerPerson0IsPlayer[_playerIndex];
        _amountTrialsPerBlock = _config.amountTrialsPerBlocks;
        _amountTrialsTraining = _config.amountTrialsInTraining;
        _oneTrialDuration = _config.trialsDuration;

    }
    void StateOfExperimentChanged (s_VSearchControl.GameStates _gameState)
    {
        switch (_gameState){
            case s_VSearchControl.GameStates.InExperiment:
                if(s_RoomController.room.GetOverallGameState() == s_RoomController.OverallGameStates.InTraining)
                {
                    AssignRightReliability();
                    CalculateIfTargetIsFoundOrNotList(true);        
                }
                else
                {
                    CalculateIfTargetIsFoundOrNotList(false);        
                }
                break;
        }
    }

    void AssignRightReliability ()
    {
        var _avatars = FindObjectsOfType<s_OneAgentDefine>();
        foreach (var _avatar in _avatars)
        {
            if(_playerIndex == _avatar.transform.parent.GetComponent<s_AgentSpwanPos>().postitionIndex)
            {
                _reliability = _avatar.GetReliability();
            }
        }
    }

    void GameStateInGameChanged (s_VSearchControl.GameStatesInGame _gameState)
    {
        switch (_gameState)
        {
            case s_VSearchControl.GameStatesInGame.inGame:
                StartGameTrial();
                break;
        }
    } 
    void CalculateIfTargetIsFoundOrNotList (bool isTraining)
    {
        if (FindNextTarget.Count > 0)
        {
            Debug.LogWarning("NextTargetListInSelectTargetIsNotEmty");
        }
        FindNextTarget.Clear();
        int _trials = isTraining ? _amountTrialsTraining : _amountTrialsPerBlock;

        for (int i = 0; i < _trials; i++)
        {
            FindNextTarget.Add(((int)((float)_trials * _reliability))>i);
        }
        Helpers.ShuffleList(FindNextTarget);
    }
    void StartGameTrial ()
    {
        if(!_isPlayerDesk)
        {
            //Select randomly between .25 and .75% of trial duration
            switch (_playerIndex)
            {
                case 1:
                    SaveManager.sm.actualTrialSave.AgentHitWithoutPlayerImpact_A1 = FindNextTarget[0]?1:0;
                    break;
                case 2:
                    SaveManager.sm.actualTrialSave.AgentHitWithoutPlayerImpact_A2 = FindNextTarget[0]?1:0;
                    break; 
                case 3:
                    SaveManager.sm.actualTrialSave.AgentHitWithoutPlayerImpact_A3 = FindNextTarget[0]?1:0;
                    break; 
            }
            StartCoroutine(DelayedAutomaticSelectPlayer(Random.Range(_oneTrialDuration*.75f, _oneTrialDuration*.25f)));
        }
    }
    public void ResetAlreadySelected ()
    {
        _selectedAlready = false;
    }
    bool _selectedAlready = false;
    public bool SelectTargetWhenOterwiseDisappear()
    {
        if (!_selectedAlready)
        {
            ClickTarget();
            bool _ac = FindNextTarget[0];
            //      Debug.LogError(_playerIndex + " REMOVE DIS");
            FindNextTarget.RemoveAt(0);
            _selectedAlready = true;
            return _ac;
        }
        return false;
    }
    IEnumerator DelayedAutomaticSelectPlayer (float _delay)
    {
        yield return new WaitForSeconds (_delay);
        if (!_selectedAlready)
        {
            _selectedAlready = true;
            ClickTarget();
            //      Debug.LogError(_playerIndex + " REMOVE AUTO");
            FindNextTarget.RemoveAt(0);
        }
        else
        {
            Debug.Log("Already Selected");
        }
    }

    void ClickTarget ()
    {
        if(FindNextTarget[0])
        {
            foreach (var item in _oneDeskRef.selectPlates)
            {
                if (item.actualState == s_SelectPlate.PlateStates.target)
                {
                    var _ag = FindObjectsOfType<s_AgentSpwanPos>();
                    foreach (var i in _ag)
                    {
                        if (i.postitionIndex == _playerIndex)
                        {
                            var _anii = i.GetComponentInChildren<s_start_animation>();
                            _anii.Click();
                        }
                    }

                    item.PlateClicked(true);
                    break;
                }
            }
        }
    }
}
