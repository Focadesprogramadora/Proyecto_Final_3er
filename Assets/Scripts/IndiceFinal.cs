using UnityEngine;
using UnityEngine.SceneManagement;

public class PantallaGanaste : MonoBehaviour
{
    [Header("Imágenes en orden (1, 2, 3, 4)")]
    [SerializeField] private GameObject[] imagenes;

    [Header("Botones")]
    [SerializeField] private GameObject botonSiguiente;
    [SerializeField] private GameObject botonVolverInicio;

    [Header("Nombre de la escena de inicio")]
    [SerializeField] private string nombreEscenaInicio = "Pantalla_Inicio";

    private int indiceActual = 0;

    void OnEnable()
    {
        indiceActual = 0;
        ActualizarSecuencia();
    }

    public void SiguienteImagen()
    {
        if (indiceActual < imagenes.Length - 1)
        {
            indiceActual++;
            ActualizarSecuencia();
        }
    }

    public void VolverAlInicio()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaInicio);
    }

    private void ActualizarSecuencia()
    {
        for (int i = 0; i < imagenes.Length; i++)
        {
            if (imagenes[i] != null)
            {
                imagenes[i].SetActive(i == indiceActual);
            }
        }

        bool esUltimaImagen = (indiceActual >= imagenes.Length - 1);

        if (botonSiguiente != null)
        {
            botonSiguiente.SetActive(!esUltimaImagen);
        }

        if (botonVolverInicio != null)
        {
            botonVolverInicio.SetActive(esUltimaImagen);
        }
    }
}