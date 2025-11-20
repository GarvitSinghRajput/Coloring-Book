using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

///Developed by Indie Studio
///https://assetstore.unity.com/publishers/9268
///www.indiestd.com
///info@indiestd.com

namespace IndieStudio.DrawingAndColoring.Logic
{
	public class ToolContent : MonoBehaviour
	{
		[SerializeField] private GameObject selectionToggle;
		
		public bool UseSpriteForButton;

		public bool UseOtherSprite;
		/// <summary>
		/// The color of the content.
		/// </summary>
		public Gradient gradientColor;

		/// <summary>
		/// The sprite reference.
		/// </summary>
		public Sprite sprite;

		public Sprite otherSprite;

		/// <summary>
		/// Whether to apply the color of ToolContent e.g on the line,stamp.
		/// </summary>
		public bool applyColor = true;

		/// <summary>
		/// Enable content selection.
		/// </summary>
		public void EnableSelection(){
			GetComponent<Animator>().SetBool("RunScale",true);
			PopUpManager.CloseNotify();
			PopUpManager.CloseColorPopUp();
			if (selectionToggle != null)
			{
				selectionToggle.gameObject.SetActive(true); 
			}
			
		}

		private void OnValidate()
		{
			if (selectionToggle != null)
			{
				return; 
			}
			
			if (transform.childCount > 0)
			{
				selectionToggle = transform.GetChild(0).gameObject;
			}
			
		} 

		/// <summary>
		/// Disable content selection.
		/// </summary>
		public void DisableSelection(){
			
			GetComponent<Animator>().SetBool("RunScale",false);

			if (selectionToggle != null)
			{
				selectionToggle.gameObject.SetActive(false);
			}
		}
	}
}
