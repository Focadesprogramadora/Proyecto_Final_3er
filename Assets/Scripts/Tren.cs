using UnityEngine;

public class Tren : MonoBehaviour
{
    [Header("Movimiento del Tren")]
    [SerializeField] private float velocidad = 7f;
    [SerializeField] private int direccion = 1; // 1 = derecha, -1 = izquierda

    [Header("Destrucción al salir")]
    [SerializeField] private float limiteX = 15f;

    private bool GolpearJaguar = false;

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
        if (GolpearJaguar) return;

        if (otro.CompareTag("Player"))
        {
            GolpearJaguar = true;
            Debug.Log("¡El tren hizo instakill al jaguar!");

            GameManager.Instancia?.MuerteInstantanea();
        }
    }
}