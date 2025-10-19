using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardDrag : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    //고유 번호
    //선택, 드래그, 놓기

    /// <summary>
    /// 자식으로 가지는 고유 번호
    /// </summary>
    public int index = -1;
    /// <summary>
    /// 카드 고유 번호
    /// </summary>
    public int cardID = -1;
    /// <summary>
    /// 카드 이미지
    /// </summary>
    public Image image;

    /// <summary>
    /// 카드가 사용가능한지 저장하는 변수
    /// </summary>
    public bool canUseCard = true;
    CardDragManager cardDragManager;
    public RectTransform rectTransform;
    private void Awake()
    {
        cardDragManager = GetComponentInParent<CardDragManager>();
        rectTransform= GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(canUseCard)
            cardDragManager.OnDownCard(eventData, image.sprite,index);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(canUseCard)
            cardDragManager.OnDragCard(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(canUseCard)
            cardDragManager.OnUpCard(eventData,index);
    }
}
