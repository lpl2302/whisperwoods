using UnityEngine;
using System.Collections;
public class RedElfNPC : MonoBehaviour, IInterActable
{
    public Animator animator;
    public AudioSource audioSource;
    public void Interact()
    {
        NPCMove npcmovement = GetComponentInParent<NPCMove>();
        if (DialogueManager.Instance.IsOpen())
        {
            DialogueManager.Instance.HideDialogue();
            if (npcmovement != null) npcmovement.ResumeMoving(); // resume when dialogue closes
            return;}
            
        if (npcmovement != null) npcmovement.StopMoving();
        string[] triggers = { "Wave", "Cheer", "Jump" };
        animator.SetTrigger(triggers[Random.Range(0, 3)]);
        DialogueManager.Instance.ShowDialogue("Someone’s been whispering about diamonds hidden all around the village.");
        StartCoroutine(PlaySpeech());
    }
    IEnumerator PlaySpeech()
    {
        audioSource.loop = true;
        audioSource.Play();

        yield return new WaitForSeconds(1.2f);

        audioSource.Stop();
    }

}