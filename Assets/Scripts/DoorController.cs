using UnityEngine;
using System.Collections;


public class DoorController : MonoBehaviour, IInterActable
{
    [Header ("Rotation Settings")]
    [SerializeField] private bool rotateSelf = true; // If true, rotate this object; otherwise rotate doorObject
    [SerializeField] private GameObject doorObject; // Optional: assign a different door GameObject to rotate
    [SerializeField] private Vector3 rotationAxis = Vector3.up; // Axis to rotate around (usually Y)
    [SerializeField] private float rotationAngle = -90f; // Amount to rotate (positive or negative for direction)
    [SerializeField] private float rotationSpeed = 1.5f; // Speed of rotation (higher is faster)
    
    [Header ("Audio" )]
    [SerializeField] private AudioClip soundClip = null; // Sound to play when door opens/closes

    // Private references
    private Quaternion initialRotation; 
    private Quaternion targetRotation;
    private bool isOpen = false;
    private Transform targetTransform; //The actual transform that will rotate
    private AudioSource doorAudioSource;
    private bool isRotating = false;

    private void Awake()
    {
        targetTransform = (rotateSelf || doorObject == null) ? transform: doorObject. transform;
        initialRotation = targetTransform.rotation;
        doorAudioSource = GetComponent<AudioSource>();
    }

    public void ToggleDoor()
    {
        if (isRotating) return; // Prevent toggling while already rotating  
        StopAllCoroutines(); // Stop any previous rotation
        StartCoroutine(RotateDoor(!isOpen));
    }


    private IEnumerator RotateDoor(bool opening)
    {
        isRotating = true;

        // Determine target rotation based on open/close
        targetRotation = opening ? initialRotation * Quaternion.Euler(rotationAxis * rotationAngle) : initialRotation;
        Quaternion startRotation = targetTransform.rotation;
        
        if (soundClip != null)
        {
            doorAudioSource.PlayOneShot(soundClip);
        }

        float duration = 1f / rotationSpeed; // Convert speed into duration
        float elapsedTime = 0f;

        // Interpolate rotation over time
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            targetTransform.rotation = Quaternion.Lerp(startRotation, targetRotation, t);
            yield return null;
        }

        // Ensure exact final rotation and update state
        targetTransform.rotation = targetRotation;
        isOpen = opening;
        isRotating = false;
    }
    public void Interact()
    {
        ToggleDoor();
    }
}