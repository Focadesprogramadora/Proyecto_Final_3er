using UnityEngine;
using UnityEngine.InputSystem;

public class Jaguar : MonoBehaviour
{
    [Header("Velocidad del Jaguar")]
    public float velocidad = 3f;


    private Animator anim;
    private Rigidbody2D rb;

    private SpriteRenderer sprite;

    private Vector2 direccion;



    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;

        float movX = 0f;
        float movY = 0f;

        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed)
            movY = 1f;
        else if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed)
            movY = -1f;

        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed)
            movX = -1f;
        else if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed)
            movX = 1f;

        direccion = new Vector2(movX, movY).normalized;
        bool Movimiento = direccion.magnitude > 0.01f;

        if (Movimiento)
        {
            GirarJaguar(movX, movY);
        }

        if (anim != null)
        {
            anim.SetBool("Caminando", Movimiento);
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = direccion * velocidad;
        }
    }

    void GirarJaguar(float x, float y)
    {
        float anguloZ = transform.eulerAngles.z;

        if (y > 0) anguloZ = 0f;        // Arriba
        else if (y < 0) anguloZ = 180f; // Abajo
        else if (x > 0) anguloZ = -90f; // Derecha
        else if (x < 0) anguloZ = 90f;  // Izquierda

        transform.rotation = Quaternion.Euler(0f, 0f, anguloZ);
    }
}