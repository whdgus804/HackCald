using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CladCardDataBase : MonoBehaviour
{
    [SerializeField]List<CladCardData> cards;

    Dictionary<int, CladCardData> cladCardData = new Dictionary<int, CladCardData>();

    private void Awake()
    {
        foreach (CladCardData card in cards)
        {
            cladCardData[card.id] = card;
        }
        cards = null;
    }

    /// <summary>
    /// 클래드 카드 데이타를 반환하는 함수
    /// </summary>
    /// <param name="id">카드 id</param>
    /// <returns></returns>
    public CladCardData GetCladCardData(int id)
    {
        if (cladCardData.ContainsKey(id))
        {
            return cladCardData[id];
        }
        Debug.LogError($"{id}를 가진 클래드 카드가 없습니다");
        return null;
    }
    /// <summary>
    /// 현재 페이즈에 따라 클레드 카드 덱을 보충하는 함수
    /// </summary>
    public List<int> GetCladCard()
    {
        List<int> deck = new List<int>();
        switch (GameManager.Instance.TrunManager.Phase)
        {
            case 1:
                //100번대 카드 저장
                foreach(var cardData in cladCardData)
                {
                    if (cardData.Key > 199)
                        break;
                    deck.Add(cardData.Key);
                }
                break;
            case 2:
                //200번대 카드까지 저장
                foreach (var cardData in cladCardData)
                {
                    if (cardData.Key > 299)
                        break;
                    deck.Add(cardData.Key);
                }
                break;
            case 3:
                //모든 카드id저장
                foreach (var cardData in cladCardData)
                {
                    deck.Add(cardData.Key);
                }
                break;
        }

        return SuffleDeck(deck);
    }
    /// <summary>
    /// 리스트를 섞는 함수
    /// </summary>
    /// <param name="deck"></param>
    /// <returns></returns>
    List<int> SuffleDeck(List<int> deck)
    {
        //리스트 섞기
        for (int i = 0; i < deck.Count; i++)
        {
            int temp = deck[i];
            int randIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randIndex];
            deck[randIndex] = temp;
        }
        return deck;
    }
}
