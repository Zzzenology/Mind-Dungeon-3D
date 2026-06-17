using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controleaza toate panelurile din scena de Meniu Principal.
/// Atasaza-l pe un GameObject gol numit "ManagerMeniu" in scena MainMenu.
/// </summary>
public class ManagerMeniu : MonoBehaviour
{
    [Header("Paneluri Meniu")]
    public GameObject panelMeniuPrincipal;  // butoane Play / Options / Quit
    public GameObject panelOptiuni;          // slidere volum
    public GameObject panelPoveste;          // descrierea povestii + buton Start

    [Header("Slidere Volum (din Panel Optiuni)")]
    public Slider sliderMuzica;
    public Slider sliderSFX;

    [Header("Sunet Butoane")]
    public AudioSource sursaAudio;
    public AudioClip sunetButon;

    [Header("Indexul scenei de joc in Build Settings")]
    public int indexScenaJoc = 1; // 0 = MainMenu, 1 = SampleScene

    void Start()
    {
        // Stare initiala: afisam doar meniul principal
        AfiseazaDoar(panelMeniuPrincipal);

        // Initializam sliderele cu valorile salvate
        if (ManagerAudio.Instance != null)
        {
            if (sliderMuzica != null) sliderMuzica.value = ManagerAudio.Instance.VolumeMusica;
            if (sliderSFX    != null) sliderSFX.value    = ManagerAudio.Instance.VolumeSFX;
        }

        // Mouse liber in meniu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    // ── Butoane Meniu Principal ───────────────────────────────────────────

    // Buton PLAY → arata panelul cu povestea
    public void OnPlayApasat()
    {
        AfiseazaDoar(panelPoveste);
    }

    // Buton OPTIONS
    public void OnOptiuniApasat()
    {
        AfiseazaDoar(panelOptiuni);
    }

    // Buton QUIT
    public void OnIesireApasat()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ── Butoane Panel Poveste ─────────────────────────────────────────────

    // Buton INAPOI din Poveste → reintoarce la meniu principal
    public void OnInapoiDinPoveste()
    {
        AfiseazaDoar(panelMeniuPrincipal);
    }

    // Buton INCEPE AVENTURA → incarca scena de joc
    public void OnIncarcaJocul()
    {
        SceneManager.LoadScene(indexScenaJoc);
    }

    // ── Butoane Panel Optiuni ─────────────────────────────────────────────

    // Buton INAPOI din Optiuni → reintoarce la meniu principal
    public void OnInapoiDinOptiuni()
    {
        AfiseazaDoar(panelMeniuPrincipal);
    }

    // Slider Muzica → OnValueChanged
    public void OnMuzicaSchimbata(float val)
    {
        if (ManagerAudio.Instance != null) ManagerAudio.Instance.SetVolumeMusica(val);
    }

    // Slider SFX → OnValueChanged
    public void OnSFXSchimbat(float val)
    {
        if (ManagerAudio.Instance != null) ManagerAudio.Instance.SetVolumeSFX(val);
    }

    // ── Sunet ─────────────────────────────────────────────────────────────

    public void JoacaSunetButon()
    {
        if (sunetButon != null && sursaAudio != null)
        {
            float vol = ManagerAudio.Instance != null ? ManagerAudio.Instance.VolumeSFX : 1f;
            sursaAudio.PlayOneShot(sunetButon, vol);
        }
    }

    // ── Helper ────────────────────────────────────────────────────────────

    private void AfiseazaDoar(GameObject panelActiv)
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(panelMeniuPrincipal == panelActiv);
        if (panelOptiuni        != null) panelOptiuni.SetActive(panelOptiuni               == panelActiv);
        if (panelPoveste        != null) panelPoveste.SetActive(panelPoveste               == panelActiv);
    }
}
