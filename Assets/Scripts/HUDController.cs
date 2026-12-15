using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public static HUDController instance;

    public GameObject[] corazones;
    public GameObject[] monedasUI;

    public GameObject panelGameOver;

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

    void Start()
    {
        // Aseguramos que el juego corra a velocidad normal y el panel esté oculto al empezar
        Time.timeScale = 1f;
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(false);
        }

        vidasActuales = corazones.Length;
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].SetActive(true);
        }

        for (int i = 0; i < monedasUI.Length; i++)
        {
            monedasUI[i].SetActive(false);
        }
    }

    public void PerderVida()
    {
        if (vidasActuales <= 0) return;

        vidasActuales--;
        corazones[vidasActuales].SetActive(false);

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
        if (monedasRecogidas >= monedasUI.Length) return;

        monedasUI[monedasRecogidas].SetActive(true);
        monedasRecogidas++;
    }
}