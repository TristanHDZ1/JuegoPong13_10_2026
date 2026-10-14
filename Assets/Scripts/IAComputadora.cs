using UnityEngine;

public class IAComputadora : MonoBehaviour
{
    public GameObject miPelota;
    public bool esIA_Derecha; // <-- NUEVO: Identifica qué paleta es
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(Configuracion.tipoJuego == 1)
        {
            
            bool IAActiva = (Configuracion.lado == 1 && esIA_Derecha) || (Configuracion.lado == 2 && !esIA_Derecha);

            if(IAActiva)
            {
                
                float velBaseIA = 6.0f;
                if(Configuracion.dificultad == 1) velBaseIA = 4.0f;
                else if(Configuracion.dificultad == 3) velBaseIA = 9.0f;

                float velocidadIA = Mathf.Lerp(velBaseIA, Juego.velJugador * 1.5f, Pelota.numToques / 20f);
                float pelotaY = miPelota.transform.position.y;

                if(pelotaY > rb2d.position.y)
                    rb2d.velocity = Vector2.up * velocidadIA;
                else if(pelotaY < rb2d.position.y)
                    rb2d.velocity = Vector2.down * velocidadIA;
                else
                    rb2d.velocity = Vector2.zero;
            }
        }
    }
}