using UnityEngine;
using TMPro; // Necesario para TextMeshPro

public class DialogoNPC : MonoBehaviour
{
    [Header("Configuración")]
    public KeyCode teclaInteraccion = KeyCode.E;
    [TextArea(4, 5)]
    public string[] lineasDialogo = {
        "Hola querido visitante, impactado con las vistas de la casa Milà?",
        "Resulta increible pensar que los humanos podemos crear cosas como estas.",
        "Perdón, no me he presentado, soy Antoni Gaudí, el creador de esta obra, es un placer conocerle."
    };

    [Header("Referencias UI")]
    public GameObject panelDialogo;
    public TMP_Text textoDialogo;
    public GameObject avisoInteractuar; // Opcional: icono "[E]"

    private bool jugadorCerca = false;
    private bool dialogoActivo = false;
    private int indiceLinea = 0;

    void Start()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (avisoInteractuar != null) avisoInteractuar.SetActive(false);
    }

    void Update()
    {
        if (jugadorCerca && Input.GetKeyDown(teclaInteraccion))
        {
            if (!dialogoActivo)
            {
                IniciarDialogo();
            }
            else
            {
                SiguienteLinea();
            }
        }
    }

    void IniciarDialogo()
    {
        dialogoActivo = true;
        indiceLinea = 0;
        panelDialogo.SetActive(true);
        if (avisoInteractuar != null) avisoInteractuar.SetActive(false);
        textoDialogo.text = lineasDialogo[indiceLinea];
    }

    void SiguienteLinea()
    {
        indiceLinea++;
        if (indiceLinea < lineasDialogo.Length)
        {
            textoDialogo.text = lineasDialogo[indiceLinea];
        }
        else
        {
            CerrarDialogo();
        }
    }

    void CerrarDialogo()
    {
        dialogoActivo = false;
        panelDialogo.SetActive(false);
        if (jugadorCerca && avisoInteractuar != null)
            avisoInteractuar.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;

            // S'obre automàticament en acostar-s'hi perquè sempre sigui visible.
            // La tecla E serveix per avançar de línia i tancar el diàleg.
            if (!dialogoActivo)
            {
                IniciarDialogo();
            }
            else if (avisoInteractuar != null)
            {
                avisoInteractuar.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            CerrarDialogo();
            if (avisoInteractuar != null)
                avisoInteractuar.SetActive(false);
        }
    }
}