using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TrunManager : MonoBehaviour
{
    /// <summary>
    /// 플레이어 관리 스크립트
    /// </summary>
    public PlayerCore playerCore;
    /// <summary>
    /// 클래드 관리 스크립트
    /// </summary>
    public CladCore cladCore;

    public DraftManager draftManager;
    public delegate void NextAction();
    public PlayerHitDamage playerHitDamage;
    public int playerTrun = -1;
    public Button trunButton;
    public bool nowGameEnd = false;
    int nowTrunCount =-1;
    NextAction nextAction;
    PlayerReSpawn playerReSpawn;
    public enum NowTrun
    {
        Player,
        Recting,
        Clad,
        Draft
    }
    public NowTrun nowTrun=NowTrun.Clad;
    [SerializeField] TextMeshProUGUI phaseUI;
    /// <summary>
    /// 현재 게임 페이즈
    /// </summary>
    int phase = 0;
    public int Phase
    {
        get => phase;
        set
        {
            phase = value;
            if(phase > 3)
            {
                EndGame();
                return;
            }
            PhaseStart();
        }
    }
    private void Awake()
    {
        playerCore = FindAnyObjectByType<PlayerCore>();
        playerHitDamage = GameManager.Instance.PlayerHitDamage;
        playerReSpawn = GetComponent<PlayerReSpawn>();
        //draftManager = GetComponent<DraftManager>();    
    }
    private void Start()
    {
        playerCore.playerDeck.OnDrawCard();
        Phase++;
        playerReSpawn.OnSpawnTrun();
        nextAction = RoundStart;
        StartCoroutine(WaitPlayerRespawn());
    }
    void PhaseStart()
    {
        
        cladCore.Damage++;
        phaseUI.text = phase.ToString();
        cladCore.claddeck.CladDeckReplenish();


    }
    void EndGame()
    {
        nowGameEnd = true;
        StopAllCoroutines();
        SceneManager.LoadScene(2);
        //Debug.Log("게임 끝");
    }
    /// <summary>
    /// 라운드를 시작하는 함수
    /// 드래프트를 띄워준다
    /// </summary>
    public void RoundStart()
    {
        if (nowGameEnd)
        {
            return;
        }
        if(cladCore == null)
        {
            //Debug.LogWarning("클래드 스크립트가 지정되지 않았습니다");
            return;
        }
        playerCore.OnSkillCountReset();
        if(phase < 2 && nowTrunCount < 0)
        {
            StartFirstTrun();
            nowTrunCount = 0;
        }
        else
        {
            OnDraft();
        }
        //플레이어 턴 유지 버프 초기화
        playerCore.buff.OnResetTrunBuff();
        //클래드 덱 재보충
    }
    public void SetPlayerTrun(int playerTrun)
    {
        if (nowGameEnd)
        {
            return;
        }
        trunButton.interactable = true;
        this.playerTrun = playerTrun;

       
        OnActionStart();
    }
    /// <summary>
    /// 클래드와 플레이어턴을 시작하는  함수
    /// </summary>
    public void OnActionStart()
    {
        if (nowGameEnd)
        {
            return;
        }
        //마지막 턴이면 드레프트 띄우기
        trunButton.interactable = false;
        if(nowTrunCount > 3)
        {
            nowTrunCount = 0;
            nextAction=RoundStart;
        }
        else
        {

            if (nowTrunCount == playerTrun)
            {
                //플레이어턴

                nextAction = PlayerTrunStart;
            }
            else
            {
                //클래드 턴
                nowTrun = NowTrun.Clad;
                GameManager.Instance.HandCardManager.cardArrange.CheckCardAndEnableSet();
                nextAction = cladCore.claddeck.OnAction;
            }
            nowTrunCount++; //차례증가
        }
        //다음 차례  1초 딜레이 후 시작 
        StartCoroutine(WaitSec());
    }
    IEnumerator WaitSec()
    {
        WaitForSeconds waitForSeconds = new WaitForSeconds(1.0f);
        yield return waitForSeconds;
        nextAction();
    }

    public void PlayerTrunStart()
    {
        playerCore.playerAnimation.LookClad();
        playerCore.buff.CheckJewelOfVarona();
        nowTrun = NowTrun.Player;
        GameManager.Instance.HandCardManager.cardArrange.CheckCardAndEnableSet();
        if(playerCore.gridPos.x > 90)
        {
            playerReSpawn.OnSpawnTrun();
            //return;
        }
        
        trunButton.interactable = true;
        
    }
    /// <summary>
    /// 플레이어가 공격 범위 및 이동 범위에 있을 때 대응을 할 수 있는 차례
    /// </summary>
    /// <param name="canDiscountDamage">감소 할 수 있는 공격이면 true </param>
    public void PlayerReacting(bool canDiscountDamage, int damage)
    {
        //playerTrun= true;
        //rectingTrun = true;
        trunButton.interactable = true;
        nowTrun = NowTrun.Recting;
        //Debug.Log("플레이어 대응 턴 시작");
        if(canDiscountDamage)
        {
            //Debug.Log($"플레이어가 클래드의 공격 범위에 있어 {damage} 피해를 받을 수 있는 상태입니다");
            playerHitDamage.HitDamage = damage;
        }
        else
        {
            //Debug.Log("플레이어가 클래드의 이동 범위에 있어 벗어나지 못하면 방아불가 피해를 받습니다");
        }
        GameManager.Instance.HandCardManager.cardArrange.CheckCardAndEnableSet();
    }
    /// <summary>
    /// 플레이어가 클래드의 공격을 받으면 실행 함수
    /// </summary>
    public void OnPlayerHit()
    {
        playerCore.playerAnimation.OnHit();
        nextAction = playerCore.OnBackUp;
        StartCoroutine(WaitforSec(0.3f));
        
    }
    public void StartFirstTrun()
    {
        nowTrun = NowTrun.Draft;
        draftManager.StartFirstTrun();
    }
    public void OnDraft()
    {
        if (playerCore.gridPos.x > 90)
        {
            playerReSpawn.OnSpawnTrun();
            nextAction = OnDraft;
            StartCoroutine(WaitPlayerRespawn());
            return;
        }

        nowTrun = NowTrun.Draft;
        draftManager.DraftTrunStart();
    }

    
    IEnumerator WaitPlayerRespawn()
    {
        TileClickManager tileClickManager = GameManager.Instance.TileClickManager;
        WaitUntil waitUntil = new WaitUntil(() => !tileClickManager.ReSpawnTrun);
        yield return waitUntil;
        nextAction();
        //OnDraft();
    }
    IEnumerator WaitforSec(float time)
    {
        WaitForSeconds wait= new WaitForSeconds(time);
        yield return wait;
        nextAction();
    }
}
