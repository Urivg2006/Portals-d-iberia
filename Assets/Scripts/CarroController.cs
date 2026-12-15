using UnityEngine;

public class CarroController : MonoBehaviour
{
    public int dany = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player ??= other.GetComponentInParent<PlayerController>();

            if (player == null)
            {
                Debug.Log("NO TROBA PlayerController!");
                return;
            }

            bool teTagEnemy = CompareTag("Enemy");
            bool estaAtacant = player.EstaAtacant();

            Debug.Log($"[DEBUG] Obj: {gameObject.name} | TagEnemy: {teTagEnemy} | EstaAtacant: {estaAtacant}");

            if (teTagEnemy && estaAtacant)
            {
                Debug.Log("Enemic neutralitzat atacant!");
                Destroy(gameObject);
                return;
            }

            Debug.Log("Impacte amb la verge!");
            player.RebreDany(dany);
        }
    }
}