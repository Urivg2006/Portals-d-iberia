using UnityEngine;
using System.Collections;

public class DMGController : MonoBehaviour
{
    public float tiempoInvulnerabilidad = 1.5f;
    private static float siguienteTiempoDano = 0f;

    private void Awake()
    {
        siguienteTiempoDano = 0f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IntentarHacerDano(collision);
    }

    // Por si el jugador sigue tocando a la gaviota justo al terminar la invulnerabilidad
    private void OnTriggerStay2D(Collider2D collision)
    {
        IntentarHacerDano(collision);
    }

    private void IntentarHacerDano(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Time.time >= siguienteTiempoDano)
        {
            siguienteTiempoDano = Time.time + tiempoInvulnerabilidad;

            if (HUDController.instance != null)
            {
                HUDController.instance.PerderVida();
            }

            SpriteRenderer spriteJugador = collision.GetComponent<SpriteRenderer>();
            if (spriteJugador != null)
            {
                StartCoroutine(ParpadearJugador(spriteJugador));
            }
        }
    }

    private IEnumerator ParpadearJugador(SpriteRenderer spriteJugador)
    {
        float tiempoFin = Time.time + tiempoInvulnerabilidad;

        while (Time.time < tiempoFin && spriteJugador != null)
        {
            spriteJugador.enabled = !spriteJugador.enabled;
            yield return new WaitForSeconds(0.1f);
        }

        if (spriteJugador != null)
        {
            spriteJugador.enabled = true;
        }
    }
}
