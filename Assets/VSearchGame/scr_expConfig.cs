using UnityEngine;

[CreateAssetMenu(fileName ="ConfigExperiment", menuName = "Scriptables/ConfigExperiment")]
public class scr_expConfig : ScriptableObject
{
    public string VP_Nummer = "001";
    public int AvatarNumberSelf = 3;
   // public int OtherAvatarNumber = 0;
    public float [] reliabilitiesPerPerson0IsPlayer = {0, .9f, .9f, .7f};
    public int Condition = 0;
    public float DeskHeight = 130;
    public int amountDistractorsPerPerson = 8;
    public int amountTargetsPerPerson = 3;

    public float trialsDuration = 3.0f;
    public float waitDurationBetweenTrials = 1.0f;
    public float breakDurationInSek= 15.0f;
    public string experimentName = "carControl_toChange!";

    public int amountBlocks = 4;
    public int amountTrialsPerBlocks = 50;
    public int amountTrialsInTraining = 10;

    public bool hasDisappearingTargets = true;
    public float disappearingAfter = 1f;
    public float highlightDurationRedCircle = .5f;

    public bool robotDoTalk = false;

    public bool ShowEyeHighlightSprite = true;
    public bool ShowTargetHitSprite = false;
    public bool ShowTargetMissDistractorSprite = false;

}
