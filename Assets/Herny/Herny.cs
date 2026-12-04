
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadMovimiento = 5f;

    [Header("Salto")]
    public float fuerzaSalto = 12f;
    public LayerMask sueloLayer;
    public Transform groundCheck;
    public float radioGroundCheck = 0.2f;

    [Header("Gravedad")]
    public float multiplicadorCaida = 2.5f;

    [Header("Ataque")]
    public float duracionAtaque = 0.4f;
    public KeyCode teclaAtaque = KeyCode.Mouse0;

    private Rigidbody2D rb;
    private Animator animator;

    private bool enSuelo;
    private bool atacando;
    private float tiempoAtaque;
    private float velocidadActual;
    private bool mirandoDerecha = true;

    private static readonly string PARAM_VELOCIDAD = "Speed";
    private static readonly string PARAM_SALTAR = "Jump";
    private static readonly string PARAM_EN_SUELO = "Grounded";
    private static readonly string PARAM_ATACAR = "Attack";

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        ComprobarSuelo();
        ManejarAtaque();

        if (!atacando)
        {
            ManejarMovimiento();
            ManejarSalto();
        }
        else
        {
            velocidadActual = 0f;
        }

        ActualizarAnimator();
    }

    void FixedUpdate()
    {
        // Aumentar la gravedad cuando Herny está cayendo
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector2.up
                * Physics2D.gravity.y
                * (multiplicadorCaida - 1f)
                * rb.gravityScale
                * Time.fixedDeltaTime;
        }
    }

    void ComprobarSuelo()
    {
        if (groundCheck != null)
        {
            enSuelo = Physics2D.OverlapCircle(
                groundCheck.position,
                radioGroundCheck,
                sueloLayer
            );
        }
    }

    void ManejarMovimiento()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(
            horizontal * velocidadMovimiento,
            rb.linearVelocity.y
        );

        velocidadActual = Mathf.Abs(horizontal);

        if (horizontal > 0 && !mirandoDerecha)
        {
            Voltear();
        }
        else if (horizontal < 0 && mirandoDerecha)
        {
            Voltear();
        }
    }

    void Voltear()
    {
        mirandoDerecha = !mirandoDerecha;

        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    void ManejarSalto()
    {
        if (Input.GetButtonDown("Jump") && enSuelo)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                0f
            );

            rb.AddForce(
                Vector2.up * fuerzaSalto,
                ForceMode2D.Impulse
            );

            animator.SetTrigger(PARAM_SALTAR);
        }
    }

    void ManejarAtaque()
    {
        if (Input.GetKeyDown(teclaAtaque) && !atacando)
        {
            atacando = true;
            tiempoAtaque = duracionAtaque;

            animator.SetTrigger(PARAM_ATACAR);

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }

        if (atacando)
        {
            tiempoAtaque -= Time.deltaTime;

            if (tiempoAtaque <= 0f)
            {
                atacando = false;
            }
        }
    }

    void ActualizarAnimator()
    {
        animator.SetFloat(PARAM_VELOCIDAD, velocidadActual);
        animator.SetBool(PARAM_EN_SUELO, enSuelo);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                radioGroundCheck
            );
        }
    }
}
