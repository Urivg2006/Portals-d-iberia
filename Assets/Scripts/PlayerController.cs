using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private readonly float speed = 3f;
    [SerializeField] private readonly float jumpForce = 6f;
    [SerializeField] private GameObject TutorialExplicacio;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private string nomEstatAtac = "Atack_animation_virgen";

    private Rigidbody2D RGB2D;
    private float moveX;
    private bool isGrounded;
    private bool enTutorial = false;
    public int vidaMaxima = 3;
    private int vidaActual;
    public VidesController videsController;
    private readonly bool atacant = false;


    void Start()
    {
        RGB2D = GetComponent<Rigidbody2D>();
        vidaActual = vidaMaxima;

        // S'executarà SEMPRE que iniciïs el joc
        if (TutorialExplicacio != null)
        {
            TutorialExplicacio.SetActive(true);
            Time.timeScale = 0f; // Pausa el joc
            enTutorial = true;
        }
        animator = GetComponent<Animator>();
        if (vidaActual <= 0)
        {
            vidaActual = vidaMaxima;
        }

        if (videsController != null)
        {
            videsController.ActualitzarCors(vidaActual);
        }
    }

    void Update()
    {
        if (enTutorial)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                TancarTutorial();
            }
            return; // Bloqueja el moviment mentre està obert
        }

        moveX = Input.GetAxisRaw("Horizontal");

        if (moveX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveX) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGrounded)
        {
            RGB2D.linearVelocity = new Vector2(RGB2D.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Atack");
        }
    }

    private void FixedUpdate()
    {
        if (enTutorial)
        {
            RGB2D.linearVelocity = new Vector2(0, RGB2D.linearVelocity.y);
            return;
        }

        RGB2D.linearVelocity = new Vector2(moveX * speed, RGB2D.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    public void TancarTutorial()
    {
        if (TutorialExplicacio != null)
        {
            TutorialExplicacio.SetActive(false);
        }
        Time.timeScale = 1f; // Arrenca el joc
        enTutorial = false;
    }

    public void RebreDany(int quantitat)
    {
        vidaActual -= quantitat;

        if (vidaActual <= 0)
        {
            vidaActual = 0;

            gameOver?.SetActive(true);

            Time.timeScale = 0f;

            gameObject.SetActive(false);
        }

        videsController?.ActualitzarCors(vidaActual);
    }
    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
            animator ??= GetComponentInChildren<Animator>();
        }
    }
    public bool EstaAtacant()
    {
        if (animator == null ) return atacant;
        AnimatorStateInfo estatActual = animator.GetCurrentAnimatorStateInfo(0);
        bool estaAtacant = estatActual.IsName(nomEstatAtac);
        return estaAtacant || atacant;
    }
}

