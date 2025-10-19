using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerCoroutine : MonoBehaviour
{
    [SerializeField] PlayerCore playerCore;
    public void OnMove(Vector2Int gridPos)
    {
        GridSlot grid = GameManager.Instance.GridManager.GetGrid(gridPos);
        Vector3 targetPos = grid.transform.position;
        targetPos.y = 5;
        StopAllCoroutines();
        StartCoroutine(OnMoveCoroutin(targetPos));
    }
    public void OnMove(Vector3 position)
    {
        StopAllCoroutines();
        position.y = 5;
        StartCoroutine(OnMoveCoroutin(position));
    }
    IEnumerator OnMoveCoroutin(Vector3 targetPos)
    {
        //움직임을 시작할 시간
        float elapsedTime = 0.0f;
        //시작위치
        Vector3 startPosition = transform.position;
        //시작 회전값
        while (elapsedTime < playerCore.moveTime)
        {
            //시작 시간 증가
            elapsedTime += Time.deltaTime;
            //정규화된 시간 값 구하기 시작=0 끝=1
            float t = Mathf.Clamp01(elapsedTime / playerCore.moveTime);
            //smoothStep 움직임 속도 조절 시작과 끝은 천천히 중간은 빠르게 움직이기
            t = t * t * (3f - 2f * t);
            //목표위치로 t를 기반으로 움직이기
            transform.position = Vector3.Lerp(startPosition, targetPos, t);
            yield return null;
        }

        //정확한 위치 받기
        transform.position = targetPos;
        playerCore.playerAnimation.OnMove(false);
    }
}
