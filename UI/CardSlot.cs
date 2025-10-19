using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    /// <summary>
    /// 슬롯의 원래 위치
    /// </summary>
    [SerializeField] Vector3 originalPos;
    /// <summary>
    /// 움직일 목표위치
    /// </summary>
    [SerializeField] Vector3 targetPosition;
    /// <summary>
    /// 이동까지 걸릴 시간
    /// </summary>
    [SerializeField] float moveTime;
    [SerializeField]Image cardImage;
    [SerializeField] DraftManager draftManager;
    [SerializeField] Button cancleButton;

    private void OnEnable()
    {
        cardImage.enabled = false;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(Move(targetPosition));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(Move(originalPos));
    }
    public void OnCard(int cardID)
    {
        CardData cardData = GameManager.Instance.CardDatabase.GetPlayerCard(cardID);
        cardImage.sprite = cardData.cardSPrite;
        if(cardID > 900)
        {
            cardID = draftManager.playerCore.playerDeck.inDeckCards[0];   
            draftManager.playerCore.playerDeck.inDeckCards.Remove(cardID);
            cancleButton.interactable= false;
        }
        else
        {
            if(draftManager.SlotCardID > 0)
            {
                draftManager.playerCore.playerDeck.OnDrawCard(draftManager.SlotCardID);
                draftManager.SlotCardID = -1;
            }
            draftManager.playerCore.playerDeck.handCards.Remove(cardID);
            cancleButton.interactable = true;
        }
        draftManager.SlotCardID = cardID;
        cardImage.enabled = true;
    }
    IEnumerator Move(Vector3 targetPos)
    {
        //저장할 시간
        float elapsedTime = 0.0f;
        Vector3 thisPosition=transform.localPosition;
        //정해진 시간안에 회전
        while (elapsedTime < moveTime)
        {
            //시간 추가
            elapsedTime += Time.deltaTime;
            //시간 정규화
            float t = Mathf.Clamp01(elapsedTime / moveTime);
            //smoothStep
            t = t * t * (3f - 2f * t);
            transform.localPosition = Vector3.Lerp(thisPosition, targetPos, t);
            
            yield return null;
        }
        transform.localPosition = targetPos;
    }
    public void OnCancle()
    {
        cardImage.enabled = false;
        draftManager.playerCore.playerDeck.OnDrawCard(draftManager.SlotCardID);
        draftManager.SlotCardID = -1;
        cancleButton.interactable = false;
    }
}
