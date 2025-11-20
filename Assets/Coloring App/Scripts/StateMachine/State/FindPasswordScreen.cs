using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class FindPasswordScreen : IState
{
    private readonly FindPasswordUI _findPasswordUI;

    public FindPasswordScreen(FindPasswordUI findPasswordUI)
    {
        _findPasswordUI = findPasswordUI;
    }

    public void Enter()
    {
        _findPasswordUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _findPasswordUI.ClearSetup();
    }
}
