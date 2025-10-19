using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridColorChanger : MonoBehaviour
{
    [SerializeField] GridColorManager colorManager;
    /// <summary>
    /// 클래드가 타일을 공격할 때 공격 색으로 깜빡일 함수
    /// </summary>
    /// <param name="gridSlot">색을 변할 타일</param>
    /// <param name="originalColor">원래 색</param>
    /// <param name="changeColor">바뀔 색</param>
    public void OnCladAttackGrid(GridSlot gridSlot,Color originalColor,Color changeColor,bool onplayer)
    {
        StartCoroutine(OnCladAttackGridBlink(gridSlot, originalColor,changeColor,onplayer));
    }
    IEnumerator OnCladAttackGridBlink(GridSlot gridSlot,Color originalColor,Color changeColor,bool onplayer)
    {
        WaitForSeconds waitSec = new WaitForSeconds(0.15f);

        for(int i = 0; i < 3; i++)
        {
            gridSlot.fram.color = changeColor;
            yield return waitSec;
            gridSlot.fram.color = originalColor;
            yield return waitSec;
        }
        if(onplayer)
            gridSlot.fram.color = changeColor;
        else
            GameManager.Instance.TrunManager.cladCore.cladAction.readyToNextAction = true;
    }
    public void OnSelectSlot(GridSlot gridSlot,bool onEnable)
    {
        if (onEnable)
        {
            gridSlot.fram.color = colorManager.selectMata.color;

        }
        else
        {
            gridSlot.fram.color= colorManager.originalColor.color;
        }
    }
}
