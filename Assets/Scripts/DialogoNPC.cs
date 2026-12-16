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
        ConfigurarUI();

        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (avisoInteractuar != null) avisoInteractuar.SetActive(false);
    }

    // L'escena té el panell i el text mal col·locats; els corregim en temps d'execució
    // perquè Unity torni a desar l'escena no ho torni a trencar.
    private void ConfigurarUI()
    {
        if (panelDialogo != null)
        {
            RectTransform panel = panelDialogo.GetComponent<RectTransform>();
            if (panel != null)
            {
                panel.anchorMin = new Vector2(0.5f, 0.5f);
                panel.anchorMax = new Vector2(0.5f, 0.5f);
                panel.anchoredPosition = Vector2.zero;
                panel.sizeDelta = new Vector2(900f, 300f);
                panel.localScale = Vector3.one;
            }
        }

        if (textoDialogo != null)
        {
            RectTransform texto = textoDialogo.rectTransform;
            if (texto != null)
            {
                texto.anchorMin = Vector2.zero;
                texto.anchorMax = Vector2.one;
                texto.anchoredPosition = Vector2.zero;
                texto.sizeDelta = Vector2.zero;
                texto.localScale = Vector3.one;
            }

            textoDialogo.enableAutoSizing = true;
            textoDialogo.fontSizeMin = 18f;
            textoDialogo.fontSizeMax = 28f;
            textoDialogo.fontSize = 28f;
        }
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