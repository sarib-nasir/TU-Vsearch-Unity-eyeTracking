using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_HandVisibilityControl : MonoBehaviour
{
    [SerializeField] GameObject handFemaleRight;
    [SerializeField] GameObject handFemaleLeft;
    [SerializeField] GameObject handMaleRight;
    [SerializeField] GameObject handMaleLeft;
    void Start()
    {
        if(AllManager.man.Config().AvatarNumberSelf <3)
        {
            handFemaleRight.SetActive(false);
            handFemaleLeft.SetActive(false);
        }
        else
        {
            handMaleRight.SetActive(false);
            handMaleLeft.SetActive(false);
        }
    }
}
