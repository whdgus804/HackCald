using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test02_Trun : TestBase
{
    [SerializeField] int cardID;
    [SerializeField] CladAction action;
    TrunManager trunManager;
    private void Start()
    {
        trunManager =GameManager.Instance.TrunManager;
    }
    protected override void TestOne(InputAction.CallbackContext context)
    {
        trunManager.RoundStart();
    }
    protected override void TestTwo(InputAction.CallbackContext context)
    {
        action.OnAction(cardID);
    }
    protected override void TestThree(InputAction.CallbackContext context)
    {
        action.readyToNextAction = !action.readyToNextAction;
    }
    protected override void TestFour(InputAction.CallbackContext context)
    {
        //trunManager.playerTrun = false;
    }
}
