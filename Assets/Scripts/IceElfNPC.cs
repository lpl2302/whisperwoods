using UnityEngine;
using System.Collections;
public class IceElfNPC : MonoBehaviour, IInterActable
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
        DialogueManager.Instance.ShowDialogue("I used to be an adventurer like you, then I took an arrow to the knee");
        StartCoroutine(PlaySpeech());
    }
    IEnumerator PlaySpeech()
    {
        audioSource.loop = true;
        audioSource.Play();

        yield return new WaitForSeconds(1.5f);

        audioSource.Stop();
    }

}