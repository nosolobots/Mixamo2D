using Mono.Cecil.Cil;
using NUnit.Framework;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float jumpForce;

    int GROUND_MASK;

    Rigidbody2D rb;
    Collider2D groundCollider;
    Vector2 movementInput;
    bool isGrounded;
    bool doJumping;
    Vector2 velocity;
    public Vector2 Velocity => velocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();    
        groundCollider = GetComponent<Collider2D>();
        GROUND_MASK = LayerMask.GetMask("Platforms");
    }

    void Update()
    {
        ReadInput();    
        CheckGrounded();
        Jump();
    }

    void FixedUpdate()
    {
        Move();
        //Jump();
    }

    void ReadInput()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        movementInput = new Vector2(moveX, moveY);
        velocity = movementInput * speed;

        doJumping = isGrounded && Input.GetButtonDown("Jump");
    }

    void CheckGrounded()
    {    
        isGrounded = groundCollider.IsTouchingLayers(GROUND_MASK);
    }

    void Jump()
    {
        if (!doJumping) return;

        doJumping = false;
        rb.linearVelocityY += jumpForce;
    }

    void Move()
    {
        float absX = Mathf.Abs(movementInput.x);
        if (absX < 0.1f) return;

        Vector2 velocity = new Vector2(movementInput.x * speed * Time.fixedDeltaTime, rb.linearVelocity.y);
        rb.linearVelocity = velocity;
    }
}
