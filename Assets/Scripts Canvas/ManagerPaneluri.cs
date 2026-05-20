using UnityEngine;

public class ManagerPaneluri : MonoBehaviour
{
    [Header("Toate Panelurile din Joc")]
    public GameObject panelMeniuPrincipal;
    public GameObject panelDificultate;
    public GameObject panelIntrebare;

    [Header("UI-ul pe tot parcursul jocului")]
    public GameObject containerViata;

    void Start()
    {
        // La începutul jocului 3D, ascundem tot în afară de viață
        IncepeExplorarea();
    }

    public void IncepeExplorarea()
    {
        // Ascundem interfața 2D
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(false);
        if (panelIntrebare != null) panelIntrebare.SetActive(false);

        // Lăsăm viața aprinsă pe ecran
        if (containerViata != null) containerViata.SetActive(true);

        // Ne asigurăm că mouse-ul este blocat pentru a putea mișca camera
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Timpul curge normal ca să ne putem mișca
        Time.timeScale = 1f;
    }

    public void AfiseazaDificultate()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(true);
        if (panelIntrebare != null) panelIntrebare.SetActive(false);
        if (containerViata != null) containerViata.SetActive(true);

        // Deblocăm cursorul și oprim mișcarea jucătorului
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void AfiseazaIntrebarea()
    {
        if (panelMeniuPrincipal != null) panelMeniuPrincipal.SetActive(false);
        if (panelDificultate != null) panelDificultate.SetActive(false);
        if (panelIntrebare != null) panelIntrebare.SetActive(true);
        if (containerViata != null) containerViata.SetActive(true);

        // Asigurăm că mouse-ul rămâne vizibil pentru a alege răspunsul A, B, C, D
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}