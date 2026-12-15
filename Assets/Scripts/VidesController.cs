using UnityEngine;
using System.Collections.Generic;
public class VidesController : MonoBehaviour
{
    public List<GameObject> cors = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void ActualitzarCors(int vidaActual)
    {
        for (int i = 0; i < cors.Count; i++)
        {
            if (cors[i] != null)
            {
                cors[i].SetActive(i < vidaActual);
            }
        }
    }
}
