using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxActivator : StateMachineBehaviour
{
    private Collider2D[] colliders;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Disable colliders at the beginning of the animation
        colliders = animator.GetComponentsInChildren<Collider2D>();
        SetCollidersEnabled(true);
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Enable colliders at the end of the animation
        SetCollidersEnabled(false);
    }

    private void SetCollidersEnabled(bool enabled)
    {
        foreach (Collider2D collider in colliders)
        {
            collider.enabled = enabled;
        }
    }
}
