using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDataBase : MonoBehaviour
{
    [SerializeField] CardData secretCardData;
    /// <summary>
    /// 인스펙터 창에서 지정해야하는 카드 데이터를 저장할 리스트
    /// </summary>
    public List<CardData> cardDatasList = new List<CardData>();

    public List<CardData> eXCardList = new List<CardData>();

    public List<CardData> explosionCard=new List<CardData>();
    /// <summary>
    /// 카드를 id와 데이터를 한 쌍으로 저장할 dictionary변수
    /// </summary>
    Dictionary<int,CardData> cardDataDictionary = new Dictionary<int,CardData>();

    private void Awake()
    {
        foreach (var cardData in cardDatasList)
        {
            if (cardDataDictionary.ContainsKey(cardData.cardID))
            {
                Debug.LogError("중복된 카드가 혹은 중복된 아이디를 가진 카드가 리스트에 있습니다");
                return;
            }
            cardDataDictionary.Add(cardData.cardID, cardData);
        }
        foreach(var cardData in eXCardList)
        {
            if (cardDataDictionary.ContainsKey(cardData.cardID))
            {
                Debug.LogError("중복된 카드가 혹은 중복된 아이디를 가진 카드가 리스트에 있습니다");
                return;
            }
            cardDataDictionary.Add(cardData.cardID, cardData);
        }
        foreach(var cardData in explosionCard)
        {
            if(cardDataDictionary.ContainsKey(cardData.cardID))
            {
                Debug.LogError("중복된 카드가 혹은 중복된 아이디를 가진 카드가 리스트에 있습니다");
                return;
            }
            cardDataDictionary.Add(cardData.cardID, cardData);
        }
        cardDataDictionary.Add(secretCardData.cardID, secretCardData);
    }
    /// <summary>
    /// 카드 id를 이용해 카드 데이터를 반환하는 함수
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public CardData GetPlayerCard(int id)
    {
        if (cardDataDictionary.ContainsKey(id))
        {
            return cardDataDictionary[id];
        }
        else
        {
            Debug.LogError($"{id}를 가진 카드가 없습니다");
            return null;
        }
    }
    
}
