using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Bafarada : MonoBehaviour
{
    public TMP_Text Text1;
    public TMP_Text Text2;
    public TMP_Text Text3;
    public TMP_Text Text4;

    private int pass = 0;
    private bool estaTocant = false;

    private void Start()
    {
        OcultarTextos();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            estaTocant = true;
            pass = 0;

            Text4?.gameObject.SetActive(true);
            ActualitzarTextos();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            estaTocant = false;
            pass = 0;
            OcultarTextos();
        }
    }

    private void Update()
    {
        if (!estaTocant) return;

        Text4?.gameObject.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
        {
            pass++;
            ActualitzarTextos();
        }
    }

    private void ActualitzarTextos()
    {
        Text1?.gameObject.SetActive(pass == 0);
        Text2?.gameObject.SetActive(pass == 1);
        Text3?.gameObject.SetActive(pass == 2);
        if (pass >= 3)
        {
            SceneManager.LoadScene("TorreOro");
        }
        
    }

    private void OcultarTextos()
    {
        Text1?.gameObject.SetActive(false);
        Text2?.gameObject.SetActive(false);
        Text3?.gameObject.SetActive(false);
        Text4?.gameObject.SetActive(false);
    }
}