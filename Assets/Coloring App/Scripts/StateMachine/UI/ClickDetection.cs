using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClickDetection : MonoBehaviour
{
   public Button rightImage;
   public Button leftImage;
   [SerializeField] private BookBase book;
   
   
   // [SerializeField]
   // private DrawingCategoryHolder drawingCategoryHolder;
   
   public void OnEnable()
   {
      rightImage.onClick.AddListener(book.OnClick_RightPage);
      leftImage.onClick.AddListener(book.OnClick_LeftPage);
      //rightImage.onClick.AddListener( ()=> OnClickOnButtonImage( book.GetCurrentBook(0)));
      //leftImage.onClick.AddListener( ()=>OnClickOnButtonImage(  book.GetCurrentBook(1)));
   }

   private void OnDisable()
   {
      rightImage.onClick.RemoveAllListeners();
      leftImage.onClick.RemoveAllListeners();
   }

   public void OnClickOnButtonImage(DrawingCharacterData drawingCharacterData)
   {
      DrawingData.drawingCharacterData = drawingCharacterData;
      DrawingData.currentType = CharacterType.VillianFairyTaleBook;
      SceneManager.LoadScene(2 , LoadSceneMode.Additive);
      LogSystem.LogEvent("duyfsdtfgyudsf");
   }
}
