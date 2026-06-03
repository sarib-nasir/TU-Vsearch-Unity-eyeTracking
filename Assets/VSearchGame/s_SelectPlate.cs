using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class s_SelectPlate : MonoBehaviour
{
    public int playerIndex = 0;
    public s_DeskLogic deskOwnerRef;
    public s_VSearchControl vSearchControlRef;
    public PlateStates actualState = PlateStates.betweenTrials;
    public bool isBeeingWatched = false;
    public enum PlateStates
    { betweenTrials, empty, distractor, target, alreadyClicked, disappeared }
    [SerializeField] GameObject _debugPosSprite; 
    [SerializeField] SpriteRenderer _displaySprite; 
    [SerializeField] SpriteRenderer _highlightSprite; 
    [SerializeField] GameObject _rotateDisplay; 
    [SerializeField] GameObject _collision; 
    [SerializeField] Material _highlightMat; 
    Material _baseMaterial;

    bool _showTargetHit;
    bool _showTargetMiss;

    public bool _didPlayerClick = false;

    void Start()
    {
        _baseMaterial = _collision.GetComponent<Renderer>().material;
      //  Destroy(_debugPosSprite);   // Destroy visual position
        _debugPosSprite.SetActive(false);
        _highlightSprite.gameObject.SetActive(false);

        _showTargetHit = AllManager.man.Config().ShowTargetHitSprite;
        _showTargetMiss = AllManager.man.Config().ShowTargetMissDistractorSprite;

      //  Debug.Log(_showTargetHit + "hit  ---   miss: " +  _showTargetMiss);
    }

    public void ChangeBeeingWatched (bool _isWatched)
    {
        if (_isWatched != isBeeingWatched)
        {
         //   AddRemoveFromWatchedList(_isWatched);
            isBeeingWatched = _isWatched;
            if(_isWatched)
            {
                startWatched();
            } 
            else
            {
                endWatched();
            }
        }
    }
    void AddRemoveFromWatchedList (bool _add)
    {
        if(!vSearchControlRef.watchedPlates.Contains(this) && _add)
        {
            vSearchControlRef.watchedPlates.Add(this);
        }
        if (vSearchControlRef.watchedPlates.Contains(this) && !_add)
        {
            vSearchControlRef.watchedPlates.Remove(this);
        }
    }
    void startWatched ()
    {
        Debug.Log("Start watch " + gameObject.name);
        if(s_VSearchControl.con.GameState == s_VSearchControl.GameStates.InTraining || s_VSearchControl.con.GameState == s_VSearchControl.GameStates.InExperiment)
        {
            _debugPosSprite.SetActive(AllManager.man.Config().ShowEyeHighlightSprite ? true : false);
        }
    }
    void endWatched ()
    {
        _debugPosSprite.SetActive(false);
        Debug.Log("End watch " + gameObject.name);

    }
    public void PlateClicked (bool didComputerClick = false)
    {
        switch (actualState)
        {
            case PlateStates.target:
                if(didComputerClick) {
                    s_VSearchScoreHandler.sco.AddScore (s_VSearchScoreHandler.ScoreAddTypes.AgentTargetHit, playerIndex, this);
                    PlayClickAnimation(playerIndex);
                } else
                {
                    if(playerIndex == 0)
                    {
                        s_VSearchScoreHandler.sco.AddScore (s_VSearchScoreHandler.ScoreAddTypes.PlayerTargetHit, playerIndex, this);
                        s_VSearchControl.con.amountTargetHitInTraining++;
                    }
                    else
                        s_VSearchScoreHandler.sco.AddScore (s_VSearchScoreHandler.ScoreAddTypes.PlayerTargetOtherSegment,playerIndex, this);
                }
                SetHighlight(true);
                deskOwnerRef.PlaySuccessSound();
                SetState(PlateStates.alreadyClicked);
                _didPlayerClick = !didComputerClick;
                AddMouseClickWithSense(false, didComputerClick);

                DoRimFeedback(s_RimControl.Feedback.target);
                break;
            case PlateStates.alreadyClicked:
                break;
            case PlateStates.distractor:
                if(didComputerClick) {
                    s_VSearchScoreHandler.sco.AddScore (s_VSearchScoreHandler.ScoreAddTypes.AgentDistractor, playerIndex, this);
                } else {
                    if(playerIndex == 0)
                        s_VSearchScoreHandler.sco.AddScore (s_VSearchScoreHandler.ScoreAddTypes.PlayerDistractor, playerIndex, this);
                    else
                        s_VSearchScoreHandler.sco.AddScore (s_VSearchScoreHandler.ScoreAddTypes.PlayerDistractorOtherSegment,playerIndex, this);
                }
                SetHighlight(true, true);
                _didPlayerClick = true; // only player select wrong ones
                _displaySprite.color = new Color (1,1,1,.3f);
                SetState(PlateStates.alreadyClicked);
                AddMouseClickWithSense(true, didComputerClick);

                DoRimFeedback(s_RimControl.Feedback.distractor);
                break;
            case PlateStates.empty:
                _displaySprite.sprite = null;
                break;
            case PlateStates.betweenTrials:
                Debug.Log("Plate clicked when between Trials");
                break;
        }
    }
    void PlayClickAnimation (int index)
    {
        //GameObject _go;

        //if( TryGetComponent (out _go))


        //var _avatars = FindObjectsOfType<s_start_animation>();
        //foreach (var _avatar in _avatars)
        //{
            
        //    if (index == GetComponentInParent<s_AgentSpwanPos>().agentIndex)
        //    {
        //        _avatar.Click();
        //    }
        //}
    }
  //7  void ContinueClickAni (GameObject posObject)
    void AddMouseClickWithSense (bool _distractor, bool didComputerClick)
    {
        var _s = s_VSearchControl.con.GetActualSaveBlock();
        var _t = SaveManager.sm.actualTrialSave;

        if(!_distractor)
        {
            switch (playerIndex)
            {
                case 0:
                    _t.Time_To_HitTarget_inseg_P = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 1:
                    _t.Time_To_HitTarget_inseg_A1 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 2:
                    _t.Time_To_HitTarget_inseg_A2 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 3:
                    _t.Time_To_HitTarget_inseg_A3 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
            }
        }
        else
        {
            switch (playerIndex)
            {
                case 0:
                    if(_t.Time_To_HitDistractor_inseg_P == 0)
                        _t.Time_To_HitDistractor_inseg_P = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 1:
                    if (_t.Time_To_HitDistractor_inseg_A1 == 0)
                        _t.Time_To_HitDistractor_inseg_A1 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 2:
                    if (_t.Time_To_HitDistractor_inseg_A2 == 0)
                        _t.Time_To_HitDistractor_inseg_A2 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 3:
                    if (_t.Time_To_HitDistractor_inseg_A3 == 0)
                        _t.Time_To_HitDistractor_inseg_A3 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
            }
        }

        if (!didComputerClick)
        {
            switch (playerIndex)
            {
                case 0:
                    _s.MouseClicksWithSenseArea0 ++;
                    _t.Mouse_ClicksWithEffect_P++;
                    break;
                case 1:
                    _s.MouseClicksWithSenseArea1 ++;
                    _t.Mouse_ClicksWithEffect_A1++;
                    break;
                case 2:
                    _s.MouseClicksWithSenseArea2 ++;
                    _t.Mouse_ClicksWithEffect_A2++;
                    break;
               	case 3: 
               		_s.MouseClicksWithSenseArea3 ++;
                    _t.Mouse_ClicksWithEffect_A3++;
                    break;
            }

            if(_distractor)     // Distractor hit from player
            {
                switch (playerIndex)
                {
                    case 0:
                        _s.amountDistractorHits0 ++;
                        _t.Distractor_Hit_P++;
                        break;
                    case 1:
                        _s.amountDistractorHits1 ++;
                        _t.Distractor_Hit_A1++;
                        break;
                    case 2:
                        _s.amountDistractorHits2 ++;
                        _t.Distractor_Hit_A2++;
                        break;
                    case 3:
                        _s.amountDistractorHits3++;
                        _t.Distractor_Hit_A3++;
                        break;
                }
            }
            else    // target hit from player
            {
                switch(playerIndex)
                {
                    case 0:
                        _s.amountTargetHits0 ++;
                        _t.Target_Hit_P++;
                        break;
                    case 1:
                        _s.amountTargetHits1 ++;
                        _t.Target_Hit_A1++;
                        break;
                    case 2: 
                        _s.amountTargetHits2 ++;
                        _t.Target_Hit_A2++;
                        break;
                    case 3:
                        _s.amountTargetHits3++;
                        _t.Target_Hit_A3++;
                        break;
                }
            }
        } 
        else
        {
            switch(playerIndex)
            {
                case 1:
                    _s.amountTargetHitsAgent1 ++;
                    _t.Agent_Target_Hit_A1 ++;
                    break;
                case 2: 
                    _s.amountTargetHitsAgent2 ++;
                    _t.Agent_Target_Hit_A2 ++;
                    break;
                case 3:
                    _s.amountTargetHitsAgent3++;
                    _t.Agent_Target_Hit_A3 ++;
                    break;
            }
        }
        
        if(!deskOwnerRef.wasFistClickTimeTracked && !didComputerClick)
        {
            deskOwnerRef.wasFistClickTimeTracked = true;
            switch (playerIndex)
            {
                case 0:
                    s_VSearchControl.con.GetActualSaveBlock().timeToFirstClick0.Add(s_VSearchControl.con.GetGameTimeCounter());
                    SaveManager.sm.actualTrialSave.Time_1st_MClick_P = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 1:
                    s_VSearchControl.con.GetActualSaveBlock().timeToFirstClick1.Add(s_VSearchControl.con.GetGameTimeCounter());
                    SaveManager.sm.actualTrialSave.Time_1st_MClick_A1 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 2:
                    s_VSearchControl.con.GetActualSaveBlock().timeToFirstClick2.Add(s_VSearchControl.con.GetGameTimeCounter());
                    SaveManager.sm.actualTrialSave.Time_1st_MClick_A2 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
                case 3:
                    s_VSearchControl.con.GetActualSaveBlock().timeToFirstClick3.Add(s_VSearchControl.con.GetGameTimeCounter());
                    SaveManager.sm.actualTrialSave.Time_1st_MClick_A3 = s_VSearchControl.con.GetGameTimeCounter();
                    break;
            }
        }
    }
    public void SetState (PlateStates newState, int _distractorNum = 0)
    {
        if(newState == PlateStates.betweenTrials)   // rotate in break
            _rotateDisplay.transform.eulerAngles = new Vector3 (0, UnityEngine.Random.Range(0f,360f), 0);

        if(newState != actualState)
        {
          //  Debug.Log("New state: " + newState);
            if(actualState == PlateStates.target && newState == PlateStates.betweenTrials)
            {
                DoRimFeedback(s_RimControl.Feedback.miss);
                AddMissToSave();
            }

            actualState = newState;

            switch (newState)
            {
                case PlateStates.target:
                    _displaySprite.sprite = s_VSearchStaticConfig.con.GetTargetSprite();
                    _displaySprite.color = s_VSearchStaticConfig.con.GetTargetColor();
                    break;
                case PlateStates.distractor:
                    switch (_distractorNum)
                    {
                        case 0:
                            _displaySprite.sprite = s_VSearchStaticConfig.con.GetDistractorSprite();
                            _displaySprite.color = s_VSearchStaticConfig.con.GetDistractorColor();
                            break;
                        case 1:
                            _displaySprite.sprite = s_VSearchStaticConfig.con.GetTargetSprite();
                            _displaySprite.color = s_VSearchStaticConfig.con.GetDistractorColor();
                            break;
                        case 2:
                            _displaySprite.sprite = s_VSearchStaticConfig.con.GetDistractorSprite();
                            _displaySprite.color = s_VSearchStaticConfig.con.GetTargetColor();
                            break;
                    }
                    break;
                case PlateStates.empty:
                    _displaySprite.sprite = null;
                    break;
                case PlateStates.betweenTrials:
                    _displaySprite.sprite = null;
                    SetHighlight();
                    break;
                case PlateStates.disappeared:
                    AddMissToSave();
                    DoRimFeedback(s_RimControl.Feedback.miss);
                    SetHighlight(true, false, true);
                    break;
            }

        }
        else
            Debug.LogError("StateWasAlreadyTheSame");
    }

    void AddMissToSave()
    {
        Debug.Log("Miss saved");
        var _s = s_VSearchControl.con.GetActualSaveBlock();
        var _t = SaveManager.sm.actualTrialSave;
        switch (playerIndex)
        {
            case 0:
                _s.amountTargetMiss0++;
                _t.Miss_P++;
                break;
            case 1:
                _s.amountTargetMiss1++;
                _t.Miss_A1++;
                break;
            case 2:
                _s.amountTargetMiss2++;
                _t.Miss_A2++;
                break;
			case 3:
                _s.amountTargetMiss3++;
                _t.Miss_A3++;
                break;
        }
    }

    void SetHighlight (bool highlight = false, bool distractor = false, bool disappeared = false)
    {
        _displaySprite.color = highlight ? new Color (1,1,1,.3f) : new Color(1,1,1,1);

        _highlightSprite.color = new Color(1, 1, 1, 1);

      //  _highlightSprite.gameObject.SetActive(highlight);

        if (highlight)
        {
            if (disappeared || distractor)
            {
                _highlightSprite.gameObject.SetActive(_showTargetMiss);
            }
            else
            {
                _highlightSprite.gameObject.SetActive(_showTargetHit);
            }
        }
        else
        {
            _highlightSprite.gameObject.SetActive(false);
        }


        if (highlight)
        {
         //   _highlightSprite.gameObject.SetActive(!distractor && _showTargetHit);
            StartCoroutine(HideWhiteHighlight());
        }
        if(disappeared||distractor)
        {
            StartCoroutine(hideRedHighlight());
        }
    //  _collision.GetComponent<Renderer>().material = highlight?_highlightMat:_baseMaterial;
    }

    IEnumerator hideRedHighlight ()
    {
        _highlightSprite.color = new Color(1, 0, 0, 1);

       // _highlightSprite.gameObject.SetActive(true);
        yield return new WaitForSeconds(AllManager.man.Config().highlightDurationRedCircle);
        _highlightSprite.gameObject.SetActive(false);

    }
    
    IEnumerator HideWhiteHighlight()
    {
        //_highlightSprite.color = new Color(1, 1, 1, 1);

        //_highlightSprite.gameObject.SetActive(true);
        yield return new WaitForSeconds(AllManager.man.Config().highlightDurationRedCircle);
        _highlightSprite.gameObject.SetActive(false);
    }

    void DoRimFeedback (s_RimControl.Feedback typ)
    {
        var rims = FindObjectsOfType<s_RimControl>();
        foreach (var rim in rims)
        {
         //   Debug.Log(deskOwnerRef.playerID + " pl index " + rim.GetRimIndex());
            if(rim.GetRimIndex()==deskOwnerRef.playerID)
            {
                rim.PlayRimFeedback(typ);
                return;
            }
        }
    }
    public IEnumerator DissappearTarget(float _disappearAfter)
    {
        Debug.Log(actualState.ToString() + " START DISAPPEAR");

        yield return new WaitForSeconds(_disappearAfter);
        Debug.Log(actualState.ToString() + " DisappearState");
        if(actualState == PlateStates.target)
        {
            if(deskOwnerRef.gameObject.GetComponent<s_DeskAutomaticSelector>().GetIsPlayerDesk())
            {   // player desk
                SetState(PlateStates.disappeared);
            }
            else
            {
                if (!deskOwnerRef.gameObject.GetComponent<s_DeskAutomaticSelector>().SelectTargetWhenOterwiseDisappear())
                {
                    SetState(PlateStates.disappeared);
                }
                else
                {
                    Debug.Log("Otherwise would have been disappeared");
                }
            }
        }
    }

}
