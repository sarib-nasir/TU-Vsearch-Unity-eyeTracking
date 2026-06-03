using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using static UnityEngine.ParticleSystem;

public class s_OneTrialSave : MonoBehaviour
{
    string serverURL = "https://webservice.kke.tu-berlin.de/sendTrial.php";
    string saveLoc = "/TrialData/";

    bool init = false;

    public int trial_number = 0;
    public int block_number = 0;
    public bool is_training_block = false;

    public string vp_number;
    public string player_name;

    public string target_color;
    public string target_shape;
    public string condition;
    public float reliabilityAgent1 = 0;
    public float reliabilityAgent2 = 0;
    public float reliabilityAgent3 = 0;

    public string Avatar_Choice_P;
    public string Avatar_Choice_A1;
    public string Avatar_Choice_A2;
    public string Avatar_Choice_A3;
    public int Mouse_Clicks_P = 0;
    public int Mouse_Clicks_A1 = 0;
    public int Mouse_Clicks_A2 = 0;
    public int Mouse_Clicks_A3 = 0;
    public int Mouse_ClicksWithEffect_P = 0;
    public int Mouse_ClicksWithEffect_A1 = 0;
    public int Mouse_ClicksWithEffect_A2 = 0;
    public int Mouse_ClicksWithEffect_A3 = 0;
    public int Mouse_Move_P = 0;
    public int Mouse_Move_A1 = 0;
    public int Mouse_Move_A2 = 0;
    public int Mouse_Move_A3 = 0;
    public int Mouse_MoveOnce_P = 0;
    public int Mouse_MoveOnce_A1 = 0;
    public int Mouse_MoveOnce_A2 = 0;
    public int Mouse_MoveOnce_A3 = 0;
    public float Time_in_P = 0;
    public float Time_in_A1 = 0;
    public float Time_in_A2 = 0;
    public float Time_in_A3 = 0;
    public float Time_1st_MClick_P = 0;
    public float Time_1st_MClick_A1 = 0;
    public float Time_1st_MClick_A2 = 0;
    public float Time_1st_MClick_A3 = 0;
    
    public float Time_To_HitTarget_inseg_P = 0;
    public float Time_To_HitTarget_inseg_A1 = 0;
    public float Time_To_HitTarget_inseg_A2 = 0;
    public float Time_To_HitTarget_inseg_A3 = 0;

    public float Time_To_HitDistractor_inseg_P = 0;
    public float Time_To_HitDistractor_inseg_A1 = 0;
    public float Time_To_HitDistractor_inseg_A2 = 0;
    public float Time_To_HitDistractor_inseg_A3 = 0;

    public int Target_Hit_P = 0;
    public int Target_Hit_A1 = 0;
    public int Target_Hit_A2 = 0;
    public int Target_Hit_A3 = 0;
    public int Agent_Target_Hit_A1 = 0;
    public int Agent_Target_Hit_A2 = 0;
    public int Agent_Target_Hit_A3 = 0;
    public int Distractor_Hit_P = 0;
    public int Distractor_Hit_A1 = 0;
    public int Distractor_Hit_A2 = 0;
    public int Distractor_Hit_A3 = 0;
    public int Miss_P = 0;
    public int Miss_A1 = 0;
    public int Miss_A2 = 0;
    public int Miss_A3 = 0;

    public int AgentHitWithoutPlayerImpact_A1 = 0;
    public int AgentHitWithoutPlayerImpact_A2 = 0;
    public int AgentHitWithoutPlayerImpact_A3 = 0;
    
    //public int Score_Total = 0;       // Is taken from ScoreManager
    //public int Score_byBlock = 0;
    public int Score_P = 0;
    public int Score_A1 = 0;
    public int Score_A2 = 0;
    public int Score_A3 = 0;

    void Start()
    {
        if (SaveManager.sm.initTrialSave)
        {
            init = true;
            SaveManager.sm.initTrialSave = false;
        }
        is_training_block = s_VSearchControl.con.GetIsTraining();
        StartCoroutine(DelayedSetStartThings());
        condition = AllManager.man.Config().Condition.ToString();

        trial_number = s_VSearchControl.con.ActualTrialCounter;
        block_number = s_VSearchControl.con.ActualBlockCounter;
        vp_number = AllManager.man.Config().VP_Nummer;
        player_name = "";

        target_shape = s_VSearchStaticConfig.con.GetTargetSprite().name;
        target_color = s_VSearchStaticConfig.con.GetTargetColor().g == 1 ? "green" : "blue";

       // var _tempList = s_OverallGameManager.gm.GetOtherPlayerAiInGame();
        Avatar_Choice_P = AllManager.man.Config().AvatarNumberSelf.ToString();

        var _automations = FindObjectsOfType<s_OneAgentDefine>();
        foreach (var _a in _automations)
        {
            switch (_a.transform.parent.GetComponent<s_AgentSpwanPos>().postitionIndex)
            {
                case 1:
                    Avatar_Choice_A1 = _a.name;
                    break;
                case 2:
                    Avatar_Choice_A2 = _a.name;
                    break;
                case 3:
                    Avatar_Choice_A3 = _a.name;
                    break;
            }
        }

        var _autArr = FindObjectsOfType<s_DeskAutomaticSelector>();
        foreach (var i in _autArr)      // Get Right reliabilities for right position
        {
            switch (i.GetPlayerIndex())
            {
                case 1:
                    reliabilityAgent1 = i.GetReliability();
                    break;
                case 2:
                    reliabilityAgent2 = i.GetReliability();
                    break;
                case 3:
                    reliabilityAgent3 = i.GetReliability();
                    break;
            }
        }
    }

    IEnumerator DelayedSetStartThings ()
    {
        yield return new WaitForSeconds(1);
        is_training_block = s_VSearchControl.con.GetIsTraining();
    }

    public void FinalizeTrial ()
    {

      //  StartCoroutine(SendString());     // Online send
    }

    int noSuccessCounter = 0;
    //IEnumerator SendString()
    //{
    //    WWWForm form = new WWWForm();

    //    form.AddField("prolificID", s_OverallGameManager.gm.ProlificData["PROLIFIC_PID"]);

    //    form.AddField("trialData", GetStringFromTrialData());
    //    form.AddField("titleLine", init?GetTitleLine():" ");

    //    using UnityWebRequest www = UnityWebRequest.Post(serverURL, form);
    //    yield return www.SendWebRequest();

    //    if (www.result != UnityWebRequest.Result.Success)
    //    {
    //        noSuccessCounter++;
    //        Debug.LogError("ERROR " + www.error);
    //        if (noSuccessCounter >= 5)
    //        {
    //            noSuccessCounter = 0;
    //            // Failed to send Trial data
    //        }
    //        else
    //        {
    //            StartCoroutine(DelaySendAgain());
    //        }
    //    }
    //    else
    //    {
    //        noSuccessCounter = 0;
    //        Debug.Log("String sent successfully!");
    //    }
    //}
    //IEnumerator DelaySendAgain()
    //{
    //    yield return new WaitForSecondsRealtime(.5f);
    //    StartCoroutine(SendString());
    //}

    public string GetStringFromTrialData ()
    {
        string _ret = "";
        Dictionary<string, string> _dic = new Dictionary<string, string>();

        _dic.Add("trial_number", trial_number.ToString());
        _dic.Add("block_number", block_number.ToString());
        _dic.Add("is_training_block", is_training_block.ToString());
        _dic.Add("vp_number", vp_number);
        _dic.Add("player_name", player_name);

        _dic.Add("target_color", target_color);
        _dic.Add("target_shape", target_shape);
        _dic.Add("condition", condition);
        _dic.Add("reliabilityAgent1", reliabilityAgent1.ToString());
        _dic.Add("reliabilityAgent2", reliabilityAgent2.ToString());
        _dic.Add("reliabilityAgent3", reliabilityAgent3.ToString());
        
        _dic.Add("Avatar_Choice_P", Avatar_Choice_P);
        _dic.Add("Avatar_Choice_A1", Avatar_Choice_A1);
        _dic.Add("Avatar_Choice_A2", Avatar_Choice_A2);
        _dic.Add("Avatar_Choice_A3", Avatar_Choice_A3);
        _dic.Add("Mouse_Clicks_P", Mouse_Clicks_P .ToString());
        _dic.Add("Mouse_Clicks_A1", Mouse_Clicks_A1 .ToString());
        _dic.Add("Mouse_Clicks_A2", Mouse_Clicks_A2 .ToString());
        _dic.Add("Mouse_Clicks_A3", Mouse_Clicks_A3 .ToString());
        _dic.Add("Mouse_ClicksWithEffect_P", Mouse_ClicksWithEffect_P .ToString());
        _dic.Add("Mouse_ClicksWithEffect_A1", Mouse_ClicksWithEffect_A1 .ToString());
        _dic.Add("Mouse_ClicksWithEffect_A2", Mouse_ClicksWithEffect_A2 .ToString());
        _dic.Add("Mouse_ClicksWithEffect_A3", Mouse_ClicksWithEffect_A3 .ToString());
        _dic.Add("Mouse_Move_P", Mouse_Move_P .ToString());
        _dic.Add("Mouse_Move_A1", Mouse_Move_A1 .ToString());
        _dic.Add("Mouse_Move_A2", Mouse_Move_A2 .ToString());
        _dic.Add("Mouse_Move_A3", Mouse_Move_A3 .ToString());
        _dic.Add("Mouse_MoveOnce_P", Mouse_MoveOnce_P .ToString());
        _dic.Add("Mouse_MoveOnce_A1", Mouse_MoveOnce_A1 .ToString());
        _dic.Add("Mouse_MoveOnce_A2", Mouse_MoveOnce_A2 .ToString());
        _dic.Add("Mouse_MoveOnce_A3", Mouse_MoveOnce_A3 .ToString());
        _dic.Add("Time_in_P", Time_in_P .ToString());
        _dic.Add("Time_in_A1", Time_in_A1 .ToString());
        _dic.Add("Time_in_A2", Time_in_A2 .ToString());
        _dic.Add("Time_in_A3", Time_in_A3 .ToString());
        _dic.Add("Time_1st_MClick_P", Time_1st_MClick_P .ToString());
        _dic.Add("Time_1st_MClick_A1", Time_1st_MClick_A1 .ToString());
        _dic.Add("Time_1st_MClick_A2", Time_1st_MClick_A2 .ToString());
        _dic.Add("Time_1st_MClick_A3", Time_1st_MClick_A3 .ToString());

        _dic.Add("Time_To_HitTarget_inseg_P", Time_To_HitTarget_inseg_P.ToString());
        _dic.Add("Time_To_HitTarget_inseg_A1", Time_To_HitTarget_inseg_A1.ToString());
        _dic.Add("Time_To_HitTarget_inseg_A2", Time_To_HitTarget_inseg_A2.ToString());
        _dic.Add("Time_To_HitTarget_inseg_A3", Time_To_HitTarget_inseg_A3.ToString());

        _dic.Add("Time_To_HitDistractor_inseg_P", Time_To_HitDistractor_inseg_P.ToString());
        _dic.Add("Time_To_HitDistractor_inseg_A1", Time_To_HitDistractor_inseg_A1.ToString());
        _dic.Add("Time_To_HitDistractor_inseg_A2", Time_To_HitDistractor_inseg_A2.ToString());
        _dic.Add("Time_To_HitDistractor_inseg_A3", Time_To_HitDistractor_inseg_A3.ToString());

        _dic.Add("Target_Hit_P", Target_Hit_P .ToString());
        _dic.Add("Target_Hit_A1", Target_Hit_A1 .ToString());
        _dic.Add("Target_Hit_A2", Target_Hit_A2 .ToString());
        _dic.Add("Target_Hit_A3", Target_Hit_A3 .ToString());
        _dic.Add("Agent_Target_Hit_A1", Agent_Target_Hit_A1 .ToString());
        _dic.Add("Agent_Target_Hit_A2", Agent_Target_Hit_A2 .ToString());
        _dic.Add("Agent_Target_Hit_A3", Agent_Target_Hit_A3 .ToString());
        _dic.Add("Distractor_Hit_P", Distractor_Hit_P .ToString());
        _dic.Add("Distractor_Hit_A1", Distractor_Hit_A1 .ToString());
        _dic.Add("Distractor_Hit_A2", Distractor_Hit_A2 .ToString());
        _dic.Add("Distractor_Hit_A3", Distractor_Hit_A3 .ToString());
        _dic.Add("Miss_P", Miss_P .ToString());
        _dic.Add("Miss_A1", Miss_A1 .ToString());
        _dic.Add("Miss_A2", Miss_A2 .ToString());
        _dic.Add("Miss_A3", Miss_A3 .ToString());
        
        _dic.Add("AgentHitWithoutPlayerImpact_A1", AgentHitWithoutPlayerImpact_A1.ToString());
        _dic.Add("AgentHitWithoutPlayerImpact_A2", AgentHitWithoutPlayerImpact_A2.ToString());
        _dic.Add("AgentHitWithoutPlayerImpact_A3", AgentHitWithoutPlayerImpact_A3.ToString());

        _dic.Add("Score_Total", s_VSearchScoreHandler.sco.TotalScore.ToString());
        _dic.Add("Score_byBlock", s_VSearchScoreHandler.sco.BlockScore.ToString());
        _dic.Add("Score_P", Score_P .ToString());
        _dic.Add("Score_A1", Score_A1 .ToString());
        _dic.Add("Score_A2", Score_A2.ToString());
        _dic.Add("Score_A3", Score_A3.ToString());

        bool _first = true;
        foreach (var elem in _dic)  // Make string
        {
            _ret += (_first ? "\n" : ";") + elem.Value;
            _first = false;
        }

        return _ret;
    }
    public string GetTitleLine ()
    {
        string _ret = "";

        _ret += "trial_number;";
        _ret += "block_number;";
        _ret += "is_training_block;";
        _ret += "vp_number;";
        _ret += "player_name;";

        _ret += "target_color;";
        _ret += "target_shape;";
        _ret += "condition;";
        _ret += "reliabilityAgent1;";
        _ret += "reliabilityAgent2;";
        _ret += "reliabilityAgent3;";

        _ret += "Avatar_Choice_P;";
        _ret += "Avatar_Choice_A1;";
        _ret += "Avatar_Choice_A2;";
        _ret += "Avatar_Choice_A3;";
        _ret += "Mouse_Clicks_P;";
        _ret += "Mouse_Clicks_A1;";
        _ret += "Mouse_Clicks_A2;";
        _ret += "Mouse_Clicks_A3;";
        _ret += "Mouse_ClicksWithEffect_P;";
        _ret += "Mouse_ClicksWithEffect_A1;";
        _ret += "Mouse_ClicksWithEffect_A2;";
        _ret += "Mouse_ClicksWithEffect_A3;";
        _ret += "Mouse_Move_P;";
        _ret += "Mouse_Move_A1;";
        _ret += "Mouse_Move_A2;";
        _ret += "Mouse_Move_A3;";
        _ret += "Mouse_MoveOnce_P;";
        _ret += "Mouse_MoveOnce_A1;";
        _ret += "Mouse_MoveOnce_A2;";
        _ret += "Mouse_MoveOnce_A3;";
        _ret += "Time_in_P;";
        _ret += "Time_in_A1;";
        _ret += "Time_in_A2;";
        _ret += "Time_in_A3;";
        _ret += "Time_1st_MClick_P;";
        _ret += "Time_1st_MClick_A1;";
        _ret += "Time_1st_MClick_A2;";
        _ret += "Time_1st_MClick_A3;";

        _ret += "Time_To_HitTarget_inseg_P;";
        _ret += "Time_To_HitTarget_inseg_A1;";
        _ret += "Time_To_HitTarget_inseg_A2;";
        _ret += "Time_To_HitTarget_inseg_A3;";

        _ret += "Time_To_HitDistractor_inseg_P;";
        _ret += "Time_To_HitDistractor_inseg_A1;";
        _ret += "Time_To_HitDistractor_inseg_A2;";
        _ret += "Time_To_HitDistractor_inseg_A3;";

        _ret += "Target_Hit_P;";
        _ret += "Target_Hit_A1;";
        _ret += "Target_Hit_A2;";
        _ret += "Target_Hit_A3;";
        _ret += "Agent_Target_Hit_A1;";
        _ret += "Agent_Target_Hit_A2;";
        _ret += "Agent_Target_Hit_A3;";
        _ret += "Distractor_Hit_P;";
        _ret += "Distractor_Hit_A1;";
        _ret += "Distractor_Hit_A2;";
        _ret += "Distractor_Hit_A3;";
        _ret += "Miss_P;";
        _ret += "Miss_A1;";
        _ret += "Miss_A2;";
        _ret += "Miss_A3;";

        _ret += "AgentHitWithoutPlayerImpact_A1;";
        _ret += "AgentHitWithoutPlayerImpact_A2;";
        _ret += "AgentHitWithoutPlayerImpact_A3;";

        _ret += "Score_Total;";
        _ret += "Score_byBlock;";
        _ret += "Score_P;";
        _ret += "Score_A1;";
        _ret += "Score_A2;";
        _ret += "Score_A3;";

        return _ret;
    }
}
