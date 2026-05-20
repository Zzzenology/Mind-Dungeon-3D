using UnityEngine;
using UnityEngine.UI;

public class ViataPlayerInamic : MonoBehaviour
{
    public float viataPlayer = 100f;
    public float viataMonstru = 200f; // Poate fi schimbată pentru bosi diferiți

    public Slider sliderPlayer;
    public Slider sliderMonstru;
    public ManagerPaneluri managerPaneluri;
    public GameObject obiectMonstru3D; // Trage aici cubul/monstrul din scenă

    void Start()
    {
        sliderPlayer.maxValue = viataPlayer;
        sliderMonstru.maxValue = viataMonstru;
        ActualizeazaUI();
    }

    public void AplicaDaune(float daunaMonstru, float daunaPlayer)
    {
        viataMonstru -= daunaMonstru;
        viataPlayer -= daunaPlayer;

        ActualizeazaUI();

        if (viataMonstru <= 0)
        {
            Debug.Log("Ai câștigat!");
            if (obiectMonstru3D != null) obiectMonstru3D.SetActive(false); // Monstrul dispare
            FinalizeazaLupta();
        }
        else if (viataPlayer <= 0)
        {
            Debug.Log("Game Over!");
            FinalizeazaLupta();
        }
        else
        {
            // Dacă lupta continuă, ne întoarcem la alegerea dificultății
            managerPaneluri.AfiseazaDificultate();
        }
    }

    void ActualizeazaUI()
    {
        sliderPlayer.value = viataPlayer;
        sliderMonstru.value = viataMonstru;
    }

    void FinalizeazaLupta()
    {
        // Această funcție închide tot UI-ul și deblochează mouse-ul
        managerPaneluri.IncepeExplorarea();
    }
}