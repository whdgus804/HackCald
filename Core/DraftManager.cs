using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DraftManager : MonoBehaviour
{
    
    //해당 턴 시작 시 플레이어는 카드 손패가 세 장이 될때까지 카드 뽑기
    //클래드 두 번째 행동을 빼고 보여주기
    //대기 슬롯에 저장된 카드 손으로 가져오기
    //카드 한 장을 드르프트 칸에 내려놓기
    TrunManager trunManager;
    /// <summary>
    /// 손패 캔버스
    /// </summary>
    [SerializeField] Canvas handCardCanvase;
    /// <summary>
    /// 클래드 행동 이미지들
    /// </summary>
    [SerializeField] Image[] cladActionImages;

    /// <summary>
    /// 드레프트 턴 종료 버튼 
    /// </summary>
    [SerializeField] Button nextActButton;
    /// <summary>
    /// 플레이어가 차례를 선택 유무를 저장할 변수
    /// </summary>
    public bool onPlayerTrun = false;
    /// <summary>
    /// 플레이어 관리 스크립트
    /// </summary>
    [HideInInspector]public PlayerCore playerCore;
    /// <summary>
    /// 플레이어가 선택한 차례를 저장할 변수
    /// </summary>
    int slotIndex = -1;
    CardSelectUI cardSelectUI;
    [SerializeField] GameObject obj;
    ActionSequenceUI actionSequenceUI;
    public int SlotIndx
    {
        get => slotIndex;
        set
        {
            slotIndex = value;
            //Debug.Log($"플레이어 차례 {slotIndex}");
            if (slotCardID > 0)
            {
                nextActButton.interactable = true;
            }
            else
            {

                nextActButton.interactable = false;
            }
        }
    }

    int slotCardID = -1;
    public int SlotCardID
    {
        get => slotCardID;
        set
        {
            slotCardID = value;
            if (onPlayerTrun)
            {
                nextActButton.interactable = true;
            }
        }
    }
    private void Awake()
    {
        trunManager = GameManager.Instance.TrunManager;
        playerCore = FindAnyObjectByType<PlayerCore>();
        cardSelectUI =FindAnyObjectByType<CardSelectUI>();
        actionSequenceUI = FindAnyObjectByType<ActionSequenceUI>();
    }



    /// <summary>
    /// 맨처음 드래프트 턴 시작 함수
    /// </summary>
    public void StartFirstTrun()
    {
        Draft();
        GameManager.Instance.HandCardManager.cardUIDraw.OnDrawCard(999);
    }
    /// <summary>
    /// 드레프트 턴 시작 시 공통으로 실행될 함수
    /// </summary>
    void Draft()
    {

        if (slotCardID > 0)
        {
            playerCore.playerDeck.OnDrawCard(slotCardID);
        }
        //변수 초기화
        GameManager.Instance.HandCardManager.cardArrange.CheckCardAndEnableSet();
        onPlayerTrun = false;

        slotIndex = -1;
        slotCardID = -1;
        GameManager.Instance.GridManager.canSelectSlot = false;
        nextActButton.interactable = false;
        GameManager.Instance.GridManager.canSelectSlot = false;
        handCardCanvase.sortingOrder = 210;
        CladCardDataBase cladCardDataBase = GameManager.Instance.CladCardDatabase;
        CladCardData cladCardData;
        if(trunManager.cladCore.claddeck.attackCard.Count < 1)
        {
            trunManager.cladCore.claddeck.DrawCard();
        }
        if (trunManager.nowGameEnd)
        {
            obj.SetActive(false);
            return;
        }
        obj.gameObject.SetActive(true);
        for (int i = 0; i < cladActionImages.Length; i++)
        {
            if (i != 1)
            {
                cladCardData = cladCardDataBase.GetCladCardData(trunManager.cladCore.claddeck.attackCard[i]);
                cladActionImages[i].sprite = cladCardData.sprite;
                actionSequenceUI.cladActions[i].sprite = cladCardData.sprite;
            }
        }
    }
    /// <summary>
    /// 드래프트 턴 시작 함수
    /// 플레이어의 손패가 3장이 될때까지 뽑는다
    /// </summary>
    public void DraftTrunStart()
    {
        Draft();
        //Debug.Log("드래프트 시작");
        for(int i = trunManager.playerCore.playerDeck.handCards.Count; i < 4; i++)
        {
            trunManager.playerCore.playerDeck.OnDrawCard();

        }

    }
    public void OnRountStartButton()
    {
        for (int i = trunManager.playerCore.playerDeck.handCards.Count; i < 3; i++)
        {
            playerCore.playerDeck.OnDrawCard();
        }
       
        if (onPlayerTrun && slotCardID > 0)
        {
            switch (slotIndex)
            {
                case 0:
                    //카드 한장 뽑기
                    playerCore.playerDeck.OnDrawCard();
                    break;
                case 1:
                    playerCore.MP++;
                    //mp++
                    break;
                case 2:
                    playerCore.playerDeck.DrawCardAndPutACardDeck();
                    //카드 한 장 뽑고 한장 덱에 올려놓기
                    break;
                case 3:
                    GameManager.Instance.GridManager.OnPlayerMove();
                    //이동 한 칸 
                    break;
            }
        }
        if (slotIndex == 0 || slotIndex == 1)
            EndTrun();
        else
            MoveOrDrawCard();
    }
    void EndTrun()
    {
        trunManager.SetPlayerTrun(slotIndex);
        obj.SetActive(false);
        GameManager.Instance.GridManager.canSelectSlot = true;
        handCardCanvase.sortingOrder = 0;
    }
    void MoveOrDrawCard()
    {
        GameManager.Instance.HandCardManager.cardArrange.CardEnableSetBool(false);
        handCardCanvase.sortingOrder = 0;
        obj.SetActive(false);
        StopAllCoroutines();
        StartCoroutine(Wait());
    }
    IEnumerator Wait()
    {
        TileClickManager tileClickManager = GameManager.Instance.TileClickManager;
        WaitUntil waitUntil;
        if (tileClickManager.readyToMove)
        {
            waitUntil = new WaitUntil(() => !tileClickManager.readyToMove);
        }
        else
        {
            waitUntil = new WaitUntil(() => !cardSelectUI.nowSelecting);
        }
        yield return waitUntil;
        EndTrun();

    }
}
