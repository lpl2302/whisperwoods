using System.Collections.Generic;
using UnityEngine;
using System.Collections;
public class Minigame_starting_npc_script : MonoBehaviour, IInterActable
{
    public Animator animator;
    private bool has_interacted = false;

    private List<Rigidbody> balls = new List<Rigidbody>();
    private Dictionary<Rigidbody, Vector3> startPositions = new Dictionary<Rigidbody, Vector3>();
    private Dictionary<Rigidbody, Quaternion> startRotations = new Dictionary<Rigidbody, Quaternion>();
    
    
    minigame_handler handler;
    
    public AudioSource audioSource;
    private float talkDuration = 1.8f; 
    
    
    void Start()
    {
        handler = GetComponentInParent<minigame_handler>();
        Transform parent = transform.parent;

        foreach (Transform child in parent.GetComponentsInChildren<Transform>())
        {
            if (child.CompareTag("Ball"))
            {
                Rigidbody rb = child.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    balls.Add(rb);
                    startPositions[rb] = rb.transform.position;
                    startRotations[rb] = rb.transform.rotation;
                }
            }
        }
        
    }

    public void Interact()
    {
        
        if (DialogueManager.Instance.IsOpen())
        {
            DialogueManager.Instance.HideDialogue();
            return;
        }
        if (handler != null && handler.isComplete)
        {
            talkDuration = 1.0f;
            DialogueManager.Instance.ShowDialogue("Nice job! You did it!");
            StartCoroutine(PlaySpeech());
            return; 
        }
        if (has_interacted)
        {
            DialogueManager.Instance.ShowDialogue("Retry!");
            TeleportBalls();
            talkDuration = 0.5f;
            StartCoroutine(PlaySpeech());
            return;
        }


        string[] triggers = { "Wave", "Cheer", "Jump" };
        animator.SetTrigger(triggers[Random.Range(0, 3)]);

        DialogueManager.Instance.ShowDialogue("Throw these balls into the basket for collectibles");
        TeleportBalls();

        has_interacted = true;
        StartCoroutine(PlaySpeech());
    }
    IEnumerator PlaySpeech()
    {
        audioSource.loop = true;
        audioSource.Play();

        yield return new WaitForSeconds(talkDuration);

        audioSource.Stop();
    }

    private void TeleportBalls()
    {
        foreach (var rb in balls)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.transform.position = startPositions[rb];
            rb.transform.rotation = startRotations[rb];
        }
    }
}