using UnityEngine;

public class PlatformaInteractiva : MonoBehaviour
{
    [Header("Referințe")]
    public ManagerPaneluri managerulDePaneluri;
    public AlegereDificultate scriptDificultate;
    public ManagerSunete managerSunete;

    [Header("Setări")]
    public int viataAcestMonstru = 200; // Poți pune 300 pentru un Boss

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Calculăm jetoanele special pentru acest monstru

            if (managerSunete != null) managerSunete.JoacaSunetPlatforma();
            scriptDificultate.CalculeazaJetoane(viataAcestMonstru);

            // 2. Deschidem meniul
            managerulDePaneluri.AfiseazaDificultate();

            // Dezactivăm platforma să nu o mai călcăm o dată din greșeală
            this.gameObject.SetActive(false);
        }
    }
}