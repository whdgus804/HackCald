using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New CladCard", menuName = "Custom/CladCard")]
public class CladCardData : ScriptableObject
{
    /// <summary>
    /// 100자리 수는 valtage수 10자리 수는 난이도 1노말 2면 하드 1의 자리수는 카드 고유 식별 번호
    /// </summary>
    public int id=-1;
    /// <summary>
    /// 스프라이트
    /// </summary>
    public Sprite sprite;
    //공격 범위
    public List<Vector2Int> attackGridPos = new List<Vector2Int>();
    /// <summary>
    /// 잼을 떨굴위치
    /// </summary>
    public List<Vector2Int> dropJamPos = new List<Vector2Int>();
    /// <summary>
    /// 이동/회전방향
    /// </summary>
    public List<DirectionManager.Direction> moveTrun = new List<DirectionManager.Direction>();
}
