using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Configuracion : MonoBehaviour
{
    [Header("Subrayados de Modo de Juego")]
    public GameObject op1; 
    public GameObject op2; 

    [Header("Elementos de Dificultad")]
    public GameObject txtDificultad; 
    public GameObject sdFacil;       
    public GameObject sdMedia;       
    public GameObject sdDificil;     

    [Header("Subrayados de Lado")]
    public GameObject sLadoIzquierdo; 
    public GameObject sLadoDerecho;   

   
    public static int tipoJuego = 1;  // 1: VS Computadora, 2: VS Jugador
    public static int dificultad = 2; // 1: Fácil, 2: Media, 3: Difícil (Por defecto Media)
    public static int lado = 1;       // 1: Izquierdo, 2: Derecho

    void Awake()
    {
        
        tipoJuego = 1;
        dificultad = 2; 
        lado = 1;

        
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

       
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            SceneManager.LoadScene("Main");
        }
    }

    
    private void ActualizarModoJuego()
    {
        op1.SetActive(tipoJuego == 1);
        op2.SetActive(tipoJuego == 2);

       
        if(txtDificultad != null) 
            txtDificultad.SetActive(tipoJuego == 1);

        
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