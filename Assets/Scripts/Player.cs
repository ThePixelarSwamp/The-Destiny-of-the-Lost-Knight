using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using JetBrains.Annotations;

public class Player : MonoBehaviour
{
    public float velocidad = 5.0f;
    public Rigidbody2D rb;
    public Transform playerTransform;
    public bool rodando = false;
    public float duracionRodado = 1.0f;
    public float impulsoRodado = 10.0f;
    public Animator playerAnimator;
    public float duracionAtaque = 1.0f;
    public float duracionEspecial1 = 1.0f;
    public float duracionEspecial2 = 1.0f;
    public float esperaCollider = 1.0f;
    public float esperaCollider2 = 1.0f;
    private bool atacando = false;
    public static bool miraPantalla = true;
    public static bool miraDerecha = false;
    public static bool miraIzquierda = false;
    public static bool miraAtras = false;
    public Transform cameraTransform;
    public BoxCollider2D colliderDerecha;
    public BoxCollider2D colliderIzquierda;
    public BoxCollider2D colliderArriba;
    public BoxCollider2D colliderAbajo;
    public BoxCollider2D colliderEspecialDerecha;
    public BoxCollider2D colliderEspecialIzquierda;
    public BoxCollider2D colliderEspecialTrasero;
    public BoxCollider2D colliderEspecialFrente;
    public CapsuleCollider2D capsuleBase;
    public Mimic mimicScript;
    public float esperaSpawn = 1.0f;
    public BoxCollider2D columnaDelante;
    public BoxCollider2D columnaDetras;
    public bool abriendo = false;
    public bool loSigue = false;
    public float potenciaGolpe = 5.0f;
    public bool golpeado = false;
    public float tiempoGolpeado = 3.0f;
    public float potenciaGolpe2 = 5.0f;
    public Image heartImage;
    public Image heartImage2;
    public Image heartImage3;
    public Image heartImage4;
    public Slider staminaBar;
    public Image especial1;
    public Image especial2;
    public float staminaMaxima = 100.0f;
    public float velocidadRegen = 5.0f;
    public float stamRestaurada = 5.0f;
    public bool especial1Usado = false;
    public float tiempoCoolDown1 = 180;
    public Sprite corazonVacio;
    public Sprite corazonEscudo;
    public Sprite corazon;
    public Sprite especial1CuadroTachado;
    public Sprite especial1Cuadro;
    public Sprite especial2CuadroTachado;
    public Sprite especial2Cuadro;
    public bool especial2Usado = false;
    public float tiempoCoolDown2 = 300;
    public float esperaDaño = 0.3f;
    public BoxCollider2D columnaDelante2;
    public BoxCollider2D columnaDetras2;
    public float vuelveAreaMimic = 0.3f;
    public bool dentroTrigger = false;
    public bool wPulsada = false;
    public bool sPulsada = false;
    public bool dPulsada = false;
    public bool aPulsada = false;
    public bool inMovement = false;
    public bool enLanzallamas = false;
    public BoxCollider2D piesPlayer;
    public Animator chestAnimator;
    public bool puedeCofre = false;
    public bool abriendoCofre = false;
    public float esperaCofre = 1.0f;
    public Image muñecaV;
    public Image ascuaI;
    public BoxCollider2D colliderPuerta;
    public BoxCollider2D colliderPuerta2;
    public BoxCollider2D colliderPuerta3;
    public bool puedePuerta = false;
    public bool abriendoPuerta = false;
    public bool puedePuerta2 = false;
    public bool abriendoPuerta2 = false;
    public bool puedePuerta3 = false;
    public bool abriendoPuerta3 = false;
    public Animator puertaAnimator;
    public Animator puerta2Animator;
    public Animator puerta3Animator;
    public float esperaPuerta = 1.0f;
    public bool enShadow = false;
    public Shadow shadowScript;
    public Light2D ascuaPlayer;
    public Shadow shadowScript2;
    public GameObject menuPausa;
    public bool menuOn = false;
    public AudioSource playerAudioSource;
    public AudioClip clipPasos;
    public AudioClip clipAtaque;
    public AudioClip clipGolpeado;
    public AudioClip clipRuedo;
    public AudioClip clipCarga;
    public AudioClip clipEspecial;
    public AudioClip clipCofreReal;
    public AudioClip clipPuerta;
    public bool enMimic = false;
    public bool enMimic1 = false;
    public bool enMimic2 = false;
    public bool enMimic3 = false;
    public MenuManager menuManager;
    public bool inTimer = false;
    public float tiempo = 30.0f;
    public bool playerDying = false;
    public float deadTime = 1f;
    public bool enEspecial2 = false;
    public bool stunned = false;
    public float stunnedTime = 1f;
    public Transform areasDanoTransform;
    public bool muriendo = false;

    void Start()
    {
        rb = GameObject.Find("Knight").GetComponent<Rigidbody2D>();
        playerTransform = GameObject.Find("Knight").GetComponent<Transform>();
        rb.gravityScale = 0;
        playerAnimator = GameObject.Find("Knight").GetComponent<Animator>();
        playerAnimator.SetBool("Idle", true);
        cameraTransform = GameObject.Find("Main Camera").GetComponent<Transform>();
        colliderDerecha = GameObject.Find("AtaqueDerecha").GetComponent<BoxCollider2D>();
        colliderIzquierda = GameObject.Find("AtaqueIzquierda").GetComponent<BoxCollider2D>();
        colliderArriba = GameObject.Find("AtaqueTrasero").GetComponent<BoxCollider2D>();
        colliderAbajo = GameObject.Find("AtaqueFrente").GetComponent<BoxCollider2D>();
        capsuleBase = GameObject.Find("Knight").GetComponent<CapsuleCollider2D>();
        colliderEspecialDerecha = GameObject.Find("EspecialDerecha").GetComponent<BoxCollider2D>();
        colliderEspecialIzquierda = GameObject.Find("EspecialIzquierda").GetComponent<BoxCollider2D>();
        colliderEspecialTrasero = GameObject.Find("EspecialTrasero").GetComponent<BoxCollider2D>();
        colliderEspecialFrente = GameObject.Find("EspecialFrente").GetComponent<BoxCollider2D>();
        colliderDerecha.enabled = false;
        colliderIzquierda.enabled = false;
        colliderArriba.enabled = false;
        colliderAbajo.enabled = false;
        capsuleBase.enabled = true;
        colliderEspecialDerecha.enabled = false;
        colliderEspecialIzquierda.enabled = false;
        colliderEspecialTrasero.enabled = false;
        colliderEspecialFrente.enabled = false;
        playerAnimator.SetBool("SeeScreen", true);
        columnaDelante = GameObject.Find("ZonaAlante").GetComponent<BoxCollider2D>();
        columnaDetras = GameObject.Find("ZonaAtra").GetComponent<BoxCollider2D>();
        abriendo = false;
        loSigue = false;
        heartImage = GameObject.Find("Life").GetComponent<Image>();
        heartImage2 = GameObject.Find("Life2").GetComponent<Image>();
        heartImage3 = GameObject.Find("Life3").GetComponent<Image>();
        heartImage4 = GameObject.Find("Life4").GetComponent<Image>();
        staminaBar = GameObject.Find("Stamina").GetComponent<Slider>();
        especial1 = GameObject.Find("Especial1").GetComponent<Image>();
        especial2 = GameObject.Find("Especial2").GetComponent<Image>();
        staminaBar.maxValue = staminaMaxima;
        staminaBar.value = staminaMaxima;
        columnaDelante2 = GameObject.Find("ZonaAlante2").GetComponent<BoxCollider2D>();
        columnaDetras2 = GameObject.Find("ZonaAtra2").GetComponent<BoxCollider2D>();
        piesPlayer = GameObject.Find("AreaPies").GetComponent<BoxCollider2D>();
        chestAnimator = GameObject.Find("Cofre1").GetComponent<Animator>();
        muñecaV = GameObject.Find("Muñeca").GetComponent<Image>();
        ascuaI = GameObject.Find("Ascua").GetComponent<Image>();
        colliderPuerta = GameObject.Find("PuertaTrasera1").GetComponent<BoxCollider2D>();
        puertaAnimator = GameObject.Find("PuertaTrasera1").GetComponent<Animator>();
        colliderPuerta2 = GameObject.Find("PuertaTrasera2").GetComponent<BoxCollider2D>();
        colliderPuerta3 = GameObject.Find("PuertaTrasera3").GetComponent<BoxCollider2D>();
        puerta2Animator = GameObject.Find("PuertaTrasera2").GetComponent<Animator>();
        puerta3Animator = GameObject.Find("PuertaTrasera3").GetComponent<Animator>();
        shadowScript = GameObject.Find("Shadow").GetComponent<Shadow>();
        ascuaPlayer = GameObject.Find("AscuaObtenida").GetComponent<Light2D>();
        shadowScript2 = GameObject.Find("Shadow2").GetComponent<Shadow>();
        menuPausa = GameObject.Find("Pausa");
        playerAudioSource = GameObject.Find("Knight").GetComponent<AudioSource>();
        menuManager = GameObject.Find("MenuManager").GetComponent<MenuManager>();
        muñecaV.enabled = false;
        ascuaI.enabled = false;
        ascuaPlayer.enabled = false;
        transform.position = new Vector3(56.77f, -41.68f, -1f);
        menuPausa.SetActive(false);
        menuOn = false;
        areasDanoTransform = GameObject.Find("AreasAtaquesPlayer").GetComponent<Transform>();

        StartCoroutine(RegenStamina());
    }

    void Update()
    {
        if (rodando == false && atacando == false && abriendo == false && golpeado == false && playerDying == false && enEspecial2 == false && abriendoCofre == false)
        {
            DireccionPlayer();
            KnightMovement();
        }

        if (Input.GetKeyDown(KeyCode.Space) && rodando == false && atacando == false && golpeado == false && staminaBar.value >=20 && inMovement == true && menuOn == false && playerDying == false && enEspecial2 == false && abriendo == false && abriendoCofre == false)
        {
            StartCoroutine(Rodar());
        }

        if(Input.GetMouseButtonDown(0) && rodando == false && atacando == false && golpeado == false && staminaBar.value >= 25 && menuOn == false && playerDying == false && enEspecial2 == false && abriendo == false && abriendoCofre == false)
        {
            StartCoroutine(Ataque());
        }

        if (Input.GetMouseButtonDown(1) && rodando == false && atacando == false && golpeado == false && especial1Usado == false && staminaBar.value >= 50 && menuOn == false && playerDying == false && enEspecial2 == false && abriendo == false && abriendoCofre == false)
        {
            especial1Usado = true;
            especial1.sprite = especial1CuadroTachado;
            StartCoroutine(Especial1());
            StartCoroutine(Especial1CoolDown());
        }

        if (Input.GetKeyDown(KeyCode.F) && rodando == false && atacando == false && golpeado == false && especial2Usado == false && staminaBar.value >= 80 && menuOn == false && playerDying == false && enEspecial2 == false && abriendo == false && abriendoCofre == false)
        {
            especial2Usado = true;
            especial2.sprite = especial2CuadroTachado;
            StartCoroutine(Especial2());
            StartCoroutine(Especial2CoolDown());
        }

        if (Input.GetKeyDown(KeyCode.C) && dentroTrigger == true && menuOn == false && playerDying == false && atacando == false)
        {
            Debug.Log("Funciona");
            abriendo = true;
            StartCoroutine(AbrirCofre());
        }

        if (Input.GetKeyDown(KeyCode.C) && puedeCofre == true && menuOn == false && playerDying == false && atacando == false)
        {
            abriendoCofre = true;
            StartCoroutine(AbrirCofreReal());
        }

        if (Input.GetKeyDown(KeyCode.C) && puedePuerta == true && menuOn == false && playerDying == false)
        {
            abriendoPuerta = true;
            StartCoroutine(AbrirPuerta());
        }

        if (Input.GetKeyDown(KeyCode.C) && puedePuerta2 == true && menuOn == false && playerDying == false)
        {
            abriendoPuerta2 = true;
            StartCoroutine(AbrirPuerta2());
        }

        if (Input.GetKeyDown(KeyCode.C) && puedePuerta3 == true && menuOn == false && playerDying == false)
        {
            abriendoPuerta3 = true;
            StartCoroutine(AbrirPuerta3());
        }

        if (muñecaV.enabled == true)
        {
            DesactivarObjetosPorTag("FakePinchos");
            DesactivarObjetosPorTag("FakeLanzallamas");
            DesactivarObjetosPorTag("MuroPadre");
        }

        if (inMovement == true && !playerAudioSource.isPlaying && rodando == false && atacando == false && playerDying == false)
        {
            playerAudioSource.clip = clipPasos;
            playerAudioSource.Play();
        }

        if (rodando == false && atacando == false && abriendo == false && golpeado == false && menuManager.controlesUp == false && playerDying == false && enEspecial2 == false)
        {
            Abrir_CerrarMenu();
        }

        areasDanoTransform.position = playerTransform.position;
    }

    public void Abrir_CerrarMenu()
    {
        if (Input.GetKeyDown(KeyCode.Escape) == true && menuOn == false)
        {
            rb.velocity = new Vector2(0, 0);
            menuOn = true;
            menuPausa.SetActive(true);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape) == true && menuOn == true)
        {
            menuOn = false;
            menuPausa.SetActive(false);
            return;
        }
    }

    void DesactivarObjetosPorTag(string tag)
    {
        GameObject[] objetos = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objetos)
        {
            obj.SetActive(false);
        }
    }

    IEnumerator Especial1CoolDown ()
    {
        yield return new WaitForSeconds(tiempoCoolDown1);

        especial1Usado = false;
        especial1.sprite = especial1Cuadro;
    }

    IEnumerator Especial2CoolDown()
    {
        yield return new WaitForSeconds(tiempoCoolDown2);

        especial2Usado = false;
        especial2.sprite = especial2Cuadro;
    }

    private void KnightMovement ()
    {
        if (Input.GetAxis("Horizontal") > 0 && Input.GetKey(KeyCode.D))
        {
            inMovement = true;
            playerAnimator.SetBool("IsWalking", true);
            playerAnimator.SetBool("Idle", false);
        }
        else if (Input.GetAxis("Horizontal") < 0 && Input.GetKey(KeyCode.A))
        {
            inMovement = true;
            playerAnimator.SetBool("IsWalking", true);
            playerAnimator.SetBool("Idle", false);
        }
        else if (Input.GetAxis("Vertical") > 0 && Input.GetKey(KeyCode.W))
        {
            inMovement = true;
            playerAnimator.SetBool("IsWalking", true);
            playerAnimator.SetBool("Idle", false);
        }
        else if (Input.GetAxis("Vertical") < 0 && Input.GetKey(KeyCode.S))
        {
            inMovement = true;
            playerAnimator.SetBool("IsWalking", true);
            playerAnimator.SetBool("Idle", false);
        }
        else if (Input.GetAxis("Vertical") == 0 && Input.GetAxis("Horizontal") == 0)
        {
            inMovement = false;
            playerAnimator.SetBool("IsWalking", false);
            playerAnimator.SetBool("Idle", true);
        }

        if (inMovement == true)
        {
            rb.velocity = new Vector2(Input.GetAxis("Horizontal") * velocidad, Input.GetAxis("Vertical") * velocidad);
        }

        if (inMovement == false)
        {
            rb.velocity = Vector2.zero;
        }
    }

    IEnumerator Rodar ()
    {
        Vector2 velocidadOriginal = rb.velocity;
        rodando = true;

        playerAudioSource.Stop();
        playerAudioSource.clip = clipRuedo;
        playerAudioSource.Play();

        rb.velocity = velocidadOriginal * impulsoRodado;
        staminaBar.value -= 20;
        playerAnimator.SetBool("IsRolling", true);
        playerAnimator.SetBool("IsWalking", false);

        if (playerDying == true)
        {
            rb.velocity = Vector2.zero;
            yield break;
        }

        yield return new WaitForSeconds(duracionRodado);

        if (playerDying == true)
        {
            rb.velocity = Vector2.zero;
            yield break;
        }

        rb.velocity = velocidadOriginal;
        playerAnimator.SetBool("IsRolling", false);
        rodando = false;
    }

    private void DireccionPlayer()
    {
        if (Input.GetKey(KeyCode.W))
        {
            wPulsada = true;
            playerAnimator.SetBool("SeeBack", true);
            playerAnimator.SetBool("SeeScreen", false);
            playerAnimator.SetBool("SeeRight", false);
            playerAnimator.SetBool("SeeLeft", false);
            miraPantalla = false;
            miraDerecha = false;
            miraIzquierda = false;
            miraAtras = true;
}
        else if (Input.GetKey(KeyCode.S))
        {
            sPulsada = true;
            playerAnimator.SetBool("SeeScreen", true);
            playerAnimator.SetBool("SeeBack", false);
            playerAnimator.SetBool("SeeRight", false);
            playerAnimator.SetBool("SeeLeft", false);
            miraPantalla = true;
            miraDerecha = false;
            miraIzquierda = false;
            miraAtras = false;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            dPulsada = true;
            playerAnimator.SetBool("SeeRight", true);
            playerAnimator.SetBool("SeeLeft", false);
            playerAnimator.SetBool("SeeBack", false);
            playerAnimator.SetBool("SeeScreen", false);
            miraPantalla = false;
            miraDerecha = true;
            miraIzquierda = false;
            miraAtras = false;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            aPulsada = true;
            playerAnimator.SetBool("SeeLeft", true);
            playerAnimator.SetBool("SeeRight", false);
            playerAnimator.SetBool("SeeBack", false);
            playerAnimator.SetBool("SeeScreen", false);
            miraPantalla = false;
            miraDerecha = false;
            miraIzquierda = true;
            miraAtras = false;
        }

        if (Input.GetKeyUp(KeyCode.W))
        {
            wPulsada = false;
        }

        if (Input.GetKeyUp(KeyCode.S))
        {
            sPulsada = false;
        }

        if (Input.GetKeyUp(KeyCode.D))
        {
            dPulsada = false;
        }

        if (Input.GetKeyUp(KeyCode.A))
        {
            aPulsada = false;
        }
    }

    IEnumerator Ataque()
    {
        atacando = true;
        rb.velocity = new Vector2(0, 0);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipAtaque;
        playerAudioSource.Play();

        staminaBar.value -= 25;

        playerAnimator.SetBool("IsRolling", false);
        playerAnimator.SetBool("IsWalking", false);
        playerAnimator.SetBool("Idle", false);
        playerAnimator.SetBool("IsAttacking", true);

        if (golpeado == true)
        {
            playerAnimator.SetBool("IsAttacking", false);
            atacando = false;
            stunned = true;
            
            yield return new WaitForSeconds(stunnedTime);

            stunned = false;
            yield break;
        }

        yield return new WaitForSeconds(esperaCollider2);

        if (miraPantalla == true)
        {
            colliderAbajo.enabled = true;
        }
        else if (miraAtras == true)
        {
            colliderArriba.enabled = true;
        }
        else if (miraDerecha == true)
        {
            colliderDerecha.enabled = true;
        }
        else if (miraIzquierda == true)
        {
            colliderIzquierda.enabled = true;
        }

        if (golpeado == true)
        {
            playerAnimator.SetBool("IsAttacking", false);
            colliderAbajo.enabled = false;
            colliderArriba.enabled = false;
            colliderDerecha.enabled = false;
            colliderIzquierda.enabled = false;

            atacando = false;
            stunned = true;

            yield return new WaitForSeconds(stunnedTime);

            stunned = false;
            yield break;
        }


        yield return new WaitForSeconds(duracionAtaque - esperaCollider2);

        playerAnimator.SetBool("IsAttacking", false);
        colliderAbajo.enabled = false;
        colliderArriba.enabled = false;
        colliderDerecha.enabled = false;
        colliderIzquierda.enabled = false;

        atacando = false;
    }

    IEnumerator Especial1()
    {
        atacando = true;
        rb.velocity = new Vector2(0, 0);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipCarga;
        playerAudioSource.Play();

        staminaBar.value -= 50;
        playerAnimator.SetBool("IsRolling", false);
        playerAnimator.SetBool("IsWalking", false);
        playerAnimator.SetBool("Idle", false);
        playerAnimator.SetBool("IsAttacking", false);
        playerAnimator.SetBool("Especial1On", true);

        if (golpeado == true)
        {
            atacando = false;
            playerAnimator.SetBool("Especial1On", false);
            stunned = true;

            yield return new WaitForSeconds(stunnedTime);

            stunned = false;
            yield break;
        }

        yield return new WaitForSeconds(esperaCollider);
        
        if (miraPantalla)
        {
            colliderEspecialFrente.enabled = true;
        }
        else if (miraAtras == true)
        {
            colliderEspecialTrasero.enabled = true;
        }
        else if (miraDerecha == true)
        {
            colliderEspecialDerecha.enabled = true;
        }
        else if (miraIzquierda == true)
        {
            colliderEspecialIzquierda.enabled = true;
        }

        if (golpeado == true)
        {
            atacando = false;
            playerAnimator.SetBool("Especial1On", false);
            colliderEspecialFrente.enabled = false;
            colliderEspecialTrasero.enabled = false;
            colliderEspecialDerecha.enabled = false;
            colliderEspecialIzquierda.enabled = false;
            stunned = true;

            yield return new WaitForSeconds(stunnedTime);

            stunned = false;
            yield break;
        }

        playerAudioSource.Stop();
        playerAudioSource.clip = clipEspecial;
        playerAudioSource.Play();


        yield return new WaitForSeconds(duracionEspecial1 - esperaCollider);

        atacando = false;
        playerAnimator.SetBool("Especial1On", false);
        colliderEspecialFrente.enabled = false;
        colliderEspecialTrasero.enabled = false;
        colliderEspecialDerecha.enabled = false;
        colliderEspecialIzquierda.enabled = false;
    }

    IEnumerator Especial2()
    {
        enEspecial2 = true;
        rb.velocity = new Vector2(0, 0);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipCarga;
        playerAudioSource.Play();

        staminaBar.value -= 80;
        playerAnimator.SetBool("IsRolling", false);
        playerAnimator.SetBool("IsWalking", false);
        playerAnimator.SetBool("Idle", false);
        playerAnimator.SetBool("IsAttacking", false);
        playerAnimator.SetBool("Especial1On", false);
        playerAnimator.SetBool("Especial2On", true);

        if (golpeado == true)
        {
            enEspecial2 = false;
            playerAnimator.SetBool("Especial2On", false);
        }

        yield return new WaitForSeconds(duracionEspecial2);

        heartImage.sprite = corazonEscudo;
        heartImage2.sprite = corazonEscudo;
        heartImage3.sprite = corazonEscudo;
        heartImage4.sprite = corazonEscudo;
        enEspecial2 = false;
        playerAnimator.SetBool("Especial2On", false);
    }

    IEnumerator RegenStamina()
    {
        while (true)
        {
            yield return new WaitForSeconds(velocidadRegen);

            if (staminaBar.value < staminaMaxima && staminaBar.value >= 0)
            {
                staminaBar.value += stamRestaurada;
                staminaBar.value = Mathf.Min(staminaBar.value, staminaMaxima);
            }
        }
    }

    public void CambiarSpriteVida()
    {
        if(heartImage.sprite == corazonEscudo && heartImage2.sprite == corazonEscudo && heartImage3.sprite == corazonEscudo && heartImage4.sprite == corazonEscudo)
        {
            heartImage4.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazonEscudo && heartImage3.sprite == corazonEscudo && heartImage4.sprite == corazon)
        {
            heartImage3.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazonEscudo && heartImage3.sprite == corazon && heartImage4.sprite == corazon)
        {
            heartImage2.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazon && heartImage3.sprite == corazon && heartImage4.sprite == corazon)
        {
            heartImage.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazon && heartImage3.sprite == corazon && heartImage4.sprite == corazon)
        {
            heartImage4.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazon && heartImage3.sprite == corazon && heartImage4.sprite == corazonVacio)
        {
            heartImage3.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazon && heartImage3.sprite == corazonVacio && heartImage4.sprite == corazonVacio)
        {
            heartImage2.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazonVacio && heartImage3.sprite == corazonVacio && heartImage4.sprite == corazonVacio)
        {
            heartImage.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            StartCoroutine(TiempoMuerte());
            return;
        }
    }

    public void CambiarSpriteVida2()
    {
        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazonEscudo && heartImage3.sprite == corazonEscudo && heartImage4.sprite == corazonEscudo)
        {
            heartImage4.sprite = corazon;
            heartImage3.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazonEscudo && heartImage3.sprite == corazonEscudo && heartImage4.sprite == corazon)
        {
            heartImage3.sprite = corazon;
            heartImage2.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazonEscudo && heartImage3.sprite == corazon && heartImage4.sprite == corazon)
        {
            heartImage2.sprite = corazon;
            heartImage.sprite = corazon;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazonEscudo && heartImage2.sprite == corazon && heartImage3.sprite == corazon && heartImage4.sprite == corazon)
        {
            heartImage.sprite = corazon;
            heartImage4.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazon && heartImage3.sprite == corazon && heartImage4.sprite == corazon)
        {
            heartImage4.sprite = corazonVacio;
            heartImage3.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazon && heartImage3.sprite == corazon && heartImage4.sprite == corazonVacio)
        {
            heartImage3.sprite = corazonVacio;
            heartImage2.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazon && heartImage3.sprite == corazonVacio && heartImage4.sprite == corazonVacio)
        {
            heartImage2.sprite = corazonVacio;
            heartImage.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            StartCoroutine(TiempoMuerte());
            return;
        }

        if (heartImage.sprite == corazon && heartImage2.sprite == corazonVacio && heartImage3.sprite == corazonVacio && heartImage4.sprite == corazonVacio)
        {
            heartImage.sprite = corazonVacio;
            playerAudioSource.Stop();
            playerAudioSource.clip = clipGolpeado;
            playerAudioSource.Play();
            StartCoroutine(TiempoMuerte());
            return;
        }
    }

    private void DanoLanzallamas()
    {
        if (enLanzallamas == false)
        {
            return;
        }
        CambiarSpriteVida2();
    }

    private void DanoShadow()
    {
        if (enShadow == false)
        {
            return;
        }
        CambiarSpriteVida2();
    }

    private void DanoLanzallamas2()
    {
        if (enLanzallamas == false)
        {
            return;
        }
        CambiarSpriteVida();
    }

    private void ShadowCome()
    {
        shadowScript.teSigue2 = true;
    }

    IEnumerator TiempoUltimaSala()
    {
        while (tiempo > 0)
        {
            if (inTimer == false)
            {
                tiempo = 30.0f;
                yield break;
            }
            
            yield return new WaitForSeconds(1.0f);
            tiempo -= 1.0f;
        }

        if (tiempo <= 0)
        {
            StartCoroutine(TiempoMuerte());
        }
    }

    private void OnTriggerStay2D (Collider2D collision)
    {
        if (collision.gameObject.tag == "Delante" || collision.gameObject.tag == "DelanteColumna")
        {
            playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, -1);
            columnaDetras.enabled = false;
            columnaDetras2.enabled = false;
            mimicScript.zonaDetras.enabled = false;
        }
        
        if (collision.gameObject.tag == "Detras" || collision.gameObject.tag == "DetrasColumna")
        {
            playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, -0.7f);
            columnaDelante.enabled = false;
            columnaDelante2.enabled = false;
            mimicScript.zonaDelante.enabled = false;
        }

        if (collision.gameObject.tag == "FalsoMuro" && rodando == true)
        {
            collision.transform.parent.gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "FalsoMuro2" && rodando == true)
        {
            collision.transform.parent.gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "FalsoMuro3" && rodando == true)
        {
            collision.transform.parent.gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "FalsoMuro4" && rodando == true)
        {
            collision.transform.parent.gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "FalsoMuro5" && rodando == true)
        {
            collision.transform.parent.gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "FalsoMuro6" && rodando == true)
        {
            collision.transform.parent.gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Abrir" && mimicScript.teSigue == false && abriendo == false && atacando == false)
        {
            dentroTrigger = false;
            Debug.Log("Saliste del trigger del mimic.");
        }

        if (collision.gameObject.tag == "AbrirC" && atacando == false && abriendoCofre == false)
        {
            puedeCofre = false;
        }

        if (collision.gameObject.tag == "AreaPuerta" && atacando == false && abriendoPuerta == false)
        {
            puedePuerta = false;
        }

        if (collision.gameObject.tag == "AreaPuerta2" && atacando == false && abriendoPuerta2 == false)
        {
            puedePuerta2 = false;
        }

        if (collision.gameObject.tag == "AreaPuerta3" && atacando == false && abriendoPuerta3 == false)
        {
            puedePuerta3 = false;
        }

        if (collision.gameObject.tag == "Delante" || collision.gameObject.tag == "DelanteColumna")
        {
            columnaDetras.enabled = true;
            columnaDetras2.enabled = true;
            mimicScript.zonaDetras.enabled = true;
        }

        if (collision.gameObject.tag == "Detras" || collision.gameObject.tag == "DetrasColumna")
        {
            columnaDelante.enabled = true;
            columnaDelante2.enabled = true;
            mimicScript.zonaDelante.enabled = true;
        }

        if (collision.gameObject.tag == "Lanzallamas")
        {
            piesPlayer.enabled = true;
            enLanzallamas = false;
        }

        if (collision.gameObject.tag == "Shadow")
        {
            piesPlayer.enabled = true;
            enShadow = false;
        }

        if (collision.gameObject.tag == "AreaL1" && atacando == false || collision.gameObject.tag == "AreaL2" && atacando == false || collision.gameObject.tag == "AreaL3" && atacando == false)
        {
            collision.transform.parent.gameObject.SetActive(false);
            Invoke("ShadowCome", 0.3f);
        }

        if (collision.gameObject.tag == "AreaLuzS" && atacando == false)
        {
            Invoke("ShadowCome", 0.3f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Abrir" && mimicScript.teSigue == false && abriendo == false && atacando == false)
        {
            dentroTrigger = true;
            Debug.Log("Entraste en el trigger del mimic.");
        }

        if (collision.gameObject.tag == "AbrirC" && atacando == false && abriendoCofre == false)
        {
            puedeCofre = true;
        }

        if (collision.gameObject.tag == "AreaPuerta" && atacando == false && abriendoPuerta == false)
        {
            puedePuerta = true;
        }

        if (collision.gameObject.tag == "AreaPuerta2" && atacando == false && abriendoPuerta2 == false)
        {
            puedePuerta2 = true;
        }

        if (collision.gameObject.tag == "AreaPuerta3" && atacando == false && abriendoPuerta3 == false)
        {
            puedePuerta3 = true;
        }

        if (collision.gameObject.tag == "Sala3" && atacando == false)
        {
            transform.position = new Vector3(40.01f, 163.68f, transform.position.z);
            inTimer = true;
            StartCoroutine(TiempoUltimaSala());
        }

        if (collision.gameObject.tag == "Sala4" && atacando == false)
        {
            transform.position = new Vector3(-0.02f, -2.29f, transform.position.z);
        }

        if (collision.gameObject.tag == "Sala5" && atacando == false)
        {
            shadowScript.teSigue2 = true;
            transform.position = new Vector3(96.01f, 29.68f, transform.position.z);
        }

        if (collision.gameObject.tag == "Sala6" && atacando == false)
        {
            shadowScript.teSigue2 = false;
            transform.position = new Vector3(64.99f, -32.67f, transform.position.z);
        }

        if (collision.gameObject.tag == "Sala7" && atacando == false)
        {
            transform.position = new Vector3(57.02f, -32.67f, transform.position.z);
            inTimer = false;
        }

        if (collision.gameObject.tag == "Sala8" && atacando == false)
        {
            transform.position = new Vector3(49f, -32.67f, transform.position.z);
        }

        if (collision.gameObject.tag == "ZonaMimic1")
        {
            mimicScript = GameObject.Find("Mimic").GetComponent<Mimic>();
            enMimic = true;
            enMimic1 = false;
            enMimic2 = false;
            enMimic3 = false;
        }
        else if (collision.gameObject.tag == "ZonaMimic2")
        {
            mimicScript = GameObject.Find("Mimic(1)").GetComponent<Mimic>();
            enMimic = false;
            enMimic1 = true;
            enMimic2 = false;
            enMimic3 = false;
        }
        else if (collision.gameObject.tag == "ZonaMimic3")
        {
            mimicScript = GameObject.Find("Mimic(2)").GetComponent<Mimic>();
            enMimic = false;
            enMimic1 = false;
            enMimic2 = true;
            enMimic3 = false;
        }
        else if (collision.gameObject.tag == "ZonaMimic4")
        {
            mimicScript = GameObject.Find("Mimic(3)").GetComponent<Mimic>();
            enMimic = false;
            enMimic1 = false;
            enMimic2 = false;
            enMimic3 = true;
        }

        if (collision.gameObject.tag == "Sala2" && atacando == false)
        {
            transform.position = new Vector3(-0.02f, 59.68f, transform.position.z);
        }

        if (collision.gameObject.tag == "Sala1" && atacando == false )
        {
            transform.position = new Vector3(-1.01f, 12.58f, transform.position.z);
        }

        if (collision.gameObject.tag == "Mimic" && golpeado == false && mimicScript.teSigue == true && mimicScript.atacando == false && enEspecial2 == false && rodando == false)
        {
            CambiarSpriteVida();
            mimicScript.mimicBody.enabled = false;
            StartCoroutine(ReapareceAreaMimic());

            if (mimicScript.vaAbajo == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(0, 1);
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * -potenciaGolpe2);
                Invoke("ReanudarMovimiento", tiempoGolpeado);

            }
            else if (mimicScript.vaArriba == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(0, 1);
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * potenciaGolpe2);
                Invoke("ReanudarMovimiento", tiempoGolpeado);
            }
            else if (mimicScript.vaDerecha == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(1, 0);
                rb.velocity = new Vector2(rb.velocity.x * potenciaGolpe2, rb.velocity.y);
                Invoke("ReanudarMovimiento", tiempoGolpeado);
            }
            else if (mimicScript.vaIzquierda == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(1, 0);
                rb.velocity = new Vector2(rb.velocity.x * -potenciaGolpe2, rb.velocity.y);
                Invoke("ReanudarMovimiento", tiempoGolpeado);
            }
        }

        if(collision.gameObject.tag == "MimicAtaque" && golpeado == false && mimicScript.teSigue == true && rodando == false)
        {
            CambiarSpriteVida();

            if (mimicScript.vaAbajo == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(0, 1);
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * -potenciaGolpe);
                Invoke("ReanudarMovimiento", tiempoGolpeado);

            }
            else if (mimicScript.vaArriba == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(0, 1);
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * potenciaGolpe);
                Invoke("ReanudarMovimiento", tiempoGolpeado);
            }
            else if (mimicScript.vaDerecha == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(1, 0);
                rb.velocity = new Vector2(rb.velocity.x * potenciaGolpe, rb.velocity.y);
                Invoke("ReanudarMovimiento", tiempoGolpeado);
            }
            else if (mimicScript.vaIzquierda == true)
            {
                golpeado = true;
                rb.velocity = new Vector2(1, 0);
                rb.velocity = new Vector2(rb.velocity.x * -potenciaGolpe, rb.velocity.y);
                Invoke("ReanudarMovimiento", tiempoGolpeado);
            }
        }

        if (collision.gameObject.tag == "Lanzallamas")
        {
            piesPlayer.enabled = false;
        }

        if (collision.gameObject.tag == "Lanzallamas" && rodando == false && atacando == false)
        {
            enLanzallamas = true;
            CambiarSpriteVida2();
            Invoke("DanoLanzallamas", 0.5f);
            Invoke("DanoLanzallamas", 1.0f);
            Invoke("DanoLanzallamas", 1.5f);
        }

        if (collision.gameObject.tag == "Lanzallamas" && rodando == true && atacando == false)
        {
            enLanzallamas = true;
            CambiarSpriteVida();
            Invoke("DanoLanzallamas2", 0.5f);
            Invoke("DanoLanzallamas2", 1.0f);
            Invoke("DanoLanzallamas2", 1.5f);
        }

        if (collision.gameObject.tag == "Shadow")
        {
            piesPlayer.enabled = false;
        }

        if (collision.gameObject.tag == "Shadow" && rodando == false && atacando == false && ascuaI.enabled == false)
        {
            enShadow = true;
            CambiarSpriteVida2();
            Invoke("DanoShadow", 0.5f);
            Invoke("DanoShadow", 1.0f);
            Invoke("DanoShadow", 1.5f);
        }

        if (collision.gameObject.tag == "AreaL1" && atacando == false || collision.gameObject.tag == "AreaL2" && atacando == false || collision.gameObject.tag == "AreaL3" && atacando == false || collision.gameObject.tag == "AreaLuzS" && atacando == false)
        {
            shadowScript.teSigue2 = false;
        }

        if (collision.gameObject.tag == "Ascua")
        {
            ascuaI.enabled = true;
            ascuaPlayer.enabled = true;
            collision.transform.parent.gameObject.SetActive(false);

        }

        if (collision.gameObject.tag == "Shadow" && ascuaI.enabled == true)
        {
            shadowScript.ascuaUp = true;
            shadowScript.shadowDestruida = true;
            shadowScript2.shadowDestruida = true;
        }

        if (collision.gameObject.tag == "Shadow2" && ascuaI.enabled == true)
        {
            shadowScript2.ascuaUp = true;
            shadowScript2.shadow2Destruida = true;
            shadowScript.shadow2Destruida = true;
        }

        if (collision.gameObject.tag == "Final" && atacando == false)
        {
            SceneManager.LoadScene("TheEnd");
        }

        if (collision.gameObject.tag == "EscaleraInfinita")
        {
            playerTransform.position = new Vector3(40.983f, 208.15f, playerTransform.position.z);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "MuroFrente" || collision.gameObject.tag == "MuroIzquierda" || collision.gameObject.tag == "MuroTrasero" || collision.gameObject.tag == "MuroDerecha")
        {
            rb.velocity = Vector2.zero;
        }
    }

    private void ReanudarMovimiento()
    {
        golpeado = false;
        rb.velocity = Vector2.zero;
    }

    IEnumerator AbrirCofre()
    {
        mimicScript.mimicAnimator.SetBool("IsSpawning", true);
        mimicScript.mimicAnimator.SetBool("IsHitted", false);
        CambiarSpriteVida2();

        yield return new WaitForSeconds(esperaDaño);
        
        CambiarSpriteVida2();

        yield return new WaitForSeconds(esperaSpawn-esperaDaño);

        mimicScript.teSigue = true;
        abriendo = false;
    }

    IEnumerator AbrirCofreReal()
    {
        chestAnimator.SetBool("CofreAbriendose", true);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipCofreReal;
        playerAudioSource.Play();

        yield return new WaitForSeconds(esperaCofre);

        chestAnimator.SetBool("CofreAbriendose", false);
        chestAnimator.SetBool("CofreAbierto", true);
        puedeCofre = false;
        abriendoCofre = false;

        muñecaV.enabled = true;
    }

    IEnumerator AbrirPuerta()
    {
        puertaAnimator.SetBool("AbriendoPuerta", true);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipPuerta;
        playerAudioSource.Play();

        yield return new WaitForSeconds(esperaPuerta);

        puertaAnimator.SetBool("AbriendoPuerta", false);
        puertaAnimator.SetBool("PuertaAbierta", true);

        colliderPuerta.enabled = false;
        puedePuerta = false;

        playerAudioSource.Stop();
    }

    IEnumerator AbrirPuerta2()
    {
        puerta2Animator.SetBool("AbriendoPuerta", true);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipPuerta;
        playerAudioSource.Play();

        yield return new WaitForSeconds(esperaPuerta);

        puerta2Animator.SetBool("AbriendoPuerta", false);
        puerta2Animator.SetBool("PuertaAbierta", true);

        colliderPuerta2.enabled = false;
        puedePuerta2 = false;

        playerAudioSource.Stop();
    }

    IEnumerator AbrirPuerta3()
    {
        puerta3Animator.SetBool("AbriendoPuerta", true);

        playerAudioSource.Stop();
        playerAudioSource.clip = clipPuerta;
        playerAudioSource.Play();

        yield return new WaitForSeconds(esperaPuerta);

        puerta3Animator.SetBool("AbriendoPuerta", false);
        puerta3Animator.SetBool("PuertaAbierta", true);

        colliderPuerta3.enabled = false;
        puedePuerta3 = false;

        playerAudioSource.Stop();
    }

    IEnumerator ReapareceAreaMimic()
    {
        yield return new WaitForSeconds(vuelveAreaMimic);

        mimicScript.mimicBody.enabled = true;
    }

    IEnumerator TiempoMuerte()
    {
        playerDying = true;
        rb.velocity = Vector2.zero;

        playerAudioSource.Stop();

        playerAnimator.SetBool("IsRolling", false);
        playerAnimator.SetBool("IsWalking", false);
        playerAnimator.SetBool("Idle", false);
        playerAnimator.SetBool("IsAttacking", false);
        playerAnimator.SetBool("Especial1On", false);
        playerAnimator.SetBool("Especial2On", false);
        playerAnimator.SetBool("IsDying", true);

        yield return new WaitForSeconds(deadTime);

        SceneManager.LoadScene("YouDead");
    }

}
