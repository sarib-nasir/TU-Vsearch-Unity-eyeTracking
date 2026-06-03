using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_RimControl : MonoBehaviour
{
    [SerializeField] int rimIndex = 0;
    public int GetRimIndex () { return rimIndex; }
    public enum Feedback { miss, target, distractor }
    public void PlayRimFeedback (Feedback typ)
    {
        GetComponentInChildren<Animator>().SetTrigger(typ.ToString());
        //GetComponent<Animator>().SetTrigger(typ.ToString());
    }
}
