using UnityEngine;
using TMPro;

public class RecolectorTornillos : MonoBehaviour
{
    public TMP_Text contadorTexto;
    private int tornillos = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tornillo"))
        {
            tornillos++;
            contadorTexto.text = "Tornillos: " + tornillos;

            Destroy(other.gameObject);
        }
    }
}
