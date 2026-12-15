using UnityEngine;
using UnityEngine.SceneManagement;

public class botoRecarrega : MonoBehaviour
{
    public void Reintentar()
    {
        Time.timeScale = 1f;

        Scene escenaActual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(escenaActual.buildIndex);
    }
}
