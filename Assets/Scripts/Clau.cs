using UnityEngine;

public class Clau : MonoBehaviour
{
    public static bool clauAgafada { get; private set; }

    [Header("Condicions per agafar la clau")]
    [SerializeField] private bool requereixAtac = true;
    [SerializeField] private bool requereixSalt = true;

    private bool avisat = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        IntentarAgafar(other);
    }

    // Per si el jugador ataca mentre ja està dins del trigger
    private void OnTriggerStay2D(Collider2D other)
    {
        IntentarAgafar(other);
    }

    private void IntentarAgafar(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController jugador = other.GetComponent<PlayerController>();
        if (jugador == null) return;

        if (requereixAtac && !jugador.AtacRecent) return;
        if (requereixSalt && !jugador.EstaEnAire) return;

        Debug.Log("Has agafat la clau!");
        clauAgafada = true;
        Destroy(gameObject);
    }
}
