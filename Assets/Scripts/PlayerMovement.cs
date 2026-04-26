using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    // movement settings
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public Animator animator;

    // private variables
    private CharacterController cc;
    private Vector3 velocity;
    private bool isGrounded;
    private InputAction movekey;
    private InputAction jumpkey;
    // walking sound 
    public AudioSource audioSource;
    public AudioClip[] footstepClips;
    public float stepInterval = 0.7f; // time between steps
    private float stepTimer;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        movekey = InputSystem.actions.FindAction("Player/Move");
        jumpkey = InputSystem.actions.FindAction("Player/Jump");
        movekey.Enable();
        jumpkey.Enable();
    }

    void Update()
    {
        // check if player is on the ground
        isGrounded = cc.isGrounded;

        // reset downward velocity when grounded
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // read wasd input
        Vector2 input = movekey.ReadValue<Vector2>();

        // convert input to 3D movement direction
        Vector3 move = transform.right * input.x + transform.forward * input.y;

        // move the player horizontally
        cc.Move(move * moveSpeed * Time.deltaTime);

        // tell animator if player is walking
        if (animator != null)
            animator.SetBool("isWalking", move.magnitude > 0.1f);

        // jump if space pressed and on ground
        if (jumpkey.WasPressedThisFrame() && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // apply gravity every frame
        velocity.y += gravity * Time.deltaTime;

        // move player vertically
        cc.Move(velocity * Time.deltaTime);
        if (move != Vector3.zero)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = stepInterval;
            }
        }
    }
    void PlayFootstep()
    {
        int index = Random.Range(0, footstepClips.Length);
        audioSource.PlayOneShot(footstepClips[index]);
    }
}