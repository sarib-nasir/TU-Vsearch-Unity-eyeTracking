using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_AgentSpwanPos : MonoBehaviour
{
    public int agentIndex = 1;
    public int reliabilityIndex = 1;
    public int postitionIndex = 1;
    private void Awake()
    {
        var _age = FindObjectsOfType<s_AgentSpwanPos>();
        var _list = new List<int>();
        int c = 0;  // starting at 1
        foreach (var i in _age)
        {
            c++;
            _list.Add(c);
        }
        Helpers.ShuffleList(_list);
        int c2 = -1;
        foreach (var _a in _age)
        {
            c2++;
            _a.agentIndex = _list[c2];
        }

        var _age2 = FindObjectsOfType<s_AgentSpwanPos>();
        var _list2 = new List<int>();
        int c3 = 0;  // starting at 1
        foreach (var i in _age2)
        {
            c3++;
            _list2.Add(c3);
        }
        Helpers.ShuffleList(_list2);
        int c4 = -1;
        foreach (var _a in _age2)
        {
            c4++;
            _a.reliabilityIndex = _list2[c4];
        }
    }
}
