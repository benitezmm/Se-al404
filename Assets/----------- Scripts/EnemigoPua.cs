
using UnityEngine;

public class EnemigoPua : MonoBehaviour
{
    private Vector3 posicionInicial;

    private void Start()
    {
        GameObject henry = GameObject.Find("Herny");

        if (henry != null)
        {
            posicionInicial = henry.transform.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Herny")
        {
            other.transform.position = posicionInicial;
        }
    }
}
