using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class s_ShowTargetScript : MonoBehaviour
{
    [SerializeField] private GameObject toActivate;
    [SerializeField] private Image imageRef;
    [SerializeField] private float showTime = 6;

    public void ActivateTargetShow()
    {
        var _man = s_VSearchStaticConfig.con;
        imageRef.sprite = _man.GetTargetSprite();
        imageRef.color = _man.GetTargetColor();
    
        toActivate.SetActive(true);
        StartCoroutine(hideAfterTime());
    }
    IEnumerator hideAfterTime ()
    {
        yield return new WaitForSeconds(showTime);
        toActivate.SetActive(false);
    }
}
