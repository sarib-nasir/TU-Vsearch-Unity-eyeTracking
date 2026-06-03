using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
//using UnityEngine.UIElements;

public class s_ProgressControl : MonoBehaviour
{
    [SerializeField] GameObject parentObj;
    float _duration = 0;
    double _startTime;
    [SerializeField] GameObject progressBar;
    Image progress;
    bool _started = false;

    private void Start()
    {
        parentObj.SetActive(false);
    }
    public void StartProgress()
    {
        _started = true;
        progress = progressBar.GetComponent<Image>();
        _duration = AllManager.man.Config().waitDurationBetweenTrials;
        _startTime = Time.timeAsDouble;
    }
    void Update()
    {
        if (_started)
        {
            float temp = (float)(Time.timeAsDouble - _startTime) / _duration;
            progress.fillAmount = temp;
            if(temp >= 1)
            {
                parentObj.SetActive(false);
            }
        }
    }
}

