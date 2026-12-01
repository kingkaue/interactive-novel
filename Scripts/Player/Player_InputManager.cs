using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player_InputManager : MonoBehaviour
{
    private InputSystem_Actions inputSystemActions;
    
    [Header("Script References")]
    [SerializeField] private Player_BasicMovement playerBasicMovement;
    [SerializeField] private Player_InteractionDetect interactionDetect;
    

    void Awake()
    {
        inputSystemActions = new InputSystem_Actions();

        if (playerBasicMovement == null)
        {
            playerBasicMovement = GetComponent<Player_BasicMovement>();
        }

        if (interactionDetect == null)
        {
            interactionDetect = GetComponentInChildren<Player_InteractionDetect>();
        }
    }

    void OnEnable()
    {
        inputSystemActions.Enable();
        if (playerBasicMovement != null)
        {
            // Player Move Subscription
            inputSystemActions.Player.Move.performed += playerBasicMovement.OnMove;
            inputSystemActions.Player.Move.canceled += playerBasicMovement.OnMove;
        }
        else
        {
            Debug.LogError("Player_InputManager: playerBasicMovement is null");
        }

        if (interactionDetect != null)
        {
            inputSystemActions.Player.Interact.performed += interactionDetect.OnInteract;
            inputSystemActions.Player.Interact.canceled += interactionDetect.OnInteract;
        }
        else
        {
            Debug.LogError("Player_InputManager: interactionDetect is null");
        }
    }

    void OnDisable()
    {
        if (playerBasicMovement != null)
        {
            // Player Move Subscription
            inputSystemActions.Player.Move.performed -= playerBasicMovement.OnMove;
            inputSystemActions.Player.Move.canceled -= playerBasicMovement.OnMove;
        }
        else
        {
            Debug.LogError("Player_InputManager: playerBasicMovement is null");
        }

        if (interactionDetect != null)
        {
            inputSystemActions.Player.Interact.performed -= interactionDetect.OnInteract;
            inputSystemActions.Player.Interact.canceled -= interactionDetect.OnInteract;
        }
        else
        {
            Debug.LogError("Player_InputManager: interactionDetect is null");
        }
        
        inputSystemActions.Disable();
    }
}
