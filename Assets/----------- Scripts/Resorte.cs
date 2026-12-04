
using UnityEngine;

public class Resorte : MonoBehaviour
{
    [Header("Super salto")]
    public float fuerzaSuperSalto = 18f;

    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null && rb.linearVelocity.y <= 0.1f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSuperSalto);

                if (animator != null)
                {
                    animator.Play("AnimRuedaTrampolin", 0, 0f);
                }
            }
        }
    }
}
