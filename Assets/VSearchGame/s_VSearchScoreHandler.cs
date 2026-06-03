using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_VSearchScoreHandler : MonoBehaviour
{
    public enum ScoreAddTypes { PlayerTargetHit, PlayerDistractor, PlayerMiss, PlayerTargetOtherSegment, PlayerDistractorOtherSegment, AgentTargetHit, AgentDistractor, AgentMiss}
    int GetScoreFromType (ScoreAddTypes _type)
    {
        switch (_type)
        {
            case ScoreAddTypes.PlayerTargetHit:
                return 10; 
            case ScoreAddTypes.PlayerDistractor:
                return -5;
            case ScoreAddTypes.PlayerMiss:
                return 0;
            case ScoreAddTypes.PlayerTargetOtherSegment:
                return 5;
            case ScoreAddTypes.PlayerDistractorOtherSegment:
                return -10;
            case ScoreAddTypes.AgentTargetHit:
                return 10;
            case ScoreAddTypes.AgentDistractor:
                return -5;
            case ScoreAddTypes.AgentMiss:
                return 0;
        }
        return 0;
    }
    [HideInInspector] public static s_VSearchScoreHandler sco;
    private int _blockScore = 0;
    public int BlockScore {get{return _blockScore;} private set{_blockScore = value;}}
    private int _totalScore = 0;
    public int TotalScore {get{return _totalScore;} private set{_totalScore = value;}}
    private void Awake() {
        if(sco != null)
        {
            Destroy(this);
        }
        else
        {
            sco = this;
        }
    }

    public void AddScore (ScoreAddTypes scoreType, int playerIndex , MonoBehaviour _callingScript = null)
    {
        int _sco = GetScoreFromType(scoreType);
        TotalScore += _sco;
        BlockScore +=  _sco;
        var _sav = s_VSearchControl.con.GetActualSaveBlock();
        var _trialSave = SaveManager.sm.actualTrialSave;
        _sav.blockScore +=  _sco;
        
        switch (playerIndex)
        {
            case 0:
                _sav.blockScoreParticipant += _sco;
                _trialSave.Score_P += _sco;
                break;
            case 1:
                _sav.blockScoreAgent1 += _sco;
                _trialSave.Score_A1 += _sco;
                break;
            case 2:
                _sav.blockScoreAgent2 += _sco;
                _trialSave.Score_A2 += _sco;
                break;
            case 3:
                _sav.blockScoreAgent3 += _sco;
                _trialSave.Score_A3 += _sco;
                break;
        }
        Debug.Log(_callingScript.name + " added " +  GetScoreFromType(scoreType) + " to score");
    }
    public void ResetScoreAfterBlock (bool resetTotalScore = false)
    {
        BlockScore = 0;
        Debug.Log("Reset Block Score called");
        if(resetTotalScore)
            TotalScore = 0;
    }
}
