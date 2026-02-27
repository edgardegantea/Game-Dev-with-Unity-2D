using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public Transform groundCheck;
    public LayerMask whatIsGround;
    private Rigidbody2D rb;
    private Animator animator;

    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    private float moveInput;
    private bool isFacingRight = true;
    private bool isRunning;

    public float jumpForce = 10f;
    public float groundCheckRadius = 0.2f;
    private bool isGrounded;
    private bool canDoubleJump;

    private bool isCrouching;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        CheckInput();
        CheckJump();
        CheckCrouch();
        CheckCombat();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        Move();
        CheckSurroundings();
    }

    void CheckInput()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift);
    }

    void Move()
    {
        if (!isCrouching)
        {
            float currentSpeed = isRunning ? runSpeed : walkSpeed;
            rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);

            if (moveInput > 0 && !isFacingRight) Flip();
            else if (moveInput < 0 && isFacingRight) Flip();
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void CheckJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.linearVelocity = Vector2.up * jumpForce;
                canDoubleJump = true;
            }
            else if (canDoubleJump)
            {
                rb.linearVelocity = Vector2.up * jumpForce;
                canDoubleJump = false;
            }
        }
    }

    void CheckCrouch()
    {
        if (isGrounded && (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)))
        {
            isCrouching = true;
        }
        else
        {
            isCrouching = false;
        }
    }

    void CheckCombat()
    {
        if (Input.GetKeyDown(KeyCode.F)) animator.SetTrigger("Golpe");
        if (Input.GetKeyDown(KeyCode.G)) animator.SetTrigger("Patada");
        if (Input.GetKeyDown(KeyCode.Q)) animator.SetTrigger("Poder");
    }

    void CheckSurroundings()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
    }

    void UpdateAnimations()
    {
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsJumping", !isGrounded);
        animator.SetBool("IsCrouching", isCrouching);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}