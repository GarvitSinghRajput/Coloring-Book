using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class MyStoryBookScreen : IState
{
    private readonly MyStoryBookUI _myStoryBookUI;

    public MyStoryBookScreen(MyStoryBookUI myStoryBookUI)
    {
        _myStoryBookUI = myStoryBookUI;
    }

    public void Enter()
    {
        _myStoryBookUI.Setup();
        
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _myStoryBookUI.ClearSetup();
    }
}
