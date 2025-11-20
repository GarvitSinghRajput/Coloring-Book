using System;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CharacterHolder", order = 1)]
public class DrawingCategoryHolder : ScriptableObject
{
    [NonReorderable]
    public List<DrawingCharacterHolder> DrawingCharacterHolder = new();

    public void AddDrawingCharacter( CharacterType characterType, DrawingCharacterData drawingCharacterData)
    {
        foreach (var characterHolder in this.DrawingCharacterHolder)
        {
            if (characterType == characterHolder.characterType)
            {
                characterHolder.AddCharacter(drawingCharacterData);
                break;
            }
            
        }
    }


    public DrawingCharacterData[] GetDrawingCharacterData(CharacterType characterType)
    {
        foreach (var characterHolder in DrawingCharacterHolder)
        {
            if (characterHolder.characterType == characterType)
            {
                return characterHolder.drawingCharacterData.ToArray();
            }
        }

        return null;
    }
    
    
}