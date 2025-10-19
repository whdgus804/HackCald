using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowCardUI : MonoBehaviour
{
    [SerializeField] CardSelectUI cardSelectUI;
    int cardID = -1;
    /// <summary>
    /// 카드 id를 받고 화면에 띄워주는 함수
    /// 추가로 버튼을 띄워주는 함수랑 같이 사용해함
    /// </summary>
    /// <param name="cardID"></param>
    public void OnShowSingleCard(int cardID)
    {
        this.cardID = cardID;
        CardDataBase cardDataBase = GameManager.Instance.CardDatabase;
        CardData cardData = cardDataBase.GetPlayerCard(cardID);
        cardSelectUI.cardImage.sprite = cardData.cardSPrite;
        cardSelectUI.singleCard.SetActive(true);
    }
    /// <summary>
    /// 덱 맨 위 혹은 아래에 넣는 버튼ui활성 함수
    /// </summary>
    public void OnSelectPutDeckButtons()
    {
        cardSelectUI.putDeckButtons.SetActive(true);
    }
    public void OnCheckButton()
    {
        cardSelectUI.checkButton.SetActive(true);
    }
    public void PutOnDeck()
    {
        if (cardSelectUI.playerCore.playerDeck.inDeckCards[0] != cardID)
        {
            cardSelectUI.playerCore.playerDeck.inDeckCards.Remove(cardID);
            cardSelectUI.playerCore.playerDeck.inDeckCards.Insert(0,cardID);
        }
        cardSelectUI.DoneCardSelect();
    }
    public void PutUnderDeck()
    {
        cardSelectUI.playerCore.playerDeck.inDeckCards.Remove(cardID);
        cardSelectUI.playerCore.playerDeck.inDeckCards.Add(cardID);
        cardSelectUI.DoneCardSelect();
    }
    public void OnDrawSelectButtons()
    {
        cardSelectUI.drawSelectButtons.SetActive(true);
    }
    public void OnDraw()
    {
        cardSelectUI.playerCore.playerDeck.OnDrawCard();
        cardSelectUI.DoneCardSelect();
    }
    public void RetrunToDeck()
    {
        cardSelectUI.DoneCardSelect();
    }
}
