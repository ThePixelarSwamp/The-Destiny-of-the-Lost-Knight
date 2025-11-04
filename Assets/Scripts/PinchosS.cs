using UnityEngine;
using System.Collections;

public class PinchosS : MonoBehaviour
{
    public Player playerScript;
    public float intervaloDaño = 10.0f;

    void Start()
    {
        playerScript = GameObject.Find("Knight").GetComponent<Player>();
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Pies" && playerScript.rodando == false && playerScript.inMovement == true)
        {
            playerScript.CambiarSpriteVida();
        }

        if (collision.gameObject.tag == "Pies" && playerScript.rodando == true && playerScript.inMovement == true)
        {
            playerScript.CambiarSpriteVida2();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Pies" && playerScript.rodando == false && playerScript.inMovement == true)
        {
            playerScript.CambiarSpriteVida();
        }

        if (collision.gameObject.tag == "Pies" && playerScript.rodando == true && playerScript.inMovement == true)
        {
            playerScript.CambiarSpriteVida2();
        }
    }
}
