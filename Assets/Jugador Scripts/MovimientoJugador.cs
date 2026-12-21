using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public int vidaMax;
    public float velocidad;
    public float distCaja;
    public Vector2 tamannoCaja;
    public LayerMask capaSuelo;

    Vector3 movimiento;
    Rigidbody2D cuerpo;
    SpriteRenderer sprite;
    Animator anim;
    Vector2 knockBack;
    int vidaRestante;

    // Start is called before the first frame update
    void Start()
    {
        knockBack = Vector2.zero;
        vidaRestante = vidaMax;
        movimiento = new Vector3();
        cuerpo = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        LeerMovimiento();
        ActualizarAnim();
        LeerAtaque();
    }

    void ActualizarAnim()
    {
        if (movimiento.magnitude != 0)
        {
            anim.SetFloat("MovX", movimiento.x);
            anim.SetFloat("MovY", movimiento.y);
            anim.SetBool("Moviendo", true);
        }
        else
        {
            anim.SetBool("Moviendo", false);
        }
    }

    private void LeerAtaque()
    {
        if (Input.GetMouseButtonDown(0))
        {
            anim.SetTrigger("Atacando");
        }
  
    }

    private void LeerMovimiento()
    {
        if (Input.GetKey(KeyCode.A))
        {
            // Izquierda
            movimiento = Vector3.left;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            // Derecha
            movimiento = Vector3.right;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            //arriba
            movimiento = Vector3.up;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            //abajo
            movimiento = Vector3.down;
        }
        else
        {
            movimiento = new Vector3();
        }
    }

    void FixedUpdate()
    {
        // Movimiento horizontal y vertical
        cuerpo.velocity = new Vector2(movimiento.x * velocidad, movimiento.y * velocidad);

        if (knockBack != Vector2.zero)
        {
            cuerpo.AddForce(knockBack);
            knockBack = Vector2.zero;
        }
    }

    public void RecibeDanno(int cuanto, Vector2 posEnemigo)
    {
        vidaRestante -= cuanto;
        Debug.Log("Ouch!! Vida restante: " + vidaRestante);
        if (vidaRestante <= 0) Destroy(gameObject);
        Vector2 direccionAtaque = ((Vector2)transform.position) - posEnemigo;
        direccionAtaque.Normalize();
        knockBack = direccionAtaque * 250 + 100 * Vector2.up;
    }

    void OnMouseDrag()
    {
        Vector3 mouseWP = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        gameObject.transform.position = new Vector3(mouseWP.x, mouseWP.y, gameObject.transform.position.z);

    }
}
