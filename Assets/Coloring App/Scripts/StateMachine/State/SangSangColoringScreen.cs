using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SangSangColoringScreen : IState
{
    private readonly SangSangToonColoringUI _sangSangToonColoringUI;

    public SangSangColoringScreen(SangSangToonColoringUI sangSangToonColoringUI)
    {
        _sangSangToonColoringUI = sangSangToonColoringUI;
    }

    public void Enter()
    {
        _sangSangToonColoringUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _sangSangToonColoringUI.ClearSetup();
    }
}
