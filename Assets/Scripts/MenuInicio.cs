using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{
    [Header("Nombre de la escena del Nivel 1")]
    [SerializeField] private string nombreEscenaNivel1 = "Escenario1";

    public void Jugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaNivel1);
    }
}