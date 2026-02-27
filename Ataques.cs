using UnityEngine;

public class Ataques : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;

    public float fuerzaSalto = 7f;
    private bool tocandoSuelo = true;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        CheckCombatInputs();
        CheckJumpInput();
    }

    void CheckCombatInputs()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            animator.SetTrigger("Golpe");
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            animator.SetTrigger("Patada");
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            animator.SetTrigger("Poder");
        }
    }

    void CheckJumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && tocandoSuelo)
        {
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            animator.SetTrigger("Salto");
            tocandoSuelo = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            tocandoSuelo = true;
        }
    }
}