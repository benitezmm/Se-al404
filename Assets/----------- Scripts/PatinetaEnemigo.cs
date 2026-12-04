
using UnityEngine;

public class PatinetaEnemigo : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 4f;

    private float posicionInicial;

    void Start()
    {
        posicionInicial = transform.position.x;
    }

    void Update()
    {
        float desplazamiento = Mathf.PingPong(
            Time.time * velocidad,
            distancia
        );

        transform.position = new Vector3(
            posicionInicial - distancia / 2f + desplazamiento,
            transform.position.y,
            transform.position.z
        );
    }
}

