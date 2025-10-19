using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridRepositionManager : MonoBehaviour
{
    [SerializeField]GridManager gridManager;


    /// <summary>
    /// 목표 타일 값을 받고 position을 리턴하는 함수
    /// </summary>
    /// <param name="targetGridPos"></param>
    /// <returns></returns>
    public Vector3 GetVecotr3GridPosition(Vector2Int targetGridPos) => gridManager.GetGrid(targetGridPos).transform.position;


    /// <summary>
    /// 타일을 현재 기준 방향에 따라 회전 시키는 함수
    /// </summary>
    /// <param name="nowGridPos">현재 유닛 위치</param>
    /// <param name="gridPos">상호작용 타일 위치</param>
    /// <param name="direction">방향</param>
    /// <returns></returns>
    public Vector2Int RotateGridPos(Vector2Int nowGridPos, Vector2Int gridPos, DirectionManager.Direction direction)
    {
        switch (direction)
        {
            case DirectionManager.Direction.Front:
                break;
            case DirectionManager.Direction.Right:
                int x = gridPos.x;
                gridPos.x = gridPos.y;
                gridPos.y = -x;
                break;
            case DirectionManager.Direction.Back:
                gridPos *= -1;
                break; ;
            case DirectionManager.Direction.Left:
                int setx = gridPos.x;
                gridPos.x = -gridPos.y;
                gridPos.y = setx;
                break;
        }
        gridPos += nowGridPos;
        gridPos = RePositionGridPos(gridPos);
        return gridPos;
    }
    /// <summary>
    /// 타일값이 맵을 벗어났을때 재조정하는 함수
    /// </summary>
    /// <param name="nowGridPos"></param>
    /// <returns></returns>
    public Vector2Int RePositionGridPos(Vector2Int nowGridPos)
    {
        if (nowGridPos.x < -2 || nowGridPos.x > 2)          //만약 오른쪽 끝 초과했다면
        {
            if (nowGridPos.x < 0)
            {
                nowGridPos.x += 5;                          //초과한 수 만큼  반대로 이동
            }
            else
            {
                nowGridPos.x -= 5;                          //초과한 수 만큼 반대로 이동
            }
        }
        if (nowGridPos.y < -2 || nowGridPos.y > 2)          //만약 위 아래로 끝을 초과 했다면
        {
            if (nowGridPos.y < 0)
            {
                nowGridPos.y += 5;                          //초과한 수 만큼 반대로 이동
            }
            else
            {
                nowGridPos.y -= 5;                          //초과한 수 만큼 반대로 이동
            }
        }
        return nowGridPos;
    }
}
