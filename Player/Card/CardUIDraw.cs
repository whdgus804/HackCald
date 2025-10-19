using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardUIDraw : MonoBehaviour
{
    /// <summary>
    /// 카드 정보데이타 베이스
    /// </summary>
    CardDataBase cardDataBase;

    /// <summary>
    /// 카드 프리팹
    /// </summary>
    [SerializeField] GameObject cardPrefab;
    [SerializeField] Transform cardSpawnPos;
    private void Awake()
    {
        cardDataBase = GameManager.Instance.CardDatabase;
    }
    public void OnDrawCard(int cardId)
    {
        CardData data= cardDataBase.GetPlayerCard(cardId);

        CardDrag cardDrag = cardPrefab.GetComponent<CardDrag>();
        cardDrag.cardID = data.cardID;
        cardDrag.image.sprite = data.cardSPrite;

        Instantiate(cardPrefab, cardSpawnPos.position, Quaternion.identity, transform);
    }

}
