using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }  // guarda referencia globas para que pueda ser llamado en otro script

    [Header("Audio Source")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SFXSource;

    [Header("Audio")]
    public AudioClip fondoInicio;
    public AudioClip fondoGanastePantalla;
    public AudioClip fondoEscenarios;
    public AudioClip carroCrash;
    public AudioClip trenesSonido;

    //Revisa si ya existe otro AudioManager actvo y si no es este mimosmo. S
    // se destruye el duplicado -- Si ya existe una instancia y no es la misma, destruye esta cosa
    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource != null)
        {
            musicSource.loop = true;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void Start()
    {
        ReproducirMusicaDeEscena(SceneManager.GetActiveScene().name);
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ReproducirMusicaDeEscena(escena.name);
    }

    public void ReproducirMusicaDeEscena(string nombreEscena)
    {
        if (musicSource == null) return;

        AudioClip clipDeseado = null;

        if (nombreEscena == "Pantalla_Inicio")
        {
            clipDeseado = fondoInicio;
        }
        else if (nombreEscena == "Escenario1" || nombreEscena == "Escenario2")
        {
            clipDeseado = fondoEscenarios;
        }
        else if (nombreEscena == "Ganaste_Pantalla")
        {
            clipDeseado = fondoGanastePantalla;
        }

        if (clipDeseado != null && musicSource.clip != clipDeseado)
        {
            musicSource.clip = clipDeseado;
            musicSource.Play();
        }
        else if (clipDeseado != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (SFXSource != null && clip != null)
        {
            SFXSource.PlayOneShot(clip);
        }
    }
}