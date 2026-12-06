using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Vidas del Jaguar")]
    [SerializeField] private int vidasMaximas = 3;
    public int VidasActuales { get; private set; }

    [Header("Interfaz (UI)")]
    [SerializeField] private TMP_Text textoVidas;
    [SerializeField] private GameObject pantallaPerdiste;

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
        AsignarReferenciasUI();
        ConectarBotonReintentar();
        if (pantallaPerdiste != null) pantallaPerdiste.SetActive(false);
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
        AsignarReferenciasUI();
        ConectarBotonReintentar();
        if (pantallaPerdiste != null) pantallaPerdiste.SetActive(false);
        ActualizarUI();
    }

    private void AsignarReferenciasUI()
    {
        GameObject objTexto = GameObject.Find("TextoVidas");
        if (objTexto != null)
        {
            textoVidas = objTexto.GetComponent<TMP_Text>();
        }

        GameObject objPerdiste = GameObject.Find("PerdistePantalla");
        if (objPerdiste != null)
        {
            pantallaPerdiste = objPerdiste;
        }
    }

    private void ConectarBotonReintentar()
    {
        if (pantallaPerdiste == null) return;

        Button boton = pantallaPerdiste.GetComponentInChildren<Button>(true);
        if (boton != null)
        {
            boton.onClick.RemoveAllListeners();
            boton.onClick.AddListener(ReintentarNivel);
        }
    }

    public void RecibirDmg(int cantidad)
    {
        if (VidasActuales <= 0) return;

        VidasActuales -= cantidad;
        if (VidasActuales < 0) VidasActuales = 0;

        Debug.Log("¡Carro golpeó al jaguar! Vidas restantes: " + VidasActuales);
        ActualizarUI();

        if (VidasActuales == 0)
        {
            AlQuedarseSinVidas();
        }

        if (AudioManager.Instancia != null)
        {
            AudioManager.Instancia.PlaySFX(AudioManager.Instancia.carroCrash);
        }
    }

    public void MuerteInstantanea()
    {
        if (VidasActuales <= 0) return;

        VidasActuales = 0;
        Debug.Log("¡El tren hizo instakill! Vidas restantes: " + VidasActuales);
        ActualizarUI();
        AlQuedarseSinVidas();


        if (AudioManager.Instancia != null)
        {
            AudioManager.Instancia.PlaySFX(AudioManager.Instancia.trenesSonido);
        }

    }

    private void AlQuedarseSinVidas()
    {
        Debug.Log("El jaguar se quedó sin vidas.");

        GameObject jaguar = GameObject.FindGameObjectWithTag("Player");
        if (jaguar != null)
        {
            jaguar.SetActive(false);
        }

        if (pantallaPerdiste != null)
        {
            pantallaPerdiste.SetActive(true);
        }
    }

    public void ReintentarNivel()
    {
        VidasActuales = vidasMaximas;
        Time.timeScale = 1f;
        ActualizarUI();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ActualizarUI()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + VidasActuales;
        }
    }

    public void CargarEscena(string nombreEscena)
    {
        if (string.IsNullOrEmpty(nombreEscena)) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }
}