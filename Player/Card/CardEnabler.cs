using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardEnabler : MonoBehaviour
{
    /// <summary>
    /// 플레이어 스크립트
    /// </summary>
    PlayerCore playerCore;
    /// <summary>
    /// 카드 데이터 스크립트
    /// </summary>
    CardDataBase cardData;
    CheckGridTile checkGridTile;
    TrunManager trunManager;
    private void Awake()
    {
        cardData = GameManager.Instance.CardDatabase;
        playerCore = FindAnyObjectByType<PlayerCore>();
        checkGridTile = GameManager.Instance.CheckGridTile;
        trunManager = GameManager.Instance.TrunManager;
    }
    public void CardEnableSetBool(List<CardDrag> cards, bool enable)
    {
        
        foreach (CardDrag card in cards)
        {
            card.canUseCard = enable;
            EnableDisableCard(card, card.canUseCard);
        }
    }
    /// <summary>
    /// 카드가 사용가능한지 확인하는 함수
    /// </summary>
    /// <param name="cards"></param>
    public void CheckCard(List<CardDrag> cards)
    {
        if(trunManager.nowTrun == TrunManager.NowTrun.Draft)
        {
            foreach(CardDrag card in cards)
            {
                card.canUseCard= true;
                EnableDisableCard(card, card.canUseCard);
            }
            return;
        }
        if(trunManager.nowTrun == TrunManager.NowTrun.Clad)
        {
            foreach (CardDrag card in cards)
            {
                card.canUseCard = false;
                EnableDisableCard(card, card.canUseCard);
            }
            return;
        }
        //카드가 사용가능한지 확인
        foreach (CardDrag card in cards)
        {
            //사용가능으로 변수 초기화
            card.canUseCard = true;
            CardData data= cardData.GetPlayerCard(card.cardID);
            if (trunManager.nowTrun != TrunManager.NowTrun.Recting)
            {
                //마나가 플레이어가 가진 마나보다 많으면 변수 변경
                if (data.mP > playerCore.MP)
                {
                    card.canUseCard = false;

                }else if (data.cardType == CardData.CardType.Attack || data.cardType==CardData.CardType.Magic)
                {
                    //변수 변겅(공격 가능한 카드만 활성)
                    card.canUseCard = false;
                    //스크립트 지정 타일 회전 스크립트
                    GridRepositionManager gridRepositionManager = GameManager.Instance.GridRepositionManager;
                    //회전 변수 지정
                    DirectionManager.Direction direction = DirectionManager.Direction.Front;
                    for(int i = 0 ; i < 4; i++)
                    {
                        switch (i)
                        {
                            case 1:
                                direction = DirectionManager.Direction.Right;
                                break;
                            case 2: direction = DirectionManager.Direction.Back;
                                break;
                            case 3: direction = DirectionManager.Direction.Left;
                                break;
                        }
                        //공격 범위 내에 클래드가 있는지 확인
                        foreach(var grid in data.attackRange)
                        {
                            //공격범위에 클래드가 있는 지 확인
                            if (checkGridTile.CheckOnClad(gridRepositionManager.RotateGridPos(playerCore.gridPos, grid, direction)))
                            {
                                card.canUseCard= true;
                                break;
                            }
                        }
                    }
                }else if(data.cardType == CardData.CardType.React)
                {
                    card.canUseCard = false;
                }
            }
            else
            {
                if(data.cardType != CardData.CardType.React || data.mP > playerCore.MP)
                {
                    card.canUseCard = false;
                }
                else
                {
                    card.canUseCard = true;
                }
            }

            //턴에 맞지 않으면 (플레이어 턴에 대응 카드, 대응 턴에 대응 외 카드)



            EnableDisableCard(card,card.canUseCard);
        }
    }

    /// <summary>
    /// 카드를 비/활성하는 함수
    /// </summary>
    /// <param name="card">카드가 가지고 있는 스크립트</param>
    /// <param name="enable">활성 여부</param>
    void EnableDisableCard(CardDrag card,bool enable)
    {
        if (enable)
        {
            card.image.color = Color.white;
        }
        else
        {
            card.image.color = Color.gray;
        }
    }
}
