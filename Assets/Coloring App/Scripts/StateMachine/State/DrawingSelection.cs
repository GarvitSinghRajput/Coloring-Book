using StateMachine;

public class DrawingSelection : IState
{
    private readonly DrawingSelectionUI drawingSelectionUI;

    public DrawingSelection(DrawingSelectionUI drawingSelectionUI)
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