using UnityEngine;
using UnityEngine.SceneManagement;

public class CanviEscenaFinal : MonoBehaviour
{
    [SerializeField] private string nomEscenaDesti = "PlazaToros";
    private bool jugadorAProp = false;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = true;
            Debug.Log("Jugador a prop.");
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
