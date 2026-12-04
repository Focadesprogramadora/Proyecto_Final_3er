using UnityEngine;

public class SpawnerCarro : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private GameObject CarroPrefab;
    [SerializeField] private Transform PuntoAparicion;
    [SerializeField] private float TiempoEntreCarros = 2.5f;

    private float temporizador;

    void Start()
    {
        temporizador = TiempoEntreCarros;
    }

    void Update()
    {
        if (CarroPrefab == null || PuntoAparicion == null) return;

        temporizador += Time.deltaTime;

        if (temporizador >= TiempoEntreCarros)
        {
            GenerarCarro();
            temporizador = 0f;
        }
    }

    void GenerarCarro()
    {
        Instantiate(CarroPrefab, PuntoAparicion.position, Quaternion.identity);
    }
}