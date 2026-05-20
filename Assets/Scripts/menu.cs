using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("nivel1"); 
    }

    public void victoria()
    {
        SceneManager.LoadScene("victoria");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
    

}

