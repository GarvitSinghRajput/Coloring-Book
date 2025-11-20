using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class BlueBoxScreen : IState
{
    private readonly BlueScreenUI _blueScreenUI;

    public BlueBoxScreen(BlueScreenUI blueScreenUI)
    {
        _blueScreenUI = blueScreenUI;
    }

    public void Enter()
    {
        _blueScreenUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _blueScreenUI.ClearSetup();
    }
}