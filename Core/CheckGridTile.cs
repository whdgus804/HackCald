using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckGridTile : MonoBehaviour
{
    [SerializeField] PlayerCore playerCore;
    [SerializeField] CladCore cladCore;
    private void Start()
    {
        if(playerCore ==null) playerCore = FindAnyObjectByType<PlayerCore>();
        if(cladCore == null) cladCore = FindAnyObjectByType<CladCore>();
    }
    public bool CheckOnPlayer(Vector2Int gridPos) => playerCore.gridPos == gridPos;
    public bool CheckOnClad(Vector2Int gridPos) => cladCore.gridPos == gridPos;
}
