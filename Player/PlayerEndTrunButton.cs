using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEndTrunButton : MonoBehaviour
{
    TrunManager trunManager;
    PlayerHitDamage playerHitDamage;
    private void Awake()
    {
        playerHitDamage = GameManager.Instance.PlayerHitDamage;
        trunManager = GameManager.Instance.TrunManager;
    }
    /// <summary>
    /// 플레이어가 턴을 넘기면 
    /// </summary>
    public void EndTrun()
    {
        if(trunManager.nowTrun == TrunManager.NowTrun.Recting)
        {
            GameManager.Instance.TrunManager.playerCore.Injurd++;
            playerHitDamage.EndPlayerTrunAndHit();
        }else if(trunManager.nowTrun == TrunManager.NowTrun.Player)
        {
            trunManager.OnActionStart();
        }
        trunManager.trunButton.interactable = false;
    }
}
