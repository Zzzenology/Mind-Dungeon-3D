using UnityEngine;
using TMPro;

public class ManagerIntrebare : MonoBehaviour
{
    [Header("Elemente UI Intrebare")]
    public TextMeshProUGUI textAfisareIntrebare;
    public TextMeshProUGUI[] texteButoaneRaspuns;

    [Header("Legaturi Scripts Globale")]
    
    public ViataPlayerInamic managerViata;
    public ManagerSunete managerSunete;
    private IntrebareJSON intrebareCurenta;

    public void SeteazaIntrebarea(IntrebareJSON intrebareNoua)
    {
        intrebareCurenta = intrebareNoua;
        textAfisareIntrebare.text = intrebareCurenta.textIntrebare;

        for (int i = 0; i < texteButoaneRaspuns.Length; i++)
        {
            if (i < intrebareCurenta.varianteRaspuns.Length)
            {
                texteButoaneRaspuns[i].text = intrebareCurenta.varianteRaspuns[i];
            }
        }
    }

    public void VerificaRaspuns(int indexButonApasat)
    {
        if (indexButonApasat == intrebareCurenta.indexRaspunsCorect)
        {
            if (managerSunete != null) managerSunete.JoacaSunetMonstru();
            Debug.Log("<color=green>CORECT!</color> Ai dat " + intrebareCurenta.damage + " damage!");
            managerViata.AplicaDaune(intrebareCurenta.damage, 0);
        }
        else
        {
            if (managerSunete != null) managerSunete.JoacaSunetPlayer();
            Debug.Log("<color=red>GREȘIT!</color>");
            managerViata.AplicaDaune(0, 20);
        }
    }
}