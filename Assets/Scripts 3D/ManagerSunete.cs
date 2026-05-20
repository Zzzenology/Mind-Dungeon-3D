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

    // Aceste funcții vor fi strigate de butoane sau de celelalte scripturi
    public void JoacaSunetButon()
    {
        if (sunetButon != null) sursaAudio.PlayOneShot(sunetButon);
    }

    public void JoacaSunetPlatforma()
    {
        if (sunetPlatforma != null) sursaAudio.PlayOneShot(sunetPlatforma);
    }

    public void JoacaSunetMonstru()
    {
        if (sunetLovesteMonstru != null) sursaAudio.PlayOneShot(sunetLovesteMonstru);
    }

    public void JoacaSunetPlayer()
    {
        if (sunetIaDamagePlayer != null) sursaAudio.PlayOneShot(sunetIaDamagePlayer);
    }
}