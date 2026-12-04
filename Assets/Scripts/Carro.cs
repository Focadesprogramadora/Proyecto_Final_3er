using UnityEngine;

public class Carro : MonoBehaviour
{
    [Header("Movimiento del Carro")]
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private int direccion = 1; // 1 = derecha, -1 = izquierda
    [SerializeField] private int dmg = 1;

    [Header("Destrucción al salir")]
    [SerializeField] private float limiteX = 15f;

    private bool PegarJaguar = false;

    void Update()
    {
        float movimientoX = direccion * velocidad * Time.deltaTime;
        transform.Translate(movimientoX, 0f, 0f, Space.World);

        if (direccion > 0 && transform.position.x > limiteX)
        {
            Destroy(gameObject);
        }
        else if (direccion < 0 && transform.position.x < -limiteX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (PegarJaguar) return;

        if (otro.CompareTag("Player"))
        {
            PegarJaguar = true;
            Debug.Log("¡El carro golpeó al jaguar! Daño: " + dmg);

            GameManager.Instancia?.RecibirDmg(dmg);
        }
    }
}