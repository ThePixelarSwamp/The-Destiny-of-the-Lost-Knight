using UnityEngine;

public class SegumientoSuelo : MonoBehaviour
{
    public Transform playerTransform;
    void Start()
    {
        playerTransform = GameObject.Find("Knight").GetComponent<Transform>();
    }

    void Update()
    {
        PosicionSuelo();
    }
    private void PosicionSuelo()
    {
        if (playerTransform != null)
        {
            Vector3 posicionJugador = playerTransform.position;
            Vector3 siguePlayer = new Vector3(posicionJugador.x, posicionJugador.y, transform.position.z);
            transform.position = siguePlayer;
        }
    }
}
