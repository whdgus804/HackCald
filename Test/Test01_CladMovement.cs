using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test01_CladMovement : TestBase
{
    [SerializeField] CladCore cladCore;
    protected override void TestOne(InputAction.CallbackContext context)
    {
        cladCore.OnRotate(DirectionManager.Direction.Right,true);
    }
    protected override void TestTwo(InputAction.CallbackContext context)
    {
        cladCore.OnRotate(DirectionManager.Direction.Left,true);
    }
    protected override void TestThree(InputAction.CallbackContext context)
    {
        cladCore.GetKonkBack(DirectionManager.Direction.Right);
    }
    protected override void TestFour(InputAction.CallbackContext context)
    {
        cladCore.MoveFront();
    }
}
