using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("nivel1"); 
    }

    public void Victoria()
    {
        SceneManager.LoadScene("victoria");
    }
    public void derrota()
    {
        SceneManager.LoadScene("derrota");
    }
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
    

}

