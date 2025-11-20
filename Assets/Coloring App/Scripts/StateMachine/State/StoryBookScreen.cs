using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class StoryBookScreen : IState
{
    private readonly StoryBookSectionUI _storyBookSectionUI;

    public StoryBookScreen(StoryBookSectionUI storyBookSectionUI)
    {
        _storyBookSectionUI = storyBookSectionUI;
        
    }

    public void Enter()
    {
        _storyBookSectionUI.Setup();
       // _storyBookSectionUI.CallGetBookPageApi();
        //_storyBookSectionUI.GetAllBooks();
        //_storyBookSectionUI.AddBookPageApi();
        // _storyBookSectionUI.CallAddBookApi();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _storyBookSectionUI.ClearSetup();
    }
}
