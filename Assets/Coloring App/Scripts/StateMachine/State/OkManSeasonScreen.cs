using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class OkManSeasonScreen : IState
{
    private readonly OkManSeasonUI _okManSeasonUI;

    public OkManSeasonScreen(OkManSeasonUI okManSeasonUI)
    {
        _okManSeasonUI = okManSeasonUI;
    }

    public void Enter()
    {
        _okManSeasonUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _okManSeasonUI.ClearSetup();
    }
}
