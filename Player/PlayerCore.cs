using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCore : MonoBehaviour
{
    /// <summary>
    /// 현재 플레이어의 위치값
    /// </summary>
    public Vector2Int gridPos;
    /// <summary>
    /// 플레이어 이동시간
    /// </summary>
    public float moveTime;
    public float rotateTime;
    /// <summary>
    /// 버프 스크립트
    /// </summary>
    public PlayerBuff buff;
    /// <summary>
    /// 플레이어 덱 스크립트
    /// </summary>
    public PlayerDeck playerDeck;
    /// <summary>
    /// 카드 선택 함수
    /// </summary>
    public CardSelectUI cardSelectUI;
    [HideInInspector]public PlayerAnimation playerAnimation;
    /// <summary>
    /// 손패 UI매니저
    /// </summary>
    HandCardManager handCardManager;
    /// <summary>
    /// 플래이어 mp 등 ui스크립트
    /// </summary>
    PlayerCostUI costUI;
    /// <summary>
    /// 플레이어 잼(점수) ui
    /// </summary>
    PlayerJemUI jemUI;
    /// <summary>
    /// 플레이어의 현재 mp
    /// </summary>
    [SerializeField] int mp = 0;
    /// <summary>
    /// 플레이어의 현재 cp
    /// </summary>
    [SerializeField]int cp = 0;
    /// <summary>
    /// 플레이어 코루틴 스크립트
    /// </summary>
    [SerializeField] PlayerCoroutine playerCoroutine;
    [SerializeField] Transform backUpPos;
    PlayerSkill playerSkill;
    public int CP
    {
        get => cp;
        set
        {
            costUI.CP = value;
            cp = value;
        }
    }
    public int MP
    {
        get => mp;
        set
        {
            if (value > 7)
                value = 7;
            mp = value;
            costUI.MP = mp;
            //마나를 참고하여 사용가능한 카드 활성
            handCardManager.cardEnabler.CheckCard(handCardManager.cardDragManager.childCard);
            //활성/비활성카드들의 재정렬
            handCardManager.cardArrange.SortCard();
        }
    }
    [SerializeField]int jems;
    public int Jems
    {
        get => jems;
        set
        {
            jems = value;
            jemUI.JemCount=jems;
        }
    }
    [SerializeField] int injurd = 0;
    public int Injurd
    {
        get => injurd;
        set
        {
            injurd= value;
            costUI.Injurd=value;
        }
    }
    private void Awake()
    {
        playerSkill = GetComponent<PlayerSkill>();  
        jemUI = FindAnyObjectByType<PlayerJemUI>();
        handCardManager = GameManager.Instance.HandCardManager;
        costUI = FindAnyObjectByType<PlayerCostUI>();
        playerAnimation =GetComponent<PlayerAnimation>();
    }
    /// <summary>
    /// 플레이어가 클래드의 공격을 받고 필드 밖으로 빠지는 함수
    /// </summary>
    public void OnBackUp()
    {
        //Debug.Log("백업 포지션이동");
        gridPos.x = 100;
        OnMove(backUpPos.position);
        
    }
    public void OnMove(Vector2Int gridPos)
    {
        playerAnimation.OnMove(true);
        playerCoroutine.OnMove(gridPos);
        //이동칸에 잼 획득
        if(GameManager.Instance.GridManager.InJemsCheck(gridPos))
        {
            buff.getJemTrun = true;
            Jems += GameManager.Instance.GridManager.CheckGridJem(gridPos);
            GameManager.Instance.GridManager.RemoveGridJems(gridPos);
        }
        this.gridPos = gridPos;
    }
    public void OnMove(Vector3 position)
    {
        playerAnimation.OnMove(true);
        playerCoroutine.OnMove(position);
    }
    public void OnSkillCountReset()
    {
        playerSkill.OnSkillCountReset();
    }
}
