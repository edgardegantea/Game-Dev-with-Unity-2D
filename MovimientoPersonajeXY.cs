using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float velocidad = 5f;
    public Rigidbody2D rb;

    private Vector2 movimiento;

    void Update()
    {
        movimiento.x = Input.GetAxisRaw("Horizontal");
        movimiento.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movimiento.normalized * velocidad * Time.fixedDeltaTime);
    }
}






