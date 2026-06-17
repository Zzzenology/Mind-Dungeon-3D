using UnityEngine;

public class AnimatieMonstru : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            Debug.Log("[AnimatieMonstru] Initialized on " + gameObject.name);
        }
        else
        {
            Debug.LogError("[AnimatieMonstru] NO Animator found on " + gameObject.name);
        }
    }

    public void JoacaAtac()
    {
        if (animator == null) return;
        Debug.Log("[AnimatieMonstru] JoacaAtac called");

        int r = Random.Range(0, 2);
        animator.SetInteger("AttackIndex", r);
        animator.SetTrigger("Attack");
    }

    public void JoacaGetHit()
    {
        if (animator == null) return;
        Debug.Log("[AnimatieMonstru] JoacaGetHit called");
        animator.SetTrigger("GetHit");
    }

    public void JoacaDie()
    {
        if (animator == null) return;
        Debug.Log("[AnimatieMonstru] JoacaDie called");
        animator.SetTrigger("Die");
    }

    public void JoacaVictory()
    {
        if (animator == null) return;
        Debug.Log("[AnimatieMonstru] JoacaVictory called");
        animator.SetTrigger("Victory");
    }

    public float DurataAnimatieCurenta()
    {
        if (animator == null) return 1f;
        AnimatorStateInfo stare = animator.GetCurrentAnimatorStateInfo(0);
        return stare.length > 0f ? stare.length : 2f;
    }
}
