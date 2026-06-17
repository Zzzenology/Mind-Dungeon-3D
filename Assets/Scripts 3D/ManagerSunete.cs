using UnityEngine;

public class ManagerSunete : MonoBehaviour
{
    [Header("Difuzorul (Audio Source)")]
    public AudioSource sursaAudio;

    [Header("Sunetele Tale (Audio Clips)")]
    public AudioClip sunetButon;
    public AudioClip sunetPlatforma;
    public AudioClip sunetLovesteMonstru;
    public AudioClip sunetIaDamagePlayer;

    // Returneaza volumul SFX curent (din ManagerAudio daca exista, altfel 1)
    private float VolumSFX => ManagerAudio.Instance != null ? ManagerAudio.Instance.VolumeSFX : 1f;

    public void JoacaSunetButon()
    {
        if (sunetButon != null) sursaAudio.PlayOneShot(sunetButon, VolumSFX);
    }

    public void JoacaSunetPlatforma()
    {
        if (sunetPlatforma != null) sursaAudio.PlayOneShot(sunetPlatforma, VolumSFX);
    }

    public void JoacaSunetMonstru()
    {
        if (sunetLovesteMonstru != null) sursaAudio.PlayOneShot(sunetLovesteMonstru, VolumSFX);
    }

    public void JoacaSunetPlayer()
    {
        if (sunetIaDamagePlayer != null) sursaAudio.PlayOneShot(sunetIaDamagePlayer, VolumSFX);
    }
}