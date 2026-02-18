using JetBrains.Annotations;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class Mimic : MonoBehaviour
{
    public int health = 0;
    public float potenciaDeEmpuje = 5.0f;
    public Vector3 targetPosition;
    public float numerinAlpha = 0.3f;
    public bool impulsandose = false;
    public bool dasheando = false;
    public float esperaImpulso = 0.5f;
    public GameObject player;
    public float rango = 25.0f;
    public Vector3 impulso;
    public float speed = 5.0f;
    public Animator mimicAnimator;
    public float esperaMimic = 0.3f;
    public float esquiva = 5.0f;
    public Vector3 dash;
    public bool teSigue = false;
    public float esperaSpawn2 = 1.0f;
    public BoxCollider2D patadaDerecha;
    public BoxCollider2D patadaIzquierda;
    public BoxCollider2D patadaFrente;
    public BoxCollider2D patadaTrasera;
    public BoxCollider2D zonaDelante;
    public BoxCollider2D zonaDetras;
    public BoxCollider2D mimicBody;
    public bool atacando = false;
    public float tiempoAtaqueMimic = 1.0f;
    public Vector3 direction;
    public float aumentoSpeed = 20.0f;
    public float speedOriginal = 1.0f;
    public bool puedeAtacar = false;
    public float cooldownAtaque = 15.0f;
    public bool vaArriba = false;
    public bool vaAbajo = false;
    public bool vaDerecha = false;
    public bool vaIzquierda = false;
    public Player playerScript;
    public float mimicQuieto = 3.0f;
    public float mimicQuieto1 = 0.25f;
    public bool mimicAtrapado = false;
    public int dañoRecibidoEspada = 50;
    public int dañoRecibidoEspecial = 150;
    public float tiempoRelleno = 0.00000001f;
    public AudioSource miAudioSource;
    public AudioClip clipPatada;
    public AudioClip clipMordida;
    public AudioClip clipAnda;
    public AudioClip clipDash;
    public bool mimicGolpeado = false;
    public bool mimicMuerto = false;
    public bool mimic1Muerto = false;
    public bool mimi2cMuerto = false;
    public bool mimic3Muerto = false;
    public Mimic scriptMimicLife;
    public Mimic scriptMimic1Life;
    public Mimic scriptMimic2Life;
    public Mimic scriptMimic3Life;
    private bool inicio = true;
    public float cooldownAtaque2 = 4f;

    void Start()
    {
        targetPosition = transform.position;
        player = GameObject.Find("Knight");
        mimicAnimator = GetComponent<Animator>();
        mimicAnimator.SetBool("GoForward", true);
        teSigue = false;
        patadaDerecha = transform.Find("MimicAtaque_Derecha").GetComponent<BoxCollider2D>();
        patadaIzquierda = transform.Find("MimicAtaque_Izquierda").GetComponent<BoxCollider2D>();
        patadaFrente = transform.Find("MimicAtaque_Frente").GetComponent<BoxCollider2D>();
        patadaTrasera = transform.Find("MimicAtaque_Trasero").GetComponent<BoxCollider2D>();
        zonaDelante = transform.Find("MimicZonaDelantera").GetComponent<BoxCollider2D>();
        zonaDetras = transform.Find("MimicZonaTrasera").GetComponent<BoxCollider2D>();
        patadaDerecha.enabled = false;
        patadaIzquierda.enabled = false;
        patadaFrente.enabled = false;
        patadaTrasera.enabled = false;
        atacando = false;
        puedeAtacar = false;
        playerScript = GameObject.Find("Knight").GetComponent<Player>();
        scriptMimicLife = GameObject.Find("Mimic").GetComponent<Mimic>();
        scriptMimic1Life = GameObject.Find("Mimic(1)").GetComponent<Mimic>();
        scriptMimic2Life = GameObject.Find("Mimic(2)").GetComponent<Mimic>();
        scriptMimic3Life = GameObject.Find("Mimic(3)").GetComponent<Mimic>();
        health = 300;
    }

    void Update()
    {
        
        if (playerScript.enMimic == true && scriptMimicLife.health > 0)
        {
            miAudioSource = GameObject.Find("Mimic").GetComponent<AudioSource>();
            mimicBody = GameObject.Find("Mimic").GetComponent<BoxCollider2D>();
        }
        else if (playerScript.enMimic1 == true && scriptMimic1Life.health > 0)
        {
            miAudioSource = GameObject.Find("Mimic(1)").GetComponent<AudioSource>();
            mimicBody = GameObject.Find("Mimic(1)").GetComponent<BoxCollider2D>();
        }
        else if (playerScript.enMimic2 == true && scriptMimic2Life.health > 0)
        {
            miAudioSource = GameObject.Find("Mimic(2)").GetComponent<AudioSource>();
            mimicBody = GameObject.Find("Mimic(2)").GetComponent<BoxCollider2D>();
        }
        else if (playerScript.enMimic3 == true && scriptMimic3Life.health > 0)
        {
            miAudioSource = GameObject.Find("Mimic(3)").GetComponent<AudioSource>();
            mimicBody = GameObject.Find("Mimic(3)").GetComponent<BoxCollider2D>();
        }

        if (playerScript.abriendo == true && !miAudioSource.isPlaying)
        {
            miAudioSource.clip = clipMordida;
            miAudioSource.Play();
        }

        if (playerScript.playerDying == true && teSigue == true)
        {
            mimicAnimator.SetBool("IsSpawning", false);
            mimicAnimator.SetBool("IsWalking", true);
            mimicAnimator.SetBool("IsHitted", false);
            mimicAnimator.SetBool("IsAttacking", false);

            if (miAudioSource.clip != clipAnda)
            {
                miAudioSource.Stop();
            }
            
            if (!miAudioSource.isPlaying)
            {
                miAudioSource.clip = clipAnda;
                miAudioSource.Play();
            }
            
        }

        if (teSigue == true && playerScript.playerDying == false)
        {
            if (inicio == true)
            {
                inicio = false;
                Invoke("CoolDown", cooldownAtaque2);
            }
            
            if (!impulsandose && !atacando)
            {
                mimicAnimator.SetBool("IsSpawning", false);
                mimicAnimator.SetBool("IsWalking", true);
                mimicAnimator.SetBool("IsHitted", false);
                mimicAnimator.SetBool("IsAttacking", false);
            }

            if (!miAudioSource.isPlaying && mimicGolpeado == false && impulsandose == false && dasheando == false)
            {
                miAudioSource.clip = clipAnda;
                miAudioSource.Play();
            }
            
            float distance = Vector3.Distance(player.transform.position, transform.position); //Distancia entre el mimic y el jugador
            direction = player.transform.position - transform.position; //Se define el movimiento que debe realizar el mimic en el gráfico de coordenadas para llegar a la posición de jugador
            direction.Normalize();

            if (distance < rango && distance > 1 && !impulsandose)
            {
                targetPosition = transform.position + (direction * speed) * Time.deltaTime;//Se define la posición a la que la que el mimic debe ir, a qué velocidad debe hacerlo,y se añade la función Time.deltaTime para que su movimiento no dependa del rendimiento del procesador

            }

            if (direction.x > 0.5) //Reproduce la animación de caminado derecho
            {
                mimicAnimator.SetBool("GoRight", true);
                mimicAnimator.SetBool("GoLeft", false);
                mimicAnimator.SetBool("GoForward", false);
                mimicAnimator.SetBool("GoBack", false);
                vaArriba = false;
                vaAbajo = false;
                vaDerecha = true;
                vaIzquierda = false;
            }
            else if (direction.x < -0.5) //Reproduce la animación de caminado izquierdo
            {
                mimicAnimator.SetBool("GoRight", false);
                mimicAnimator.SetBool("GoLeft", true);
                mimicAnimator.SetBool("GoForward", false);
                mimicAnimator.SetBool("GoBack", false);
                vaArriba = false;
                vaAbajo = false;
                vaDerecha = false;
                vaIzquierda = true;
            }
            else if (direction.y > 0.5) //Reproduce la animación de caminado trasero
            {
                mimicAnimator.SetBool("GoRight", false);
                mimicAnimator.SetBool("GoLeft", false);
                mimicAnimator.SetBool("GoForward", false);
                mimicAnimator.SetBool("GoBack", true);
                vaArriba = true;
                vaAbajo = false;
                vaDerecha = false;
                vaIzquierda = false;
            }
            else if (direction.y < -0.5) //Reproduce la animación de caminado frontal
            {
                mimicAnimator.SetBool("GoRight", false);
                mimicAnimator.SetBool("GoLeft", false);
                mimicAnimator.SetBool("GoForward", true);
                mimicAnimator.SetBool("GoBack", false);
                vaArriba = false;
                vaAbajo = true;
                vaDerecha = false;
                vaIzquierda = false;
            }

            targetPosition += impulso * Time.deltaTime + dash * Time.deltaTime; //Se le añade a su movimiento el impulso de cuando es golpeado o está atacando

            float x = Mathf.Lerp(transform.position.x, targetPosition.x, numerinAlpha);
            float y = Mathf.Lerp(transform.position.y, targetPosition.y, numerinAlpha);
            transform.position = new Vector3(x, y, transform.position.z); //Se incorpora un sistema de desplazamiento interpolado con Lerp, para que el movimiento sea progresivo y no abrupto

            if (distance >= 2.8f && distance < rango && atacando == false && puedeAtacar == true && dasheando == false)
            {
                puedeAtacar = false;
                StartCoroutine(Ataque());
            }

            if (!miAudioSource.isPlaying)
            {
                if (impulsandose == true || dasheando == true)
                {
                    miAudioSource.PlayOneShot(clipDash);
                }
            }
        }

        if (health <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    IEnumerator Ataque()
    {
        atacando = true;
        speedOriginal = speed;
        speed *= aumentoSpeed;
        mimicAnimator.SetBool("IsWalking", false);
        mimicAnimator.SetBool("IsAttacking", true);

        miAudioSource.PlayOneShot(clipPatada);


        if (direction.x > 0.5)
        {
            patadaDerecha.enabled = true;
        }
        else if (direction.x < -0.5)
        {
            patadaIzquierda.enabled = true;
        }
        else if (direction.y > 0.5)
        {
            patadaTrasera.enabled = true;
        }
        else if (direction.y < -0.5)
        {
            patadaFrente.enabled = true;
        }

        yield return new WaitForSeconds(tiempoAtaqueMimic);

        patadaDerecha.enabled = false;
        patadaIzquierda.enabled = false;
        patadaFrente.enabled = false;
        patadaTrasera.enabled = false;
        atacando = false;
        speed = speedOriginal;
        CoolDown2();
    }

    private void CoolDown()
    {
        puedeAtacar = true;
    }

    private void CoolDown2()
    {
        Invoke("CoolDown", cooldownAtaque);
    }

    private IEnumerator OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Obstaculo" && impulsandose == false && atacando == false && dasheando == false && mimicGolpeado == false)
        {
            if (Player.miraPantalla == true)
            {
                dasheando = true;
                dash = new Vector3(0, -esquiva);
            }
            else if (Player.miraDerecha == true)
            {
                dasheando = true;
                dash = new Vector3(esquiva, 0);
            }
            else if (Player.miraIzquierda == true)
            {
                dasheando = true;
                dash = new Vector3(-esquiva, 0);
            }
            else if (Player.miraAtras == true)
            {
                dasheando = true;
                dash = new Vector3(0, esquiva);
            }
            
            yield return new WaitForSeconds(esperaMimic);

            dasheando = false;
            dash = Vector3.zero;
        }
        
        if (collision.gameObject.tag == "Player_Sword" && teSigue == true && atacando == false)
        {
            mimicAnimator.SetBool("IsHitted", true);
            mimicAnimator.SetBool("IsWalking", false);
            mimicGolpeado = true;
            
            playerScript.colliderAbajo.enabled = false;
            playerScript.colliderArriba.enabled = false;
            playerScript.colliderDerecha.enabled = false;
            playerScript.colliderIzquierda.enabled = false;

            if (Player.miraPantalla == true)
            {
                impulsandose = true;
                impulso = new Vector3(0, -potenciaDeEmpuje);

            }
            else if (Player.miraDerecha == true)
            {
                impulsandose = true;
                impulso = new Vector3(potenciaDeEmpuje, 0);
            }
            else if (Player.miraIzquierda == true)
            {
                impulsandose = true;
                impulso = new Vector3(-potenciaDeEmpuje, 0);
            }
            else if (Player.miraAtras == true)
            {
                impulsandose = true;
                impulso = new Vector3(0, potenciaDeEmpuje);
            }
            yield return new WaitForSeconds(esperaImpulso);
            impulso = Vector3.zero;
            yield return new WaitForSeconds(0.3f);
            health -= dañoRecibidoEspada;
            impulsandose = false;
            mimicAnimator.SetBool("IsHitted", false);
            mimicGolpeado = false;

        }

        if (collision.gameObject.tag == "Player_Sword" && teSigue == false)
        {
            mimicAnimator.SetBool("IsSpawning", true);
            mimicAnimator.SetBool("IsHitted", true);

            yield return new WaitForSeconds(esperaSpawn2);

            teSigue = true;
        }

        if (collision.gameObject.tag == "Especial 1" && teSigue == true)
        {
            mimicAnimator.SetBool("IsHitted", true);
            mimicAnimator.SetBool("IsWalking", false);
            mimicGolpeado = true;

            playerScript.colliderAbajo.enabled = false;
            playerScript.colliderArriba.enabled = false;
            playerScript.colliderDerecha.enabled = false;
            playerScript.colliderIzquierda.enabled = false;

            if (Player.miraPantalla == true)
            {
                impulsandose = true;
                impulso = new Vector3(0, -potenciaDeEmpuje);

            }
            else if (Player.miraDerecha == true)
            {
                impulsandose = true;
                impulso = new Vector3(potenciaDeEmpuje, 0);
            }
            else if (Player.miraIzquierda == true)
            {
                impulsandose = true;
                impulso = new Vector3(-potenciaDeEmpuje, 0);
            }
            else if (Player.miraAtras == true)
            {
                impulsandose = true;
                impulso = new Vector3(0, potenciaDeEmpuje);
            }
            yield return new WaitForSeconds(esperaImpulso);
            impulso = Vector3.zero;
            yield return new WaitForSeconds(0.3f);
            health -= dañoRecibidoEspecial;
            impulsandose = false;
            mimicAnimator.SetBool("IsHitted", false);
            mimicGolpeado = false;
        }

        if (collision.gameObject.tag == "Especial 1" && teSigue == false)
        {
            mimicAnimator.SetBool("IsSpawning", true);
            mimicAnimator.SetBool("IsHitted", true);

            yield return new WaitForSeconds(esperaSpawn2);

            teSigue = true;
        }

        if (collision.gameObject.tag == "MuroTrasero")
        {
            dash = Vector3.zero;
            impulso = Vector3.zero;

            yield return new WaitForSeconds(tiempoRelleno);

            dash = Vector3.zero;
        }
        
        if (collision.gameObject.tag == "MuroIzquierda")
        {
            dash = Vector3.zero;
            impulso = Vector3.zero;

            yield return new WaitForSeconds(tiempoRelleno);

            dash = Vector3.zero;
        }
        
        if (collision.gameObject.tag == "MuroDerecha")
        {
            dash = Vector3.zero;
            impulso = Vector3.zero;

            yield return new WaitForSeconds(tiempoRelleno);

            dash = Vector3.zero;
        }
        
        if (collision.gameObject.tag == "MuroFrente")
        {
            dash = Vector3.zero;
            impulso = Vector3.zero;

            yield return new WaitForSeconds(tiempoRelleno);

            dash = Vector3.zero;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "DelanteColumna")
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -0.9f);
            playerScript.columnaDetras.enabled = false;
        }

        if (collision.gameObject.tag == "DetrasColumna")
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -0.6f);
            playerScript.columnaDelante.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "DelanteColumna")
        {
            playerScript.columnaDetras.enabled = true;
        }

        if (collision.gameObject.tag == "DetrasColumna")
        {
            playerScript.columnaDelante.enabled = true;
        }
    }
}
