using UnityEngine;

public class SpawnerTren : MonoBehaviour
{
    [Header("Configuración de Aparición")]
    [SerializeField] private GameObject TrenPrefab;
    [SerializeField] private Transform puntoAparicion;
    [SerializeField] private float tiempoEntreTrenes = 4f;

    private float temporizador;

    void Start()
    {
        // Empieza listo para generar el primer tren al cumplirse el tiempo
        temporizador = tiempoEntreTrenes;
    }

    void Update()
    {
        if (TrenPrefab == null || puntoAparicion == null) return;

        temporizador += Time.deltaTime;

        if (temporizador >= tiempoEntreTrenes)
        {
            GenerarTren();
            temporizador = 0f;
        }
    }

    void GenerarTren()
    {
        Instantiate(TrenPrefab, puntoAparicion.position, Quaternion.identity);
    }
}