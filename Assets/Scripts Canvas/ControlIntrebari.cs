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

    void Start()
    {
        IncarcaIntrebarileDinFisier();
    }

    public void IncarcaIntrebarileDinFisier()
    {
        if (fisierJSON != null)
        {
            toateIntrebarileIncarcate = JsonUtility.FromJson<StructuraJSON>(fisierJSON.text);
            Debug.Log("<color=green>Baza de date incarcata cu succes!</color>");
        }
        else
        {
            Debug.LogError("Nu ai atasat fisierul JSON in Inspector!");
        }
    }

    public void SeteazaDificultate(string dificultate)
    {
        List<IntrebareJSON> listaCurenta = null;

        if (dificultate == "Usor") listaCurenta = toateIntrebarileIncarcate.intrebariUsoare;
        else if (dificultate == "Mediu") listaCurenta = toateIntrebarileIncarcate.intrebariMedii;
        else if (dificultate == "Greu") listaCurenta = toateIntrebarileIncarcate.intrebariGrele;

        // Verificăm dacă mai avem întrebări în listă
        if (listaCurenta != null && listaCurenta.Count > 0)
        {
            // Alegem random
            int indexRandom = Random.Range(0, listaCurenta.Count);
            IntrebareJSON intrebareAleasa = listaCurenta[indexRandom];

            // TRIMITEM ÎNTREBAREA CĂTRE UI
            managerIntrebareUI.SeteazaIntrebarea(intrebareAleasa);

            // ȘTERGEM ÎNTREBAREA CA SĂ NU SE MAI REPTE!
            listaCurenta.RemoveAt(indexRandom);
        }
        else
        {
            // Dacă ai epuizat toate întrebările din acea dificultate
            Debug.LogWarning("Nu mai sunt întrebări pentru dificultatea: " + dificultate);

            // Reîncărcăm baza de date ca să nu se blocheze jocul
            IncarcaIntrebarileDinFisier();
        }
    }
}