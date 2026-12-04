
using UnityEngine;

public class PatinetaContacto : MonoBehaviour
{
    private Vector3 posicionInicial;

    private void Start()
    {
        GameObject herny = GameObject.Find("Henry");

        if (herny == null)
        {
            herny = GameObject.Find("Herny");
        }

        if (herny != null)
        {
            posicionInicial = herny.transform.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            other.transform.root.position = posicionInicial;
        }
    }
}

