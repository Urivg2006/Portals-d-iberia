using UnityEngine;

public class Autobus_despl : MonoBehaviour
{
    public float velocitat = 5f;
    public Transform finalPoint;
    private bool enMoviment = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (finalPoint == null)
        {
            GameObject puntObj = GameObject.Find("FinalPoint");
            if (puntObj != null)
            {
                finalPoint = puntObj.transform;
            }
        }

        if (finalPoint != null)
        {
            enMoviment = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!enMoviment || finalPoint == null)
        {
            return;
        }

        Vector2 objectiu2D = new Vector2(finalPoint.position.x, finalPoint.position.y);
        transform.position = Vector2.MoveTowards(transform.position, objectiu2D, velocitat * Time.deltaTime);

        if (Vector2.Distance(transform.position, objectiu2D) < 0.01f)
        {
            transform.position = new Vector3(objectiu2D.x, objectiu2D.y, transform.position.z);
            enMoviment = false;
        }
    }
}
