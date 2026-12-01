using UnityEngine;
using UnityEngine.InputSystem;

public class Player_InteractionDetect : MonoBehaviour
{
    private IInteractable interactableInRange = null;
    public GameObject interactIcon;
    [SerializeField] private bool bCanInteract = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactIcon.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (interactableInRange != null && bCanInteract)
            {
                interactableInRange.Interact();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable.bCanInteract() && bCanInteract)
        {
            interactableInRange = interactable;
            Debug.Log(interactableInRange);
            interactIcon.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange && bCanInteract)
        {
            interactableInRange = null;
            interactIcon.SetActive(false);
        }
    }
}
