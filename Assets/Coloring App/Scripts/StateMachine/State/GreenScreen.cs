using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class GreenScreen : IState
{
    private readonly GreenScreenUI _greenScreenUI;

    public GreenScreen(GreenScreenUI greenScreenUI)
    {
        _greenScreenUI = greenScreenUI;
    }

    public void Enter()
    {
        _greenScreenUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _greenScreenUI.ClearSetup();
    }
}
