using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridSlot : MonoBehaviour
{
    //마우스를 올리면 색 변환 
    //마우스를 올리면 현재 해당 슬롯에 있는 마석 ui로 보여주기
    //타일 좌표도 같이 보여주기
    //해당 좌표에 유닛이 있으면 같이 보여주기
    //보스 유닛이면 좌표도 같이 보여주기
    /// <summary>
    /// 고유 좌표값
    /// </summary>
    public Vector2Int gridPos;
    /// <summary>
    /// 해당 슬롯에 있는 잼의 갯수
    /// </summary>
    public int jems = 0;
    public int Jem
    {
        get => jems;
        set
        {
            jems = value;
            if(jems < 1)
            {
                jemSpriteRenderer.color = Color.clear;
            }
            else
            {
                jemSpriteRenderer.color = Color.white;
                jemSpriteRenderer.sprite = jemSprite;
                if(jems > 2)
                {
                    jemSpriteRenderer.sprite = jemsSprite;
                }
            }
        }
    } 
    /// <summary>
    /// 잼 스프라이트 랜더러
    /// </summary>
    [HideInInspector]public SpriteRenderer jemSpriteRenderer;
    /// <summary>
    /// 잼 스프라이트
    /// </summary>
    public Sprite jemSprite;
    /// <summary>
    /// 여러개의 잼들 스프라이트
    /// </summary>
    public Sprite jemsSprite;
    /// <summary>
    /// 프레임 스프라이트 랜더러
    /// </summary>
    public SpriteRenderer fram;
    /// <summary>
    /// 타일들을 관리할 스크립트
    /// </summary>
    GridManager gridManager;

    public bool readyToClick = false;
    private void Awake()
    {
        gridManager = GetComponentInParent<GridManager>();
        jemSpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        jemSpriteRenderer.enabled = false;
    }
    private void OnMouseEnter()
    {
        gridManager.OnSLotEnter(gridPos);
    }
    private void OnMouseDown()
    {
        if (readyToClick)
        {
            gridManager.OnSlotDown(gridPos);
        }
    }
    private void OnMouseExit()
    {
        gridManager.OnSlotExit(gridPos);
    }
    public void OnReset(Color color)
    {
        readyToClick = false;
        fram.color = color;
    }
    public void SetEnable(bool enable)
    {
        this.enabled = enable;
    }
}
