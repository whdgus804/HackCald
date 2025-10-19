using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragManager : MonoBehaviour
{
    //가장 위에 렌더링될 캔버스 받기
    //드래그 오브젝트를 해당 캔버스에 생성
    //드래그 시 위치 전달
    //놓을때 값 처리

    /// <summary>
    /// 카드 사용 구역 이미지
    /// </summary>
    [SerializeField] Image cardUseAreaImage;
    /// <summary>
    /// 카드 사이즈
    /// </summary>
    [SerializeField] Vector2 cardSize = new Vector2(300f, 380f);
    /// <summary>
    /// 적을 조준하는 게임 오브젝트의 rectTransform
    /// </summary>
    [SerializeField] RectTransform aimTransform;
    /// <summary>
    /// 드래그 오브젝트를 저장할 변수
    /// </summary>
    [HideInInspector]public GameObject dragObj= null;
    /// <summary>
    /// 드래그 오브젝트가 움직일 수 있는 구역을 저장할 recttransform;
    /// </summary>
    [SerializeField] RectTransform dragLimitRect;
    /// <summary>
    /// 플레이어가 공격카드를 사용하려하면 활성화될 ui
    /// </summary>
    [SerializeField] PlayerActionViewUI playerActionView;
    /// <summary>
    /// 드래그 오브젝트의 recttranform;
    /// </summary>
    RectTransform dragRectTransform;
    /// <summary>
    /// 부모 오브젝트의 recttransform;
    /// </summary>
    RectTransform parentRectTransform;

    CanvasGroup canvasGroup;

    TrunManager trunManager;
    /// <summary>
    /// 현재 드래그 중인 카드가 공격카드면 활성화
    /// </summary>
    bool isAttackCard = false;
    GridManager gridManager;
    private void Awake()
    {
        parentRectTransform = GetComponentInParent<RectTransform>();
        gridManager = GameManager.Instance.GridManager;
        canvasGroup = transform.parent.GetComponent<CanvasGroup>();
        trunManager = GameManager.Instance.TrunManager;
    }
    /// <summary>
    /// 카드를 드래그 할려고 누르면 드래그 캔버스에 해당 이미지를 마우스 위치에 띄우기
    /// </summary>
    /// <param name="eventData"></param>
    /// <param name="cardID"></param>
    public void OnDownCard(PointerEventData eventData, int cardID)
    {
        //마우스위치에 미리 받은 카드 프리팹을 생성 기존 게임 오브젝트 숨기기
        //받은 id로 스프라이트 받기
        isAttackCard = false;
        gridManager.canSelectSlot = false;
        CardData cardData=GameManager.Instance.CardDatabase.GetPlayerCard(cardID);
        //드레프트 차례이면 사용 영역 없에고 슬롯에 넣을 수 있는환경 만들기
        if(trunManager.nowTrun == TrunManager.NowTrun.Draft)
        {
            cardUseAreaImage.raycastTarget = false;
            canvasGroup.blocksRaycasts = false;
            //드래그 오브젝트 생성
            dragObj = CreatDragCard(cardData.cardSPrite);

            //마우스 위치에 오브젝트 이동
            dragObj.transform.position = eventData.position;
            return;
        }else if(trunManager.nowTrun != TrunManager.NowTrun.Draft)
        {
            cardUseAreaImage.raycastTarget=true;
            canvasGroup.blocksRaycasts = true;
        }
        if(cardData.cardType == CardData.CardType.Attack || cardData.cardType == CardData.CardType.Magic)
        {
            isAttackCard= true;
            playerActionView.transform.parent.gameObject.SetActive(true);

        }

        //드래그 오브젝트 생성
        dragObj = CreatDragCard(cardData.cardSPrite);
        
        //마우스 위치에 오브젝트 이동
        dragObj.transform.position= eventData.position;

        cardUseAreaImage.raycastTarget = true;
    }
    /// <summary>
    /// 카드를 드래그 할 때 카드를 움직이게 하는 함수
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDragCard(PointerEventData eventData)
    {
        if(dragObj != null)
        {
            DragLimit(eventData);
        }
    }
    /// <summary>
    /// 드래그를 가능한 구역까지 움직이게 하는 함수
    /// </summary>
    /// <param name="eventData"></param>
    void DragLimit(PointerEventData eventData)
    {
        //스크린 좌표를 부모recttransform의 로컬 좌표로 변환
        Vector2 mouseLocalPoint;
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRectTransform,eventData.position,eventData.pressEventCamera, out mouseLocalPoint))
        {
            //변환을 못하면 함수 끝
            return;
        }
        //드래그 제한 영역을 부모 로컬 좌표 Rect로변환
        Vector2 limitMin = dragLimitRect.anchoredPosition - dragLimitRect.sizeDelta / 2f;
        Vector2 limitMax = dragLimitRect.anchoredPosition + dragLimitRect.sizeDelta / 2f;
        //마우스의 로컬조하표을 제한 영역 내로 클램프
        //float clampedX = Mathf.Clamp(mouseLocalPoint.x, limitMin.x, limitMax.x);
        //float clampedY = Mathf.Clamp(mouseLocalPoint.y, limitMin.y, limitMax.y);
        if (isAttackCard)
        {
            if (mouseLocalPoint.y > limitMax.y)
            {
                if(dragObj.activeSelf == true)
                {
                    dragObj.SetActive(false);   
                    aimTransform.gameObject.SetActive(true);
                    dragRectTransform = aimTransform;
                }
            }
            else
            {
                if(dragObj.activeSelf == false)
                {
                    dragObj.SetActive(true);
                    aimTransform.gameObject.SetActive(false);
                    dragRectTransform = dragObj.GetComponent<RectTransform>();
                }
            }
        }
        //클램프된 좌표값으로 드래그 오브젝트 이동
        dragRectTransform.anchoredPosition = new Vector2(mouseLocalPoint.x,mouseLocalPoint.y);
    }
    

    /// <summary>
    /// 카드를 사용 할 수 있는지 확인하는 변수
    /// </summary>
    /// <returns></returns>
    public bool CanCardUse(PointerEventData eventData,int cardID)
    {
        //마우스 위치에 발사한레이가 맞을 것 들을 저장할 리스트 변수 
        List<RaycastResult> result = new List<RaycastResult>();
        //리스트에 저장
        EventSystem.current.RaycastAll(eventData, result);
        //카드 사용구역이 가지고 있을 스크립트 생성 
        foreach(RaycastResult raycastResult in result)
        {
            //카드 사용구역인지 확인
            if (raycastResult.gameObject.CompareTag("CardUseArea"))
            {
                if(trunManager.nowTrun == TrunManager.NowTrun.Draft)
                {
                    CardSlot cardSlot = raycastResult.gameObject.GetComponent<CardSlot>();
                    if(cardSlot != null)
                    {
                        cardSlot.OnCard(cardID);
                    }
                    else
                    {
                        Debug.LogError($"카드 슬롯 스크립트가 없습니다");
                    }
                }
                return true;
            }
        }
        //여기까지 실행되면 카드 사용구역이 아니므로 false반환
        return false;
    }
    
    /// <summary>
    /// 드래그 오브젝트 카드를 만드는 함수
    /// </summary>
    /// <param name="cardID">카드 고유 번호</param>
    /// <returns></returns>
    GameObject CreatDragCard(Sprite sprite)
    {
        //오브젝트 생성 
        dragObj = new GameObject();
        //이미지 넣기 해당 이미지는 카드 아이디에 스프라이트를 받아 넣기
        Image image=dragObj.AddComponent<Image>();
        //비율 맞추기
        image.preserveAspect = true;
        CanvasGroup canvasGroup = dragObj.GetComponent<CanvasGroup>();
        //canvasGroup.blocksRaycasts = false;
        //스프라이트 지정
        image.sprite = sprite;
        //rectTransform받기
        RectTransform rectTransform = dragObj.GetComponent<RectTransform>();
        //사이즈 맞추기
        rectTransform.sizeDelta = cardSize;
        //이름 변경
        dragObj.name = ("DragCard");

        dragRectTransform = rectTransform;
        //가장 맨위 캔버스에 생성
        dragObj.transform.SetParent(transform);
        //오브젝트 반환
        return dragObj;
    }
    public void OnDragUp()
    {
        if (playerActionView.transform.parent.gameObject.activeSelf)
        {
            playerActionView.OnViewStart(false);
            aimTransform.gameObject.SetActive(false);
        }
        cardUseAreaImage.raycastTarget = false;
        gridManager.canSelectSlot = true;
        Destroy(dragObj);
    }
}
