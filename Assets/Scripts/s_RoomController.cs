using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using ViveSR.anipal.Eye;

public class s_RoomController : MonoBehaviour
{
    [SerializeField] GameObject malePrefab;
    [SerializeField] GameObject malePrefab2;

    [SerializeField] GameObject femalePrefab;
    [SerializeField] GameObject femalePrefab2;
    
    [SerializeField] GameObject naoPrefabFemale;
    [SerializeField] GameObject naoPrefabFemale2;
    [SerializeField] GameObject naoPrefabFemale3;
    [SerializeField] GameObject naoPrefabMale;
    [SerializeField] GameObject naoPrefabMale2;
    [SerializeField] GameObject naoPrefabMale3;

    [SerializeField] GameObject aiPrefab;
    [SerializeField] GameObject aiPrefab2; 
    [SerializeField] GameObject aiPrefab3;

    List<s_OneAgentDefine> tempAgentOrder = new List<s_OneAgentDefine>();

    public enum OverallGameStates { LookAtRoom, InIntroduce, InTraining, InGame }
    private OverallGameStates overallGameState = OverallGameStates.LookAtRoom;
    public OverallGameStates GetOverallGameState () { return overallGameState; }

    public readonly Dictionary <int, AgentTypes[]> configAgentTypes = new Dictionary <int, AgentTypes[]>
    {
        {0, new [] {AgentTypes.AI, AgentTypes.AI2, AgentTypes.AI3 } },      // To be edited
        {1, new [] {AgentTypes.NaoFemale, AgentTypes.NaoFemale2, AgentTypes.NaoFemale3}},
        //{2, new [] {AgentTypes.NaoFemale, AgentTypes.NaoMale2, AgentTypes.NaoMale3 }},
        //{3, new [] {AgentTypes.NaoFemale, AgentTypes.NaoMale2, AgentTypes.NaoFemale3 }},
        //{4, new [] {AgentTypes.NaoMale, AgentTypes.NaoMale2, AgentTypes.NaoFemale3 }},
        //{5, new [] {AgentTypes.NaoMale, AgentTypes.NaoFemale2, AgentTypes.NaoFemale3 }},
        //{6, new [] {AgentTypes.NaoMale, AgentTypes.NaoFemale2, AgentTypes.NaoMale3 }},
        //{7, new [] {AgentTypes.NaoFemale, AgentTypes.NaoFemale2, AgentTypes.NaoFemale3 }},
        //{8, new [] {AgentTypes.NaoMale, AgentTypes.NaoMale2, AgentTypes.NaoMale3 }},

        {9, new [] {AgentTypes.Male2, AgentTypes.Female, AgentTypes. Female2}},
        {10, new [] {AgentTypes.Male, AgentTypes.Female, AgentTypes. Female2}},
        {11, new [] {AgentTypes.Male, AgentTypes.Male2, AgentTypes. Female2}},
        {12, new [] {AgentTypes.Male, AgentTypes.Male2, AgentTypes. Female}},

    };

    public enum AgentTypes { Male, Female, NaoMale, NaoFemale, NaoMale2, NaoMale3, NaoFemale2, NaoFemale3, AI, AI2, AI3, Male2, Female2}
    public static s_RoomController room;
    public Dictionary<int, GameObject> spawnPoints = new Dictionary<int, GameObject>();
    private void Awake() {
        if(room != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            room = this;
        }
    }

    private void Start()
    {
        AssignSpawnPoints();
    }

    public bool waitForTrainingFinished = false;
    private bool wasTrainingDoneBefore = false;
    public void GoToNextGameState (OverallGameStates _nextGameState)
    {
        if(_nextGameState != overallGameState || _nextGameState == OverallGameStates.InTraining)    // Allow training twice
        {
            _onceSpace = false;
            overallGameState = _nextGameState;

            switch (overallGameState)
            {
                case OverallGameStates.InIntroduce:
                    int _tempIndex = AllManager.man.Config().Condition;
                    //if (_tempIndex >= 1 && _tempIndex <= 8)
                    //    _tempIndex = Random.Range(1, 9);
                    if (_tempIndex == 13)
                        _tempIndex = Random.Range(9, 13);
                    SpawnOthers(configAgentTypes[_tempIndex]);
                    var _dic = new Dictionary<string,string>();
                    _dic.Add("condition_is", _tempIndex.ToString());
                    _dic.Add("_vp_number", AllManager.man.Config().VP_Nummer);
                    SaveManager.sm.AddEntryToAllSaveData(_dic);
                    break;
                case OverallGameStates.InTraining:
                    var _tar = FindObjectsOfType<s_ShowTargetScript>();
                    foreach (var i in _tar)
                    {
                        i.ActivateTargetShow();
                    }

                    StartCoroutine(DelayedStartGame(10));
                    // Trigger GamingPose
                    var _ani = FindObjectsOfType<s_start_animation>();
                    foreach (var i in _ani)
                    {
                        i.TriggerToGaming();
                    }
                    if(wasTrainingDoneBefore)
                    {
                        wasTrainingDoneBefore =true;
                    }
                    break;
                case OverallGameStates.InGame:
                    StartCoroutine(DelayedStartGame(5));
                    // Trigger GamingPose
                    var _ani2 = FindObjectsOfType<s_start_animation>();
                    foreach (var i1 in _ani2)
                    {
                        i1.TriggerToGaming();
                    }
                    break;
            }
        }
    }

    IEnumerator DelayedStartGame(float delay = 2f)
    {
        yield return new WaitForSeconds(delay);
        s_VSearchControl.con.GameState =s_VSearchControl.GameStates.tempState;            
        s_VSearchControl.con.GameState =s_VSearchControl.GameStates.InExperiment;            
    }

    bool _onceSpace = false;

    private void Update()
    {
        // temp
        if(Input.GetKeyDown(KeyCode.K))
        {
            UnityEngine.Debug.Log("Click K");
            var _ani = FindObjectsOfType<s_start_animation>();
            foreach (var i in _ani)
            {
                UnityEngine.Debug.Log("Loop K");
                i.Click();
            }
        }
        if(!_onceSpace)
        {
            if(Input.GetKeyDown(KeyCode.Space))
            {
                UnityEngine.Debug.Log("Space pressed");
                StartCoroutine (SpaceReset());
                switch (overallGameState)
                {
                    case OverallGameStates.LookAtRoom:
                        GoToNextGameState(OverallGameStates.InIntroduce); 
                        break;
                    case OverallGameStates.InIntroduce:
                        GoToNextGameState(OverallGameStates.InTraining);
                        break;
                    case OverallGameStates.InTraining:
                        if(waitForTrainingFinished)
                        {
                            GoToNextGameState(OverallGameStates.InGame);
                            s_VSearchScoreHandler.sco.ResetScoreAfterBlock(true);
                        }
                        break;

                }
            }
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            var _arr = FindObjectsOfType<s_OneAgentDefine>();
            List<s_OneAgentDefine> _list = new List<s_OneAgentDefine>();
            foreach (var obj in _arr)
            {
                _list.Add(obj);
                obj.alreadySaidReady = false;
            }
            Helpers.ShuffleList(_list);

            _list[0].SayThatIAmReady();
        }

        if (Input.GetKeyDown (KeyCode.R)) 
        {
            if(overallGameState == OverallGameStates.InTraining && waitForTrainingFinished)
            {
                s_VSearchControl.con.amountTargetHitInTraining = 0;
                waitForTrainingFinished = false;

                var _ani2 = FindObjectsOfType<s_start_animation>();
                foreach (var i in _ani2)
                {
                    i.TriggerToGaming();
                }

                StartCoroutine(DelayedStartGame(3));  // Copied from Change state but is already in this state
            }
        }
        if(Input.GetKeyDown (KeyCode.C))    // Start calibration
        {
            try
            {
                SRanipal_Eye_v2.LaunchEyeCalibration();
            } catch { }
        }
    }
    IEnumerator SpaceReset ()
    {
        yield return new WaitForSecondsRealtime(1f);
        _onceSpace = false;
    }



    private void AssignSpawnPoints()
    {
        var _spawn = FindObjectsOfType<s_AgentSpwanPos>();
        foreach (var sp in _spawn)
        {
            spawnPoints.Add(sp.agentIndex, sp.gameObject);
        }
    }

    public void SpawnOthers(AgentTypes[] _agentTypes3Indexes) 
    {
        float _minSpawnDelay = .1f;
        float _maxSpawnDelay = 1f;
        int c = 0;

        StartCoroutine(DelayedIntrodoceAgents(_maxSpawnDelay + 6));

        foreach (var item in _agentTypes3Indexes)
        {
            c++;
            switch (item)
            {
                case AgentTypes.Male:
                    StartCoroutine(DelayedSpwanAgent(malePrefab, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.Female:
                    StartCoroutine(DelayedSpwanAgent(femalePrefab, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.NaoFemale:
                    StartCoroutine(DelayedSpwanAgent(naoPrefabFemale, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.NaoFemale2:
                    StartCoroutine(DelayedSpwanAgent(naoPrefabFemale2, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.NaoFemale3:
                    StartCoroutine(DelayedSpwanAgent(naoPrefabFemale3, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.NaoMale:
                    StartCoroutine(DelayedSpwanAgent(naoPrefabMale, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.NaoMale2:
                    StartCoroutine(DelayedSpwanAgent(naoPrefabMale2, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.NaoMale3:
                    StartCoroutine(DelayedSpwanAgent(naoPrefabMale3, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.AI:
                    StartCoroutine(DelayedSpwanAgent(aiPrefab, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.AI2:
                    StartCoroutine(DelayedSpwanAgent(aiPrefab2, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.AI3:
                    StartCoroutine(DelayedSpwanAgent(aiPrefab3, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.Male2:
                    StartCoroutine(DelayedSpwanAgent(malePrefab2, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
                case AgentTypes.Female2:
                    StartCoroutine(DelayedSpwanAgent(femalePrefab2, c, _minSpawnDelay, _maxSpawnDelay));
                    break;
            }
        }
    }

    //IEnumerator DelayedIntrodoceAgents(float delay)
    //{

        IEnumerator DelayedIntrodoceAgents (float delay)
    {
        float tempDelay = 0.0f; 
        
        Helpers.ShuffleList(tempAgentOrder);
        yield return new WaitForSecondsRealtime(delay);

        if(AllManager.man.Config().robotDoTalk) 
        {
            tempAgentOrder.ForEach(agent =>{
                tempDelay += 1f;    // Delay between agents
                agent.StartCoroutine(agent.IntroduceSelf(tempDelay));
                tempDelay += agent.GetSayDuration();
            });
        }
    }
    IEnumerator DelayedSpwanAgent (GameObject _prefab, int index, float min,  float max)
    {
        yield return new WaitForSeconds(Random.Range(min,max));

        var _dic = new Dictionary<string, string>();
        _dic.Add("other_agents_pos_" + index, _prefab.name);
        UnityEngine.Debug.Log(SaveManager.sm);
        SaveManager.sm.AddEntryToAllSaveData(_dic);

        GameObject tempAgent = GameObject.Instantiate(_prefab, spawnPoints[index].transform);
        tempAgent.GetComponent<s_OneAgentDefine>().AssignReliability(spawnPoints[index].GetComponent<s_AgentSpwanPos>().reliabilityIndex);
        tempAgentOrder.Add(tempAgent.GetComponent<s_OneAgentDefine>());
}

}
