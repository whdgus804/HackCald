using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CladAnimation : MonoBehaviour
{
    Animator anim;
    readonly int onMoveToHash = Animator.StringToHash("OnMove");
    readonly int onAttackToHash = Animator.StringToHash("OnAttack");
    readonly int onHitToHash = Animator.StringToHash("OnHit");
    private void Awake()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
    }
    public void OnAttack() => anim.SetTrigger(onAttackToHash);
    
    public void OnHit() => anim.SetTrigger(onHitToHash);
    public void OnMove(bool enable) => anim.SetBool(onMoveToHash, enable);
}
