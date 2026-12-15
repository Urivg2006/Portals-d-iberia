using UnityEngine;

public class MCBarcelonaController : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 10f;
    public float gravedadEnCaida = 2.5f;

    public Transform detectorSuelo;
    public float radioDetector = 0.2f;
    public LayerMask capaSuelo;

    public Transform puntoGolpe;
    public float radioGolpe = 0.5f;

    private Rigidbody2D rb;
    private Animator anim;
    private float movimientoHorizontal;
    private bool estaEnSuelo;
    private bool saltando;
    private int contadorSaltos = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        movimientoHorizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && (estaEnSuelo || contadorSaltos < 2))
        {
            saltando = true;
        }

        if (movimientoHorizontal != 0)
        {
            anim.SetBool("isWalking", true);

            if (anim.GetBool("isWalking") && Input.GetButtonDown("Fire1"))
            {
                anim.SetBool("isWalking", false);
                anim.SetTrigger("Punch");
                anim.SetBool("isWalking", true);
            }

            GirarPersonaje(movimientoHorizontal);
        }
        else
        {
            anim.SetBool("isWalking", false);
        }

        if (Input.GetButtonDown("Fire1"))
        {
            anim.SetTrigger("Punch");
            EjecutarGolpe();
        }
    }

    void FixedUpdate()
    {
        estaEnSuelo = Physics2D.OverlapCircle(detectorSuelo.position, radioDetector, capaSuelo);

        if (estaEnSuelo && rb.linearVelocity.y <= 0.1f)
        {
            contadorSaltos = 0;
        }

        rb.linearVelocity = new Vector2(movimientoHorizontal * velocidad, rb.linearVelocity.y);

        if (saltando)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            contadorSaltos++;
            saltando = false;
        }

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (gravedadEnCaida - 1) * Time.fixedDeltaTime;
        }
    }

    private void EjecutarGolpe()
    {
        if (puntoGolpe == null) return;

        Collider2D[] objetosGolpeados = Physics2D.OverlapCircleAll(puntoGolpe.position, radioGolpe);

        foreach (Collider2D objeto in objetosGolpeados)
        {
            if (objeto.CompareTag("Moneda"))
            {
                if (HUDController.instance != null)
                {
                    HUDController.instance.SumarMoneda();
                }
                Destroy(objeto.gameObject);
            }
        }
    }

    private void GirarPersonaje(float direccion)
    {
        Vector3 escala = transform.localScale;
        if (direccion > 0)
        {
            escala.x = Mathf.Abs(escala.x);
        }
        else if (direccion < 0)
        {
            escala.x = -Mathf.Abs(escala.x);
        }
        transform.localScale = escala;
    }

    private void OnDrawGizmosSelected()
    {
        if (detectorSuelo != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(detectorSuelo.position, radioDetector);
        }

        if (puntoGolpe != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(puntoGolpe.position, radioGolpe);
        }
    }
}