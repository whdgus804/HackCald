using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test03_playerInfoUI : TestBase
{

    [SerializeField] PlayerCore playerCore;
    [SerializeField] HandCardManager handCardManager;
    [SerializeField] int cadId;
    protected override void TestOne(InputAction.CallbackContext context)
    {
        handCardManager.cardUIDraw.OnDrawCard(cadId);
    }
    protected override void TestTwo(InputAction.CallbackContext context)
    {
        playerCore.MP++;
    }
    protected override void TestThree(InputAction.CallbackContext context)
    {
    }
}
