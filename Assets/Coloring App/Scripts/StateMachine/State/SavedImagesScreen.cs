using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SavedImagesScreen : IState
{
    private readonly SavedImagesUI _saveimageUI;

    public SavedImagesScreen(SavedImagesUI savedImagesUI)
    {
        _saveimageUI = savedImagesUI;
    }

    public void Enter()
    {
        _saveimageUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _saveimageUI.ClearSetup();
    }
}
