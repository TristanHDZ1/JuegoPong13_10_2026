using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Juego : MonoBehaviour
{
    public AudioSource audio;
    public AudioClip sndSilbato,sndGameOver;
    public Text txtGameOver;
    
    private GameObject txtMarcador1;
    private GameObject pelota;

    public static float velBola = 5.0f, velBolMax = 20.0f, velJugador = 8.0f; 
    private int signoX, signoY, velocidad = 4 ;
    
    void Start()
    {
        Application.targetFrameRate = 60;
        txtGameOver.gameObject.SetActive(false);
        audio = GetComponent<AudioSource>();
        pelota = GameObject.Find("pelota");
        txtMarcador1 = GameObject.Find("txtMarcador");
        txtMarcador1.GetComponent<Text>().text = "0 - 0";

        // --- Ajustar velocidad de la pelota y jugadores según dificultad ---
        if (Configuracion.dificultad == 1) {
            velBola = 4.0f; velocidad = 3; velJugador = 7.0f;
        } else if (Configuracion.dificultad == 2) {
            velBola = 6.0f; velocidad = 5; velJugador = 9.0f;
        } else if (Configuracion.dificultad == 3) {
            velBola = 9.0f; velocidad = 8; velJugador = 12.0f;
        }
        velBolMax = 20.0f;
    
        if(Random.Range(0f, 1f) > 0.5f){
            signoX = 1;
        }else{
            signoX = -1;
        }

        StartCoroutine(AlbitroPitaInicio());
    }

    void Update()
    {
        if(Keyboard.current[Key.Escape].wasPressedThisFrame){
            SceneManager.LoadScene("Inicio");
        }
        if(Pelota.golesJugadorIzq == 3 || Pelota.golesJugadorDer == 3){
           if(Keyboard.current.anyKey.wasPressedThisFrame){
                Pelota.golesJugadorIzq = 0;
                Pelota.golesJugadorDer = 0;
                SceneManager.LoadScene("Inicio");
           }
        }
    }

    public void EscribeMarcador(){
        txtMarcador1.GetComponent<Text>().text = Pelota.golesJugadorIzq.ToString() + " - " + Pelota.golesJugadorDer.ToString();
        if(Pelota.golesJugadorIzq == 3 || Pelota.golesJugadorDer == 3){
            txtGameOver.gameObject.SetActive(true);
            audio.clip = sndGameOver;
            audio.Play();
        }else {
            StartCoroutine(AlbitroPitaInicio());
        }
    }

    IEnumerator AlbitroPitaInicio(){
        yield return new WaitForSeconds(1.0f);
        LanzarPelota();
    }

    public void LanzarPelota(){
        audio.clip = sndSilbato;
        audio.Play();
        pelota.transform.position = gameObject.transform.position = new Vector3(0,0,0);
        
        signoY = Random.Range(0f, 1f) > 0.5f ? 1 : -1;
        
        pelota.GetComponent<Rigidbody2D>().velocity = new Vector2(signoX * velocidad, signoY * velocidad);
    }
}