using UnityEngine;

public class PlatformaInteractiva : MonoBehaviour
{
    [Header("Referinte")]
    public ManagerPaneluri managerulDePaneluri;
    public AlegereDificultate scriptDificultate;
    public ManagerSunete managerSunete;

    [Header("Setari")]
    public int viataAcestMonstru = 200;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (managerSunete != null) managerSunete.JoacaSunetPlatforma();
        scriptDificultate.CalculeazaJetoane(viataAcestMonstru);
        managerulDePaneluri.AfiseazaDificultate();
        gameObject.SetActive(false);
    }
}
