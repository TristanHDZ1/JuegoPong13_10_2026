using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Configuracion : MonoBehaviour
{
    [Header("Subrayados de Modo de Juego")]
    public GameObject op1; // Arrastra aquí "SenalaOp1"
    public GameObject op2; // Arrastra aquí "SenalaOp2"

    [Header("Elementos de Dificultad")]
    public GameObject txtDificultad; // Arrastra el texto "PRESIONA: F-> FACIL..." (TxtDificultad)
    public GameObject sdFacil;       // Arrastra aquí "SDFacil"
    public GameObject sdMedia;       // Arrastra aquí "SDMedia"
    public GameObject sdDificil;     // Arrastra aquí "SDDificil"

    [Header("Subrayados de Lado")]
    public GameObject sLadoIzquierdo; // Arrastra aquí "SLadoIzquierdo"
    public GameObject sLadoDerecho;   // Arrastra aquí "SLadoDerecho"

    // Variables estáticas para leerlas desde la escena "Main"
    public static int tipoJuego = 1;  // 1: VS Computadora, 2: VS Jugador
    public static int dificultad = 2; // 1: Fácil, 2: Media, 3: Difícil (Por defecto Media)
    public static int lado = 1;       // 1: Izquierdo, 2: Derecho

    void Awake()
    {
        // Valores por defecto al cargar la escena
        tipoJuego = 1;
        dificultad = 2; 
        lado = 1;

        // Inicializamos la interfaz
        ActualizarModoJuego();
        ActualizarLado();
    }

    void Update()
    {
        // --- SELECCIÓN DE MODO DE JUEGO ---
        if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
        {
            tipoJuego = 1;
            ActualizarModoJuego();
        }
        if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
        {
            tipoJuego = 2;
            ActualizarModoJuego();
        }

        // --- SELECCIÓN DE DIFICULTAD (Solo activa si tipoJuego == 1) ---
        if (tipoJuego == 1)
        {
            if (Keyboard.current[Key.F].wasPressedThisFrame)
            {
                dificultad = 1;
                ActualizarDificultad();
            }
            if (Keyboard.current[Key.M].wasPressedThisFrame)
            {
                dificultad = 2;
                ActualizarDificultad();
            }
            if (Keyboard.current[Key.D].wasPressedThisFrame)
            {
                dificultad = 3;
                ActualizarDificultad();
            }
        }

        // --- SELECCIÓN DE LADO ---
        if (Keyboard.current[Key.L].wasPressedThisFrame)
        {
            lado = 1;
            ActualizarLado();
        }
        if (Keyboard.current[Key.R].wasPressedThisFrame)
        {
            lado = 2;
            ActualizarLado();
        }

        // --- INICIAR JUEGO ---
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            SceneManager.LoadScene("Main");
        }
    }

    // Funciones para actualizar visualmente la interfaz de manera limpia
    private void ActualizarModoJuego()
    {
        op1.SetActive(tipoJuego == 1);
        op2.SetActive(tipoJuego == 2);

        // Oculta o muestra el texto principal de dificultad basándose en si es PVE o PVP
        if(txtDificultad != null) 
            txtDificultad.SetActive(tipoJuego == 1);

        // Oculta o actualiza los subrayados de dificultad
        if (tipoJuego == 2)
        {
            sdFacil.SetActive(false);
            sdMedia.SetActive(false);
            sdDificil.SetActive(false);
        }
        else
        {
            ActualizarDificultad();
        }
    }

    private void ActualizarDificultad()
    {
        sdFacil.SetActive(dificultad == 1);
        sdMedia.SetActive(dificultad == 2);
        sdDificil.SetActive(dificultad == 3);
    }

    private void ActualizarLado()
    {
        sLadoIzquierdo.SetActive(lado == 1);
        sLadoDerecho.SetActive(lado == 2);
    }
}