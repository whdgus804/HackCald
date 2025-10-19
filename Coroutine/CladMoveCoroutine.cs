using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CladMoveCoroutine : MonoBehaviour
{
    [SerializeField] CladCore cladCore;
    /// <summary>
    /// 클래드 이동함수
    /// </summary>
    /// <param name="position"></param>
    public void MoveStart(Vector2Int targetPos)
    {
        StopAllCoroutines();
        //position.y = 5;
        StartCoroutine(MoveStartCoroutine(targetPos));
    }
    /// <summary>
    /// 플레이어가 대응이 끝날때 까지 기다리는 코루틴 함수를 실행하는 함수
    /// </summary>
    /// <param name="position">원래 클래드가 이동하려는 곳</param>
    public void WaitForMoveAttackEnd()
    {
        StopAllCoroutines();
        StartCoroutine(WaitForeMoveAttackEndCoroutine());
    }
    IEnumerator WaitForeMoveAttackEndCoroutine()
    {
        TrunManager trunManager = GameManager.Instance.TrunManager;
        WaitUntil waitForPlayerTrunEnd = new WaitUntil(() => trunManager.nowTrun==TrunManager.NowTrun.Clad);
        yield return waitForPlayerTrunEnd;
        if (cladCore.cladAction.CheckPlayer(cladCore.claddeck.attackCard[0]))
        {
            GameManager.Instance.TrunManager.OnPlayerHit();
        }
        //CladCore.MoveFront();
        GameManager.Instance.GridManager.OnGridReset();
        Vector2Int position = cladCore.GetCladFrontGridPos();
        cladCore.gridPos= position;
        MoveStart(position);
    }
    IEnumerator MoveStartCoroutine(Vector2Int target)
    {
        Vector3 targetPosition= GameManager.Instance.GridRepositionManager.GetVecotr3GridPosition(target);
        targetPosition.y = 5;
        //움직임을 시작할 시간
        float elapsedTime = 0.0f;
        //시작위치
        Vector3 startPosition = transform.position;
        //시작 회전값
        while (elapsedTime < cladCore.moveTime)
        {
            //시작 시간 증가
            elapsedTime += Time.deltaTime;
            //정규화된 시간 값 구하기 시작=0 끝=1
            float t = Mathf.Clamp01(elapsedTime / cladCore.moveTime);
            //smoothStep 움직임 속도 조절 시작과 끝은 천천히 중간은 빠르게 움직이기
            t = t * t * (3f - 2f * t);
            //목표위치로 t를 기반으로 움직이기
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
        cladCore.cladAction.readyToNextMove = true;

        //정확한 위치 받기
        transform.position = targetPosition;
        cladCore.gridPos = target;
        cladCore.cladAnimation.OnMove(false);
    }

    /// <summary>
    /// 목표회전값과 시작 회전값을 받고 객체를 회전시키는 코루틴을 시작하는함수
    /// </summary>
    /// <param name="stasrtRotate">시작 회전값</param>
    /// <param name="quaternion">목표 회전값</param>
    public void RotateStart(Quaternion stasrtRotate,Quaternion quaternion, bool onNextAction)
    {
        //StopAllCoroutines();
        StartCoroutine(RotateCoroutin(stasrtRotate, quaternion,onNextAction));
    }
    /// <summary>
    /// 지정된 시간안에 목표회전값까지 회전시키는 코루틴함수
    /// </summary>
    /// <param name="startRotate">시작 회전갑</param>
    /// <param name="quaternion">목표회전값</param>
    /// <returns></returns>
    IEnumerator RotateCoroutin(Quaternion startRotate,Quaternion quaternion, bool onNextAction)
    {
        //저장할 시간
        float elapsedTime = 0.0f;
        //정해진 시간안에 회전
        while(elapsedTime < cladCore.rotateTime)
        {
            //시간 추가
            elapsedTime += Time.deltaTime;
            //시간 정규화
            float t =Mathf.Clamp01(elapsedTime / cladCore.rotateTime);
            //smoothStep
            t = t * t * (3f - 2f * t);
            //객체 회전
            transform.rotation = Quaternion.Slerp(startRotate, quaternion, t);
            yield return null;  
        }
        cladCore.cladAction.readyToNextMove = onNextAction;
        //정확하게 회전값 조정하기
        
        transform.rotation = quaternion;
        
    }

}
