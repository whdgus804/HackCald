using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class CardArrange : MonoBehaviour
{
    //손패 카드를 정렬하는 스크립트
    //자식으로 카드가 들어오면 현재 있는 카드들의 위치를 정렬
    //사용 불가능한 카드를 구분 가능하게 하기

    /// <summary>
    /// 카드들이 정렬할 때 기준이 되는 원의 반지름
    /// </summary>
    [Tooltip("카드들이 정렬할 때 기준이 되는 원의 반지름")]
    [SerializeField] float arcRadius = 500f;

    /// <summary>
    /// 카드가 비활성화 될때 이동할 원의 반지름
    /// </summary>
    [Tooltip("카드가 비활성화 될때 이동할 원의 반지름")]
    [SerializeField] float disableCardArcRadius = 300f;
    /// <summary>
    /// 카드에 적용될 카드의 최대 회전 값
    /// </summary>
    [Tooltip("카드에 적용될 카드의 최대 회전 값")]
    [SerializeField] float maxFanAngle = 90f;
    /// <summary>
    /// 카드간의 최소 떨어져야할 간격
    /// </summary>
    [Tooltip("카드간에 서로 떨어져야할 최소 값")]
    [SerializeField] float padding = 20f;
    /// <summary>
    /// 카드들이 정렬할 때 기준이 되는 원의 중심
    /// </summary>
    [Tooltip("카드들이 정렬할 때 기준이 되는 원의 중심")]
    [SerializeField] Transform centerPosition;
    /// <summary>
    /// 카드를 저장할 리스트 변수
    /// </summary>
    List<RectTransform> cards = new List<RectTransform>();
    //핸드 카드 관리 스크립트 관리스크립트
    HandCardManager handCardManager;
    CardArrangeCoroutine CardArrangeCoroutine;
    private void Awake()
    {
        handCardManager = GameManager.Instance.HandCardManager;
        CardArrangeCoroutine = GetComponent<CardArrangeCoroutine>();
    }
    private void Start()
    {
        OnTransformChildrenChanged();
    }
    //private void OnValidate()
    //{
    //    if(Application.isPlaying == false)
    //    {
    //        OnTransformChildrenChanged();
    //        SortCard();
    //    }
    //}
    
    private void OnTransformChildrenChanged()
    {
        //자식(카드)가 들어오거나 나가면 변경 및 재 졍렬

        //리스트 초기화
        cards.Clear();
        //자식들의 rectTransform받기
        foreach(Transform child in transform)
        {
            RectTransform cardRect=child.GetComponent<RectTransform>();
            if(cardRect != null)
                cards.Add(cardRect);
        }
        //카드 정렬
        handCardManager.cardDragManager.SetChildIndex();
        CheckCardAndEnableSet();
    }
    /// <summary>
    /// 카드들을 확인하고 사용가능한지 불가능한지 확인 후 변수저장하는 함수
    /// </summary>
    public void CheckCardAndEnableSet()
    {

        handCardManager.cardEnabler.CheckCard(handCardManager.cardDragManager.childCard);
        SortCard();
    }
    public void CardEnableSetBool(bool enable)
    {
        handCardManager.cardEnabler.CardEnableSetBool(handCardManager.cardDragManager.childCard, enable);
        SortCard();
        
    }
    /// <summary>
    /// 카드를 정렬하는 함수
    /// </summary>
    public void SortCard()
    {
        //카드가 없다면 함수 중지
        if(cards.Count < 1) return;
        //카드의 개수 저장
        int cardCount= cards.Count;
        //카드들의 폭을 저장할 변수
        float totalWidth = 0f;
        //카드들의 폭 저장
        foreach(var card in cards)
        {
            totalWidth += card.rect.width;
        }
        //카드사이 간격까지 더하기 
        totalWidth += (cardCount- 1) * padding;
        //카드의 너비로 인한 최소 각도 구한후 변수에 저장
        float requiredAngle = (totalWidth/arcRadius) * Mathf.Rad2Deg;


        //최대 값과 최소 값 중 작은값 구하기 최대 각도를 초과하지 않게 하기
        float appliedFanAngle = Mathf.Min(requiredAngle, maxFanAngle);
        //각 카드에 적용할 각도 값
        float angleStep = appliedFanAngle / (cardCount > 1 ? cardCount - 1 : 1);

        //카드가 사용붉능일때 이동할 위치/각도 똑같이 계산하되 변수 하나만 다름
        float disableCardRequiredAbgle= (totalWidth /disableCardArcRadius) * Mathf.Rad2Deg;
        float disableFanAngle= Mathf.Min(disableCardRequiredAbgle, maxFanAngle);
        float disableCardAngleStep = disableFanAngle / (cardCount > 1 ? cardCount - 1 : 1);


        //카드를 저장할 변수 생성 
        RectTransform carRect;
        CardDrag cardDrag;
        //카드 각도를 정하고 코루틴 스크립트에 값전달
        for(int i = 0; i < cardCount; i++)
        {
            cardDrag = cards[i].GetComponent<CardDrag>();
            if(cardDrag == null )
            {
                Debug.LogError("카드 드래그 스크립트가 없습니다");
                return;
            }
            float angle = 0;
            float xPosition = 0f;
            float yPosition = 0f;
            //변수 저장
            carRect = cards[i];
            //만약 사용가능카드면
            if (cardDrag.canUseCard)
            {
                //각도 구하기
                angle = (i- (cardCount-1)/2.0f)*angleStep;
                //라디안 값 구하기
                float angleRadius=angle * Mathf.Deg2Rad;
                //x,y값 구하기
                xPosition = arcRadius * Mathf.Sin(angleRadius);
                yPosition =arcRadius * Mathf.Cos(angleRadius);
            }
            else
            {
                //사용 불가면
                angle = (i-(cardCount-1)/2.0f)*disableCardAngleStep;

                float angleRadius= angle * Mathf.Deg2Rad;
                xPosition = disableCardArcRadius * Mathf.Sin(angleRadius);
                yPosition = disableCardArcRadius * Mathf.Cos(angleRadius);
            }
            //목표 위치값 저장
            Vector3 newPosition = centerPosition.position + new Vector3(xPosition, yPosition, 0);
            //목표 회전값 저장
            Quaternion newRotation = Quaternion.Euler(0, 0, -angle);


            //코루틴 스크립트에 값전달
            
            handCardManager.cardArrangeCoroutine.CardMove(carRect, newPosition, newRotation,0.3f);
            //carRect.position = newPosition;
            //carRect.rotation = Quaternion.Euler(0,0,-angle);
        }
    }
    public void RemoveCard(int cardID)
    {
        CardDrag cardDrag;
        foreach(RectTransform rectTransform in cards)
        {
            cardDrag = rectTransform.GetComponent<CardDrag>();  
            if(cardDrag != null)
            {
                if (cardDrag.cardID == cardID)
                {
                    CardArrangeCoroutine.StopCardMove(rectTransform);
                    Destroy(rectTransform.gameObject);
                    return;
                }
            }
        }
    }
}
