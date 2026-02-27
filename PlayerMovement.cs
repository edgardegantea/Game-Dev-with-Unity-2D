using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    public float sprintSpeed = 8f;
    private bool isSprinting = false;

    private int extraJumps;
    public int extraJumpsValue = 1;

    public float crouchSpeed = 2f;
    private Vector2 originalColliderSize;
    private BoxCollider2D playerCollider;
    private bool isCrouching = false;

    private Rigidbody2D rb;
    private float moveInput;

    private bool isGrounded;
    public Transform groundCheck;
    public float checkRadius;
    public LayerMask whatIsGround;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<BoxCollider2D>();
        originalColliderSize = playerCollider.size;
        extraJumps = extraJumpsValue;
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

        moveInput = Input.GetAxisRaw("Horizontal");
        
        if (Input.GetKey(KeyCode.LeftShift))
        {
            isSprinting = true;
        }
        else
        {
            isSprinting = false;
        }

        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.velocity = Vector2.up * jumpForce;
            }
            else if (extraJumps > 0)
            {
                rb.velocity = Vector2.up * jumpForce;
                extraJumps--;
            }
        }

        if (Input.GetKey(KeyCode.LeftControl) && isGrounded)
        {
            isCrouching = true;
            playerCollider.size = new Vector2(originalColliderSize.x, originalColliderSize.y / 2);
        }
        else
        {
            isCrouching = false;
            playerCollider.size = originalColliderSize;
        }
    }

    void FixedUpdate()
    {
        float currentSpeed;

        if (isCrouching)
        {
            currentSpeed = crouchSpeed;
        }
        else if (isSprinting)
        {
            currentSpeed = sprintSpeed;
        }
        else
        {
            currentSpeed = moveSpeed;
        }

        rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
    }
}