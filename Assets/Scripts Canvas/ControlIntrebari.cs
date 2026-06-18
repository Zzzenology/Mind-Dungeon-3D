using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class IntrebareJSON
{
    public string textIntrebare;
    public string[] varianteRaspuns;
    public int indexRaspunsCorect;
    public int damage;
}

[System.Serializable]
public class StructuraJSON
{
    public List<IntrebareJSON> intrebariUsoare;
    public List<IntrebareJSON> intrebariMedii;
    public List<IntrebareJSON> intrebariGrele;
}

public class ControlIntrebari : MonoBehaviour
{
    [Header("Fisierul JSON cu Intrebari")]
    public TextAsset fisierJSON;

    [Header("Referinta catre Afisaj UI")]
    public ManagerIntrebare managerIntrebareUI;

    [Header("Intrebarile incarcate in Joc")]
    public StructuraJSON toateIntrebarileIncarcate;

    void Start() { IncarcaIntrebarileDinFisier(); }

    public void IncarcaIntrebarileDinFisier()
    {
        if (fisierJSON != null)
            toateIntrebarileIncarcate = JsonUtility.FromJson<StructuraJSON>(fisierJSON.text);
    }

    public void SeteazaDificultate(string dificultate)
    {
        List<IntrebareJSON> lista = null;
        if (dificultate == "Usor")  lista = toateIntrebarileIncarcate.intrebariUsoare;
        else if (dificultate == "Mediu") lista = toateIntrebarileIncarcate.intrebariMedii;
        else if (dificultate == "Greu")  lista = toateIntrebarileIncarcate.intrebariGrele;

        if (lista != null && lista.Count > 0)
        {
            int idx = Random.Range(0, lista.Count);
            managerIntrebareUI.SeteazaIntrebarea(lista[idx]);
            lista.RemoveAt(idx);
        }
        else IncarcaIntrebarileDinFisier();
    }
}
