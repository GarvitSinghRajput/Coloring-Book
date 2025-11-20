using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class VillianFairyTaleBookImagesScreen : IState
{
    private readonly VillianFairyTaleBookImagesUI _villianFairyTaleBookImagesUI;

    public VillianFairyTaleBookImagesScreen(VillianFairyTaleBookImagesUI villianFairyTaleBookImagesUI)
    {
        _villianFairyTaleBookImagesUI = villianFairyTaleBookImagesUI;
    }

    public void Enter()
    {
        _villianFairyTaleBookImagesUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _villianFairyTaleBookImagesUI.ClearSetup();
    }
}
