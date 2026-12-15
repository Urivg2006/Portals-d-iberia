using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviEscenaEsglesia : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private string escenaEsglesiaDins = "EsglesiaDins";
    private bool jugadorAProp = false;
    public GameObject Entrar;
    void Start()
    {
        if (Entrar != null)
        {
            Entrar.SetActive(false);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = true;
            Entrar?.SetActive(true);
            Debug.Log("Jugador a prop de la porta. Prem 'Enter' per entrar.");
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

    void Update()
    {
        if (jugadorAProp && Input.GetKeyDown(KeyCode.E))
        {
            if (!Clau.clauAgafada)
            {
                Debug.Log("Et falta la clau per entrar.");
                return;
            }

            if (!string.IsNullOrEmpty(escenaEsglesiaDins))
            {
                Debug.Log("Canviant a l'escena: " + escenaEsglesiaDins);
                Entrar?.SetActive(false);
                SceneManager.LoadScene(escenaEsglesiaDins);
            }
        }
    }
}
