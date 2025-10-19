using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardArrangeCoroutine : MonoBehaviour
{
    /// <summary>
    /// 카드 움직임을 저장할 코루틴 함수
    /// </summary>
    Dictionary<RectTransform,Coroutine> cardCoroutines = new Dictionary<RectTransform, Coroutine>();
    /// <summary>
    /// 카드 움직임을 시작할 함수
    /// </summary>
    /// <param name="rectTransform">움직일 rectTransform</param>
    /// <param name="targetPos">목표 위치</param>
    /// <param name="angel">목표 각도 </param>
    /// <param name="time">해당 목표까지 움직이는데 걸릴 시간</param>
    public void CardMove(RectTransform rectTransform,Vector3 targetPos, Quaternion angel, float time)
    {
        //만약 카드가 이미 움직임 중이라면
        if (cardCoroutines.ContainsKey(rectTransform))
        {
            //코루틴 정지
            StopCoroutine(cardCoroutines[rectTransform]);
            //dictionary에 키,값 빼기 
            cardCoroutines.Remove(rectTransform);
        }
        //저장할 코루틴 생성 및 실행
        Coroutine newCoroutin = StartCoroutine(CardMoveSmooth(rectTransform, targetPos, angel, time));
        //전달받은 rectTransform을 키값으로 dictionary에 저장
        cardCoroutines.Add(rectTransform, newCoroutin);
    }
    /// <summary>
    /// 카드 움직임 코루틴 함수
    /// </summary>
    /// <param name="rectTransform">움직일 rectTransform</param>
    /// <param name="targetPos">목표 위치</param>
    /// <param name="angel">묙표 각도</param>
    /// <param name="time">걸릴 시간</param>
    /// <returns></returns>
    IEnumerator CardMoveSmooth(RectTransform rectTransform, Vector3 targetPos, Quaternion angel, float time)
    {
        //움직임을 시작할 시간
        float elapsedTime = 0.0f;
        //시작위치
        Vector3 startPosition = rectTransform.position;
        //시작 회전값
        Quaternion startRotation=rectTransform.rotation;
        //시간 동안 카드 위치 움직이기
        while(elapsedTime < time)
        {
            if(rectTransform == null)
            {
                cardCoroutines.Remove(rectTransform);
                yield break;
            }
            //시작 시간 증가
            elapsedTime += Time.deltaTime;
            //정규화된 시간 값 구하기 시작=0 끝=1
            float t = Mathf.Clamp01(elapsedTime / time);
            //smoothStep 움직임 속도 조절 시작과 끝은 천천히 중간은 빠르게 움직이기
            t = t * t * (3f - 2f * t);
            //목표위치로 t를 기반으로 움직이기
            rectTransform.position = Vector3.Lerp(startPosition, targetPos, t);
            //목표 회전값으로 회전
            rectTransform.rotation = Quaternion.Slerp(startRotation, angel, t);

            yield return null;
        }
        //정확한 위치 받기
        rectTransform.position = targetPos;
        //정확한 회전받기
        rectTransform.rotation = angel;
        //dictionart에서 값 제거
        if (cardCoroutines.ContainsKey(rectTransform))
        {
            cardCoroutines.Remove(rectTransform);
        }
    }
    /// <summary>
    /// 카드를 삭제할 때 이동 코루틴이 실행중이면 해당 코루틴 정지, dictionary에서 삭제하는 함수
    /// </summary>
    /// <param name="rectTrans"></param>
    public void StopCardMove(RectTransform rectTrans)
    {
        if (cardCoroutines.ContainsKey(rectTrans))
        {
            StopCoroutine(cardCoroutines[rectTrans]);
            cardCoroutines.Remove(rectTrans);
        }
    }
}
