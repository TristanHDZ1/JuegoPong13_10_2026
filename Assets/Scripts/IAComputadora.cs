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
                
                float velocidadIA = 65.0f; // Media
                if(Configuracion.dificultad == 1) velocidadIA = 35.0f; // Fácil
                else if(Configuracion.dificultad == 3) velocidadIA = 95.0f; // Difícil

                float deltaY = velocidadIA * Time.deltaTime + (float)Pelota.numToques / 200.0f;
                float pelotaY = miPelota.transform.position.y;

                if(pelotaY > rb2d.position.y)
                    rb2d.MovePosition(rb2d.position + Vector2.up * deltaY);
                else if(pelotaY < rb2d.position.y)
                    rb2d.MovePosition(rb2d.position + Vector2.down * deltaY);
            }
        }
    }
}