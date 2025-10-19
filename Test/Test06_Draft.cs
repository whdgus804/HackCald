using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test06_Draft : TestBase
{
    TrunManager trunManager;
    PlayerCore playerCore;
    CladCore cladCore;
    PlayerReSpawn playerReSpawn;
    private void Start()
    {
        cladCore = FindAnyObjectByType<CladCore>();
        trunManager = GameManager.Instance.TrunManager;
        playerCore = FindAnyObjectByType<PlayerCore>();
        playerReSpawn =FindAnyObjectByType<PlayerReSpawn>();
    }
    protected override void TestOne(InputAction.CallbackContext context)
    {
        //GameManager.Instance.GridManager.DropJem(new Vector2Int(-2, -1), 1);
        playerCore.playerDeck.OnDrawCard();
    }
    protected override void TestTwo(InputAction.CallbackContext context)
    {
        //GameManager.Instance.GridManager.OnPlayerMove();
        trunManager.Phase++;
    }
    protected override void TestThree(InputAction.CallbackContext context)
    {
        //trunManager.StartFirstTrun();
        playerReSpawn.OnSpawnTrun();
    }
    protected override void TestFour(InputAction.CallbackContext context)
    {
        trunManager.RoundStart();
        
    }
}
