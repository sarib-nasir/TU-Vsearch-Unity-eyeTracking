using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class s_ShowFramerate : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        GetComponent<TMP_Text>().text = System.Math.Round(1/Time.deltaTime).ToString();
    }
}
