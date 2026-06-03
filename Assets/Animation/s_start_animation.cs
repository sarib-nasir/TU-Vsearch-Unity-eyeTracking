using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class s_start_animation : MonoBehaviour
{
    Animator animator;
    
    //function for all delay operations

    IEnumerator TriggerAnimationAfterDelay(float min, float max, string triggername)
    {
        float randomDelay = Random.Range(min, max);
        //float randomDelay = 1f;

        yield return new WaitForSeconds(randomDelay);

        animator?.SetTrigger(triggername);
    }

    // Start is called before the first frame update

    void Start()
    {
        TryGetComponent<Animator>(out animator);
        
        StartCoroutine(TriggerAnimationAfterDelay(0.5f,2.5f,"TransitionToWaving"));
                
    }

    public void TriggerToGaming()
    {
        
        StartCoroutine(TriggerAnimationAfterDelay(0.5f,1.5f,"TransitionToGameMode"));

    }

    public void TriggerToBreake()
    {
        StartCoroutine(TriggerAnimationAfterDelay(1, 2.5f, "TransitionToBreak"));
    }

    public void Click()
    {
        animator?.SetTrigger("TransitionToClicking");
    }

     public void TriggerToIntroducing()
    {
        animator?.SetTrigger("TransitionToIntroducing");
    }
}
