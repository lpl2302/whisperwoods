using UnityEngine;

public class FPDoorInteractor : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Camera CustomCamera;
    [SerializeField] private float maxInteractionDistance = 3f; // Max distance to interact with doors
    [SerializeField] private LayerMask interactableLayer = -1;

    [Header("Input")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private void Awake()
    {
        if (CustomCamera == null)
        {
            CustomCamera = GetComponent<Camera>(); 
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            InteractWithDoor();
        }
    }

    private void InteractWithDoor()
    {
        Ray ray = CustomCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxInteractionDistance, interactableLayer))
        {
            DoorController door = hit.collider.GetComponent<DoorController>();
            
            if (door != null)
            {
                door.ToggleDoor();
            }
        }
    }
}
