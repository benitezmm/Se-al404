using UnityEngine;

public class CameraFollow : MonoBehaviour
{


public Transform puntoA;
public Transform puntoB; 

public Vector3 offset; 

public Transform Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    
       Vector3 positionHenry=Player.position; 

        if (
            Player.position.x > puntoA.position.x && Player.position.x < puntoB.position.x 
        )

        transform.position= new Vector3(Player.position.x,Player.position.y + offset.y,offset.z);
        else 
        transform.position= new Vector3(transform.position.x,Player.position.y + offset.y,offset.z);
        // Player.position + offset; 
    }
}
