using UnityEngine;
using TMPro;

public class ManagerIntrebare : MonoBehaviour
{
    [Header("Elemente UI Intrebare")]
    public TextMeshProUGUI textAfisareIntrebare;
    public TextMeshProUGUI[] texteButoaneRaspuns;
    public GameObject panelIntrebare;

    [Header("Legaturi Scripts Globale")]
    
    public ViataPlayerInamic managerViata;
    public ManagerSunete managerSunete;
    public EfecteCamera efecteCamera;
    public AnimatieMonstru animatieMonstru;
    private IntrebareJSON intrebareCurenta;

    void Start()
    {
        if (efecteCamera == null && Camera.main != null)
        {
            efecteCamera = Camera.main.GetComponent<EfecteCamera>();
        }
        if (efecteCamera == null)
        {
            efecteCamera = Object.FindFirstObjectByType<EfecteCamera>();
        }
        if (animatieMonstru == null)
        {
            GameObject monstru = GameObject.Find("Monstru");
            if (monstru != null) animatieMonstru = monstru.GetComponent<AnimatieMonstru>();
        }
        if (panelIntrebare == null)
        {
            ManagerPaneluri mp = Object.FindFirstObjectByType<ManagerPaneluri>();
            if (mp != null) panelIntrebare = mp.panelIntrebare;
        }
        Debug.Log("[ManagerIntrebare] efecteCamera=" + (efecteCamera != null) + " animatieMonstru=" + (animatieMonstru != null));
    }

    void Update()
    {
        if (panelIntrebare == null || !panelIntrebare.activeSelf) return;
        if (intrebareCurenta == null) return;

        int raspuns = -1;
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) raspuns = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) raspuns = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) raspuns = 2;
        if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) raspuns = 3;

        if (raspuns < 0)
        {
            foreach (char c in Input.inputString)
            {
                if (c == '1') raspuns = 0;
                else if (c == '2') raspuns = 1;
                else if (c == '3') raspuns = 2;
                else if (c == '4') raspuns = 3;
                if (raspuns >= 0) break;
            }
        }

        if (raspuns >= 0)
        {
            Debug.Log("[ManagerIntrebare] Key pressed: " + (raspuns + 1));
            VerificaRaspuns(raspuns);
        }
    }

    public void SeteazaIntrebarea(IntrebareJSON intrebareNoua)
    {
        intrebareCurenta = intrebareNoua;
        textAfisareIntrebare.text = intrebareCurenta.textIntrebare;

        for (int i = 0; i < texteButoaneRaspuns.Length; i++)
        {
            if (i < intrebareCurenta.varianteRaspuns.Length)
            {
                texteButoaneRaspuns[i].text = (i + 1) + ". " + intrebareCurenta.varianteRaspuns[i];
            }
        }
    }

    public void VerificaRaspuns(int indexButonApasat)
    {
        if (indexButonApasat == intrebareCurenta.indexRaspunsCorect)
        {
            if (managerSunete != null) managerSunete.JoacaSunetMonstru();
            if (efecteCamera != null) efecteCamera.JoacaEfectCorect(1f);
            if (animatieMonstru != null) animatieMonstru.JoacaGetHit();
            Debug.Log("<color=green>CORECT!</color> Ai dat " + intrebareCurenta.damage + " damage!");
            managerViata.AplicaDaune(intrebareCurenta.damage, 0);
        }
        else
        {
            if (managerSunete != null) managerSunete.JoacaSunetPlayer();
            if (efecteCamera != null) efecteCamera.JoacaEfectGresit(2f);
            if (animatieMonstru != null) animatieMonstru.JoacaAtac();
            Debug.Log("<color=red>GREȘIT!</color>");
            managerViata.AplicaDaune(0, 20);
        }
    }
}