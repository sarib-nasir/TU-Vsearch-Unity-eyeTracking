using System.Collections;
using System.Collections.Generic;
// using Tobii.G2OM;
using UnityEngine;

public class ColliderWhenWatched : MonoBehaviour //,IGazeFocusable
{
    public GameObject visualizerRef;


	public void GazeFocusChanged(bool hasFocus)
    {   
        GetComponentInParent<s_SelectPlate>().ChangeBeeingWatched(hasFocus);


        if(visualizerRef != null)
        {
            visualizerRef.SetActive(hasFocus);
        }
    }
}
