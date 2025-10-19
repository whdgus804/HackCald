using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    PlayerCore playerCore;
     Animator anim;
    CladCore cladCore;
    readonly int onMoveToHash = Animator.StringToHash("OnMove");
    readonly int onHitToHash = Animator.StringToHash("OnHit");
    readonly int onAttackToHash = Animator.StringToHash("OnAttack");
    private void Awake()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
        playerCore = GetComponent<PlayerCore>();
    }
    private void Start()
    {
        cladCore = GameManager.Instance.TrunManager.cladCore;
    }
    public void OnAttack()=> anim.SetTrigger(onAttackToHash);

    public void OnMove(bool enable)
    {
        anim.SetBool(onMoveToHash, enable);
        LookClad();
    } 
    /// <summary>
    /// 클래드를 바라보게하는 함수
    /// </summary>
    public void LookClad()
    {
        Vector3 lookDirection= cladCore.transform.position-playerCore.transform.position;
        Quaternion targetRotation=Quaternion.LookRotation(lookDirection,Vector3.up);
        StartCoroutine(LookForClad(targetRotation));
    }
    public void OnHit() => anim.SetTrigger(onHitToHash);

    IEnumerator LookForClad(Quaternion quaternion)
    {
        Quaternion startRotate= transform.rotation;
        //저장할 시간
        float elapsedTime = 0.0f;
        //정해진 시간안에 회전
        while (elapsedTime < playerCore.rotateTime)
        {
            //시간 추가
            elapsedTime += Time.deltaTime;
            //시간 정규화
            float t = Mathf.Clamp01(elapsedTime / playerCore.rotateTime);
            //smoothStep
            t = t * t * (3f - 2f * t);
            //객체 회전
            transform.rotation = Quaternion.Slerp(startRotate, quaternion, t);
            yield return null;
        }
        //정확하게 회전값 조정하기

        transform.rotation = quaternion;
    }
}
