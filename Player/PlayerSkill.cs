using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerSkill : MonoBehaviour
{
    /// <summary>
    /// 스킬 비용 타입
    /// </summary>
    public enum SkillCostType
    {
        CP, //cp사용
        Card//카드 사용
    }
    /// <summary>
    /// 사용한 스킬 타입
    /// </summary>
    public enum SkillEfferct
    {
        Move,   //이동
        MP,     //마나회복
        Rect,   //방어
        ExSkill //특수
    }
    /// <summary>
    /// 사용한 스킬 효과를 저장할 변수
    /// </summary>
    SkillEfferct skillEfferct;
    /// <summary>
    /// 플레이어 코어 
    /// </summary>
    PlayerCore playerCore;

    /// <summary>
    /// 턴매니저
    /// </summary>
    TrunManager trunManager;
    /// <summary>
    /// 이동 횟수 텍스트ui
    /// </summary>
    [SerializeField] TextMeshProUGUI moveCountText;
    /// <summary>
    /// 방어 횟수 텍스트ui
    /// </summary>
    [SerializeField] TextMeshProUGUI rectCountText;
    /// <summary>
    /// 마나스킬 사용 횟수 텍스트ui
    /// </summary>
    [SerializeField] TextMeshProUGUI mpCountText;
    /// <summary>
    /// 최대 사용 가능한 횟수
    /// </summary>
    [SerializeField] int setMoveCount = 0;
    /// <summary>
    /// 최대 사용 가능한 횟수
    /// </summary>
    [SerializeField] int setRectCount = 0;
    /// <summary>
    /// 최대 사용 가능한 횟수
    /// </summary>
    [SerializeField] int setMpCount = 0;
    /// <summary>
    /// 현재 남은 스킬수
    /// </summary>
    int moveCount = 0;
    /// <summary>
    /// 현재 남은 스킬수
    /// </summary>
    int rectCount =0;
    /// <summary>
    /// 현재 남은 스킬수
    /// </summary>
    int mpCount =0;

    private void Awake()
    {
        trunManager = GameManager.Instance.TrunManager;
        playerCore = GetComponent<PlayerCore>();
    }
    private void Start()
    {
        OnSkillCountReset();
    }
    /// <summary>
    /// 플레이어가 스킬을 사용했을 경우 실행 
    /// </summary>
    /// <param name="useSkillCostType">스킬 비용 타입</param>
    /// <param name="useSkillEfferct">스킬 효과</param>
    public void OnPlayerSkill(SkillCostType useSkillCostType, SkillEfferct useSkillEfferct)
    {
        //cp 사용이묜
        if(useSkillCostType == SkillCostType.CP)
        {
            //사용할 비용 확인
            if(playerCore.CP < 1)
            {
                return;
            }
            switch (useSkillEfferct)
            {
                case SkillEfferct.Move:
                    //플레이어 턴이 아니면 함수 중지
                    if (trunManager.nowTrun != TrunManager.NowTrun.Player)
                        return;
                    //이동 타일 활성
                    GameManager.Instance.GridManager.OnPlayerMove();
                    //비용감소
                    playerCore.CP--;
                    break;
                case SkillEfferct.MP:
                    //플레이어 턴이 아니면 함수 중지
                    if (trunManager.nowTrun != TrunManager.NowTrun.Player)
                        return;
                    //마나 회복
                    playerCore.MP += 2;
                    //비용감소
                    playerCore.CP--;
                    break;
                case SkillEfferct.Rect:
                    //대응 턴일 때만 사용
                    if(trunManager.nowTrun == TrunManager.NowTrun.Recting)
                    {
                        //데미지 감소
                        trunManager.playerHitDamage.HitDamage -= 2;
                        //비용감소
                        playerCore.CP--;
                    }
                break;
                case SkillEfferct.ExSkill:
                    if (playerCore.CP < 3)
                        return;
                    //플레이어 턴일 때만 사용
                    if (trunManager.nowTrun != TrunManager.NowTrun.Player)
                        return;
                    //마나 고정 
                    playerCore.MP =7;
                    //비용 감소
                    playerCore.CP-=3;
                    break;
            }
        }
        else
        {
            //소모할 카드가 있는지 확인
            if(playerCore.playerDeck.handCards.Count < 1)
            {
                return;
            }
            //대응 효과인데 대응 턴이 아니면 함수 중지
            if(useSkillEfferct == SkillEfferct.Rect && trunManager.nowTrun != TrunManager.NowTrun.Recting)
            {
                return;
            }
            //변수 저장
            skillEfferct = useSkillEfferct;
            //버릴 카드 선택 ui띄우기 및 다음 함수 저장
            playerCore.cardSelectUI.nextAction = OnCardSkillEffect;
            playerCore.cardSelectUI.OnEnableScroll(playerCore.playerDeck.handCards);
        }
    }
    /// <summary>
    /// 카드를 소모로 사용한 스킬 효과 실행 함수
    /// </summary>
    /// <param name="cardId"></param>
    void OnCardSkillEffect(int cardId)
    {

        switch (skillEfferct)
        {
            //한 칸 이동
            case SkillEfferct.Move:
                if (trunManager.nowTrun != TrunManager.NowTrun.Player)
                    return;
                if (moveCount < 1)
                    return;
                GameManager.Instance.GridManager.OnPlayerMove();
                playerCore.playerDeck.handCards.Remove(cardId);
                playerCore.playerDeck.usedCards.Add(cardId);
                GameManager.Instance.HandCardManager.cardArrange.RemoveCard(cardId);

                moveCount--;
                moveCountText.text=moveCount.ToString();
                break;
            case SkillEfferct.MP:
                //mp 1회복
                if (trunManager.nowTrun != TrunManager.NowTrun.Player)
                    return;
                if(mpCount < 1)
                    return;
                playerCore.MP++;
                playerCore.playerDeck.handCards.Remove(cardId);
                playerCore.playerDeck.usedCards.Add(cardId);
                GameManager.Instance.HandCardManager.cardArrange.RemoveCard(cardId);

                mpCount--;
                mpCountText.text=rectCount.ToString();

                break;
            case SkillEfferct.Rect:
                //데미지 1감소
                if (trunManager.nowTrun != TrunManager.NowTrun.Player)
                    return;
                if (rectCount < 1)
                    return;
                if (trunManager.nowTrun == TrunManager.NowTrun.Recting)
                {
                    trunManager.playerHitDamage.HitDamage--;
                    playerCore.playerDeck.handCards.Remove(cardId);
                playerCore.playerDeck.usedCards.Add(cardId);
                playerCore.playerDeck.usedCards.Add(cardId);
                    GameManager.Instance.HandCardManager.cardArrange.RemoveCard(cardId);

                    rectCount--;
                    rectCountText.text=rectCount.ToString();
                }
                break;
        }
    }
    /// <summary>
    /// 다음 라운드 시작 시 모든 스킬 사용획수를 초기화 하는 함수
    /// </summary>
   public void OnSkillCountReset()
    {
        moveCount = setMoveCount;
        rectCount = setRectCount;
        mpCount = setMpCount;
        moveCountText.text = moveCount.ToString();
        rectCountText.text = rectCount.ToString();
        mpCountText.text = mpCount.ToString();
    }
    
}
