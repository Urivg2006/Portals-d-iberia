using UnityEngine;
using UnityEngine.SceneManagement;

public class GestióEscenes : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private string escenaPorta = "Giralda+Catedral";
    private bool jugadorAProp = false;
    public GameObject Entrar;

    void Start()
    {
        Entrar?.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = true;
            Debug.Log("Jugador a prop de la porta. Prem 'E' per entrar.");
            Entrar?.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = false;
            Entrar?.SetActive(false);
        }
    }

    private void Update()
    {
        if (jugadorAProp && Input.GetKeyDown(KeyCode.E))
        {
            if (!string.IsNullOrEmpty(escenaPorta))
            {
                Debug.Log("Canviant a l'escena: " + escenaPorta);
                SceneManager.LoadScene(escenaPorta);
            }
            else
            {
                Debug.LogError("No s'ha configurat l'escena de destinació d'aquesta porta.");
            }
        }
    }
}
