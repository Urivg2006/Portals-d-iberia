using UnityEngine;
public class Clau : MonoBehaviour
{
    public static bool clauAgafada { get; private set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Has agafat la clau!");

            clauAgafada = true;
            Destroy(gameObject);
        }
    }
}
