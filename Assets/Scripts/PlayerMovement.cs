using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Camera mainCamera;
    public float moveSpeed = 5f;
    private Vector2 movementInput;
    // public Tilemap tilemap;
    private Vector2 MapMin,MapMax;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        animator=GetComponentInChildren<Animator>();
        spriteRenderer=GetComponentInChildren<SpriteRenderer>();

    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        
    }

    void Update()
    {
        rb.linearVelocity = movementInput * moveSpeed;
        animator.SetFloat("Speed",movementInput.magnitude);
        if (movementInput != Vector2.zero)
{
    animator.SetFloat("MoveX", movementInput.x);
    animator.SetFloat("MoveY", movementInput.y);
}
        if(movementInput.x>0)
        {
            spriteRenderer.flipX=false;
        }
        else if(movementInput.x<0)
        {
            spriteRenderer.flipX=true;
        }
    }

}
