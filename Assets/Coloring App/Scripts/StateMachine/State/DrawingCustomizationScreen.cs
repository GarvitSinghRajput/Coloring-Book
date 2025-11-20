using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class DrawingCustomizationScreen : IState
{
    private readonly DrawingCustomizationUI _drawingCustomizationUI;

    public DrawingCustomizationScreen(DrawingCustomizationUI drawingCustomizationUI)
    {
        _drawingCustomizationUI = drawingCustomizationUI;
    }

    public void Enter()
    {
        _drawingCustomizationUI.Setup();
    }

    public void Execute()
    {
       
    }

    public void Exit()
    {
        _drawingCustomizationUI.ClearSetup();
    }
}
