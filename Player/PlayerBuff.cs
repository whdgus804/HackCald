using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBuff : MonoBehaviour
{
    /// <summary>
    /// 해당 턴에 잼을 얻었는지 저장하는 변수
    /// </summary>
    public bool getJemTrun=false;
    public int trunAttackBonus=0;
    PlayerCore playerCore;
    private void Awake()
    {
        playerCore=GetComponent<PlayerCore>();
    }
    /// <summary>
    /// 해당 턴에만 존재하는 버프유무를 초기화하는 함수
    /// </summary>
    public void OnResetTrunBuff()
    {
        getJemTrun = false;
        trunAttackBonus = 0;
        CheckInTrunBuff();
    }
    /// <summary>
    /// 턴 시작 시 적용해야할 버프가 있는지 확인후 적용하는 함수
    /// </summary>
    void CheckInTrunBuff()
    {
        CheckJewelOfVarona();
    }
    /// <summary>
    /// 버려진 덱에 114번 카드가 있으면 데미지 1증가
    /// </summary>
    public void CheckJewelOfVarona()
    {
        if (playerCore.playerDeck.usedCards.Contains(114))
        {
            trunAttackBonus++;
        }
    }
}
