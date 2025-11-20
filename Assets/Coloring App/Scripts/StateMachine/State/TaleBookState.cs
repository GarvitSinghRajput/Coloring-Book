using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class TaleBookState : IState
{
    private readonly StoryBookSectionUI _storyBookSectionUI;

    public TaleBookState(StoryBookSectionUI storyBookSectionUI)
    {
        _storyBookSectionUI = storyBookSectionUI;
        
    }
    
    public void Enter()
    {
        _storyBookSectionUI.Setup();
    }

    public void Execute()
    {
    }

    public void Exit()
    {
        _storyBookSectionUI.ClearSetup();
    }
}
