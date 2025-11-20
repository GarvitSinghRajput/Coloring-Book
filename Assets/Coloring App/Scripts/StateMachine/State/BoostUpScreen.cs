using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class BoostUpScreen : IState
{
    private readonly BoostUpUI _boostUpUI;

    public BoostUpScreen(BoostUpUI boostUpUI)
    {
        _boostUpUI = boostUpUI;
    }

    public void Enter()
    {
        _boostUpUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _boostUpUI.ClearSetup();
    }
}
