using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test00_Draw : TestBase
{
    [SerializeField] CardUIDraw CardUIDraw;
    [SerializeField] PlayerCore PlayerCore;
    protected override void TestOne(InputAction.CallbackContext context)
    {
        CardUIDraw.OnDrawCard(100);
    }
    protected override void TestTwo(InputAction.CallbackContext context)
    {
        CardUIDraw.OnDrawCard(101);
    }
    protected override void TestThree(InputAction.CallbackContext context)
    {
        PlayerCore.MP++;
    }
    protected override void TestFour(InputAction.CallbackContext context)
    {
        PlayerCore.MP--;
    }
}
