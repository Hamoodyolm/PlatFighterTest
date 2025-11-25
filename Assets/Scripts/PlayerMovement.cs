using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    public PlayerInput playerInput;
    private Rigidbody2D rb;

    public InputAction moveAction;
    public InputAction jumpAction;

    public bool isGrounded = false;

    public float acceleration = 10f;
    public float deceleration = 10f;
    public float maxSpeed = 5f;

    public float jumpBufferTime = 0.2f;
    private float jumpBufferCounter;

    public float jumpTimeCounter;
    public float jumpMax = 0.25f;

    private bool isJumping;
    public float originalGravityScale = 1f;
    public float fallGravityMultiplier = 1.5f;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
    }

    void Update()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = originalGravityScale * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = originalGravityScale;
        }
        // BUFFER -------------------
        if (jumpAction.triggered)
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // START JUMP ----------------
        if (isGrounded && jumpBufferCounter > 0f)
        {
            isJumping = true;
            jumpTimeCounter = 0f;
            jumpBufferCounter = 0f;
        }

        // CONTINUE JUMP -------------
        if (isJumping && jumpAction.IsPressed())
        {
            jumpTimeCounter += Time.deltaTime;

            if (jumpTimeCounter >= jumpMax)
                isJumping = false;
        }
        else
        {
            isJumping = false;
        }
    }

    void FixedUpdate()
    {
        // HORIZONTAL -----------------
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        if (moveInput.x != 0f)
        {
            rb.linearVelocity = new Vector2(
                Mathf.MoveTowards(rb.linearVelocity.x, maxSpeed * moveInput.x,
                moveSpeed * Time.fixedDeltaTime * acceleration),
                rb.linearVelocity.y
            );
        }
        else
        {
            rb.linearVelocity = new Vector2(
                Mathf.MoveTowards(rb.linearVelocity.x, 0,
                deceleration * Time.fixedDeltaTime * 5),
                rb.linearVelocity.y
            );
        }

        // APPLY VARIABLE JUMP --------
        if (isJumping)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
