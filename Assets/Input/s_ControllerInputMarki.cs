using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using ViveSR.anipal.Eye;

public class s_ControllerInputMarki : MonoBehaviour
{
    public InputAction key;
    private void Awake()
    {
        key.performed += con => { KeyPressed(con); };
    }
    public void KeyPressed(InputAction.CallbackContext context)
    {
        s_VSearchControl.con.actualWatchedPlate?.PlateClicked();
        FindObjectOfType<s_SaveEyeTracking>()?.ThereWasAClick();
    }
    public void OnEnable()
    {
        key.Enable();
    }
    public void OnDisable()
    {
        key.Disable();
    }
}
