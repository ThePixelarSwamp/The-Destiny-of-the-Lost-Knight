using JetBrains.Annotations;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class Shadow : MonoBehaviour
{
    public Vector3 targetPosition2;
    public float numerinAlpha2 = 0.3f;
    public GameObject player2;
    public float speed2 = 5.0f;
    public float rango2 = 25.0f;
    public Vector3 direction2;
    public bool teSigue2 = true;
    public bool ascuaUp = false;
    public AudioSource shadowAudioSource;
    public AudioSource shadow2AudioSource;
    public AudioClip clipShadow;
    public bool shadowDestruida = false;
    public bool shadow2Destruida = false;
    public Player playerScript2;
    void Start()
    {
        targetPosition2 = transform.position;
        player2 = GameObject.Find("Knight");
        shadowAudioSource = GameObject.Find("Shadow").GetComponent<AudioSource>();
        shadow2AudioSource = GameObject.Find("Shadow2").GetComponent<AudioSource>();
        playerScript2 = GameObject.Find("Knight").GetComponent<Player>();
    }

    void Update()
    {
        if (teSigue2 == true && playerScript2.playerDying == false)
        {
            float distance = Vector3.Distance(player2.transform.position, transform.position);
            direction2 = player2.transform.position - transform.position;
            direction2.Normalize();

            if (distance < rango2)
            {
                targetPosition2 = transform.position + (direction2 * speed2) * Time.deltaTime;
            }

            float x = Mathf.Lerp(transform.position.x, targetPosition2.x, numerinAlpha2);
            float y = Mathf.Lerp(transform.position.y, targetPosition2.y, numerinAlpha2);
            transform.position = new Vector3(x, y, transform.position.z);
        }

        if (ascuaUp == true)
        {
            gameObject.SetActive(false);
        }

        if (shadowDestruida == true)
        {
            shadowAudioSource.Stop();
        }

        if (shadow2Destruida == true)
        {
            shadow2AudioSource.Stop();
        }
    }
}
