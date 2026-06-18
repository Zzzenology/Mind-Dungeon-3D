using UnityEngine;
using UnityEngine.UI;

public class AlegereDificultate : MonoBehaviour
{
    [Header("Setari Daune")]
    public int daunaUsor = 10;
    public int daunaMediu = 20;
    public int daunaGreu = 40;

    [Header("Jetoane Disponibile")]
    public int jetoaneUsor;
    public int jetoaneMediu;
    public int jetoaneGreu;

    [Header("Referinte UI")]
    public Button butonUsor;
    public Button butonMediu;
    public Button butonGreu;
    public ManagerPaneluri managerPaneluri;
    public ControlIntrebari managerIntrebari;

    public void CalculeazaJetoane(int viataMonstru)
    {
        jetoaneUsor  = Mathf.CeilToInt((viataMonstru * 0.25f) / daunaUsor);
        jetoaneMediu = Mathf.CeilToInt((viataMonstru * 0.5f)  / daunaMediu);
        jetoaneGreu  = 99;
        ActualizeazaStareButoane();
    }

    public void ActualizeazaStareButoane()
    {
        butonUsor.interactable  = jetoaneUsor  > 0;
        butonMediu.interactable = jetoaneMediu > 0;
        butonGreu.interactable  = jetoaneGreu  > 0;
    }

    public void AlegeUsor()  { if (jetoaneUsor  > 0) { jetoaneUsor--;  managerIntrebari.SeteazaDificultate("Usor");  managerPaneluri.AfiseazaIntrebarea(); } ActualizeazaStareButoane(); }
    public void AlegeMediu() { if (jetoaneMediu > 0) { jetoaneMediu--; managerIntrebari.SeteazaDificultate("Mediu"); managerPaneluri.AfiseazaIntrebarea(); } ActualizeazaStareButoane(); }
    public void AlegeGreu()  { if (jetoaneGreu  > 0) { jetoaneGreu--;  managerIntrebari.SeteazaDificultate("Greu");  managerPaneluri.AfiseazaIntrebarea(); } ActualizeazaStareButoane(); }
}
