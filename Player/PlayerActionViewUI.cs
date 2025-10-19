using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerActionViewUI : MonoBehaviour
{
    [SerializeField] float moveTime=3;
    [SerializeField] RectTransform playerTransform;
    [SerializeField] RectTransform cladTranform;
    [SerializeField] RectTransform playerTargetPosition;
    [SerializeField] RectTransform cladTargetPosition;

    Vector3 playerUIOriginalPos;
    Vector3 cladUIOriginalPos;
    private void OnEnable()
    {
        OnViewStart(true);
        GameManager.Instance.GridManager.canSelectSlot = false;
    }
    private void OnDisable()
    {
        if (Application.isPlaying)
        {
            GameManager.Instance.GridManager.canSelectSlot = true;
        }
    }
    /// <summary>
    /// 플레이어 액션 ui클래드 액션 ui를 위치를 이동시키는 함수
    /// </summary>
    /// <param name="moveToTarget">활성화여부</param>
    public void OnViewStart(bool moveToTarget)
    {
        StopAllCoroutines();
        StartCoroutine(OnUIMoveToTarget(moveToTarget));
    }
    private void Start()
    {
        playerUIOriginalPos = playerTransform.position;
        cladUIOriginalPos = cladTranform.position;
    }
    IEnumerator OnUIMoveToTarget(bool onTarget)
    {
        float elapsedTime = 0.0f;
        float t = 0;
        Vector3 nowPlayerPosition = playerTransform.position;
        Vector3 nowCladPosition = cladTranform.position;
        Vector3 pTarget;
        Vector3 cTarget;
        if (onTarget)
        {
            pTarget = playerTargetPosition.position;
            cTarget = cladTargetPosition.position;
        }
        else
        {
            pTarget = playerUIOriginalPos;
            cTarget = cladUIOriginalPos;
        }
            while (elapsedTime < moveTime)
            {
                elapsedTime += Time.deltaTime;
                t = Mathf.Clamp01(elapsedTime / moveTime);
                t = t * t * (3f - 2f * t);
                playerTransform.position = Vector3.Lerp(nowPlayerPosition, pTarget, t);
                cladTranform.position = Vector3.Lerp(nowCladPosition,cTarget, t);
                yield return null;
            }
        playerTransform.position = pTarget;
        cladTranform.position = cTarget;
        if (!onTarget)
            transform.parent.gameObject.SetActive(false);

    }
}
