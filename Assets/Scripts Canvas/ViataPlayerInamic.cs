using UnityEngine;
using UnityEngine.UI;

public class ViataPlayerInamic : MonoBehaviour
{
    public float viataPlayer = 100f;
    public float viataMonstru = 200f; 

    public Slider sliderPlayer;
    public Slider sliderMonstru;
    public ManagerPaneluri managerPaneluri;
    public GameObject obiectMonstru3D; 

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
            if (obiectMonstru3D != null) obiectMonstru3D.SetActive(false);
            managerPaneluri.AfiseazaCastig();
        }
        else if (viataPlayer <= 0)
        {
            Debug.Log("Game Over!");
            managerPaneluri.AfiseazaPierdere();
        }
        else
        {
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