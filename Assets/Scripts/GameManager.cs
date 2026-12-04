using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Vidas del Jaguar")]
    [SerializeField] private int vidasMaximas = 3;
    public int VidasActuales { get; private set; }

    [Header("Interfaz (UI)")]
    [SerializeField] private TMP_Text textoVidas;



    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        VidasActuales = vidasMaximas;
        ActualizarUI();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        // Si no está asignado, intenta buscar un objeto llamado "TextoVidas" en la nueva escena
        if (textoVidas == null)
        {
            GameObject objTexto = GameObject.Find("TextoVidas");
            if (objTexto != null)
            {
                textoVidas = objTexto.GetComponent<TMP_Text>();
            }
        }

        ActualizarUI();
    }

    // Para los CARROS: resta vida
    public void RecibirDmg(int cantidad)
    {
        if (VidasActuales <= 0) return;

        VidasActuales -= cantidad;
        if (VidasActuales < 0) VidasActuales = 0;

        Debug.Log("¡Carro golpeó al jaguar! Vidas restantes: " + VidasActuales);
        ActualizarUI();

        if (VidasActuales == 0)
        {
            Debug.Log("El jaguar se quedó sin vidas por los carros.");
        }
    }

    // Para los TRENES: muerte instantánea
    public void MuerteInstantanea()
    {
        if (VidasActuales <= 0) return;

        VidasActuales = 0;
        Debug.Log("¡El tren hizo instakill! Vidas restantes: " + VidasActuales);
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + VidasActuales;
        }
    }
}
