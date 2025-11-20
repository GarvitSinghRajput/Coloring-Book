using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class OrangeBoxSreen : IState
{
    private readonly DrawingSelectionUI drawingSelectionUI;

    public OrangeBoxSreen(DrawingSelectionUI drawingSelectionUI)
    {
        this.drawingSelectionUI = drawingSelectionUI;
    }

    public void Enter()
    {
        drawingSelectionUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        drawingSelectionUI.ClearSetup();
    }
}
