using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandCardManager : MonoBehaviour
{
    /// <summary>
    /// 카드 정렬 스크립트
    /// </summary>
    public CardArrange cardArrange;
    /// <summary>
    /// 카드 정렬 코루틴 스크립트
    /// </summary>
    public CardArrangeCoroutine cardArrangeCoroutine;
    /// <summary>
    /// 카드 드래그 매니저 스크립트
    /// </summary>
    public CardDragManager cardDragManager;
    /// <summary>
    /// 카드 비/활성 스크립트
    /// </summary>
    public CardEnabler cardEnabler;
    /// <summary>
    /// 카드 ui관련 카드를 뽑는 스크립트
    /// </summary>
    public CardUIDraw cardUIDraw;
}
