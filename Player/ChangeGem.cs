using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJemChanger
{
    //그리디 알고리즘
    /// <summary>
    /// 크리스탈 가격 =25
    /// </summary>
    private const int CrystalJem_Value = 25;
    /// <summary>
    /// 빨간 잼의 가격 =5
    /// </summary>
    private const int RedJem_Value = 5;
    //파란 잼은 1원
    public struct GemCount
    {
        public int crystalJem;
        public int redJem;
        public int blueJem;
    }
    /// <summary>
    /// 받은 잼을 가장 비싼 잼을 최대한 들여 교환하는 함수
    /// </summary>
    /// <param name="jem">현재 점수</param>
    /// <returns></returns>
    public GemCount ChangeGem(int jem)
    {
        //잼 수 벋기
        GemCount gem = new GemCount();
        //현재 점수 저장
        int setCount = jem;

        //25점이 얼마나 나오는지 확인
        gem.crystalJem = setCount/CrystalJem_Value;
        //남는 값을 저장
        setCount %=CrystalJem_Value;

        //5점이 얼마나 나오는지 저장
        gem.redJem = setCount/RedJem_Value;
        //남는 수 저장
        setCount %= RedJem_Value;

        //남는 수 저장
        gem.blueJem = setCount;
        //값 리턴
        return gem;
    }
}
