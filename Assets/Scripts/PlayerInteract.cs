using UnityEngine;
using UnityEngine.InputSystem;

public interface IInterActable
{
    public void Interact();
}

public class PlayerInteract : MonoBehaviour
{
    public Transform InterSource;
    public float InterRange;
    public Animator animator;
    private InputAction interactkey;

    public GameObject cubePrefab;
    public Transform spawnPoint;
    public float spawnDistance = 2f;
    private InputAction spawnKey;

    void Start()
    {
        interactkey = InputSystem.actions.FindAction("Player/Interact");
        interactkey.Enable();

        spawnKey = InputSystem.actions.FindAction("Player/SpawnCube");

        if (spawnKey != null)
        {
            spawnKey.Enable();
        }
        else
        {
            Debug.LogWarning("SpawnCube action not found.");
        }
    }

    void Update()
    {
        if (interactkey.WasPressedThisFrame())
        {
            Debug.Log("Interact triggered");
            DoInteract();

            animator.SetTrigger("InteractTrigger");
        }

        if (SpawnPressedThisFrame())
            {
                Debug.Log("Cube Spawned");
                SpawnCube();
            }
    }

    bool SpawnPressedThisFrame()
    {
        if (spawnKey != null)
        {
            return spawnKey.WasPressedThisFrame();
        }

        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
    }

    void SpawnCube()
    {
        if (cubePrefab == null)
        {
            Debug.LogWarning("Cube Prefab is missing on PlayerInteract.");
            return;
        }

        Transform source = spawnPoint != null ? spawnPoint : InterSource;

        Vector3 spawnPosition = source.position + source.forward * spawnDistance;
        Quaternion spawnRotation = source.rotation;

        Instantiate(cubePrefab, spawnPosition, spawnRotation);

        Debug.Log("Cube spawned");
    }

    void DoInteract()
    {
        Ray r = new Ray(InterSource.position, InterSource.forward);
        if (Physics.Raycast(r, out RaycastHit hitInfo, InterRange))
        {
            Debug.Log("Hit: " + hitInfo.collider.name);
            if (hitInfo.collider.TryGetComponent(out IInterActable interactObj)){
            
                interactObj.Interact();
                Debug.Log("Interacted with: " + hitInfo.collider.name);
            }
        }
    }
}