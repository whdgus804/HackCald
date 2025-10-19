using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCostUI : MonoBehaviour
{
    //플레이어 mp,cp,받은 피해 수치가 증감되면 ui아이콘 똑같이 증감
    /// <summary>
    /// 상처 ui오브젝트 
    /// </summary>
    [SerializeField] GameObject injuredObject;
    /// <summary>
    /// 최대 받을 수 있는 피해량
    /// </summary>
    [SerializeField] int maxInjuredCount;
    /// <summary>
    /// mpui오브젝트 
    /// </summary>
    [SerializeField] GameObject mpUIobject;
    /// <summary>
    /// 최대 저장 가능 mp수량
    /// </summary>
    [SerializeField] int maxMP;
    /// <summary>
    /// cpui 오브젝트
    /// </summary>
    [SerializeField] GameObject cPUIObject;
    /// <summary>
    /// 최대 저장할 수 있는 cp수량
    /// </summary>
    [SerializeField] int maxCP;
    /// <summary>
    /// 현재 피해량
    /// </summary>
    int injured = 0;
    public int Injurd
    {
        get => injured;
        set
        {
            //최대량 보다 크면 최대량으로 고정
            if(value > maxInjuredCount)
                value= maxInjuredCount;
            //음수면 0으로 저장
            if (value < 0)
                value = 0;
            //현재 수에 비례하여 ui를 보여주는 함수 실행
            SetInjuredUI(value);
            //현재 피해량 변경
            injured = value;
        }
    }
    /// <summary>
    /// 현재 mp 
    /// </summary>
    int mp= 0;
    public int MP
    {
        get => mp;
        set
        {
            //최대치 보다 크면 최대치
            if(value > maxMP)
                value= maxMP;
            //음수면 0
            if(value < 0)
                value = 0;
            //함수 실행
            SetMpUI(value);
            //변수 변경
            mp = value;
        }
    }
    /// <summary>
    /// 현재 cp수량
    /// </summary>
    int cP = 0;
    public int CP
    {
        get => cP;
        set
        {
            //최대치 초과하면 변수 변경
            if(value > maxCP)
                value= maxCP;
            //음수면 0으로 변경
            if(value < 0)
                value = 0;
            //함수실행
            SetCpUI(value);
            //변수 변경
            cP = value;
        }
    }
    /// <summary>
    /// 현재 피해량에 비례하여 ui이미지를 보여주는 함수
    /// </summary>
    /// <param name="setCount">새로 변경될 양</param>
    void SetInjuredUI(int setCount)
    {
        //새로 변경될 수가 기존 수보다 적으면 모든 자식끄기
        if(setCount < injured)
        {
            foreach(Transform child in injuredObject.transform)
            {
                child.gameObject.SetActive(false);
            }
        }
        //현재 변경되어야 할 수만큼 자식 활성화
        for(int i = 0; i < setCount; i++)
        {
            injuredObject.transform.GetChild(i).gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 현재 mp애 비례하여 ui활성
    /// </summary>
    /// <param name="setCount">새로 변경될 양</param>
    void SetMpUI(int setCount)
    {
        //기존 보다 적으면 모든 자식 끄기
        if(setCount < mp)
        {
            foreach(Transform child in mpUIobject.transform)
            {
                child.gameObject.SetActive(false);
            }
        }
        //현재 수에 비례하여 자식 활성화
        for(int i = 0;i < setCount; i++)
        {
            mpUIobject.transform.GetChild(i).gameObject.SetActive(true);
        }
    }
    /// <summary>
    /// 현재 cp에 비례하여 ui활성 함수
    /// </summary>
    /// <param name="setCount"></param>
    void SetCpUI(int setCount)
    {
        //기존보다 적으면 모든 자식 끄기
        if(setCount < cP)
        {
            foreach(Transform child in cPUIObject.transform)
            {
                child.gameObject.SetActive(false);
            }
        }
        //변경될 수를 반영하여 자식 활성화
        for(int i = 0;i <setCount; i++)
        {
            cPUIObject.transform.GetChild(i).gameObject.SetActive(true);
        }
    }
}
