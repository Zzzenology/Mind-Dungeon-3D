using UnityEngine;
using UnityEngine.UI;

public class AlegereDificultate : MonoBehaviour
{
    [Header("Setări Daune")]
    public int daunaUsor = 10;
    public int daunaMediu = 20;
    public int daunaGreu = 40;

    [Header("Jetoane Disponibile")]
    public int jetoaneUsor;
    public int jetoaneMediu;
    public int jetoaneGreu;

    [Header("Referințe UI")]
    public Button butonUsor;
    public Button butonMediu;
    public Button butonGreu;
    public ManagerPaneluri managerPaneluri;
    public ControlIntrebari managerIntrebari;

    public void CalculeazaJetoane(int viataMonstru)
    {
        // Usor: Jetoane limitate, acoperă doar 25% din viața monstrului
        // (Folosim CeilToInt ca să rotunjim în sus, să nu primim 0 din greșeală)
        jetoaneUsor = Mathf.CeilToInt((viataMonstru * 0.25f) / daunaUsor);

        // Mediu: Jetoane limitate, acoperă 50% din viața monstrului
        jetoaneMediu = Mathf.CeilToInt((viataMonstru * 0.5f) / daunaMediu);

        // Greu: INFINIT (99). Asta garantează că jucătorul are mereu cu ce să lupte
        // și previne blocarea jocului dacă a ratat prea multe întrebări anterioare.
        jetoaneGreu = 99;

        ActualizeazaStareButoane();
        Debug.Log($"Luptă nouă! Jetoane: U:{jetoaneUsor}, M:{jetoaneMediu}, G:{jetoaneGreu}");
    }

    public void ActualizeazaStareButoane()
    {
        butonUsor.interactable = jetoaneUsor > 0;
        butonMediu.interactable = jetoaneMediu > 0;
        butonGreu.interactable = jetoaneGreu > 0;
    }

    public void AlegeUsor()
    {
        if (jetoaneUsor > 0)
        {
            jetoaneUsor--;
            managerIntrebari.SeteazaDificultate("Usor");
            managerPaneluri.AfiseazaIntrebarea();
        }
        ActualizeazaStareButoane();
    }

    public void AlegeMediu()
    {
        if (jetoaneMediu > 0)
        {
            jetoaneMediu--;
            managerIntrebari.SeteazaDificultate("Mediu");
            managerPaneluri.AfiseazaIntrebarea();
        }
        ActualizeazaStareButoane();
    }

    public void AlegeGreu()
    {
        if (jetoaneGreu > 0)
        {
            jetoaneGreu--;
            managerIntrebari.SeteazaDificultate("Greu");
            managerPaneluri.AfiseazaIntrebarea();
        }
        ActualizeazaStareButoane();
    }
}