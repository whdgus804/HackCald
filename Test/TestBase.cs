using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestBase : MonoBehaviour
{
    TestInput testInput;
    private void Awake()
    {
        testInput = new TestInput();
    }
    private void OnEnable()
    {
        testInput.Enable();
        testInput.One.one.performed += TestOne;
        testInput.Two.two.performed += TestTwo;
        testInput.Three.three.performed += TestThree;
        testInput.Four.four.performed += TestFour;
    }


    private void OnDisable()
    {
        testInput.Four.four.performed -= TestFour;
        testInput.Three.three.performed -= TestThree;
        testInput.Two.two.performed -= TestTwo;
        testInput.One.one.performed -= TestOne;
        testInput.Disable();
    }
    protected virtual void TestFour(InputAction.CallbackContext context)
    {
    }
    protected virtual void TestThree(InputAction.CallbackContext context)
    {
    }

    protected virtual void TestTwo(InputAction.CallbackContext context)
    {
    }

    protected virtual void TestOne(InputAction.CallbackContext context)
    {
    }
}
