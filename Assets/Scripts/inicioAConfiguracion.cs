using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class inicioAConfiguracion : MonoBehaviour
{
    void Update(){
        if(Keyboard.current.spaceKey.wasPressedThisFrame){
            SceneManager.LoadScene("Configuracion");
        }
    }
}
