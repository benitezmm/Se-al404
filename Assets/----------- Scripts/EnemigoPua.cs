
using UnityEngine;

public class EnemigoPua : MonoBehaviour
{
    private Vector3 posicionInicial;

    private void Start()
    {
        posicionInicial = GameObject.Find("Henry").transform.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Henry")
        {
            other.transform.position = posicionInicial;
        }
    }
}

