
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioDeNivel : MonoBehaviour
{
    [Header("Siguiente nivel")]
    public string siguienteNivel;

    public void IrAlSiguienteNivel()
    {
        if (string.IsNullOrEmpty(siguienteNivel))
        {
            Debug.LogError("Falta configurar el siguiente nivel.");
            return;
        }

        SceneManager.LoadScene(siguienteNivel);
    }
}
