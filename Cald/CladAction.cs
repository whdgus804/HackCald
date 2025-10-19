using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CladAction;

public class CladAction : MonoBehaviour
{

    //모든 클래드의 행동 순서는 공격 - 잼 - 이동 순이다
    //공격이 없을 경우 이동만 한다
    //공격만 하고 잼은 없을 수 도 있다

     public bool readyToNextMove=true;
    /// <summary>
    /// 클래드가 다음 행동을 할 준비가 되어있는지 저장할 변수
    /// </summary>
    [HideInInspector]public bool readyToNextAction = false;
    public delegate void OnNextAction(int cardId);
    /// <summary>
    /// 공격 코루틴 관리 스크립트
    /// </summary>
    [SerializeField] CladActionCoroutine actionCoroutine;
    /// <summary>
    /// 코어 스크립트
    /// </summary>
    [SerializeField] CladCore CladCore;
    CladCardDataBase database;
    GridRepositionManager gridRepositionManager;
    WaitUntil waitUntil;
    TrunManager trunManager;
    public enum NowAction
    {
        Attakc,
        Move
    }
    NowAction nowAction;

    private void Awake()
    {
        trunManager=GameManager.Instance.TrunManager;
        gridRepositionManager = GameManager.Instance.GridRepositionManager;
        database = GameManager.Instance.CladCardDatabase;
    }
    /// <summary>
    /// 지정 받은 id에 저장된 공격, 이동을 하는 함수
    /// </summary>
    /// <param name="cardId"></param>
    public void OnAction(int cardId)
    {
        //카드 데이터 받기
        CladCardData cardData = database.GetCladCardData(cardId);
        if (cardData != null)
        {
            //행동 중 이므로 변수 변경
            readyToNextAction = false;
            //전달할 함수 생성
            OnNextAction onNextAction = null;
            waitUntil = new WaitUntil(() => readyToNextAction);
            //공격 카드면
            if(cardData.attackGridPos.Count > 0)
            {
                CladCore.cladAnimation.OnAttack();
                //잼까지 떨구기함수 저장
                onNextAction = DropJems;
                //공격 실행
                OnAttack(cardId);
                actionCoroutine.OnActionStart(onNextAction, cardId,waitUntil);
            }
            else
            {
                //이동 시작
                OnMoveTrun(cardId);
            }
            //다음 행동까지 기다리는 코루틴 식작
        }
    }
    /// <summary>
    /// 공격 함수
    /// </summary>
    /// <param name="cardID"></param>
    void OnAttack(int cardID)
    {
        nowAction = NowAction.Attakc;
        //플레이어가 공격 타일에 있는지 확인하는 스크립트
        CheckGridTile checkGridTile = GameManager.Instance.CheckGridTile;

        GridManager gridManager = GameManager.Instance.GridManager;
        //카드 정보 받기
        CladCardData cardData = database.GetCladCardData(cardID);
        bool onplayer = false;
        foreach(var card in cardData.attackGridPos)
        {
            //현재 클래드의 위치, 바라보는 방향을 참고하여 공격할 위치값 저장
            Vector2Int setPos=gridRepositionManager.RotateGridPos(CladCore.gridPos,card,CladCore.direction);
            //플레이어가 setpos에 있는지 확인
            if (checkGridTile.CheckOnPlayer(setPos))
            {
                onplayer=true;
                //플레이어가 타일위에 있으면
                trunManager.PlayerReacting(true,CladCore.damage);
                //플레이어 턴이 끝날 때까지 대기하는 변수 생성
                waitUntil = new WaitUntil(() => trunManager.nowTrun == TrunManager.NowTrun.Clad);
                //다음 함수 저장
                OnNextAction onNextAction = DropJems;
                //코루틴 시작
                actionCoroutine.OnActionStart(onNextAction, cardID, waitUntil);
                break;
            }
        }
        foreach (var card in cardData.attackGridPos)
            gridManager.OnCladAttackGrid(gridRepositionManager.RotateGridPos(CladCore.gridPos,card,CladCore.direction),onplayer);
        
        //StartCoroutine(TestAction());
    }
    /// <summary>
    /// 공격 후 잼을 떨구는 함수
    /// </summary>
    /// <param name="cardId"></param>
    void DropJems(int cardId)
    {
        readyToNextAction = false;
        //카드 정보받기
        CladCardData cardData = database.GetCladCardData(cardId);
        GridManager gridManager = GameManager.Instance.GridManager;
        //타일 리셋
        gridManager.OnGridReset();
        //잼을 떨구는 행동이 있으면
        if(cardData.dropJamPos.Count > 0)
        {
            Vector2Int setGrid;
            //각 타일에 잼 넣기
            foreach(var dropPos in cardData.dropJamPos)
            {
                setGrid = gridRepositionManager.RotateGridPos(CladCore.gridPos, dropPos, CladCore.direction);
                gridManager.DropJem(setGrid, 1);
            }
        }
        //이동 행동이 남았으면 이동 함수 저장 없으면 턴 종료 함수 저장
        //OnNextAction onNextAction = (cardData.moveTrun.Count > 0 ? OnMoveTrun : EndTrun);
        OnNextAction onNextAction = OnMoveTrun;
        waitUntil = new WaitUntil(() => !readyToNextAction);
        actionCoroutine.OnActionStart(onNextAction, cardId, waitUntil);
       
        //StartCoroutine(TestAction());
    }
    /// <summary>
    /// 클래드가 이동하는 함수
    /// </summary>
    /// <param name="cardID"></param>
    void OnMoveTrun(int cardID)
    {
        nowAction = NowAction.Move;
        CladCardData cardData = database.GetCladCardData(cardID);
        
        readyToNextAction = false;
        OnNextAction onNextAction = EndTrun;
        actionCoroutine.OnMoveAction(cardData.moveTrun, cardID, onNextAction);
        
       
        //StartCoroutine(TestAction());
    }
    /// <summary>
    /// 클래드가 한 카드에 있는 행동을 모두 했을 때 턴이 끝났음을 알리는 함수
    /// </summary>
    /// <param name="cardID"></param>
    void EndTrun(int cardID)
    {
        CladCore.claddeck.attackCard.RemoveAt(0);
        actionCoroutine.StopAllCoroutines();
        trunManager.OnActionStart();
    }
    //IEnumerator TestAction()
    //{
    //    yield return new WaitForSeconds(1.0f);
    //    readyToNextAction = true;
    //}
    public bool CheckPlayer(int cardID)
    {
        CheckGridTile checkGridTile = GameManager.Instance.CheckGridTile;
        
        if(nowAction == NowAction.Attakc)
        {
            CladCardData cardData= GameManager.Instance.CladCardDatabase.GetCladCardData(cardID);
            Vector2Int setAttackPos;
            foreach (var grid in cardData.attackGridPos)
            {
                setAttackPos = gridRepositionManager.RotateGridPos(CladCore.gridPos,grid ,CladCore.direction);
                if (checkGridTile.CheckOnPlayer(setAttackPos))
                {
                    return true;
                }
            }
            return false;
        }
        else
        {
            Vector2Int gridPos = CladCore.GetCladFrontGridPos();
            if(checkGridTile.CheckOnPlayer(gridPos))
                return true;
            else
                return false;
        }
    }
}
