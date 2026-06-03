using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class s_BreakController : MonoBehaviour
{
    private float _breakCounter = 0;
    private bool _isInBreak = false;
    [SerializeField] private GameObject breakActivateCanvasRef;
    [SerializeField] private TMP_Text textCounterRef;
    [SerializeField] private TMP_Text totalScoreTextRef;
    [SerializeField] private TMP_Text blockScoreTextRef;
    [SerializeField] private bool isRoot = false;

    public event s_VSearchControl.GameStateDelegate ChangeGameStateDel;

    private void Awake()
    {
        breakActivateCanvasRef.SetActive(false);
    }
    public void StartBreak ()
    {
        _isInBreak = true;
        _breakCounter = AllManager.man.Config().breakDurationInSek;
        // set score text
        totalScoreTextRef.text = s_VSearchScoreHandler.sco.TotalScore.ToString();
        blockScoreTextRef.text = s_VSearchScoreHandler.sco.BlockScore.ToString();

        waveOnce = true;
        breakActivateCanvasRef.SetActive(true);
    }
    bool waveOnce = true;
    private void Update()
    {
        if( _isInBreak )
        {
            _breakCounter -= Time.deltaTime;
            textCounterRef.text = ((int)Math.Floor(_breakCounter)).ToString();
            
            if(_breakCounter <= 2f && waveOnce && isRoot)
            {
                waveOnce = false;
                var _ani = FindObjectsOfType<s_start_animation>();
                foreach (var i in _ani)
                {
                    i.TriggerToGaming();
                }
            }

            if(_breakCounter <= 0.0f)
            {
                breakActivateCanvasRef.SetActive(false);
                s_VSearchControl.con.GameState = s_VSearchControl.GameStates.InExperiment;
                _isInBreak=false;
             //   waveOnce = true;
            }
        }
    }
    private void Start() {
        s_VSearchControl.con.GameStateCallable += GameStateChangedCall; 
    }

    private void GameStateChangedCall (s_VSearchControl.GameStates _toState)
    {
        //Subscribed to GameStateChange
    }
}
