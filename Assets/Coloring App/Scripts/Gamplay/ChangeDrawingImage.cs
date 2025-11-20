using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;

public class ChangeDrawingImage : MonoBehaviour
{
  
   private void Start()
   {
      ChangeImage();
   }

   public void ChangeImage()
   {
      if (DrawingData.drawingCharacterData == null)
      {
         return;
      }
      gameObject.GetComponent<Image>().sprite = DrawingData.drawingCharacterData.sprite;
   }
}

