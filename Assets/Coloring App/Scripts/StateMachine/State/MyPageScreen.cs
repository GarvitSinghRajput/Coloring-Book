using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class MyPageScreen : IState
{
    private readonly MyPageUI _myPageUI;

    public MyPageScreen(MyPageUI myPageUI)
    {
        _myPageUI = myPageUI;
    }

    public void Enter()
    {
        _myPageUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _myPageUI.ClearSetup();
    }
}
