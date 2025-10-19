using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJemUI : MonoBehaviour
{
    PlayerJemChanger playerJemChanger = new PlayerJemChanger();
    [SerializeField] Transform crystakJemTrans;
    [SerializeField] Transform redJemTrans;
    [SerializeField] Transform blueJemTrans;
    [SerializeField] int jemCount;
    public int JemCount
    {
        get => jemCount;
        set
        {
            if(value > -1)
            {
                PlayerJemChanger.GemCount gems=playerJemChanger.ChangeGem(value);
                JemUISet(value,gems);
                jemCount = value;
            }
        }
    }
    /// <summary>
    /// 받은 잼에 따라 해당 ui를 비/활성 시키는 함수
    /// </summary>
    /// <param name="value"></param>
    /// <param name="gems"></param>
    void JemUISet(int value,PlayerJemChanger.GemCount gems)
    {
        crystakJemTrans.gameObject.SetActive(gems.crystalJem > 0 ? true : false);
        redJemTrans.gameObject.SetActive(gems.redJem > 0 ? true : false);
        blueJemTrans.gameObject.SetActive(gems.blueJem > 0 ? true : false);
        if(gems.crystalJem > 0)
        {
            foreach(Transform child in crystakJemTrans)
            {
                child.gameObject.SetActive(false);
            }
            for(int i = 0; i < gems.crystalJem; i++)
            {
                crystakJemTrans.GetChild(i).gameObject.SetActive(true);
            }
        }
        if(gems.redJem > 0)
        {
            foreach(Transform child in redJemTrans)
            {
                child.gameObject.SetActive(false);
            }
            for(int i =0; i < gems.redJem; i++)
            {
                redJemTrans.GetChild(i).gameObject.SetActive(true);
            }
        }
        if(gems.blueJem > 0)
        {
            foreach(Transform child in blueJemTrans)
            {
                child.gameObject.SetActive(false);
            }
            for( int i = 0;i < gems.blueJem; i++)
            {
                blueJemTrans.GetChild(i).gameObject.SetActive(true);
            }
        }
    }

}
