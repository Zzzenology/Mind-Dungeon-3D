using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton care persista intre scene (Menu → Joc).
/// Controleaza volumul muzicii de fundal si al SFX-urilor.
/// </summary>
public class ManagerAudio : MonoBehaviour
{
    public static ManagerAudio Instance { get; private set; }

    [Header("Sursa Audio Muzica de Fundal")]
    public AudioSource sursaMuzica;

    [Header("Clip Muzica de Fundal (optional)")]
    public AudioClip clipMuzica;

    private float volumeMusica = 1f;
    private float volumeSFX = 1f;

    public float VolumeMusica => volumeMusica;
    public float VolumeSFX => volumeSFX;

    void Awake()
    {
        // Singleton: daca exista deja unul, distruge duplicatul
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // supravietuieste la incarcarea scenei de joc

        // Citim volumele salvate anterior
        volumeMusica = PlayerPrefs.GetFloat("VolumeMusica", 1f);
        volumeSFX    = PlayerPrefs.GetFloat("VolumeSFX",    1f);

        // Pornim muzica de fundal
        if (sursaMuzica != null)
        {
            sursaMuzica.loop   = true;
            sursaMuzica.volume = volumeMusica;

            // Daca avem clip setat in script, il punem pe AudioSource
            if (clipMuzica != null)
                sursaMuzica.clip = clipMuzica;

            // Pornim daca exista un clip (ori din script, ori pus direct pe AudioSource)
            if (sursaMuzica.clip != null && !sursaMuzica.isPlaying)
                sursaMuzica.Play();
        }

        // Ne abonam la evenimentul de schimbare scena
        SceneManager.sceneLoaded += OnScenaIncarcata;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnScenaIncarcata;
    }

    // Opreste muzica de meniu cand se intra in scena de joc (index 1+)
    private void OnScenaIncarcata(Scene scena, LoadSceneMode mod)
    {
        if (scena.buildIndex != 0)
        {
            // Suntem in scena de joc — oprim muzica de meniu
            if (sursaMuzica != null) sursaMuzica.Stop();
        }
        else
        {
            // Ne-am intors in meniu — repunem muzica
            if (sursaMuzica != null && sursaMuzica.clip != null && !sursaMuzica.isPlaying)
            {
                sursaMuzica.volume = volumeMusica;
                sursaMuzica.Play();
            }
        }
    }

    // Apelat de Slider-ul de muzica din meniu (OnValueChanged)
    public void SetVolumeMusica(float val)
    {
        volumeMusica = val;
        if (sursaMuzica != null) sursaMuzica.volume = val;
        PlayerPrefs.SetFloat("VolumeMusica", val);
    }

    // Apelat de Slider-ul de SFX din meniu (OnValueChanged)
    public void SetVolumeSFX(float val)
    {
        volumeSFX = val;
        PlayerPrefs.SetFloat("VolumeSFX", val);
    }
}
