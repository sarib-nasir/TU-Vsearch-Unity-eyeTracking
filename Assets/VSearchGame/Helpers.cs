using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;
using System.Text.RegularExpressions;

public class Helpers : MonoBehaviour
{
    public static void ShuffleList<T>(List<T> list)
    {
        System.Random random = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    public static void SaveConfigLogic (scr_expConfig _expConfig)
    {
        string _path = System.IO.Path.Combine(Application.streamingAssetsPath, "experimentConfig.txt");

        //string _path = Path.Combine(Application.streamingAssetsPath, "experimentConfig.txt");
        Debug.Log(_path);

        File.WriteAllText(_path,JsonUtility.ToJson(_expConfig, true));
        Debug.Log("Experiment Congig was created/overwritten in StreamingAssets folder");
    }

    public static IEnumerator LoadConfigLogicAsync(System.Action<scr_expConfig> onComplete)
    {
        string _path = System.IO.Path.Combine(Application.streamingAssetsPath, "experimentConfig.txt");

        // On Android, needs UnityWebRequest
        UnityEngine.Networking.UnityWebRequest request = UnityEngine.Networking.UnityWebRequest.Get(_path);
        yield return request.SendWebRequest();

        if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
        {
            string _loadedText = request.downloadHandler.text;
            var _loadObj = ScriptableObject.CreateInstance<scr_expConfig>();
            JsonUtility.FromJsonOverwrite(_loadedText, _loadObj);
            onComplete(_loadObj);
        }
        else
        {
            Debug.LogError("Failed to load experimentConfig.txt: " + request.error);
            // Return a default config so the app doesn't hang
            onComplete(ScriptableObject.CreateInstance<scr_expConfig>());
        }
    }
        public static float GetAvaerageFromList (List<float> floatList)
    {
        float _sum = 0;
        foreach (var item in floatList)
        {
            _sum += item;
        }
        return _sum/floatList.Count;
    }
    public static float CalculateStandardDeviation(List<float> numbers)
    {
        float mean = GetAvaerageFromList(numbers);
        float sumOfSquares = 0;

        foreach (float number in numbers)
        {
            sumOfSquares += (float)Math.Pow(number - mean, 2);
        }

        float variance = sumOfSquares / numbers.Count;
        return (float)Math.Sqrt(variance);
    }
    public static string RemoveSpecialCharacters(string input)
    {
        // Verwendet eine reguläre Ausdruck, um alle Sonderzeichen zu entfernen
        return Regex.Replace(input, @"[^a-zA-Z0-9 ]", "");
    }
}
