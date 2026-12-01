
using UnityEngine;
using TMPro;

public class RecolectorTornillos : MonoBehaviour
{
    public TMP_Text contadorTexto;
    public int totalTornillos = 2;

    private int tornillos = 0;
    private CambioDeNivel cambioDeNivel;

    private void Start()
    {
        cambioDeNivel = GetComponent<CambioDeNivel>();
        ActualizarContador();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tornillo"))
        {
            tornillos++;
            ActualizarContador();
            Destroy(other.gameObject);

            if (tornillos >= totalTornillos)
            {
                cambioDeNivel.IrAlNivel2();
            }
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
