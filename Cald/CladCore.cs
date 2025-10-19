using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CladCore : MonoBehaviour
{
    [HideInInspector]public CladAction cladAction;
    [HideInInspector] public CladAnimation cladAnimation;
    public int damage = 1;
    public int Damage
    {
        get => damage;
        set
        {
            damage = value;
            cladDamageUI.OnDamageUISet(damage);
        }
    }
    public float moveTime = 0.3f;
    public float rotateTime = 0.3f;
    
    /// <summary>
    /// 클래드의 방향
    /// </summary>
    public DirectionManager.Direction direction;
    [SerializeField]CladDamageUI cladDamageUI;

    /// <summary>
    /// 현재 보스가 있는 위치
    /// </summary>
    public Vector2Int gridPos=new Vector2Int(0,0);
    /// <summary>
    /// 클래드 카드 관리 스크립트
    /// </summary>
    public CladDeck claddeck;
    /// <summary>
    /// 클래드 이동 코루틴 관리 스크립트
    /// </summary>
    [SerializeField] CladMoveCoroutine moveCoroutine;
    /// <summary>
    /// 타일 관리 매니저
    /// </summary>
    GridRepositionManager repositionManager;
    /// <summary>
    /// 현재 클래드의 회전값을 저장할 변수
    /// </summary>
    Quaternion cladRotate=Quaternion.identity;

    private void Awake()
    {
        repositionManager = GameManager.Instance.GridRepositionManager;
        cladAction = GetComponent<CladAction>();
        cladAnimation = GetComponent<CladAnimation>();  
    }
    private void Start()
    {
        if(cladDamageUI == null)
        {
            Debug.LogWarning("클레드 코어에 데미지 ui스크립트가 지정되지 않았습니다");
        }
    }
    /// <summary>
    /// 전방으로 한 칸 이동하는 함수
    /// </summary>
    public void MoveFront()
    {
        //현재 바라보는 방향에 따라 이동할 위치값 구하기 
        //gridPos = GetCladFrontGridPos();
        //이동 함수실행
        Vector2Int setGrid= GetCladFrontGridPos();
        OnMove(setGrid);
    }
    /// <summary>
    /// 지정 받은 타일로 이동하는 함수
    /// </summary>
    /// <param name="targetGridPos"></param>
    public void OnMove(Vector2Int targetGridPos)
    {
        //만약 플레이어가 이동경로에 있으면
        if (GameManager.Instance.CheckGridTile.CheckOnPlayer(targetGridPos))
        {
            //위험한 타일 보이기
            GameManager.Instance.GridManager.OnCladAttackGrid(targetGridPos, true);
            //턴 매니저에 반격턴 시작
            GameManager.Instance.TrunManager.PlayerReacting(false,10000);
            //플레이어의 턴이 끝날 때 까지 기다리는 코루틴 함수실행
            moveCoroutine.WaitForMoveAttackEnd();
        }
        else
        {
            moveCoroutine.MoveStart(targetGridPos);
            cladAnimation.OnMove(true);
        }
    }


    /// <summary>
    /// 목표 방향을 갖고 회전 후 회전하는 코루틴 까지 실행하는 함수
    /// </summary>
    /// <param name="targetDirection"></param>
    public void OnRotate(DirectionManager.Direction targetDirection,bool onNextACtion)
    {
        
        if (targetDirection == DirectionManager.Direction.Front)
        {
            MoveFront();
            return;
        }
        //회전값 변수 생성
        Vector3 rot = new Vector3(0f, 90f, 0f);
        //만약 왼쪽이면 반대로 회전값 변경
        if (targetDirection == DirectionManager.Direction.Left)
            rot.y *= -1;
        //만약 뒤를 바라봐야 되면 변수 변경
        if (targetDirection == DirectionManager.Direction.Back)
            rot.y = 180;
        //목표회전값 생성 및 시작 회전값 저장
        Quaternion target= cladRotate;
        //목표 회전값 저장
        target *= Quaternion.Euler(rot);
        //회전 코루틴 시작
        moveCoroutine.RotateStart(cladRotate,target,onNextACtion);
        //현재 회전갑으로 저장
        cladRotate = target;
        //상대적 방향을 받고 방향저장
        direction = GetRelativeRotationDirection(targetDirection);
    }
    /// <summary>
    /// 클래드의 현재 바라보는 뱡향 기준으로 상대적인 회전 방향을 받는 함수
    /// </summary>
    /// <param name="targetDirection"></param>
    /// <returns></returns>
    DirectionManager.Direction GetRelativeRotationDirection(DirectionManager.Direction targetDirection)
    {
        //크래드의 현재 방향에 따른 회전 반환하기
        switch (direction)
        {
            //정면일 때는 받은 값 반환
            case DirectionManager.Direction.Front:
                return targetDirection;
            //클래드가 오른쪽을 바라볼 때
            case DirectionManager.Direction.Right:
            //전달 받은 값을 토대로 회전값 반환
                switch(targetDirection)
                {
                    //오른쪽 회전이면
                    case DirectionManager.Direction.Right:
                        return DirectionManager.Direction.Back;     //뒤보기
                    case DirectionManager.Direction.Left:           //왼쪽회전이면
                        return DirectionManager.Direction.Front;    //정면
                        //뒤를 back을 전달받으면 뒤보기
                    default: return DirectionManager.Direction.Left;    //뒤를 바라보면 왼쪽방향
                }
            case DirectionManager.Direction.Back:       //클래드가 뒤쪽을 바라보고 있으면
                switch (targetDirection)                //목표위치확인
                {
                    case DirectionManager.Direction.Right:      //오른쪽회전이면 왼쪽
                        return DirectionManager.Direction.Left;
                    case DirectionManager.Direction.Left:       //왼쪽 회전이면 오른쪽으로
                        return DirectionManager.Direction.Right;
                    default: return DirectionManager.Direction.Front;   //뒤쪽으면 정면으로
                }
            default:            //클래드가 왼쪽이면 
                {
                    switch(targetDirection)     //목표 회전 확인
                    {
                        case DirectionManager.Direction.Right:  //오른쪽이면 정면
                            return DirectionManager.Direction.Front;
                        case DirectionManager.Direction.Left:   //왼쪽이면 뒤쪽 반환
                            return DirectionManager.Direction.Back;
                        default: return DirectionManager.Direction.Right;   //뒤쪽이면 오른쪽 반환
                    }
                }
        }
    }
    /// <summary>
    /// 클래드가 뒤로 밀려나는 공격읇 받을 때
    /// </summary>
    /// <param name="direction">이동할 방향, 플레이어가 공격을 가한 방향</param>
    public void GetKonkBack(DirectionManager.Direction direction)
    {
        //방향에 따른 위치값 수정
        switch (direction)
        {
            case DirectionManager.Direction.Front:
                gridPos.y++;
                break;
            case DirectionManager.Direction.Right:
                gridPos.x++;
                break;
            case DirectionManager.Direction.Back:
                gridPos.y--;
                break;
            case DirectionManager.Direction.Left:
                gridPos.x--;
                break;
        }
        //맵을 벗어났을 경우 재조정
        gridPos = repositionManager.RePositionGridPos(gridPos);
        //움직임 시작
        OnMove(gridPos);
    }
    public Vector2Int GetCladFrontGridPos()
    {
        Vector2Int target = gridPos;
        switch (direction)
        {
            case DirectionManager.Direction.Front:
                target.y++;
                break;
            case DirectionManager.Direction.Right:
                target.x++;
                break;
            case DirectionManager.Direction.Back:
                target.y--;
                break;
            case DirectionManager.Direction.Left:
                target.x--;
                break;
        }
        //Debug.Log(target);
        //맵을 벗어났을 경우 재조정
        return repositionManager.RePositionGridPos(target);
    }
}
