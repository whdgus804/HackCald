using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDeck : MonoBehaviour
{
    
    /// <summary>
    /// 덱에 있는 카드
    /// </summary>
    public List<int> inDeckCards=new List<int>();
    /// <summary>
    /// 손에 있는카드 리스트
    /// </summary>
    public List<int> handCards=new List<int>();
    /// <summary>
    /// 사용한 카드 리스트
    /// </summary>
    public List<int> usedCards=new List<int>();
    /// <summary>
    /// 교환가능한 카드 리스트
    /// </summary>
    [SerializeField] List<int> changeCards=new List<int>();

    CardDataBase cardDataBase;
    [SerializeField]PlayerCore playerCore;
    HandCardManager handCardManager;
    private void Awake()
    {
        cardDataBase = GameManager.Instance.CardDatabase;
        foreach(CardData cardData in cardDataBase.eXCardList)
        {
            changeCards.Add(cardData.cardID);
        }
        handCardManager=GameManager.Instance.HandCardManager;
    }
    
    /// <summary>
    /// 비어 있는 덱을 섞는 함수
    /// </summary>
    public void ReDeck()
    {
        //1 버려진 덱과 교환 가능 덱중 1택하여 서로 교환
        //2 교환 후 버려진 덱을 섞은 후 사용할 덱에 전부 추가
        //3 cp증가
        if(usedCards.Count > 0)
        {
            playerCore.cardSelectUI.nextAction = ShowUsedCardDeck;
            playerCore.cardSelectUI.OnEnableScroll(changeCards);
            playerCore.CP++;

        }
        else
        {
            //버려진 카드가 없으면(맨 처음 덱 받는 중이면)
            //기본 카드를 모두 버려진 덱에 넣기
            foreach (var card in cardDataBase.cardDatasList)
            {
                usedCards.Add(card.cardID);
            }
            //카드 한 장 받기
            cardDataBase.cardDatasList = null;
            playerCore.cardSelectUI.nextAction = OnChangeCardFirst;
            playerCore.cardSelectUI.OnEnableScroll(changeCards);
        }

    }
    void ShowUsedCardDeck(int cardId)
    {
        OnChangeCardInDeck(cardId);
        playerCore.cardSelectUI.nextAction = OnChangeCardInDeck;
        playerCore.cardSelectUI.OnEnableScroll(usedCards);
    }
    void OnChangeCardFirst(int cardID)
    {
        changeCards.Remove(cardID);
        inDeckCards.Add(cardID);
        OnSuffle();
        //OnDrawCard();
    }
    /// <summary>
    /// 교환 덱과사용한 덱을 서로 카드를 교환 하는 함수
    /// </summary>
    /// <param name="cardID"></param>
    void OnChangeCardInDeck(int cardID)
    {
        if (changeCards.Contains(cardID))
        {
            changeCards.Remove(cardID);
            inDeckCards.Add(cardID);
            
        }
        else
        {
            usedCards.Remove(cardID);
            changeCards.Add(cardID);
            OnSuffle();
            OnDrawCard();

        }
    }
    
    public void OnDrawCard()
    {
        if(inDeckCards.Count < 1)
        {
            ReDeck();
            //Debug.LogWarning("아직 개발 중입니다");
            //이 함수를 델리게이트로 저장한 후 플레이어가 카드 선택이 끝나면 이 함수 실행
            return;
        }
        handCards.Add(inDeckCards[0]);
        handCardManager.cardUIDraw.OnDrawCard(inDeckCards[0]);
        inDeckCards.RemoveAt(0);
    }
    /// <summary>
    /// 카드 번호를 지정받고 해당 카드를 뽑는 함수
    /// </summary>
    /// <param name="cardID"></param>
    public void OnDrawCard(int cardID)
    {
        inDeckCards.Insert(0, cardID);
        OnDrawCard();
    }
    void OnSuffle()
    {
        inDeckCards.AddRange(usedCards);
        inDeckCards=SuffleDeck(inDeckCards);
        usedCards.Clear();
    }
    // <summary>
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
    public void UseCard(int cardID)
    {
        if (handCards.Contains(cardID))
        {
            handCards.Remove(cardID);
            usedCards.Add(cardID);
        }
        else
        {
            //Debug.LogWarning("손에 없는 카드를 사용했습니다");
        }
    }
    /// <summary>
    /// 덱에서 카드 한 장을 뽑고 손 패중 한 장을 덱에 내려놓는 함수
    /// </summary>
    public void DrawCardAndPutACardDeck()
    {
        OnDrawCard();
        playerCore.cardSelectUI.nextAction = PutADeckCard; 
        playerCore.cardSelectUI.OnEnableScroll(handCards);
    }
    void PutADeckCard(int cardID)
    {
        handCards.Remove(cardID);
        inDeckCards.Insert(0, cardID);
        handCardManager.cardArrange.RemoveCard(cardID);
    }
}
