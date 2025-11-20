using System;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;

[Serializable]
public class DrawingCharacterHolder
{
    public CharacterType characterType;
    public List<DrawingCharacterData> drawingCharacterData = new ();

    public void AddCharacter(DrawingCharacterData drawingCharacterData)
    {
        this.drawingCharacterData.Add(drawingCharacterData);
    }
    
    
}