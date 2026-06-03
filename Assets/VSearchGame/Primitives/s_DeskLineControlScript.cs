using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class s_DeskLineControlScript : MonoBehaviour
{
    [SerializeField] GameObject[] lines;
    [SerializeField] float width = .1f;
    [SerializeField] float length = 2f;
    void Start()
    {
        SetLines();   
    }
    void OnGUI()
    {
        SetLines();   
    }
    void SetLines ()
    {
        foreach (var item in lines)
        {
            item.transform.localScale = new Vector3(length, item.transform.localScale.y, width);
        }
    }
}
