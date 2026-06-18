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

    [Header("Sunet Ambient Lupta")]
    public AudioSource sursaAmbient;
    public AudioClip clipAmbient;

    private Coroutine animatieFinala;

    void Start()
    {
        sliderPlayer.maxValue  = viataPlayer;
        sliderMonstru.maxValue = viataMonstru;
        ActualizeazaUI();

        if (animatieMonstru == null && obiectMonstru3D != null)
            animatieMonstru = obiectMonstru3D.GetComponent<AnimatieMonstru>();

        if (sursaAmbient != null && clipAmbient != null)
        {
            sursaAmbient.clip   = clipAmbient;
            sursaAmbient.loop   = true;
            sursaAmbient.volume = ManagerAudio.Instance != null ? ManagerAudio.Instance.VolumeMusica : 1f;
            sursaAmbient.Play();
        }
    }

    void Update()
    {
        if (sursaAmbient != null && sursaAmbient.isPlaying && ManagerAudio.Instance != null)
            sursaAmbient.volume = ManagerAudio.Instance.VolumeMusica;
    }

    public void AplicaDaune(float daunaMonstru, float daunaPlayer)
    {
        if (animatieFinala != null) return;

        viataMonstru -= daunaMonstru;
        viataPlayer  -= daunaPlayer;
        ActualizeazaUI();

        if (viataMonstru <= 0)      animatieFinala = StartCoroutine(MonstruInvins());
        else if (viataPlayer <= 0)  animatieFinala = StartCoroutine(PlayerInvins());
        else                        managerPaneluri.AfiseazaDificultate();
    }

    private void OpresteAmbient()
    {
        if (sursaAmbient != null && sursaAmbient.isPlaying) sursaAmbient.Stop();
    }

    IEnumerator MonstruInvins()
    {
        OpresteAmbient();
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
        OpresteAmbient();
        managerPaneluri.AscundePanelIntrebare();
        if (animatieMonstru != null) animatieMonstru.JoacaVictory();
        yield return new WaitForSecondsRealtime(1f);
        managerPaneluri.AfiseazaPierdere();
        animatieFinala = null;
    }

    private void ActualizeazaUI()
    {
        sliderPlayer.value  = viataPlayer;
        sliderMonstru.value = viataMonstru;
    }
}
