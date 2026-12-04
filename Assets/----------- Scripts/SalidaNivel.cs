
using UnityEngine;

public class SalidaNivel : MonoBehaviour
{
    public RecolectorTornillos recolector;
    public CambioDeNivel cambioDeNivel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            if (recolector != null &&
                cambioDeNivel != null &&
                recolector.TodosLosTornillosRecolectados)
            {
                cambioDeNivel.IrAlSiguienteNivel();
            }
            else if (recolector == null || cambioDeNivel == null)
            {
                Debug.LogError("Falta conectar los componentes de la salida.");
            }
            else
            {
                Debug.Log("Herny todavía debe juntar los tornillos.");
            }
        }
    }
}

