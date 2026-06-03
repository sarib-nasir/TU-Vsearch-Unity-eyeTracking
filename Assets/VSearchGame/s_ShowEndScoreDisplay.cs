using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class s_ShowEndScoreDisplay : MonoBehaviour
{
    private float _breakCounter = 0;
    private bool _isInBreak = false;
    [SerializeField] private GameObject breakActivateCanvasRef;
    [SerializeField] private TMP_Text totalScoreTextRef;
    [SerializeField] private bool isRoot = false;

    public event s_VSearchControl.GameStateDelegate ChangeGameStateDel;

    private void Awake()
    {
        breakActivateCanvasRef.SetActive(false);
    }
    public void FinishAll()
    {
        _isInBreak = true;
        _breakCounter = AllManager.man.Config().breakDurationInSek;
        // set score text
        totalScoreTextRef.text = s_VSearchScoreHandler.sco.TotalScore.ToString();

        breakActivateCanvasRef.SetActive(true);
    }

    private void Start()
    {
        s_VSearchControl.con.GameStateCallable += GameStateChangedCall;
    }

    private void GameStateChangedCall(s_VSearchControl.GameStates _toState)
    {
        //Subscribed to GameStateChange
    }
}
