using UnityEngine;

public class MoviendoAdelante : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float velocidad = 10f;

    void Update()
    {
        transform.position += transform.forward * velocidad * Time.deltaTime;
    }
}
