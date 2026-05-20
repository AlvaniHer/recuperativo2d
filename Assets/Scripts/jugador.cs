using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class jugador : MonoBehaviour
{
    private float velocidad = 4f; 
    private Rigidbody2D rb;
    private Vector2 mov;
    private float movementX;
    private float movementY;
    public float fuerzaSalto = 4f; 
    public LayerMask sueloLayer;
    public Transform comprobadorSuelo; 
    public float radioComprobador = 0.1f;
    public bool estaensuelo;



    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (GameManager.instance != null)
        {
            //se reinician las frutas del Manager a 0 al cargar la escena
            //GameManager.instance.puntos = 0;

            //se actualizan los textos
           // GameManager.instance.ActualizarTexto(); // Mostrará "frutas: 0"
            GameManager.instance.ActualizarVidasUI(GameManager.instance.vidas); 
        }
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnMove(InputValue movimientos)
    {
        mov = movimientos.Get<Vector2>();

    }
    private void FixedUpdate()
    {
        Vector2 movimiento = new Vector2(mov.x, 0f);

        rb.linearVelocity = new Vector2(movimiento.x * velocidad, rb.linearVelocity.y);

        estaensuelo = Physics2D.OverlapCircle(comprobadorSuelo.position, radioComprobador, sueloLayer);


    }
    private void OnJump(InputValue movimientos)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "coins")
        {
            GameManager.instance.SumarPuntos(1);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.tag == "enemigo")
        {
            RestarVida();
        }
        if (collision.gameObject.tag == "Finish")
        {
            Victoria();
        }
        if (collision.CompareTag("SueloMuerte"))
        {
            RestarVida();
        }

    }
    void RestarVida()
    {
        GameManager.instance.vidas--; 
        int vidasActuales = GameManager.instance.vidas;
        GameManager.instance.ActualizarVidasUI(vidasActuales);
        if (vidasActuales <= 0)
        {
            SceneManager.LoadScene("derrota");
            GameManager.instance.puntos = 0;
            GameManager.instance.vidas=2;
            vidasActuales = GameManager.instance.vidas;
            GameManager.instance.ActualizarVidasUI(vidasActuales);
        }
        else
        {
            ReiniciarNivel();
        }
    }
    void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void Victoria()
    {
        SceneManager.LoadScene("victoria");
    }


}


