using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SangSangColoringImagesScreen : IState
{
    private readonly SangSangColoringImagesUI _sangSangColoringImagesUI;

    public SangSangColoringImagesScreen(SangSangColoringImagesUI sangSangColoringImagesUI)
    {
        _sangSangColoringImagesUI = sangSangColoringImagesUI;
    }

    public void Enter()
    {
        _sangSangColoringImagesUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _sangSangColoringImagesUI.ClearSetup();
    }
}
