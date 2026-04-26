using UnityEngine;
public class ElfNPC : MonoBehaviour, IInterActable
{
    public Animator animator;

    public void Interact()
    {
        NPCMove npcmovement = GetComponentInParent<NPCMove>();

        if (DialogueManager.Instance.IsOpen())
        {
            DialogueManager.Instance.HideDialogue();
            if (npcmovement != null) npcmovement.ResumeMoving(); // resume when dialogue closes
            return;
        }

        if (npcmovement != null) npcmovement.StopMoving();
        string[] triggers = { "Wave", "Cheer", "Jump" };
        animator.SetTrigger(triggers[Random.Range(0, 3)]);
        DialogueManager.Instance.ShowDialogue("I'm speaking to you right now <3");
    }
}