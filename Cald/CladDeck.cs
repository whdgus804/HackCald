using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CladDeck : MonoBehaviour
{
    /// <summary>
    /// 사용 예정인카드
    /// </summary>
    public List<int> toBeUsedCard=new List<int>();
    /// <summary>
    /// 이번 차례에 공격할 카드 
    /// </summary>
    public List<int> attackCard=new List<int>();

    /// <summary>
    /// 클레드 카드 데이타 베이스
    /// </summary>
    CladCardDataBase cladCardDataBase;
    /// <summary>
    /// 클래드 행동 관리 스크립트
    /// </summary>
    [SerializeField] CladAction cladAction;
    private void Awake()
    {
        cladCardDataBase = GameManager.Instance.CladCardDatabase;
    }

    public void OnAction()
    {
        //attackCard의 0번째 id를 이용해 카드베이스에서 정보받기
        //받은 정보를 토대로 공격이 있으면 공격, 공격이 없으면 이동확인
        //공격을 끝내면 잼을 떨굴 위치가 있는지 확인 후 있으면 떨구기
        //이동이 있는지 확인
        //이동이 있거나 회전이 있으면 이동/회전 후 차례 마치기

        if(attackCard.Count < 1)
        {
            DrawCard();
        }
        cladAction.OnAction(attackCard[0]);
        
    }
    public void DrawCard()
    {
        if(toBeUsedCard.Count < 1)
        {
            GameManager.Instance.TrunManager.Phase++;
        }
        if (GameManager.Instance.TrunManager.nowGameEnd)
        {
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            attackCard.Add(toBeUsedCard[0]);
            toBeUsedCard.RemoveAt(0);
        }
    }
    /// <summary>
    /// 사용가능한 덱을 받는 함수
    /// </summary>
    public void CladDeckReplenish() => toBeUsedCard = cladCardDataBase.GetCladCard();
}
