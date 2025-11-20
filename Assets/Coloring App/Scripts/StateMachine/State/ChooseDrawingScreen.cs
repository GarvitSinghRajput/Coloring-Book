using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class ChooseDrawingScreen : IState
{
    private readonly ChooseDrawingUI _chooseDrawingUI;

    public ChooseDrawingScreen(ChooseDrawingUI chooseDrawingUI)
    {
        _chooseDrawingUI = chooseDrawingUI;
    }

    public void Enter()
    {
        _chooseDrawingUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _chooseDrawingUI.ClearSetup();
    }
}
