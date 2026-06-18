using UnityEngine;

public class AnimatieMonstru : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();

        if (animator != null) animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    public void JoacaAtac()   { if (animator == null) return; animator.SetInteger("AttackIndex", Random.Range(0, 2)); animator.SetTrigger("Attack"); }
    public void JoacaGetHit() { if (animator == null) return; animator.SetTrigger("GetHit"); }
    public void JoacaDie()    { if (animator == null) return; animator.SetTrigger("Die"); }
    public void JoacaVictory(){ if (animator == null) return; animator.SetTrigger("Victory"); }

    public float DurataAnimatieCurenta()
    {
        if (animator == null) return 1f;
        AnimatorStateInfo stare = animator.GetCurrentAnimatorStateInfo(0);
        return stare.length > 0f ? stare.length : 2f;
    }
}
