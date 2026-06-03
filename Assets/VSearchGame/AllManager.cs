using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class AllManager : MonoBehaviour
{
    public static AllManager man;
    [SerializeField] scr_expConfig expConfig;

    void Awake()
{
    if (man == null)
    {
        man = this;
        DontDestroyOnLoad(gameObject);

        if (Application.isEditor)
        {
            Helpers.SaveConfigLogic(expConfig);
        }
        else
        {
            StartCoroutine(Helpers.LoadConfigLogicAsync(config =>
            {
                expConfig = config;
                Debug.Log("Config loaded successfully on device.");
            }));
        }
    }
    else
    {
        Destroy(this.gameObject);
    }
}

    void SaveLoadConfig ()
    {
        if(Application.isEditor)    // When Editor Write To Text that always right format of JSON Text
        {
            try
            {
                Helpers.SaveConfigLogic(expConfig);
                
            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
        
    }
    public scr_expConfig Config ()
    {
        return expConfig;
    }
}
