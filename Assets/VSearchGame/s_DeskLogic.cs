using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_DeskLogic : MonoBehaviour
{
    public GameObject progressRef;
    public int playerID = 0;
    public string playerIdemtifier = "robot_1";
    public List<s_SelectPlate> selectPlates = new List<s_SelectPlate>();

    public s_BreakController BreakControllerRef { get; private set; }
    public bool wasFistClickTimeTracked = false;

    void Awake()
    {
        var _tempPlates = GetComponentsInChildren<s_SelectPlate>();
        BreakControllerRef = GetComponentInChildren<s_BreakController>();  // AssignBreakController
        var _vSearch = GetComponentInParent<s_VSearchControl>();
        foreach (var plate in _tempPlates)
        {
            selectPlates.Add(plate);
            plate.deskOwnerRef = this;
            plate.playerIndex = playerID;
            plate.vSearchControlRef = _vSearch;
        }
    }

    public void PlaySuccessSound ()
    {
        GetComponent<AudioSource>().clip = s_VSearchStaticConfig.con.GetRewardSound(playerID);
        GetComponent<AudioSource>().Play();
    }
}
