using UnityEngine;
using UnityEngine.UI;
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
    private Button[] butoane;
    private bool raspunsAles = false;

    void Start()
    {

        if (efecteCamera == null && Camera.main != null) efecteCamera = Camera.main.GetComponent<EfecteCamera>();
        if (efecteCamera == null) efecteCamera = Object.FindFirstObjectByType<EfecteCamera>();
        if (animatieMonstru == null) { GameObject m = GameObject.Find("Monstru"); if (m != null) animatieMonstru = m.GetComponent<AnimatieMonstru>(); }
        if (panelIntrebare == null) { ManagerPaneluri mp = Object.FindFirstObjectByType<ManagerPaneluri>(); if (mp != null) panelIntrebare = mp.panelIntrebare; }

        butoane = new Button[texteButoaneRaspuns.Length];
        for (int i = 0; i < texteButoaneRaspuns.Length; i++)
            if (texteButoaneRaspuns[i] != null) butoane[i] = texteButoaneRaspuns[i].GetComponentInParent<Button>();
    }

    void Update()
    {
        if (panelIntrebare == null || !panelIntrebare.activeSelf) return;
        if (intrebareCurenta == null || raspunsAles) return;

        int raspuns = -1;
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) raspuns = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) raspuns = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) raspuns = 2;
        if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) raspuns = 3;

        if (raspuns < 0)
            foreach (char c in Input.inputString)
            {
                if (c == '1') raspuns = 0; else if (c == '2') raspuns = 1;
                else if (c == '3') raspuns = 2; else if (c == '4') raspuns = 3;
                if (raspuns >= 0) break;
            }

        if (raspuns >= 0) VerificaRaspuns(raspuns);
    }

    public void SeteazaIntrebarea(IntrebareJSON intrebareNoua)
    {
        intrebareCurenta = intrebareNoua;
        raspunsAles = false;
        SetButoane(true);
        textAfisareIntrebare.text = intrebareCurenta.textIntrebare;
        for (int i = 0; i < texteButoaneRaspuns.Length; i++)
            if (i < intrebareCurenta.varianteRaspuns.Length)
                texteButoaneRaspuns[i].text = intrebareCurenta.varianteRaspuns[i];
    }

    public void VerificaRaspuns(int indexButonApasat)
    {
        if (raspunsAles) return;
        raspunsAles = true;
        SetButoane(false);

        if (indexButonApasat == intrebareCurenta.indexRaspunsCorect)
        {
            if (managerSunete != null) managerSunete.JoacaSunetMonstru();
            if (efecteCamera != null) efecteCamera.JoacaEfectCorect(1f);
            if (animatieMonstru != null) animatieMonstru.JoacaGetHit();
            managerViata.AplicaDaune(intrebareCurenta.damage, 0);
        }
        else
        {
            if (managerSunete != null) managerSunete.JoacaSunetPlayer();
            if (efecteCamera != null) efecteCamera.JoacaEfectGresit(2f);
            if (animatieMonstru != null) animatieMonstru.JoacaAtac();
            managerViata.AplicaDaune(0, 20);
        }
    }

    private void SetButoane(bool activ)
    {
        if (butoane == null) return;
        foreach (Button b in butoane) if (b != null) b.interactable = activ;
    }
}
