using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_SaveOneBlock : MonoBehaviour
{
    public float reliabilityAgent1 = 0;
    public float reliabilityAgent2 = 0;
    public float reliabilityAgent3= 0;

    public int blockScore = 0;
    public int blockScoreParticipant = 0;
    public int blockScoreAgent1 = 0;
    public int blockScoreAgent2 = 0;
    public int blockScoreAgent3 = 0;
    public int MouseClicks_0 = 0;
    public int MouseClicks_1 = 0;
    public int MouseClicks_2 = 0;
    public int MouseClicks_3 = 0;
    public int MouseClicksWithSenseArea0 = 0;
    public int MouseClicksWithSenseArea1 = 0;
    public int MouseClicksWithSenseArea2 = 0;
    public int MouseClicksWithSenseArea3 = 0;
    public int amountMovementInArea0 = 0;
    public int amountMovementInArea1 = 0;
    public int amountMovementInArea2 = 0;
    public int amountMovementInArea3 = 0;
    public int amountWasMovementInArea0 = 0;
    public int amountWasMovementInArea1 = 0;
    public int amountWasMovementInArea2 = 0;
    public int amountWasMovementInArea3 = 0;

    public float durationArea0;
    public float durationArea1;
    public float durationArea2;
    public float durationArea3;

    public List <float> timeToFirstClick0 = new List<float> ();
    public List <float> timeToFirstClick1= new List<float> ();
    public List <float> timeToFirstClick2 = new List<float> ();
    public List <float> timeToFirstClick3 = new List<float> ();

    public float averageTimeToFirstClick0 { get {return Helpers.GetAvaerageFromList(timeToFirstClick0);}}
    public float averageTimeToFirstClick1 { get {return Helpers.GetAvaerageFromList(timeToFirstClick1);}}
    public float averageTimeToFirstClick2 { get {return Helpers.GetAvaerageFromList(timeToFirstClick2);}}
    public float averageTimeToFirstClick3 { get {return Helpers.GetAvaerageFromList(timeToFirstClick3);}}
    public float standartDeviationTimeToFirstClick0 { get {return Helpers.CalculateStandardDeviation(timeToFirstClick0);}}
    public float standartDeviationTimeToFirstClick1 { get {return Helpers.CalculateStandardDeviation(timeToFirstClick1);}}
    public float standartDeviationTimeToFirstClick2 { get {return Helpers.CalculateStandardDeviation(timeToFirstClick2);}}
    public float standartDeviationTimeToFirstClick3 { get {return Helpers.CalculateStandardDeviation(timeToFirstClick3);}}


    public int amountTargetHits0 = 0;
    public int amountTargetHits1 = 0;
    public int amountTargetHits2 = 0;
    public int amountTargetHits3 = 0;
    public int amountTargetHitsAgent1 = 0;
    public int amountTargetHitsAgent2 = 0;
    public int amountTargetHitsAgent3 = 0;
    public int amountDistractorHits0 = 0;
    public int amountDistractorHits1 = 0;
    public int amountDistractorHits2 = 0;
    public int amountDistractorHits3 = 0;

    public int amountTargetMiss0 = 0;
    public int amountTargetMiss1 = 0;
    public int amountTargetMiss2 = 0;
    public int amountTargetMiss3 = 0;

    public Dictionary<string, string> GetResultAsString (int blockIndex)
    {
        Dictionary<string, string> _ret = new Dictionary<string, string>
        {
            { "Mouse_Clicks_P" + "_B" + (blockIndex + 1), MouseClicks_0.ToString() },
            { "Mouse_Clicks_A1" + "_B" + (blockIndex + 1), MouseClicks_1.ToString() },
            { "Mouse_Clicks_A2" + "_B" + (blockIndex + 1), MouseClicks_2.ToString() },
            { "Mouse_Clicks_A3" + "_B" + (blockIndex + 1), MouseClicks_3.ToString() },
            { "Mouse_ClicksWithEffect_P" + "_B" + (blockIndex + 1), MouseClicksWithSenseArea0.ToString() },
            { "Mouse_ClicksWithEffect_A1" + "_B" + (blockIndex + 1), MouseClicksWithSenseArea1.ToString() },
            { "Mouse_ClicksWithEffect_A2" + "_B" + (blockIndex + 1), MouseClicksWithSenseArea2.ToString() },
            { "Mouse_ClicksWithEffect_A3" + "_B" + (blockIndex + 1), MouseClicksWithSenseArea3.ToString() },
            { "Mouse_Move_P" + "_B" + (blockIndex + 1), amountMovementInArea0.ToString() },
            { "Mouse_Move_A1" + "_B" + (blockIndex + 1), amountMovementInArea1.ToString() },
            { "Mouse_Move_A2" + "_B" + (blockIndex + 1), amountMovementInArea2.ToString() },
            { "Mouse_Move_A3" + "_B" + (blockIndex + 1), amountMovementInArea3.ToString() },
            { "Mouse_MoveOnce_P" + "_B" + (blockIndex + 1), amountWasMovementInArea0.ToString() },
            { "Mouse_MoveOnce_A1" + "_B" + (blockIndex + 1), amountWasMovementInArea1.ToString() },
            { "Mouse_MoveOnce_A2" + "_B" + (blockIndex + 1), amountWasMovementInArea2.ToString() },
            { "Mouse_MoveOnce_A3" + "_B" + (blockIndex + 1), amountWasMovementInArea3.ToString() },
            { "Time_in_P" + "_B" + (blockIndex + 1), durationArea0.ToString() },
            { "Time_in_A1" + "_B" + (blockIndex + 1), durationArea1.ToString() },
            { "Time_in_A2" + "_B" + (blockIndex + 1), durationArea2.ToString() },
            { "Time_in_A3" + "_B" + (blockIndex + 1), durationArea3.ToString() },
            { "Time_1st_MClick_P" + "_B" + (blockIndex + 1), averageTimeToFirstClick0.ToString() },
            { "Time_1st_MClick_A1" + "_B" + (blockIndex + 1), averageTimeToFirstClick1.ToString() },
            { "Time_1st_MClick_A2" + "_B" + (blockIndex + 1), averageTimeToFirstClick2.ToString() },
            { "Time_1st_MClick_A3" + "_B" + (blockIndex + 1), averageTimeToFirstClick3.ToString() },
            { "Time_SD_1st_MClick_P" + "_B" + (blockIndex + 1), standartDeviationTimeToFirstClick0.ToString() },
            { "Time_SD_1st_MClick_A1" + "_B" + (blockIndex + 1), standartDeviationTimeToFirstClick1.ToString() },
            { "Time_SD_1st_MClick_A2" + "_B" + (blockIndex + 1), standartDeviationTimeToFirstClick2.ToString() },
            { "Time_SD_1st_MClick_A3" + "_B" + (blockIndex + 1), standartDeviationTimeToFirstClick3.ToString() },
            { "Target_Hit_P" + "_B" + (blockIndex + 1), amountTargetHits0.ToString() },
            { "Target_Hit_A1" + "_B" + (blockIndex + 1), amountTargetHits1.ToString() },
            { "Target_Hit_A2" + "_B" + (blockIndex + 1), amountTargetHits2.ToString() },
            { "Target_Hit_A3" + "_B" + (blockIndex + 1), amountTargetHits3.ToString() },
            { "Agent1_Target_Hit" + "_B" + (blockIndex + 1), amountTargetHitsAgent1.ToString() },
            { "Agent2_Target_Hit" + "_B" + (blockIndex + 1), amountTargetHitsAgent2.ToString() },
            { "Agent3_Target_Hit" + "_B" + (blockIndex + 1), amountTargetHitsAgent3.ToString() },
            { "Distractor_Hit_P" + "_B" + (blockIndex + 1), amountDistractorHits0.ToString() },
            { "Distractor_Hit_A1" + "_B" + (blockIndex + 1), amountDistractorHits1.ToString() },
            { "Distractor_Hit_A2" + "_B" + (blockIndex + 1), amountDistractorHits2.ToString() },
            { "Distractor_Hit_A3" + "_B" + (blockIndex + 1), amountDistractorHits3.ToString() },



            { "Score_byBlock" + "_B" + (blockIndex + 1), blockScore.ToString() },
            { "Score_P" + "_B" + (blockIndex + 1), blockScoreParticipant.ToString() },
            { "Score_A1" + "_B" + (blockIndex + 1), blockScoreAgent1.ToString() },
            { "Score_A2" + "_B" + (blockIndex + 1), blockScoreAgent2.ToString() },
            { "Score_A3" + "_B" + (blockIndex + 1), blockScoreAgent3.ToString() }
        };

        _ret.Add("ReliabilityA1" + "_B" + (blockIndex + 1), reliabilityAgent1.ToString());
        _ret.Add("ReliabilityA2" + "_B" + (blockIndex + 1), reliabilityAgent2.ToString());
        _ret.Add("ReliabilityA3" + "_B" + (blockIndex + 1), reliabilityAgent3.ToString());

        _ret.Add("amountTargetMiss0" + "_B" + (blockIndex + 1), amountTargetMiss0.ToString());
        _ret.Add("amountTargetMiss1" + "_B" + (blockIndex + 1), amountTargetMiss1.ToString());
        _ret.Add("amountTargetMiss2" + "_B" + (blockIndex + 1), amountTargetMiss2.ToString());
        _ret.Add("amountTargetMiss3" + "_B" + (blockIndex + 1), amountTargetMiss3.ToString());

        return _ret;
    }

}


