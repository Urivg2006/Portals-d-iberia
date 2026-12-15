using UnityEngine;

public class RouteEnemyController : MonoBehaviour
{
    public Transform[] puntosDeRuta;
    public float velocidad = 3f;
    public bool loop = false;

    private int indiceActual = 0;
    private int direccion = 1;

    // Update is called once per frame
    void Update()
    {
        if (puntosDeRuta == null || puntosDeRuta.Length < 2) return;

        Transform objetivo = puntosDeRuta[indiceActual];

        ActualizarOrientacion(objetivo.position.x);

        transform.position = Vector2.MoveTowards(transform.position, objetivo.position, velocidad * Time.deltaTime);

        if (Vector2.Distance(transform.position, objetivo.position) < 0.05f)
        {
            CalcularSiguientePunto();
        }          
    }

    private void ActualizarOrientacion(float objetivoX)
    {
        float diferenciaX = objetivoX - transform.position.x;
        Vector3 escala = transform.localScale;

        if (diferenciaX < -0.01f)
        {
            escala.x = Mathf.Abs(escala.x);
        } else if (diferenciaX > 0.01f)
        {
            escala.x = -Mathf.Abs(escala.x);
        }
        transform.localScale = escala;
    }

    private void CalcularSiguientePunto()
    {
        if (loop)
        {
            indiceActual = (indiceActual + 1) % puntosDeRuta.Length;
        }
        else
        {
            if (indiceActual == puntosDeRuta.Length - 1)
            {
                direccion = -1;
            }
            else if (indiceActual == 0)
            {
                direccion = 1;
            }

            indiceActual += direccion;
        }
    }
}
