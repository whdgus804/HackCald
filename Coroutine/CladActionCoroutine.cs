using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CladActionCoroutine : MonoBehaviour
{
    /// <summary>
    /// 클래드 행동 스크립트
    /// </summary>
    [SerializeField] CladAction cladAction;
    /// <summary>
    /// 클래드 관리 스크립트
    /// </summary>
    [SerializeField] CladCore cladCore;
    /// <summary>
    /// 행동을 시작하는 코루틴을 시작하는 함수
    /// </summary>
    /// <param name="action">해당 행동이 끝나면 실행할 다음 행동 함수</param>
    /// <param name="cardId">사용한 카드의 id</param>
    /// <param name="waitUntil">해당 행동이 끝날 조건</param>
    public void OnActionStart(CladAction.OnNextAction action,int cardId, WaitUntil waitUntil)
    {
        StopAllCoroutines();
        StartCoroutine(WaitAction(action,cardId,waitUntil));
    }
    IEnumerator WaitAction(CladAction.OnNextAction onNextAction,int cardID, WaitUntil waitUntil)
    {
        yield return waitUntil;
        yield return new WaitForSeconds(0.3f);
        if(onNextAction == null)
        {
            //Debug.LogWarning("다음 행동이 지정되지 않았습니다");
        }
        else
        {
            onNextAction(cardID);
        }
    }
    /// <summary>
    /// 사용 카드 id의 저장된 이동, 방향회전을 순서대로 시작한다
    /// </summary>
    /// <param name="directions">방향 배열</param>
    /// <param name="cardID">사용 카드 id</param>
    /// <param name="onNextAction">다음 행동함수</param>
    public void OnMoveAction(List<DirectionManager.Direction> directions,int cardID,CladAction.OnNextAction onNextAction)
    {
        StartCoroutine(OnMoveActionCoroutin(onNextAction,cardID,directions));
    }
    IEnumerator OnMoveActionCoroutin(CladAction.OnNextAction onNextAction,int cardID ,List<DirectionManager.Direction> directions)
    {
        WaitUntil waitNextMove = new WaitUntil(() => cladAction.readyToNextMove);   
        cladAction.readyToNextMove = false;
        for (int i = 0; i < directions.Count; i++)
        {
            if (directions[i] == DirectionManager.Direction.Front)
            {
                //앞으로 이동
                cladCore.MoveFront();
                yield return waitNextMove;
            }
            else
            {
                //회전
                cladCore.OnRotate(directions[i],true);
                yield return waitNextMove;
            }
        }
        onNextAction(cardID);
    }
}
