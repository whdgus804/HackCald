using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScrollCardUI : MonoBehaviour,IPointerClickHandler
{
    public int cardID=-1;
    public CardSelectUI cardSelectUI;
    
    public void OnPointerClick(PointerEventData eventData)
    {
        cardSelectUI.OnSelectCard(cardID);
    }

}
