using UnityEngine;
using TMPro;

public class RecolectorTornillos : MonoBehaviour
{
    public TMP_Text contadorTexto;
    private int tornillos = 0;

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
        contadorTexto.text = tornillos.ToString();
    }
}
