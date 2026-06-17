using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ViataPlayerInamic : MonoBehaviour
{
    public float viataPlayer = 100f;
    public float viataMonstru = 200f; 

    public Slider sliderPlayer;
    public Slider sliderMonstru;
    public ManagerPaneluri managerPaneluri;
    public GameObject obiectMonstru3D;
    public AnimatieMonstru animatieMonstru;

    private Coroutine animatieFinala;

    void Start()
    {
        sliderPlayer.maxValue = viataPlayer;
        sliderMonstru.maxValue = viataMonstru;
        ActualizeazaUI();

        if (animatieMonstru == null && obiectMonstru3D != null)
        {
            animatieMonstru = obiectMonstru3D.GetComponent<AnimatieMonstru>();
        }
    }

    public void AplicaDaune(float daunaMonstru, float daunaPlayer)
    {
        if (animatieFinala != null) return;

        viataMonstru -= daunaMonstru;
        viataPlayer -= daunaPlayer;
        ActualizeazaUI();

        if (viataMonstru <= 0)
        {
            Debug.Log("Ai castigat!");
            animatieFinala = StartCoroutine(MonstruInvins());
        }
        else if (viataPlayer <= 0)
        {
            Debug.Log("Game Over!");
            animatieFinala = StartCoroutine(PlayerInvins());
        }
        else
        {
            managerPaneluri.AfiseazaDificultate();
        }
    }

    IEnumerator MonstruInvins()
    {
        if (animatieMonstru != null)
        {
            animatieMonstru.JoacaDie();
            yield return new WaitForSecondsRealtime(animatieMonstru.DurataAnimatieCurenta());
        }
        managerPaneluri.AfiseazaCastig();
        animatieFinala = null;
    }

    IEnumerator PlayerInvins()
    {
        if (animatieMonstru != null)
        {
            animatieMonstru.JoacaVictory();
            yield return new WaitForSecondsRealtime(animatieMonstru.DurataAnimatieCurenta());
        }
        managerPaneluri.AfiseazaPierdere();
        animatieFinala = null;
    }

    void ActualizeazaUI()
    {
        sliderPlayer.value = viataPlayer;
        sliderMonstru.value = viataMonstru;
    }

    void FinalizeazaLupta()
    {
        managerPaneluri.IncepeExplorarea();
    }
}
