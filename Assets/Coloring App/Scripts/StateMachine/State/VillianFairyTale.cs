using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class VillianFairyTale : IState
{
    private readonly VillianFairyTaleUI _villianFairyTaleUI;

    public VillianFairyTale(VillianFairyTaleUI villianFairyTaleUI)
    {
        _villianFairyTaleUI = villianFairyTaleUI;
    }

    public void Enter()
    {
        _villianFairyTaleUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _villianFairyTaleUI.ClearSetup();
    }
}
