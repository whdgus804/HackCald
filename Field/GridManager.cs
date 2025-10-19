using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    public bool canSelectSlot = true;
    /// <summary>
    /// 슬롯을 저장할 list
    /// </summary>
    [SerializeField]List<GridSlot> slots;
    /// <summary>
    /// 타일 색을 저장할 스크립트
    /// </summary>
    [SerializeField] GridColorManager colorManager;
    /// <summary>
    /// 타일의 색을 바꿔주는 스크립트
    /// </summary>
    [SerializeField] GridColorChanger colorChanger;
    /// <summary>
    /// 슬롯 좌표값이랑 같이 페어로 저장할 dictionary변수
    /// </summary>
    public Dictionary<Vector2Int,GridSlot> gridDictionary=new Dictionary<Vector2Int,GridSlot>();
    /// <summary>
    /// 필드 전용 ui
    /// </summary>
    [SerializeField]FieldUI fieldUI;

    [SerializeField] Transform pointeOBJ;

    TileClickManager tileClickManager;

    

    private void Awake()
    {
        foreach(var slot in slots)
        {
            gridDictionary.Add(slot.gridPos, slot);
        }
        slots = null;
        tileClickManager = GameManager.Instance.TileClickManager;
    }
    /// <summary>
    /// 슬롯에 마우스가 올라오면 실행
    /// </summary>
    /// <param name="gridPos"></param>
    public void OnSLotEnter(Vector2Int gridPos)
    {
        
        if (canSelectSlot)
        {
            if (fieldUI != null)
                fieldUI.ShowGridUI(true, gridPos);
            else
                Debug.LogWarning("필드 전용 ui스크립트가 지정되지 않았습니다");
            //해당 그리드의 색을 변경
            //colorChanger.OnSelectGrid(colorManager.selectMata.color, gridDictionary[gridPos]);
            pointeOBJ.gameObject.SetActive(true);
            Vector3 vector3 = gridDictionary[gridPos].transform.position;
            vector3.y = 3;
            pointeOBJ.position = vector3;
        }
    }
    public void OnSlotDown(Vector2Int gridPos)
    {
        tileClickManager.OnTileCilck(gridPos);
    }
    /// <summary>
    /// 슬롯에 마우스가 나가면 실행
    /// </summary>
    /// <param name="gridPos"></param>
    public void OnSlotExit(Vector2Int gridPos)
    {

        if(canSelectSlot)
        {
            if (fieldUI != null)
                fieldUI.ShowGridUI(false,null);
            else
                Debug.LogWarning("필드 전용 ui스크립트가 지정되지 않았습니다");
            pointeOBJ.gameObject.SetActive(false);
        }
        //해당 그리드의 색을 변경
        //colorChanger.OnSelectGrid(Color.white, gridDictionary[gridPos]);
        
    }
    /// <summary>
    /// 해당 그리드에 잼의 수량을 반환하는 함수
    /// </summary>
    /// <param name="gridPos"></param>
    /// <returns></returns>
    public int CheckGridJem(Vector2Int gridPos) => gridDictionary[gridPos].jems;

    public GridSlot GetGrid(Vector2Int gridPos) => gridDictionary[gridPos];
    /// <summary>
    /// 지정된 위치에 지정된 수량의 잼을 떨구는 함수
    /// </summary>
    /// <param name="gridPos">잼을 떨어뜨릴 위치</param>
    /// <param name="dropCount">떨어뜨릴 잼의 양</param>
    public  void DropJem(Vector2Int gridPos,int dropCount)
    {
        gridDictionary[gridPos].Jem += dropCount;
        gridDictionary[gridPos].jemSpriteRenderer.enabled = true;
        //if (gridDictionary[gridPos].jems > 2)
        //{
        //    gridDictionary[gridPos].jemSpriteRenderer.sprite = gridDictionary[gridPos].jemsSprite;
        //}
        //else
        //{
        //    gridDictionary[gridPos].jemSpriteRenderer.sprite = gridDictionary[gridPos].jemSprite;
        //}
    }

    
    /// <summary>
    /// 클래드가 공격하려는 타일을 보여주는 함수
    /// </summary>
    /// <param name="gridPos"></param>
    /// <param name="onPlayer"></param>
    public void OnCladAttackGrid(Vector2Int gridPos,bool onPlayer)
    {
        colorChanger.OnCladAttackGrid(gridDictionary[gridPos],Color.white,colorManager.attackMata.color,onPlayer);
    }


    /// <summary>
    /// 타일을 선택하능하게 혹은 초기화 시키는 함수
    /// </summary>
    /// <param name="gridos">변환 시킬 타일</param>
    /// <param name="enable">변환시킬 타입</param>
    public void GridSelectChange(Vector2Int gridos, bool enable)
    {
        gridDictionary[gridos].readyToClick = enable;
        colorChanger.OnSelectSlot(gridDictionary[gridos], enable);
    }
    public void OnGridReset()
    {
        foreach(var grid in gridDictionary.Values)
        {
            grid.OnReset(colorManager.originalColor.color);
        }
    }
    /// <summary>
    /// 지정된 타일을 리셋하는 함수
    /// </summary>
    /// <param name="gridPos"></param>
    public void OnGridReset(Vector2Int gridPos)
    {
        gridDictionary[gridPos].OnReset(colorManager.originalColor.color);
    }

    public void OnEnableSlotScript(bool enable)
    {
        foreach(var grid in gridDictionary.Values)
        {
            grid.SetEnable(enable);
        }
    }
    /// <summary>
    /// 플레이어가 한 칸 움직일 수 있는 칸을 선택하게 해주는 함수
    /// </summary>
    public void OnPlayerMove()
    {
        PlayerCore playerCore = GameManager.Instance.TrunManager.playerCore;
        List<Vector2Int> list = new List<Vector2Int>();
        GridRepositionManager gridRepositionManager = GameManager.Instance.GridRepositionManager;
        for (int i = 0; i < 4; i++)
        {
            //플레이어의 현재 위치를 기준
            Vector2Int vec = playerCore.gridPos;
            //플레이어 기준 상하좌우 한 칸 씩값 저장
            switch (i)
            {
                case 0:
                    list.Add(gridRepositionManager.RePositionGridPos(new Vector2Int(vec.x + 1, vec.y)));
                    break;
                case 1:
                    list.Add(gridRepositionManager.RePositionGridPos(new Vector2Int(vec.x - 1, vec.y)));
                    break;
                case 2:
                    list.Add(gridRepositionManager.RePositionGridPos(new Vector2Int(vec.x, vec.y + 1)));
                    break;
                case 3:
                    list.Add(gridRepositionManager.RePositionGridPos(new Vector2Int(vec.x, vec.y - 1)));
                    break;
            }
        }
        //카드 취소 버튼 활성
        CheckGridTile checkGridTile = GameManager.Instance.CheckGridTile;
        foreach (var pos in list)
        {
            //보스가 없는 타일 활성화
            if (!checkGridTile.CheckOnClad(pos))
                GridSelectChange(pos, true);
        }
        tileClickManager.readyToMove = true;
    }
    public bool InJemsCheck(Vector2Int gridpos) => (gridDictionary[gridpos].Jem > 0 ? true : false);

    public void RemoveGridJems(Vector2Int gridpos) => gridDictionary[gridpos].Jem= 0;
    
    
}
