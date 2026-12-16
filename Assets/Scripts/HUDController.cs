using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public static HUDController instance;

    public GameObject[] corazones;
    public GameObject[] monedasUI;

    public GameObject panelGameOver;
    public GameObject botonSiguienteNivel;
    public string nombreSiguienteEscena;

    private int vidasActuales;
    private int monedasRecogidas = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // Evita que quedi una referència a un HUD destruït en canviar d'escena
        if (instance == this)
        {
            instance = null;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(false);
        }

        if (botonSiguienteNivel != null)
        {
            botonSiguienteNivel.SetActive(false);
        }

        vidasActuales = corazones != null ? corazones.Length : 0;
        for (int i = 0; i < vidasActuales; i++)
        {
            if (corazones[i] != null) corazones[i].SetActive(true);
        }

        if (monedasUI != null)
        {
            for (int i = 0; i < monedasUI.Length; i++)
            {
                if (monedasUI[i] != null) monedasUI[i].SetActive(false);
            }
        }
    }

    public void PerderVida()
    {
        if (vidasActuales <= 0 || corazones == null) return;

        vidasActuales--;
        if (corazones[vidasActuales] != null) corazones[vidasActuales].SetActive(false);

        if (vidasActuales <= 0)
        {
            MostrarGameOver();
        }
    }

    private void MostrarGameOver()
    {
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SumarMoneda()
    {
        if (monedasUI == null || monedasRecogidas >= monedasUI.Length) return;

        GameObject monedaUI = monedasUI[monedasRecogidas];
        if (monedaUI != null)
        {
            monedaUI.SetActive(true);
        }
        monedasRecogidas++;

        // Cuando se recogen todas las monedas (las 3 del array), mostramos el botón
        if (monedasRecogidas >= monedasUI.Length && botonSiguienteNivel != null)
        {
            botonSiguienteNivel.SetActive(true);
        }
    }

    public void CambiarEscena()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nombreSiguienteEscena))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}