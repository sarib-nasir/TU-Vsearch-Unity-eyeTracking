using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager sm;
    List<Dictionary<string, string>> allSaveData = new List<Dictionary<string, string>>();
    [SerializeField] List<string> _debugSaveList = new List<string>();
    public s_OneTrialSave actualTrialSave;
    public bool initTrialSave = true;
    // Start is called before the first frame update
    void Awake() 
    {
        if (sm == null)
            sm = this;
        else
            Destroy(this);

        DontDestroyOnLoad(this);
    //    SaveLoadConfig();
    }

    public void StartTrial()
    {
        actualTrialSave = gameObject.AddComponent<s_OneTrialSave>();
    }
    public void EndTrial()
    {
        actualTrialSave.FinalizeTrial();
        SaveTrialDataToDisk();
    }
    public void InitSession() 
    {
        InitSaveEntry();
        SaveTrialDataToDisk();
    }

    private void InitSaveEntry ()
    {
        _startTime = System.DateTime.Now;
        string _dateString = $"{DateTime.Now.Day}_{DateTime.Now.Month}_{DateTime.Now.Year}";

        Dictionary<string, string> _dir = new Dictionary<string, string>
        {
            //{ "Prolific_ID", s_OverallGameManager.gm.ProlificData["PROLIFIC_PID"] },
            //{ "Experiment_Name", s_OverallGameManager.gm.ProlificData["STUDY_ID"] },
            //{ "Session_ID", s_OverallGameManager.gm.ProlificData["SESSION_ID"] },
            { "VP_Number" , AllManager.man.Config().VP_Nummer },
            { "Startzeit", _startTime.ToString() },
            { "Date", _dateString },
            { "Endzeit", "" },
            { "Dauer_Experiment", "" }
        };

        AddEntryToAllSaveData (_dir);

        //REMOVE LATER!
        //s_SceneManager.sm.ContactWebsiteFinishExp();
    }

    void SaveTrialDataToDisk ()
    {
        string _tempFilePath = Application.streamingAssetsPath + "/SaveData/TrialData/AllTrialData.csv";

        try
        {
            if (!Directory.Exists(Application.streamingAssetsPath + "/SaveData/TrialData/"))
                Directory.CreateDirectory(Application.streamingAssetsPath + "/SaveData/TrialData/");
            // Write CSV Title Line
            if (!File.Exists(_tempFilePath))
            {
                File.WriteAllText(_tempFilePath, actualTrialSave.GetTitleLine());
            }
            // Write CSV Content
            File.AppendAllText(_tempFilePath, actualTrialSave.GetStringFromTrialData());
        }
        catch
        {
            Debug.LogError("Failed to save data");
        }
    }


//Get Set All Save Data
    public List<Dictionary<string, string>> getAllSaveData ()
    {
        return allSaveData;
    }
    string _dateString = $"{DateTime.Now.Day}_{DateTime.Now.Month}_{DateTime.Now.Year}";

    public void AddEntryToAllSaveData (Dictionary<string,string> _dictDataToAdd , bool realSave = false)
    {
        AssertIsKeyUnique(_dictDataToAdd);

        foreach (var i in _dictDataToAdd)
        {
            _debugSaveList.Add(i.Key + "__" + i.Value);
        }

        if(realSave)
        {
        //   allSaveData.Clear(); //warum wird das immer wieder gel�scht? neue dictionaries m�ssen doch hinzugef�ht werden - war für den Pretest 
            allSaveData.Add(_dictDataToAdd);
            WriteCSVFile(true);
        }
        else
        {
            allSaveData.Add(_dictDataToAdd);
            WriteCSVFile(true);
            //Debug.Log("Break");
        }
    }

    bool AssertIsKeyUnique (Dictionary<string,string> _dictionaryToCheck)
    {
        foreach (var dic in allSaveData)
        {
            foreach (var toCheckDicEntry in _dictionaryToCheck)
            {
                if(dic.ContainsKey (toCheckDicEntry.Key))
                {
                    return true;
                }
            }
        }
        return false;
    }
        private string _fileLoc = Application.streamingAssetsPath + "/SaveData/Behavioural/"; 
        private string _fileName = "AllSaveData.csv"; 
        
        private System.DateTime _startTime;

        public string getFileLoc()
        {
            return _fileLoc;
        }


        // void createInitSaveDir()
        // {
        //     _fileLoc = Application.streamingAssetsPath + "/SaveData/";
        //     _fileName = "" + MySceneManager_TQ.Instance.GetBaseConfig().experimentName + ".csv";
        //     _vpUniqueBackupFileName = ""+ MySceneManager_TQ.Instance.GetBaseConfig() + MySceneManager_TQ.Instance.GetBaseConfig().VP_Nummer + _dateString +".csv";

        //     Debug.Log(_fileLoc + " loc  _ " + _fileName + " file name");

        //     if (!Directory.Exists(_fileLoc))
        //     {
        //         Directory.CreateDirectory(_fileLoc);
        //         Debug.Log("Created Dir");
        //     }
        //     else
        //     {
        //         Debug.Log("Directory existed");
        //     }
        // }

        // Create Title Line for CSV File
        public string CreateCSVTitle()
        {
            string returnTitle = "";
            bool first = true;

            foreach (var dic in allSaveData)
            {
                foreach (var elem in dic)
                {
                    returnTitle += (first?"":";") + elem.Key;
                    first = false;
                }
            }
            return returnTitle;
        }

        // Create Data Entry Line for CSV File
        public string CreateCSVLine()
        {
            string content = "";

            bool first = true;

            foreach (var dic in allSaveData)
            {
                foreach (var elem in dic)
                {
                    content += (first ? "\n" : ";") + elem.Value;
                    first = false;
                }
            }
            return content; 
        }

        public void createSaveDir()
        {
            if (!Directory.Exists(_fileLoc))
            {
                Directory.CreateDirectory(_fileLoc);
            }
        }

        /// <summary>
        /// Create Csv File at specified location;
        /// If file already exists only write content and add it to existing file;
        /// WARNING: If save vars are changed, title and content line might not match!
        /// </summary>
        public void WriteCSVFile(bool isBackup = false)
        {
            if(!isBackup)
            {
                allSaveData[0]["Endzeit"] = System.DateTime.Now.ToString();
                var _dur = System.DateTime.Now.Subtract(_startTime);
                allSaveData[0]["Dauer_Experiment"] = _dur.ToString();
            }

            TextWriter textWriter;
            string _backupString = isBackup ? "_backup" + "VPNummerEdit" : ""; // Save extra backup files
            string _tempFilePath = _fileLoc + _fileName + _backupString;

            try
            {
            if (!Directory.Exists(_fileLoc))
                Directory.CreateDirectory(_fileLoc);
            // Write CSV Title Line
            if (!File.Exists(_tempFilePath))
            {
                File.WriteAllText(_tempFilePath, CreateCSVTitle());
                    //textWriter = new StreamWriter(_tempFilePath, false);
                    //textWriter.WriteLine(CreateCSVTitle());
                    //textWriter.Close();
            }
                // Write CSV Content
            File.AppendAllText(_tempFilePath, CreateCSVLine());
                //textWriter = new StreamWriter(_tempFilePath, true);
                //textWriter.WriteLine(CreateCSVLine());
                //textWriter.Close();
            }
            catch
            {
                Debug.LogError("Failed to save data");
            }
        }

        // void Update ()
        // {
        //     try
        //     {
        //         var _temp = allSaveData[allSaveData.Count-1];
        //         int _counter = 0;
        //         foreach (var item in _temp.Keys)
        //         {
        //             Debug.Log(item);
        //             Debug.Log(_temp[item]);
        //         }
        //     }
        //     catch
        //     {}
        // }
}