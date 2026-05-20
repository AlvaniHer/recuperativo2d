using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int puntos = 0;
    public TextMeshProUGUI textoPuntos;
    public TextMeshProUGUI textoVidas;    
    public int vidas = 2;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SumarPuntos(int cantidad)
    {
        puntos += cantidad;
        Debug.Log("Monedas: " + puntos);  //verificar que salga esto
        ActualizarTexto();
    }

    public void ActualizarTexto()
    {
        GameObject obj = GameObject.Find("textoconteo");

        if (obj != null)
        {
            textoPuntos = obj.GetComponent<TextMeshProUGUI>();
            if (textoPuntos != null)
            {
                textoPuntos.text = "Monedas: " + puntos.ToString();
            }
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto 'textoconteo'.");
        }
    }
    public void ActualizarVidasUI(int v)
    {
        GameObject obj = GameObject.Find("textovidas");

        if (obj != null)
        {
            textoVidas = obj.GetComponent<TextMeshProUGUI>();
            if (textoVidas != null)
            {
                textoVidas.text = "Vidas: " + v.ToString();
            }
        }
        else
        {
            Debug.LogWarning("Esperando a que aparezca 'textovidas' en la nueva escena...");
        }

    }

}

