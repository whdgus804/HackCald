using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardUseManager : MonoBehaviour
{

    /// <summary>
    /// 카드데이타 베이스 스크립트
    /// </summary>
    CardDataBase cardDataBase;
    [SerializeField] PlayerCore playerCore;
    /// <summary>
    /// 플레이어 관리 스크립트
    /// </summary>
    [SerializeField] CladCore cladCore;
    /// <summary>
    /// 타일 클릭 매니저 스크립트
    /// </summary>
    TileClickManager tileClickManager;
    PlayerHitDamage playerHitDamage;
    [SerializeField] Button cancelButton;
    [SerializeField] CardSelectUI cardSelectUI;
    public delegate void OnNextAction();
    OnNextAction nextAction = null;
    /// <summary>
    /// 현재 사용한 카드의 id 없으면 -1
    /// </summary>
    int nowUsedCardId = -1;
    private void Awake()
    {
        playerHitDamage = GameManager.Instance.PlayerHitDamage;
        tileClickManager= GameManager.Instance.TileClickManager;
        cardDataBase = GameManager.Instance.CardDatabase;
    }
    private void Start()
    {
        if(playerCore == null)
        {
            Debug.LogWarning("플레이어 스크립트가 지정되지 않았습니다");
        }
        if(cladCore == null)
        {
            Debug.LogWarning("클래드 코어가 지정되지 않았습니다");
        }
        if(tileClickManager == null)
        {
            Debug.LogWarning("카드 취소 버튼이 지정되지 않았습니다");
        }
        if (cardSelectUI == null)
        {
            Debug.LogWarning("카드 선택 ui가 지정되지 않았습니다");
        }

    }
    /// <summary>
    /// 카드를 사용하는 함수
    /// </summary>
    /// <param name="cardId"></param>
    public void UseCard(int cardId)
    {
        if(GameManager.Instance.TrunManager.nowTrun != TrunManager.NowTrun.Draft)
        {
            nowUsedCardId= cardId;
            switch (cardId)
            {
                case 100:
                    Shoot(cardId);
                    break;
                case 101:
                    Move(cardId);
                    break;
                case 102:
                    Guard();
                    break;
                case 103:
                    Absorb();
                    break;
                case 104:
                    Catalyst();
                    break;
                case 105:
                    Huginn();
                    break;
                case 106:
                    Reject();
                    break;
                case 107:
                    Storm();
                    break;
                case 110:
                    Shock();
                    break;
                case 111:
                    Bombard();
                    break;
                case 112:
                    EmpyralGrasp();
                    break;
                case 113:
                    Explosion();
                    break;
                case 114:
                    JewelOfVarona();
                    break;
                case 115:
                    Teleport();
                    break;
                case 116:
                    Muninn();
                    break;
                case 117:
                    Tempest();
                    break;
                case 118:
                    MagicAmplification();
                    break;
                case 119:
                    OctspanMirror();
                    break;

                case 130:
                    UseTheExplosion(0);
                    break;
                case 131:
                    UseTheExplosion(1);
                    break;
                case 132:
                    UseTheExplosion(2);
                    break;
                case 133:
                    UseTheExplosion(3);
                    break;
                case 134:
                    UseTheExplosion(4);
                    break;
                case 135:
                    UseTheExplosion(5);
                    break;
                case 136:
                    UseTheExplosion(6);
                    break;
                case 137:
                    UseTheExplosion(7);
                    break;

            }
        }
    }
    /// <summary>
    /// 기본 공격카드 함수
    /// </summary>
    /// <param name="cardID"></param>
    void Shoot(int cardID)
    {
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        OnAttack(cardData.damage);
        UseCardDone();
    }
    /// <summary>
    /// 플레이어 한 칸 이동함수
    /// </summary>
    /// <param name="cardId"></param>
    void Move(int cardId)
    {
        GameManager.Instance.GridManager.OnPlayerMove();
        cancelButton.gameObject.SetActive(true);
        //타일 클릭 관리자에 있는 변수 변경
       
        tileClickManager.usedCardID =cardId;
    }

    /// <summary>
    /// 기본 가드카드 함수
    /// </summary>
    void Guard()
    {
        OnDiscountHitDamage(2);
    }
    /// <summary>
    /// 103번의 공격카드 업소브 함수
    /// </summary>
    void Absorb()
    {
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        //공격후 mp 1 회복
        OnAttack(cardData.damage);
        UseCardDone();
        playerCore.MP++;
        
    }
    /// <summary>
    /// 104번의 보조카드 촉매
    /// </summary>
    void Catalyst()
    {
        //mp+1
        //이번 턴에 마석을 획득했다면 추가로 MP+1
        if (playerCore.buff.getJemTrun)
        {
            playerCore.MP++;
        }
        playerCore.MP++;
        UseCardDone();
    }
    /// <summary>
    /// 105번 카드 후킨 함수
    /// </summary>
    void Huginn()
    {
        //덱 맨위 카드를 보고 덱 가장 맨 위 혹은 가장 아래에 놓는 함수
        if(playerCore.playerDeck.inDeckCards.Count > 0)
        {
            cardSelectUI.OnShowSingleCard(playerCore.playerDeck.inDeckCards[0]);
            cardSelectUI.OnSelectPutDeckButtons();
        }
        UseCardDone();
    }
    /// <summary>
    /// 106번 카드 리젝트 카드 함수
    /// </summary>
    void Reject()
    {
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        //찾은 방향대로 클래드 넉백
        cladCore.GetKonkBack(GetDirectionToTarget(nowUsedCardId));
        OnAttack(cardData.damage);
        UseCardDone();
    }
    /// <summary>
    /// 107번 카드 스톰 함수
    /// </summary>
    void Storm()
    {
        if(playerCore.playerDeck.inDeckCards.Count > 0)
        {
            //덱 맨 위 카드를 공개 후 공격/마법카드면 atk수치 +1
            //현재 카드 받기
            CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
            //덱 맨위에 있는 카드 받기
            CardData deckFirstCard = cardDataBase.GetPlayerCard(playerCore.playerDeck.inDeckCards[0]);
            //ui활성 덱 맨 위 카드 보여주기 
            cardSelectUI.OnShowSingleCard(deckFirstCard.cardID);
            //확인 버튼 활성 
            cardSelectUI.OnCheckButton();
            //만약 덱 맨 위 카드가 공격 혹은 마법 카드인지 확인
            if(deckFirstCard.cardType == CardData.CardType.Attack || deckFirstCard.cardType == CardData.CardType.Magic)
            {
                //데미지 증가후 데미지 주기
                OnAttack(cardData.damage+1);
            }
            else
            {
                //기본 데미지만 주기
                OnAttack(cardData.damage);
            }
        }
        //카드 사용마침
        UseCardDone();
    }
    /// <summary>
    /// 110번  쇼크카드 함수
    /// </summary>
    void Shock()
    {
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        if (playerCore.buff.getJemTrun)
        {
            OnAttack(cardData.damage + 1);
        }
        else
        {
            OnAttack(cardData.damage);
        }
        UseCardDone();
    }
    /// <summary>
    /// 111번 카드 강습 함수
    /// </summary>
    void Bombard()
    {
        //이 카드를 제외하고 이번 턴에 사용하는 공격/마법카드 데미지 +1
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        OnAttack(cardData.damage);
        playerCore.buff.trunAttackBonus += 1;
        UseCardDone();
    }

    /// <summary>
    /// 112번 스카이리치 카드 함수
    /// </summary>
    void EmpyralGrasp()
    {
        //덱 맨위 카드 공개
        //공격 혹은 마법카드면 손패에 추가 할 수 있다
        if(playerCore.playerDeck.inDeckCards.Count > 0)
        {
            CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
            CardData deckFirstCard = cardDataBase.GetPlayerCard(playerCore.playerDeck.inDeckCards[0]);
            cardSelectUI.OnShowSingleCard(deckFirstCard.cardID);
            if(deckFirstCard.cardType == CardData.CardType.Attack || deckFirstCard.cardType == CardData.CardType.Magic)
            {
                cardSelectUI.OnDrawSelectButtons();
            }
            else
            {
                cardSelectUI.OnCheckButton();
            }
            OnAttack(cardData.damage);
        }
        UseCardDone();
    }
    /// <summary>
    /// 113번 익스플로전 카드 함수
    /// </summary>
    void Explosion()
    {
        //사용 마나에 따른 데미지 증가
        List<int> idList = new List<int>();
        foreach(var cardData in cardDataBase.explosionCard)
        {
            idList.Add(cardData.cardID);
        }
        cardSelectUI.nextAction = UseCard;
        cardSelectUI.OnEnableScroll(idList);
        cardSelectUI.UpdateCardUsability();
    }
    void UseTheExplosion(int usedMP)
    {
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        if(usedMP > 5)
        {
            cladCore.GetKonkBack(GetDirectionToTarget(nowUsedCardId));
        }
        OnAttack(cardData.damage);
        UseCardDone(113);
    }
    /// <summary>
    /// 114번 카드 벨로나의 보옥카드 함수
    /// </summary>
    void JewelOfVarona()
    {
        //덱 맨 위카드를 보고 덱중 맨 위 혹은 가장 아래에 넣는다
        //이 카드가 버려진 덱에 있을 경우 사용하는 공격/공격마법 피해 +1
        if(playerCore.playerDeck.inDeckCards.Count > 0)
        {
            cardSelectUI.OnShowSingleCard(playerCore.playerDeck.inDeckCards[0]);
            cardSelectUI.OnSelectPutDeckButtons();
        }
        UseCardDone();
        playerCore.buff.CheckJewelOfVarona();
    }
    /// <summary>
    /// 115번 카드 공간전이
    /// </summary>
    void Teleport()
    {
        //클래드가 없는 칸 중 원하는 칸으로 이동
        GridManager gridManager = GameManager.Instance.GridManager;
        CheckGridTile checkGridTile = GameManager.Instance.CheckGridTile;
        foreach(var grid in gridManager.gridDictionary.Keys)
        {
            gridManager.GridSelectChange(grid, !checkGridTile.CheckOnClad(grid));
        }
        cancelButton.gameObject.SetActive(true);
        tileClickManager.readyToMove = true;
        tileClickManager.usedCardID = nowUsedCardId;
    }
    /// <summary>
    /// 116번 카드 무닌
    /// </summary>
    void Muninn()
    {
        //카드 한장을 뽑는다
        //버린 카드 더미에서 1장을 선택하여 덱 맨위에 놓는다
        playerCore.playerDeck.OnDrawCard();
        if (playerCore.playerDeck.usedCards.Count > 0)
        {
            cardSelectUI.nextAction = SetUpCardToDeckUpper;
            cardSelectUI.OnEnableScroll(playerCore.playerDeck.usedCards);
        }
        UseCardDone();
    }
    /// <summary>
    /// 117번 카드 템페스트
    /// </summary>
    void Tempest()
    {
        //덱맨 위 카드를 확인, 공격 혹은 공격마법카드면 데미지 +1
        if (playerCore.playerDeck.inDeckCards.Count > 0)
        {
            CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
            CardData deckFirstCard = cardDataBase.GetPlayerCard(playerCore.playerDeck.inDeckCards[0]);
            cardSelectUI.OnShowSingleCard(deckFirstCard.cardID);
            cardSelectUI.OnCheckButton();
            if (deckFirstCard.cardType == CardData.CardType.Attack || deckFirstCard.cardType == CardData.CardType.Magic)
            {
                OnAttack(cardData.damage + 1);
            }
            else
            {
                OnAttack(cardData.damage);
            }

        }
        UseCardDone();
    }
    /// <summary>
    /// 118번 카드 
    /// </summary>
    void MagicAmplification()
    {
        //mp+2
        playerCore.MP += 2;
        UseCardDone();
    }
    /// <summary>
    /// 119번카드 야타의 거울
    /// </summary>
    void OctspanMirror()
    {
        //대응: 클래드를 반대방향을 바라보게 한다
        cladCore.OnRotate(DirectionManager.Direction.Back,false);
        nextAction = CheckCladAttackInPlayer;
        StartCoroutine(WaitForeSec(new WaitForSeconds(0.5f)));
    }
    /// <summary>
    /// 현재 클래드의 공격 범위 안에 플레이어가 있는지 확인하는 함수
    /// </summary>
    void CheckCladAttackInPlayer()
    {

        playerHitDamage.HitDamage = playerHitDamage.HitDamage;
        UseCardDone();
    }
    /// <summary>
    /// 해당 카드를 덱 맨위에 넣는 함수
    /// </summary>
    /// <param name="cardId"></param>
    void SetUpCardToDeckUpper(int cardId)
    {
        if (playerCore.playerDeck.usedCards.Contains(cardId))
        {
            playerCore.playerDeck.usedCards.Remove(cardId);
            playerCore.playerDeck.inDeckCards.Insert(0, cardId);
        }
    }
    /// <summary>
    /// 플레이어가 입을 데미지를 감소하는 함수
    /// </summary>
    /// <param name="disCountDamage">감소량</param>
    void OnDiscountHitDamage(int disCountDamage)
    {
        playerHitDamage.HitDamage -= disCountDamage;
    }
    /// <summary>
    /// 클래드를 공격하는 함수
    /// </summary>
    /// <param name="damage">입힐 데미지 사용카드의 효과까지 더함</param>
    void OnAttack(int damage)
    {
        CardData cardData =cardDataBase.GetPlayerCard(nowUsedCardId);
        //패시브로 공격 보너스가 있으면 여기서 더하기

        //Debug.Log($"공격 기본 피해({damage}) 피해 보너스({playerCore.buff.trunAttackBonus})");
        playerCore.Jems += damage + playerCore.buff.trunAttackBonus;
        playerCore.playerAnimation.OnAttack();
        cladCore.cladAnimation.OnHit();
    }
    /// <summary>
    /// 카드 사용을 마치는 함수
    /// </summary>
    void UseCardDone()
    {
        UseCardDone(nowUsedCardId);
    }
    /// <summary>
    /// 카드 사용을 마치는 함수 소모값 감소 및 데미지 등
    /// </summary>
    public void UseCardDone(int cardID)
    {
        if(nowUsedCardId > 0)
        {
            CardData cardData= cardDataBase.GetPlayerCard(nowUsedCardId);
            playerCore.MP -= cardData.mP;
            
            nowUsedCardId = -1;
            if (cancelButton.gameObject.activeSelf)
            {
                cancelButton.gameObject.SetActive(false);
            }
            playerCore.playerDeck.UseCard(cardID);
        }
        else
        {
            Debug.LogError($"{nowUsedCardId}를 id로 가진 카드가 없거나 사용할 수 없습니다");
        }
    }
    /// <summary>
    /// 카드 사용을 취소하는 함수
    /// </summary>
    public void CancleUsedCard()
    {
        GameManager.Instance.HandCardManager.cardDragManager.CancelCardUse(nowUsedCardId);
        GameManager.Instance.GridManager.OnGridReset();
        cancelButton.gameObject.SetActive(false);
        nowUsedCardId = -1;
    }
    DirectionManager.Direction GetDirectionToTarget(int cardID)
    {
        //공격 후 클래드 넉백
        //사용할 변수, 스크립트 받기
        CheckGridTile checkGridTile = GameManager.Instance.CheckGridTile;
        GridRepositionManager gridRepositionManager = GameManager.Instance.GridRepositionManager;
        DirectionManager.Direction direction = DirectionManager.Direction.Front;
        CardData cardData = cardDataBase.GetPlayerCard(nowUsedCardId);
        //상하좌우 플레이어 기준 클래드가 있는 방향 찾기
        for (int i = 0; i < 4; i++)
        {
            //기본 앞
            switch (i)
            {
                case 1:
                    direction = DirectionManager.Direction.Right;
                    break;
                case 2:
                    direction = DirectionManager.Direction.Back;
                    break;
                case 3:
                    direction = DirectionManager.Direction.Left;
                    break;
            }
            //공격 범위 확인
            foreach (var attackPos in cardData.attackRange)
            {
                //클래드가 있으면 변수 조정및 반복문 탈출
                if (checkGridTile.CheckOnClad(gridRepositionManager.RotateGridPos(playerCore.gridPos, attackPos, direction)))
                {
                    return direction;
                }
            }

        }
        Debug.LogError("방향을 찾지 못하였습니다");
        return direction;
    }
    IEnumerator WaitForeSec(WaitForSeconds waitForSeconds)
    {
        yield return waitForSeconds;
        if(nextAction != null)
            nextAction();
        nextAction = null;
    }
    
}
