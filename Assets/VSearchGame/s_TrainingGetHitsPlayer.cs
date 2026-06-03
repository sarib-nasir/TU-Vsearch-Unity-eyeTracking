using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class s_TrainingGetHitsPlayer : MonoBehaviour
{
    TMP_Text textRef;
    s_VSearchControl vsearchRef;
    s_RoomController roomController;

    // Start is called before the first frame update
    void Start()
    {
        textRef = GetComponentInChildren<TMP_Text>();
        vsearchRef = s_VSearchControl.con;
        roomController = s_RoomController.room;
    }

    // Update is called once per frame
    void Update()
    {
        textRef.text = vsearchRef.amountTargetHitInTraining.ToString();

        if(roomController.GetOverallGameState() == s_RoomController.OverallGameStates.InGame)
        {
            Destroy(gameObject);
        }
    }
}
