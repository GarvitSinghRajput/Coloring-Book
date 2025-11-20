using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using IndieStudio.DrawingAndColoring.Logic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChooseStickerImage : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    [SerializeField] private Image DefaultStickerImage;
    [SerializeField] private Image StickerImage;

    public Stickers.List stickerData;

    private string drawingData;
    public bool isInGame;
    [SerializeField] private RectTransform rectTransform;

    private DrawingCharacterData drawingCharacterData;
    [SerializeField] private Image unSelectedFrameImage;
    [SerializeField] private Sprite[] selectedFrameImage;
    [SerializeField] private Sprite defaultFrameImage;

    [SerializeField] private Button stickerButton;

    [SerializeField] private int selectedValue;
    private int cancelTouchCount;

    private ChooseDrawingUI drawingUI;
    private GameManager manager;
    public Vector3 eventDataPos;
    private Vector3 dragStartPos = Vector3.zero;

    private bool hasUsed;

    public void GetDrawingUI(ChooseDrawingUI _drawing)
    {
        drawingUI = _drawing;
    }

    public void GetManager(GameManager _manager)
    {
        manager = _manager;
    }

    public void SetWidthHeightInGame()
    {
        DefaultStickerImage.gameObject.SetActive(false);
        rectTransform.sizeDelta = Vector2.zero;
        // rectTransform.localPosition = new Vector2(0f, 0f);
    }

    public void SetStickerSprite()
    {
        StickerImage.sprite = GetSprite();
    }

    public void SetStickerData(DrawingCharacterData characterData)
    {
        this.drawingCharacterData = characterData;
        if (characterData.HasSavedData)
        {
            StickerImage.sprite = characterData.GetStickerSprite();
            drawingData = characterData.JsonData;

            StickerImage.sprite = GetSprite();
        }
        else
        {
            DefaultStickerImage.sprite = characterData.GetStickerSprite();
        }

        EnableSticker(characterData.HasSavedData);
    }

    public Sprite GetSprite()
    {
        Texture2D tex = new Texture2D(2, 2);
        byte[] bytes = Convert.FromBase64String(stickerData.base64Image);
        tex.LoadImage(bytes);
        Sprite sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f),
            100.0f);
        return sprite;
    }

    private void EnableSticker(bool hasSticker)
    {
        StickerImage.enabled = hasSticker;
        DefaultStickerImage.enabled = !hasSticker;
    }


    private bool isSelected = false;
    private Coroutine cancelCoroutine;


    public void OnClickOnSticker()
    {
        if (isInGame)
        {
           // Debug.Log("DRAWING __ ");
            
        }
        else
        {
            if (isSelected || !drawingUI.CanSelect)
            {
                if (cancelCoroutine != null)
                {
                    StopCoroutine(cancelCoroutine);
                }

                cancelTouchCount++;
                cancelCoroutine = StartCoroutine(CancelClick());
                if (cancelTouchCount >= 2)
                {
                    if (cancelCoroutine != null)
                    {
                        StopCoroutine(cancelCoroutine);
                    }

                    unSelectedFrameImage.sprite = defaultFrameImage;
                    drawingUI.RemoveStickerSelection(stickerData);
                    cancelTouchCount = 0;
                    isSelected = false;
                }

                return;
            }

            drawingUI.OnClick_StikcerSelection(stickerData);
            unSelectedFrameImage.sprite = selectedFrameImage[drawingUI.SelectedStickerData.Count-1];
            isSelected = true;
        }
    }

    private IEnumerator CancelClick()
    {
        yield return new WaitForSeconds(0.5f);
    }

    private void OnEnable()
    {
        stickerButton.onClick.AddListener(OnClickOnSticker);
    }

    private void OnDisable()
    {
        stickerButton.onClick.RemoveListener(OnClickOnSticker);
    }


    public void OnDrag(PointerEventData eventData)
    {
        if(!isInGame)
            return;
        if(hasUsed)
            return;
        rectTransform.transform.position = eventData.position;
        eventDataPos = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        
        if(!isInGame)
            return;
        
        if(hasUsed)
            return;
        Vector3 vec=Vector3.zero;
        if (Camera.main != null)
        {
            vec=Camera.main.ScreenToWorldPoint(eventDataPos);
        }

        var pos= new Vector3(vec.x, vec.y, 0);
        manager.CheckInHolder(stickerData.name,pos,
            delegate
            {
                manager.InstantiateDrawingContents2(stickerData.drawingObj, stickerData._id,pos);
                hasUsed = true;
                stickerButton.interactable = false;
                StickerImage.color = Color.gray;
            });
        rectTransform.transform.position = dragStartPos;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if(hasUsed)
            return;
        dragStartPos = rectTransform.transform.position;
    }
}