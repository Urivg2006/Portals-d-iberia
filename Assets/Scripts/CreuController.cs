using UnityEngine;

public class CreuController : MonoBehaviour
{
public Vector3 velocitatRotacio = new Vector3(0f, 0f, 0f);

    public Space espai = Space.Self;

    void Update()
    {
        transform.Rotate(velocitatRotacio * Time.deltaTime, espai);
    }
}
