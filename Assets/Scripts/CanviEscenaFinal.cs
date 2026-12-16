using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviEscenaFinal : MonoBehaviour
{
    [SerializeField] private string nomEscenaDesti = "PlazaToros";
    [SerializeField] private bool requerirTecla = false;
    [SerializeField] private KeyCode teclaActivacio = KeyCode.E;
    [SerializeField] private GameObject missatgeUI;
    [SerializeField] private GameObject missatgeFaltenMonedes;

    private bool jugadorAProp = false;
    private PlayerController jugador;
    private int monedesTotals;
    private bool ultimEstatMonedes;

    private void Start()
    {
        monedesTotals = GameObject.FindGameObjectsWithTag("Moneda").Length;
        Debug.Log("Monedes a l'escena: " + monedesTotals);

        missatgeUI?.SetActive(false);
        missatgeFaltenMonedes?.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jugador = other.GetComponent<PlayerController>();
        jugadorAProp = true;
        ultimEstatMonedes = TeTotesLesMonedes();
        ActualitzarMissatges();

        if (!requerirTecla)
        {
            ProvarCanvi();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jugadorAProp = false;
        jugador = null;
        missatgeUI?.SetActive(false);
        missatgeFaltenMonedes?.SetActive(false);
    }

    private void Update()
    {
        if (!jugadorAProp) return;

        bool teMonedes = TeTotesLesMonedes();
        if (teMonedes != ultimEstatMonedes)
        {
            ultimEstatMonedes = teMonedes;
            ActualitzarMissatges();
        }

        if (teMonedes)
        {
            if (!requerirTecla || Input.GetKeyDown(teclaActivacio))
            {
                ProvarCanvi();
            }
        }
        else if (requerirTecla && Input.GetKeyDown(teclaActivacio))
        {
            Debug.Log("Falten monedes per poder continuar.");
        }
    }

    private bool TeTotesLesMonedes()
    {
        if (monedesTotals == 0) return true;
        return jugador != null && jugador.MonedesRecollides >= monedesTotals;
    }

    private void ActualitzarMissatges()
    {
        bool teMonedes = TeTotesLesMonedes();

        missatgeUI?.SetActive(teMonedes);
        missatgeFaltenMonedes?.SetActive(!teMonedes);

        if (!teMonedes)
        {
            Debug.Log("Encara falten monedes: " + (monedesTotals - (jugador != null ? jugador.MonedesRecollides : 0)));
        }
    }

    private void ProvarCanvi()
    {
        if (!TeTotesLesMonedes())
        {
            ActualitzarMissatges();
            return;
        }

        if (string.IsNullOrEmpty(nomEscenaDesti))
        {
            Debug.LogError("No s'ha configurat l'escena de destinació.");
            return;
        }

        Debug.Log("Canviant a l'escena: " + nomEscenaDesti);
        SceneManager.LoadScene(nomEscenaDesti);
    }
}
