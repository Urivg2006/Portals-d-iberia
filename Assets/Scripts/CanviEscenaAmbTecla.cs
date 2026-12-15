using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviEscenaAutomatic : MonoBehaviour
{
    [Header("Configuració")]
    [SerializeField] private string nomEscenaDesti = "EsglesiaFora";
    private bool jugadorAProp = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = true;
            Debug.Log("Jugador a prop. Prem 'Enter' per entrar.");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = false;
        }
    }

    private void Update()
    {
        if (jugadorAProp)
        {
            if (!string.IsNullOrEmpty(nomEscenaDesti))
            {
                Debug.Log("Canviant a l'escena: " + nomEscenaDesti);
                SceneManager.LoadScene(nomEscenaDesti);
            }
        }
    }
}