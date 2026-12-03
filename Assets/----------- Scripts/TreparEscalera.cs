
using UnityEngine;

public class TreparEscalera : MonoBehaviour
{
    public float velocidadTrepar = 3f;

    private bool enEscalera = false;
    private Rigidbody2D rb;
    private float gravedadOriginal;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gravedadOriginal = rb.gravityScale;
    }

    private void Update()
    {
        if (enEscalera)
        {
            float vertical = Input.GetAxisRaw("Vertical");

            if (vertical != 0)
            {
                rb.gravityScale = 0;
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    vertical * velocidadTrepar
                );
            }
            else
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x, 0
                );
            }
        }
        else
        {
            rb.gravityScale = gravedadOriginal;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Escalera"))
        {
            enEscalera = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Escalera"))
        {
            enEscalera = false;
            rb.gravityScale = gravedadOriginal;
        }
    }
}
