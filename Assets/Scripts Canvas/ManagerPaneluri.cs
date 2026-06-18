using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ManagerPaneluri : MonoBehaviour
{
    [Header("Toate Panelurile din Joc")]
    public GameObject panelMeniuPrincipal;
    public GameObject panelDificultate;
    public GameObject panelIntrebare;
    public GameObject panelCastig;
    public GameObject panelPierdere;

    [Header("Panel Pauza")]
    public GameObject panelPauza;
    public Slider sliderMuzicaPauza;
    public Slider sliderSFXPauza;

    [Header("UI-ul pe tot parcursul jocului")]
    public GameObject containerViata;

    [Header("Obiecte din Lume")]
    public GameObject patIesire;

    [Header("Player")]
    public MiscarePlayer miscarePlayer;

    private bool esteInPauza = false;
    private bool luptaActiva = true;
    private bool eraDificultateActiv = false;
    private bool eraIntrebareActiva  = false;

    void Start()
    {
        if (panelCastig  != null) panelCastig.SetActive(false);
        if (panelPierdere != null) panelPierdere.SetActive(false);
        if (panelPauza   != null) panelPauza.SetActive(false);
        if (patIesire    != null) patIesire.SetActive(false);
        IncepeExplorarea();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && luptaActiva) TogglePauza();
    }

    public void TogglePauza() { if (esteInPauza) OnResume(); else OnPauza(); }

    public void OnPauza()
    {
        esteInPauza = true;
        eraDificultateActiv = panelDificultate != null && panelDificultate.activeSelf;
        eraIntrebareActiva  = panelIntrebare   != null && panelIntrebare.activeSelf;
        if (panelDificultate != null) panelDificultate.SetActive(false);
        if (panelIntrebare   != null) panelIntrebare.SetActive(false);
        if (panelPauza       != null) panelPauza.SetActive(true);
        if (ManagerAudio.Instance != null)
        {
            if (sliderMuzicaPauza != null) sliderMuzicaPauza.value = ManagerAudio.Instance.VolumeMusica;
            if (sliderSFXPauza    != null) sliderSFXPauza.value    = ManagerAudio.Instance.VolumeSFX;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (miscarePlayer != null) miscarePlayer.pozitieBlockata = true;
    }

    public void OnResume()
    {
        esteInPauza = false;
        if (panelPauza       != null) panelPauza.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(eraDificultateActiv);
        if (panelIntrebare   != null) panelIntrebare.SetActive(eraIntrebareActiva);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (miscarePlayer != null) miscarePlayer.pozitieBlockata = eraDificultateActiv || eraIntrebareActiva;
    }

    public void OnMuzicaSchimbataPauza(float val) { if (ManagerAudio.Instance != null) ManagerAudio.Instance.SetVolumeMusica(val); }
    public void OnSFXSchimbatPauza(float val)     { if (ManagerAudio.Instance != null) ManagerAudio.Instance.SetVolumeSFX(val); }

    public void IncepeExplorarea()
    {
        luptaActiva = true; esteInPauza = false;
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate    != null) panelDificultate.SetActive(false);
        if (panelIntrebare      != null) panelIntrebare.SetActive(false);
        if (panelCastig         != null) panelCastig.SetActive(false);
        if (panelPierdere       != null) panelPierdere.SetActive(false);
        if (panelPauza          != null) panelPauza.SetActive(false);
        if (containerViata      != null) containerViata.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        if (miscarePlayer != null) miscarePlayer.pozitieBlockata = false;
    }

    public void AfiseazaDificultate()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate    != null) panelDificultate.SetActive(true);
        if (panelIntrebare      != null) panelIntrebare.SetActive(false);
        if (containerViata      != null) containerViata.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        if (miscarePlayer != null) miscarePlayer.pozitieBlockata = true;
    }

    public void AfiseazaIntrebarea()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate    != null) panelDificultate.SetActive(false);
        if (panelIntrebare      != null) panelIntrebare.SetActive(true);
        if (containerViata      != null) containerViata.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    public void AfiseazaCastig()
    {
        luptaActiva = false;
        if (panelCastig      != null) panelCastig.SetActive(true);
        if (panelIntrebare   != null) panelIntrebare.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(false);
        if (containerViata   != null) containerViata.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 0f;
    }

    public void AfiseazaPierdere()
    {
        luptaActiva = false;
        if (panelPierdere  != null) panelPierdere.SetActive(true);
        if (containerViata != null) containerViata.SetActive(false);
        if (panelIntrebare != null) panelIntrebare.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 0f;
    }

    public void AscundePanelIntrebare()
    {
        luptaActiva = false;
        if (panelIntrebare   != null) panelIntrebare.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(false);
    }

    public void OnVictoryOkPressed()
    {
        PlayerPrefs.SetInt("JocTerminat", 1);
        PlayerPrefs.Save();
        OnIesireDinVis();
    }

    public void OnRestartPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnIesireDinVis()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void OnQuitPressed()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
