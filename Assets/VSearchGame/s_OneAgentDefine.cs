using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class s_OneAgentDefine : MonoBehaviour
{
    [Header("1-3 reliabilities")]
    [SerializeField] int reliabilityIndexDebugOnly = -1; // gets from the array loaded from the text file stating at 1
    [SerializeField] float reliability;
    [SerializeField] AudioClip textToSay;
    [SerializeField] AudioClip IAmReadySayFile;
    public bool alreadySaidReady = false;
    public float GetReliability () { return reliability; }
    [SerializeField] bool isHighRisk = false; // gets from the array loaded from the text file stating at 1
    public bool GetIsHighRisk() { return isHighRisk; }
    private void Awake() {
    }
    public void AssignReliability (int index)
    {
        reliability = AllManager.man.Config().reliabilitiesPerPerson0IsPlayer[index];
        reliabilityIndexDebugOnly = index;
    }

    public float GetSayDuration () 
    {
        if (textToSay == null)
            return 0f;
        return textToSay.length;
    }
    public IEnumerator IntroduceSelf (float _delay)
    {
        yield return new WaitForSeconds(_delay);
        GetComponent<AudioSource>().clip = textToSay;
        GetComponent<AudioSource>().Play();

        GetComponentInChildren<s_start_animation>().TriggerToIntroducing();
    }

    public void SayThatIAmReady ()
    {
        alreadySaidReady = true;
        GetComponent<AudioSource>().clip = IAmReadySayFile;
        GetComponent<AudioSource>().Play();

        StartCoroutine(NextSayHello(IAmReadySayFile==null?0f:IAmReadySayFile.length));
    }
    IEnumerator NextSayHello (float delay)
    {
        yield return new WaitForSeconds(delay + UnityEngine.Random.Range(.9f, 1.5f));

        var _arr = FindObjectsOfType<s_OneAgentDefine>();
        List <s_OneAgentDefine> _list= new List<s_OneAgentDefine> ();
        foreach (var obj in _arr)
        {
            _list.Add (obj);
        }
        Helpers.ShuffleList(_list);
        foreach (var p in _list)
        {
            if (!p.alreadySaidReady)
            {
                p.SayThatIAmReady();
                break;
            }
        }
    }
}
