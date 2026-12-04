
using UnityEngine;
using TMPro;

public class RecolectorTornillos : MonoBehaviour
{
    public TMP_Text contadorTexto;
    public int totalTornillos = 2;

    private int tornillos = 0;

    public bool TodosLosTornillosRecolectados
    {
        get { return tornillos >= totalTornillos; }
    }

    private void Start()
    {
        ActualizarContador();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tornillo"))
        {
            tornillos++;
            ActualizarContador();
            Destroy(other.gameObject);
        }
    }

    private void ActualizarContador()
    {
        if (contadorTexto != null)
        {
            contadorTexto.text = tornillos + "/" + totalTornillos;
        }
    }
}
