using UnityEngine;
using UnityEngine.InputSystem;

public class Jugadores : MonoBehaviour
{
    public bool esJugadorDerecho;
    private Rigidbody2D rb2d;
    
    public Key teclaArriba, teclaAbajo;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
       // --- Lógica de Control ---
       if(Configuracion.tipoJuego == 1) 
       {
            
            if(esJugadorDerecho && Configuracion.lado == 1) return;
            
            if(!esJugadorDerecho && Configuracion.lado == 2) return;
       }

       // --- Movimiento manual del jugador ---
       float velActual = Mathf.Lerp(Juego.velJugador, Juego.velJugador * 2f, Pelota.numToques / 20f);
       if(Keyboard.current[teclaArriba].isPressed){
            rb2d.velocity = Vector2.up * velActual;
       }
       else if(Keyboard.current[teclaAbajo].isPressed){
            rb2d.velocity = Vector2.down * velActual;
       }
       else{
            rb2d.velocity = Vector2.zero;
       }
    }
}