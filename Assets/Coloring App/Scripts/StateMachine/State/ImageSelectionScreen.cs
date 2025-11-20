using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class ImageSelectionScreen : IState
{
    private readonly ImageSelectionUI _imageSelectionUI;

    public ImageSelectionScreen(ImageSelectionUI imageSelectionUI)
    {
        _imageSelectionUI = imageSelectionUI;
    }

    public void Enter()
    {
        _imageSelectionUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _imageSelectionUI.ClearSetup();
    }
}
