
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public Vector3 offset;
    public Transform Player;

    private void Start()
    {
        ActualizarCamara();
    }

    private void LateUpdate()
    {
        if (Player == null) return;

        ActualizarCamara();
    }

    private void ActualizarCamara()
    {
        float x = Player.position.x;

        if (puntoA != null && puntoB != null)
        {
            x = Mathf.Clamp(x, puntoA.position.x, puntoB.position.x);
        }

        transform.position = new Vector3(
            x + offset.x,
            Player.position.y + offset.y,
            offset.z
        );
    }
}

