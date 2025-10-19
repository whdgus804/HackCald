using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardDragManager : MonoBehaviour
{
    [SerializeField] HandCardManager handCardManager;
    /// <summary>
    /// 현재 자식들을 저장할 리스트 변수
    /// </summary>
    [HideInInspector]public List<CardDrag> childCard= new List<CardDrag>();
    /// <summary>
    /// 드래스 매니저
    /// </summary>
    DragManager dragManager;
    /// <summary>
    /// 카드 재정렬 스크립트
    /// </summary>
    CardArrange cardArrange;
    CardUseManager cardUseManager;
    private void Awake()
    {
        dragManager = GameManager.Instance.DragManager;
        cardUseManager = GameManager.Instance.CardUseManager;
        cardArrange = GetComponent<CardArrange>();
    }
    private void Start()
    {
        SetChildIndex();
    }
    //카드 자식의 고유 번호 부여
    //드래그시 드래그 매니저에 값전달
    //드래그 놓을 경우 값전달

    
    
    /// <summary>
    /// 자식들을 리스트에 저장하고 고유 번호를 지정하는 함수
    /// </summary>
    public void SetChildIndex()
    {
        childCard.Clear();
        //자식으로 카드가 들어오면 자식들에게 고유 인덱스 번호 저장
        //저장할 변수 생성
        CardDrag cardDrag = null;
        //자식의 수 받기
        int childs = transform.childCount;
        //자식들에게 반복
        for (int i = 0; i < childs; i++)
        {
            //자식들에게 스크립트를 받고 고유 번호 저장
            cardDrag = transform.GetChild(i).GetComponent<CardDrag>();
            cardDrag.index = i;
            childCard.Add(cardDrag);
        }
    }
    /// <summary>
    /// 카드 클릭 시 드래그 캔버스에 생성
    /// </summary>
    /// <param name="eventData"></param>
    /// <param name="cardID"></param>
    public void OnDownCard(PointerEventData eventData, Sprite sprite, int index)
    {
        //값 전달
        dragManager.OnDownCard(eventData, childCard[index].cardID);
        childCard[index].image.enabled = false;
        
    }
    /// <summary>
    /// 카드 드래그 시 위치값 전달
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDragCard(PointerEventData eventData)
    {
        dragManager.OnDragCard(eventData);
    }
    public void OnUpCard(PointerEventData eventData, int index)
    {


        //만약 카드 사용이 불가하면 
        //마우스 위치에서 부터 손패로 카드 돌아가게 하기
        if (!dragManager.CanCardUse(eventData, childCard[index].cardID))
        {
            //카드 이미지 활성 
            childCard[index].image.enabled = true;
            //카드 위치를 마우스 위치에 옮기기 
            childCard[index].transform.position=dragManager.dragObj.transform.position;
            //회전 초기화(안하면 갑자기 뚝하고 회전함)
            childCard[index].transform.rotation=Quaternion.Euler(0, 0, 0);
            //드래그 오브젝트 부수기
            Destroy(dragManager.dragObj);
            //카드 재정렬(카드 움직기)
            cardArrange.SortCard();
            dragManager.OnDragUp();
        }
        else
        {
            dragManager.OnDragUp();
            cardUseManager.UseCard(childCard[index].cardID);
            handCardManager.cardArrangeCoroutine.StopCardMove(childCard[index].rectTransform);
            Destroy(childCard[index].gameObject);

        }
        
    }
    public void CancelCardUse(int cardId)
    {
        handCardManager.cardUIDraw.OnDrawCard(cardId);
    }
}
