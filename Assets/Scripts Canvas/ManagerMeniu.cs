using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ManagerMeniu : MonoBehaviour
{
    [Header("Paneluri Meniu")]
    public GameObject panelMeniuPrincipal;
    public GameObject panelOptiuni;
    public GameObject panelPoveste;
    public GameObject panelFinal;

    [Header("Slidere Volum")]
    public Slider sliderMuzica;
    public Slider sliderSFX;

    [Header("Sunet Butoane")]
    public AudioSource sursaAudio;
    public AudioClip sunetButon;

    [Header("Indexul scenei de joc in Build Settings")]
    public int indexScenaJoc = 1;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        if (PlayerPrefs.GetInt("JocTerminat", 0) == 1)
        {
            PlayerPrefs.SetInt("JocTerminat", 0);
            PlayerPrefs.Save();
            AfiseazaDoar(panelFinal);
        }
        else AfiseazaDoar(panelMeniuPrincipal);

        if (ManagerAudio.Instance != null)
        {
            if (sliderMuzica != null) sliderMuzica.value = ManagerAudio.Instance.VolumeMusica;
            if (sliderSFX    != null) sliderSFX.value    = ManagerAudio.Instance.VolumeSFX;
        }
    }

    public void OnPlayApasat()       { AfiseazaDoar(panelPoveste); }
    public void OnOptiuniApasat()    { AfiseazaDoar(panelOptiuni); }
    public void OnInapoiDinPoveste() { AfiseazaDoar(panelMeniuPrincipal); }
    public void OnInapoiDinOptiuni() { AfiseazaDoar(panelMeniuPrincipal); }
    public void OnInapoiLaMeniu()    { AfiseazaDoar(panelMeniuPrincipal); }

    public void OnIncarcaJocul() { SceneManager.LoadScene(indexScenaJoc); }

    public void OnIesireApasat()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnMuzicaSchimbata(float val) { if (ManagerAudio.Instance != null) ManagerAudio.Instance.SetVolumeMusica(val); }
    public void OnSFXSchimbat(float val)     { if (ManagerAudio.Instance != null) ManagerAudio.Instance.SetVolumeSFX(val); }

    public void JoacaSunetButon()
    {
        if (sunetButon != null && sursaAudio != null)
            sursaAudio.PlayOneShot(sunetButon, ManagerAudio.Instance != null ? ManagerAudio.Instance.VolumeSFX : 1f);
    }

    private void AfiseazaDoar(GameObject panelActiv)
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(panelMeniuPrincipal == panelActiv);
        if (panelOptiuni        != null) panelOptiuni.SetActive(panelOptiuni               == panelActiv);
        if (panelPoveste        != null) panelPoveste.SetActive(panelPoveste               == panelActiv);
        if (panelFinal          != null) panelFinal.SetActive(panelFinal                   == panelActiv);
    }
}
