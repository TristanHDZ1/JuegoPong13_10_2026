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
       if(Keyboard.current[teclaArriba].isPressed && Pelota.numToques < 20){
            rb2d.MovePosition(rb2d.position + Vector2.up * Time.deltaTime * Juego.velJugador + new Vector2(0,(float)Pelota.numToques/ 100.0f));
       }
       else if(Keyboard.current[teclaAbajo].isPressed){
            rb2d.MovePosition(rb2d.position + Vector2.down * Time.deltaTime * Juego.velJugador - new Vector2(0,(float)Pelota.numToques/ 100.0f));
       }
    }
}