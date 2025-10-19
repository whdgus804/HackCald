using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHitDamage : MonoBehaviour
{
    CladCore cladCore;
    int hitDamage=0;
    public int HitDamage
    {
        get => hitDamage;
        set
        {
            hitDamage = value;
            if (hitDamage < 1)
            {
                GameManager.Instance.TrunManager.nowTrun = TrunManager.NowTrun.Clad;
            }
            else
            {
                if (!cladCore.cladAction.CheckPlayer(cladCore.claddeck.attackCard[0]))
                {
                    GameManager.Instance.TrunManager.nowTrun = TrunManager.NowTrun.Clad;
                }
            }
        }
    }
    private void Awake()
    {
        cladCore = FindAnyObjectByType<CladCore>();
    }
    /// <summary>
    /// 차감해야할 데미지가 있는 상태로 턴 종료 버튼을 누르면 실행
    /// 플레이어에게 데미지 및 턴 넘김
    /// </summary>
    public void EndPlayerTrunAndHit()
    {
        cladCore.Damage++;
        GameManager.Instance.TrunManager.nowTrun = TrunManager.NowTrun.Clad;
        GameManager.Instance.TrunManager.OnPlayerHit();
    }

}
