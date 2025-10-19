using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerReSpawn : MonoBehaviour
{
    [SerializeField]List<Vector2Int> spawnPosition;
    GridManager gridManager;
    private void Awake()
    {
        gridManager = GameManager.Instance.GridManager;
    }
    public void OnSpawnTrun()
    {
        
        GameManager.Instance.TileClickManager.ReSpawnTrun=true;
        CheckGridTile checkGridTile = GameManager.Instance.CheckGridTile;
        foreach(var grid in spawnPosition)
        {
            if(!checkGridTile.CheckOnClad(grid))
                gridManager.GridSelectChange(grid, true);
        }
    }
}
