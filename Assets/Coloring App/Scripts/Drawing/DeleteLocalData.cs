using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class DeleteLocalData : MonoBehaviour
{
    [SerializeField] private DrawingCharacterData[] drawingCharacterDatas;
    [SerializeField] private DrawingCategoryHolder holder;

    [ContextMenu("Delete Colouring Data")]
    public void DeleteColouringLocalData()
    {
        foreach (var data in drawingCharacterDatas)
        {
            if (File.Exists(data.PathLocation))
            {
                File.Delete(data.PathLocation);
                Debug.Log("Deleted Local Data");
            }
            data.EditedSprite = string.Empty;
            data.JsonData = string.Empty;
        }
        
        Debug.Log("Deletion Completed");
        
    }

    [ContextMenu("Delete All Local Data")]
    private void DeleteAllLocalData()
    {
        foreach (var charData in holder.DrawingCharacterHolder.SelectMany(character => character.drawingCharacterData))
        {
            if (File.Exists(charData.PathLocation))
            {
                File.Delete(charData.PathLocation);
            }

            charData.EditedSprite = string.Empty;
            charData.JsonData = string.Empty;
        }
        Debug.Log("Deleted All Local Data");
    }
}
