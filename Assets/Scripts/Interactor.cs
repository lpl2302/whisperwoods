/*using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
interface IInterActable
{
    public void Interact();
}
public class Interactor : MonoBehaviour
{
    public Transform InterSource;
    public float InterRange;


    private PlayerInputActions inputActions;

    void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    void OnEnable() => inputActions.Player.Enable();
    void OnDisable() => inputActions.Player.Disable();

    void Update()
    {
        if (inputActions.Player.Interact.WasPressedThisFrame())
        {
            Debug.Log("E was pressed");
            TryInteract();
        }
    }
    void TryInteract()
    {
        Ray r = new Ray(InterSource.position, InterSource.forward);
        Debug.Log("Ray cast");
        
        if (Physics.Raycast(r, out RaycastHit hitInfo, InterRange))
        {
            Debug.Log("Hit: " + hitInfo.collider.name);
            if (hitInfo.collider.TryGetComponent(out IInterActable interactObj))
            {
                interactObj.Interact();
                Debug.Log("Ray hit");
            }
        }
    }
}
*/