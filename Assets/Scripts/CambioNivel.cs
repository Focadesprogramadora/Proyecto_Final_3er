using UnityEngine;

public class CambioNivel : MonoBehaviour


{
    [Header("Nombre de la siguiente escena")]
    [SerializeField] private string nombreSiguienteEscena = "Escenario2";

    private bool yaCambioEscena = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (yaCambioEscena) return;

        if (other.CompareTag("Player"))
        {
            yaCambioEscena = true;

            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.CargarEscena(nombreSiguienteEscena);
            }
        }
    }
}