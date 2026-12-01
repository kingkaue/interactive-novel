using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player_BasicMovement : MonoBehaviour
{
    private Vector2 moveInput;
    
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    void FixedUpdate()
    {
        HandleMovement(moveInput);
    }
    
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput =  context.ReadValue<Vector2>();
    }

    void HandleMovement(Vector2 moveInput)
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed;
        
        float absX = Mathf.Abs(moveInput.x);
        float absY = Mathf.Abs(moveInput.y);
        
        animator.SetFloat("MoveX", absX);
        animator.SetFloat("MoveY", moveInput.y);
        animator.SetFloat("Speed", moveInput.magnitude);
        
        if (moveInput.magnitude > 0f)
        {
            animator.SetFloat("LastMoveX", absX);
            animator.SetFloat("LastMoveY", moveInput.y);
            
            if (moveInput.x != 0)
            {
                spriteRenderer.flipX = moveInput.x < 0;
            }
        }
    }
}
