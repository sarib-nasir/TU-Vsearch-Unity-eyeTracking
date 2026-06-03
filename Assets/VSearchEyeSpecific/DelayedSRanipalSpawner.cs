using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelayedSRanipalSpawner : MonoBehaviour
{
    [SerializeField] GameObject sRanipalPrefabRef;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DelayedSpawn());
    }

    IEnumerator DelayedSpawn ()
    {
        yield return new WaitForSeconds (1);
        Instantiate(sRanipalPrefabRef);
    }
}
