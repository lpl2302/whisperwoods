using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ThrowScript : MonoBehaviour, IInterActable
{
    public Transform playerCamera;   // Assign your camera here
    private bool grabbing = false;
    public float followDistance = 2f;
    public float followSpeed = 10f;
    public float maxSpeed = 30f;
    public float throwSpeed = 10f;
    private InputAction grabbingAction;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabbingAction = InputSystem.actions.FindAction("Player/Interact");
        grabbingAction.Enable();
        playerCamera = Camera.main.transform;
    }

    void FixedUpdate()
    {
        if (grabbing)
        {
            Vector3 targetPosition = playerCamera.position + playerCamera.forward * followDistance;

            Vector3 direction = targetPosition - transform.position;

            Vector3 desiredVelocity = direction * followSpeed;

            desiredVelocity = Vector3.ClampMagnitude(desiredVelocity, maxSpeed);

            rb.linearVelocity = desiredVelocity; 
            if (grabbingAction.ReadValue<float>() < 0.1)
            {
                Vector3 throwing = playerCamera.forward * throwSpeed;
                rb.linearVelocity = throwing;
                grabbing = false;
            }
        }
        
        

    }
    public void Interact()
    {
        grabbing = true;
    }
}