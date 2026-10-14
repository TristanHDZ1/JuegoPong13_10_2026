using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Pelota : MonoBehaviour
{
    Juego miJuego;
    private AudioSource audio;
    public AudioClip snd1, snd2, sndGol, sndPared;
    public static int numToques = 0, golesJugadorIzq = 0, golesJugadorDer = 0;


    void Start()
    {
        audio = GetComponent<AudioSource>();
        miJuego = GameObject.Find("juego").gameObject.GetComponent<Juego>(); 
    }

    
    private void OnTriggerEnter2D(Collider2D colision)
    {
        float compX = 0 , compY = 0;

        if(colision.CompareTag("gol")){
            audio.clip = sndGol;
            audio.Play();
            numToques = 0;
            GameObject nombrePorteria = colision.gameObject;
            if(nombrePorteria.name == "porteriaIzq"){
                golesJugadorDer++;
            }else if(nombrePorteria.name == "porteriaDer"){
                golesJugadorIzq++;
            }
            miJuego.EscribeMarcador();

        }
        
        if(colision.CompareTag("jugadorIzq")){
            audio.clip = snd1;
            audio.Play();
            numToques++;
            float alturaColisionIzq = GameObject.Find("jugadorIzq").gameObject.transform.position.y - transform.position.y;
            compX = Mathf.Cos(alturaColisionIzq);
            compY = Mathf.Sin(alturaColisionIzq);

            float bonoToques = Mathf.Lerp(0f, Juego.velBolMax - Juego.velBola, numToques / 20f);
            if(alturaColisionIzq >= 0){
                GetComponent<Rigidbody2D>().velocity = new Vector2(compX * (Juego.velBola + bonoToques), compY * -(Juego.velBola + bonoToques) * 0.5f);
            }else{
                GetComponent<Rigidbody2D>().velocity = new Vector2(compX * (Juego.velBola + bonoToques), compY * -(Juego.velBola + bonoToques) * 0.5f);
            }
            
        }
        
        if(colision.CompareTag("jugadorDer")){
            audio.clip = snd1;
            audio.Play();
            numToques++;
            float alturaColisionDer = GameObject.Find("jugadorDer").gameObject.transform.position.y - transform.position.y;
            compX = Mathf.Cos(alturaColisionDer);
            compY = Mathf.Sin(alturaColisionDer);

            float bonoToquesDer = Mathf.Lerp(0f, Juego.velBolMax - Juego.velBola, numToques / 20f);
            if(alturaColisionDer >= 0){
                GetComponent<Rigidbody2D>().velocity = new Vector2(compX * -(Juego.velBola + bonoToquesDer), compY * -(Juego.velBola + bonoToquesDer) * 0.5f); 
            }else{
                GetComponent<Rigidbody2D>().velocity = new Vector2(compX * -(Juego.velBola + bonoToquesDer), compY * -(Juego.velBola + bonoToquesDer) * 0.5f);
            }
        
        }
        
        
        if(colision.CompareTag("pared")){
            audio.clip = sndPared;
            audio.Play();
        }
    }
}