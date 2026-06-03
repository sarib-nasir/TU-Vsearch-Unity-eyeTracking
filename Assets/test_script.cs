using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test_script : MonoBehaviour
{
    void Start()
    {
        var all = FindObjectsOfType<AllManager>(true); // true = include inactive
        foreach (var a in all)
        {
            Debug.Log("Found AllManager on: " + a.gameObject.name 
                      + " | scene: " + a.gameObject.scene.name);
        }
    }
}
