using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_VSearchStaticConfig : MonoBehaviour
{
    [SerializeField] Sprite targetImage;
    public Sprite GetTargetSprite () {return targetImage;}
    [SerializeField] Sprite distractorImage;
    public Sprite GetDistractorSprite () {return distractorImage;}
    [SerializeField] Color distractorColor;
    public Color GetDistractorColor () {return distractorColor;}
    [SerializeField] Color targetColor;
    public Color GetTargetColor () {return targetColor;}
    List<AudioClip> rewardAudios = new List<AudioClip>();
    public static s_VSearchStaticConfig con; 
    void Awake ()
    {
        if(con == null)
        {
            con = this;
            AssignRandomDistractorTargetColorSprite();
            DontDestroyOnLoad (this.gameObject);
        }
        else
        {
            DestroyImmediate(this.gameObject);
        }
    }
    void AssignRandomDistractorTargetColorSprite ()
    {
        if(Random.Range(0,2)==0)
        {
            var _temp = targetImage;
            targetImage = distractorImage;
            distractorImage = _temp;
        }
        if(Random.Range(0,2)==0)
        {
            var _temp2 = targetColor;
            targetColor = distractorColor;
            distractorColor = _temp2;
        }
        Helpers.ShuffleList(rewardAudios);
    }
    bool _once = true;
    public void InitManual (Sprite _sprite_1, Sprite _sprite_2, Color _col_1, Color _col_2, List<AudioClip> _rewardAudios)
    {
        // if(_once)   // Assign random distactor target colors
        // {
        //     _once = false;

        //     targetImage = _sprite_1;
        //     distractorImage = _sprite_2;
            
        //     var _list = new List<Color>();
        //     if (s_OverallGameManager.gm.GetTargetColorRand()[1])     // Randomly switch target sprite and distractor sprite
        //     {   _list.Add(_col_1);  _list.Add(_col_2); }
        //     else 
        //     {   _list.Add(_col_2);  _list.Add(_col_1); }

        //     distractorColor = _list[0];
        //     _list.RemoveAt(0);
        //     targetColor = _list[0];

        //     if (s_OverallGameManager.gm.GetTargetColorRand()[0])     // Randomly switch target sprite and distractor sprite
        //     {
        //         var _intermSpr = distractorImage;
        //         distractorImage = targetImage;
        //         targetImage = _intermSpr;
        //     }
        //     rewardAudios = _rewardAudios;   // Shuffle reward sounds
        //     Helpers.ShuffleList(rewardAudios);
        // }
    }
    public AudioClip GetRewardSound(int _playerID)
    {
        try
        {
            return rewardAudios[_playerID];
        }
        catch
        {
            Debug.LogWarning("Player ID " + _playerID + " is out of range of possible Sounds array");
    	    return null;
        }
    } 
}
