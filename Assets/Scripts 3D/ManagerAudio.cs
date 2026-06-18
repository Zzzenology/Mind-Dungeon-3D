using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerAudio : MonoBehaviour
{
    public static ManagerAudio Instance { get; private set; }

    [Header("Sursa Audio Muzica de Fundal")]
    public AudioSource sursaMuzica;
    public AudioClip clipMuzica;

    private float volumeMusica = 1f;
    private float volumeSFX = 1f;

    public float VolumeMusica => volumeMusica;
    public float VolumeSFX => volumeSFX;

    void Awake()
    {

        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        volumeMusica = PlayerPrefs.GetFloat("VolumeMusica", 1f);
        volumeSFX    = PlayerPrefs.GetFloat("VolumeSFX",    1f);

        if (sursaMuzica != null)
        {
            sursaMuzica.loop   = true;
            sursaMuzica.volume = volumeMusica;
            if (clipMuzica != null) sursaMuzica.clip = clipMuzica;
            if (sursaMuzica.clip != null && !sursaMuzica.isPlaying) sursaMuzica.Play();
        }

        SceneManager.sceneLoaded += OnScenaIncarcata;
    }

    void OnDestroy() { SceneManager.sceneLoaded -= OnScenaIncarcata; }

    private void OnScenaIncarcata(Scene scena, LoadSceneMode mod)
    {
        if (scena.buildIndex != 0) { if (sursaMuzica != null) sursaMuzica.Stop(); }
        else { if (sursaMuzica != null && sursaMuzica.clip != null && !sursaMuzica.isPlaying) { sursaMuzica.volume = volumeMusica; sursaMuzica.Play(); } }
    }

    public void SetVolumeMusica(float val)
    {
        volumeMusica = val;
        if (sursaMuzica != null) sursaMuzica.volume = val;
        PlayerPrefs.SetFloat("VolumeMusica", val);
    }

    public void SetVolumeSFX(float val)
    {
        volumeSFX = val;
        PlayerPrefs.SetFloat("VolumeSFX", val);
    }
}
