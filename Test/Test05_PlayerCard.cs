using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test05_PlayerCard : TestBase
{
    [SerializeField] CladCore cladCore;
    [SerializeField] int cardID;
    [SerializeField] CardUIDraw cardUIDraw;
    [SerializeField] PlayerCore playerCore;
    [SerializeField] CardSelectUI cardSelectUI;

    protected override void TestOne(InputAction.CallbackContext context)
    {
        playerCore.playerDeck.OnDrawCard();
        playerCore.MP+=4;
    }
    protected override void TestTwo(InputAction.CallbackContext context)
    {
        GameManager.Instance.TrunManager.RoundStart();
    }
    protected override void TestThree(InputAction.CallbackContext context)
    {
        cladCore.claddeck.OnAction();
    }
    protected override void TestFour(InputAction.CallbackContext context)
    {
        //List<int> cardIDs  = new List<int>();
        //foreach(var card in GameManager.Instance.CardDatabase.eXCardList)
        //{
        //    cardIDs.Add(card.cardID);
        //}
        //cardSelectUI.OnEnableScroll(cardIDs);
    }
}
