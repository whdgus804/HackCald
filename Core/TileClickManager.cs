using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileClickManager : MonoBehaviour
{
    public bool readyToMove = false;
    [SerializeField] PlayerCore playerCore;
    public int usedCardID=-1;
    bool respawnTrun = false;
    
    public bool ReSpawnTrun
    {
        get => respawnTrun;
        set
        {
            respawnTrun=value;
            if (respawnTrun)
            {
                GameManager.Instance.HandCardManager.cardArrange.CardEnableSetBool(false);
                GameManager.Instance.TrunManager.trunButton.interactable = false;
            }
        }
    }
    private void Start()
    {
        if(playerCore == null)
        {
            Debug.LogWarning("플레이어 코어가 지정되지 않았습니다");
        }
    }
    /// <summary>
    /// 타일을 클릭 했을 때 실행되는 함수
    /// </summary>
    /// <param name="gridPos"></param>
    public void OnTileCilck(Vector2Int gridPos)
    {
        if (readyToMove)
        {
            playerCore.OnMove(gridPos);
            readyToMove = false;
            if(usedCardID > 0)
                GameManager.Instance.CardUseManager.UseCardDone(usedCardID);
            usedCardID = -1;
            GameManager.Instance.GridManager.OnGridReset();
        }
        else if(respawnTrun)
        {
            TrunManager trunManager = GameManager.Instance.TrunManager;
            playerCore.OnMove(gridPos);
            ReSpawnTrun= false;
            GameManager.Instance.GridManager.OnGridReset();
            if(trunManager.nowTrun == TrunManager.NowTrun.Draft)
            {
                trunManager.PlayerTrunStart();
            }
        }
    }

}
