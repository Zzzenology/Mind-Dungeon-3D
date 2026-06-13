using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerPaneluri : MonoBehaviour
{
    [Header("Toate Panelurile din Joc")]
    public GameObject panelMeniuPrincipal;
    public GameObject panelDificultate;
    public GameObject panelIntrebare;
    public GameObject panelCastig;     
    public GameObject panelPierdere;

    [Header("UI-ul pe tot parcursul jocului")]
    public GameObject containerViata;

    [Header("Obiecte din Lume (Final Vis)")]
    public GameObject patIesire;

    void Start()
    {
        if (panelCastig != null) panelCastig.SetActive(false);
        if (panelPierdere != null) panelPierdere.SetActive(false);
        if (patIesire != null) patIesire.SetActive(false);
        IncepeExplorarea();
    }

    public void IncepeExplorarea()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(false);
        if (panelIntrebare != null) panelIntrebare.SetActive(false);
        if (panelCastig != null) panelCastig.SetActive(false);         
        if (panelPierdere != null) panelPierdere.SetActive(false);
        if (containerViata != null) containerViata.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    public void AfiseazaDificultate()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(true);
        if (panelIntrebare != null) panelIntrebare.SetActive(false);
        if (containerViata != null) containerViata.SetActive(true);


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Lăsăm timpul pornit (1f) DOAR dacă scriptul tău de cameră depinde de el pentru rotație.
        Time.timeScale = 1f;
    }

    public void AfiseazaIntrebarea()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(false);
        if (panelIntrebare != null) panelIntrebare.SetActive(true);
        if (containerViata != null) containerViata.SetActive(true);


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    public void AfiseazaCastig()
    {
        if (panelCastig != null) panelCastig.SetActive(true);
        if (containerViata != null) containerViata.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 0f;
    }

    public void OnVictoryOkPressed()
    {
        if (panelCastig != null) panelCastig.SetActive(false);
        if (patIesire != null) patIesire.SetActive(true); 

        IncepeExplorarea();
    }

    public void AfiseazaPierdere()
    {
        if (panelPierdere != null) panelPierdere.SetActive(true);
        if (containerViata != null) containerViata.SetActive(false);
        if (panelIntrebare != null) panelIntrebare.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 0f;
    }

    public void OnRestartPressed()
    {
        Time.timeScale = 1f; // Resetează timpul, altfel noua încercare va fi complet înghețată!
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnQuitPressed()
    {
        Debug.Log("Jocul se închide...");
        Application.Quit(); // Închide aplicația finală (.exe)

        // Oprește modul de testare din Unity Editor dacă te joci în program
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}