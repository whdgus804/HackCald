using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectUI : MonoBehaviour
{
    /// <summary>
    /// 원본 이미지 오브젝트
    /// </summary>
    [SerializeField] GameObject originalObj;
    /// <summary>
    /// 스크롤 게임 오브젝트
    /// </summary>
    [SerializeField] GameObject scrollObj;
    public GameObject singleCard;
    /// <summary>
    /// 덱에 넣는 선택지 버튼
    /// </summary>
    public GameObject putDeckButtons;
    /// <summary>
    /// 카드 이미지 단독으로 잠깐 보여주거나 덱에 어떻게 넣을지 선택지와 함께 보여준다
    /// </summary>
    public Image cardImage;
    /// <summary>
    /// 확인 버튼오브젝트
    /// </summary>
    public GameObject checkButton;
    /// <summary>
    /// 카드를 뽑을 지 다시 되돌릴 지 선택 버튼
    /// </summary>
    public GameObject drawSelectButtons;
    /// <summary>
    /// 카드 ui를 넣을 부모 트랜스폼
    /// </summary>
    [SerializeField] Transform contentTrans;
    [SerializeField] ShowCardUI singleCardUI;
    public PlayerCore playerCore;
    /// <summary>
    /// 카드를 고른 다음 함수를 저장할 데리게이트
    /// </summary>
    /// <param name="cardID"></param>
    public delegate void OnNextAction(int cardID);
    public OnNextAction nextAction;
    /// <summary>
    /// 카드 비활성화 색을 가진 머터리얼
    /// </summary>
    [SerializeField] Material disableMat;

    public bool nowSelecting = false;

    private void Start()
    {
        if(playerCore == null)
        {
            Debug.LogWarning("플레이어 스크립트가 지정되지 않았습니다");
        }
    }

    /// <summary>
    /// 받은 카드 id리스트를 받고 화면에 카드들을 보여주는 오브젝트를 활성화하는 함수
    /// </summary>
    /// <param name="cardsList"></param>
    public void OnEnableScroll(List<int> cardsList)
    {
        nowSelecting= true;
        //리스트를 받고 contentTrans자식으로 originalObj를 생성
        //스프라이트 지정
        foreach(Transform t in contentTrans)
        {
            Destroy(t.gameObject);
        }
        //필요한 스크립트, 변수 받기
        GameManager.Instance.GridManager.canSelectSlot = false;
        CardDataBase cardDataBase = GameManager.Instance.CardDatabase;
        CardData cardData = null;
        Image image = null;
        ScrollCardUI scrollCardUI = originalObj.GetComponent<ScrollCardUI>();
        //변수 지정
        scrollCardUI.cardSelectUI = this;
        foreach(var cardID in cardsList)
        {
            //카드 데이터 받기
            cardData = cardDataBase.GetPlayerCard(cardID);
            //이미지 지정
            image=originalObj.GetComponent<Image>();
            //스프라이트 지정
            image.sprite = cardData.cardSPrite;
            //id 지정
            scrollCardUI.cardID = cardID;
            //오브젝트 생성
            Instantiate(originalObj, contentTrans);
        }
        //오브젝트 생성
        scrollObj.SetActive(true);
    }
    /// <summary>
    /// 카드 id를 받고 화면에 띄워주는 함수
    /// 추가로 버튼을 띄워주는 함수랑 같이 사용해함
    /// </summary>
    /// <param name="cardID"></param>
    public void OnShowSingleCard(int cardID)
    {
        nowSelecting= true;
        GameManager.Instance.GridManager.canSelectSlot = false;
        singleCardUI.OnShowSingleCard(cardID);
    }
    public void OnSelectPutDeckButtons()
    {
        singleCardUI.OnSelectPutDeckButtons();
    }
    public void OnCheckButton()
    {
        singleCardUI.OnCheckButton();
    }
    public void OnDrawSelectButtons()
    {
        singleCardUI.OnDrawSelectButtons();
    }
    /// <summary>
    /// 현재 ui가 보여주고 있는 카드중 플레이어 마나를 기반으로 사용 불/가능을 나타내는 함수
    /// </summary>
    public void UpdateCardUsability()
    {
        //스크립트 받기
        ScrollCardUI scrollCardUI;
        CardDataBase cardDataBase = GameManager.Instance.CardDatabase;
        Image image;
        CardData cardData;
        foreach (Transform chile in contentTrans)
        {
            //스크립트 지정
            scrollCardUI=chile.GetComponent<ScrollCardUI>();
            //카드 데이터 받기
            cardData = cardDataBase.GetPlayerCard(scrollCardUI.cardID);
            if(cardData == null)
            {
                Debug.LogError($"{chile.gameObject.name}에 찾아야할 컴포넌트({cardData})가 없습니다");
                return;
            }
            //플레이어의 마나보다 많으면 카드 비활성화
            if(playerCore.MP < cardData.mP)
            {
                //이미지 변수 저장
                image = chile.GetComponent<Image>();
                if(image == null)
                {
                    Debug.LogError($"{chile.gameObject.name}에 찾아야할 컴포넌트({image})가 없습니다");
                    return;
                }
                //색 변경
                image.color = disableMat.color;
                //선택 불가로 변경
                image.raycastTarget = false;
            }
        }
    }
    /// <summary>
    /// 카드를 선택 했을때 실행 함수
    /// </summary>
    /// <param name="cardID"> 해당 카드가 갖고있는 카드 id</param>
    public void OnSelectCard(int cardID)
    {
        //스크롤 오브젝트 초기화함수 실행 
        DoneCardSelect();
        //다음 함수 실행
        SelectedCard(cardID);
        nowSelecting = false;
    }
    /// <summary>
    /// 선택 완료 후 ui를 비활성화하는 함수
    /// </summary>
    public void DoneCardSelect()
    {
        GameManager.Instance.GridManager.canSelectSlot = true;
        if (putDeckButtons.activeSelf)
        {
            singleCard.SetActive(false);
            putDeckButtons.SetActive(false);
        }else if (checkButton.activeSelf)
        {
            singleCard.SetActive(false);
            checkButton.SetActive(false);
        }else if (drawSelectButtons.activeSelf)
        {
            drawSelectButtons.SetActive(false);
            singleCard.SetActive(false);
        }else if (scrollObj.activeSelf)
        {
            scrollObj.SetActive(false);
        }
    }
    /// <summary>
    /// 카드 선택후 다음 함수 실행
    /// </summary>
    /// <param name="cardId"></param>
    void SelectedCard(int cardId)
    {
        if(nextAction != null)
        {
            OnNextAction nA= nextAction;
            nextAction = null;
            nA(cardId);
            
        }
        else
        {
            Debug.LogWarning("지정된 함수가 없습니다");
        }
        //nextAction = null;
    }
}
