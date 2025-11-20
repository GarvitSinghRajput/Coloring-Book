using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VillianFairyTaleBook : BookBase
{
    public DrawingCharacterData[] bookPages;
    public DrawingCharacterData GetCurrentBook(int index) => bookPages[currentPage-index];

    [SerializeField] private Text leftPageNumberText;
    [SerializeField] private Text rightPageNumberText;

    [SerializeField] private bool isFrogBook;
    [SerializeField] private bool isRabbitBook;


    protected override void Start()
    {
        base.Start();
        OnFlip.AddListener(ResetFlipPages);
        OnFlip.AddListener(UpdatePageNumber);
    }

    private void UpdatePageNumber()
    {
        int leftPageNumber = currentPage - 1;
        int rightPageNumber = currentPage;
        leftPageNumberText.text = leftPageNumber.ToString();
        rightPageNumberText.text = rightPageNumber.ToString();
    }
    
    private void ResetFlipPages()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Book);
        RightFlipImage.sprite = null;
        LeftFlipImage.sprite = null;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        UpdatePageNumber();
    }

    private void OnDisable()
    {
        currentPage = minimumPageCount;
        leftPageNumberText.text = string.Empty;
        rightPageNumberText.text = string.Empty;
    }

    public override int TotalPageCount
    {
        get { return bookPages.Length; }
    }

    public override void DragRightPageToPoint(Vector3 point)
    {
        if (currentPage >= TotalPageCount) return;
        pageDragging = true;
        mode = FlipMode.RightToLeft;
        f = point;


        NextPageClip.rectTransform.pivot = new Vector2(0, 0.12f);
        ClippingPlane.rectTransform.pivot = new Vector2(1, 0.35f);

        Left.gameObject.SetActive(true);
        Left.rectTransform.pivot = new Vector2(0, 0);
        Left.transform.position = RightNext.transform.position;
        Left.transform.eulerAngles = new Vector3(0, 0, 0);
        LeftFlipImage.sprite = (currentPage < TotalPageCount) ? bookPages[currentPage].GetUpdatedSprite() : background;
        Left.transform.SetAsFirstSibling();
        
        Right.gameObject.SetActive(true);
        Right.transform.position = RightNext.transform.position;
        Right.transform.eulerAngles = new Vector3(0, 0, 0);
        RightFlipImage.sprite = (currentPage < TotalPageCount - 1) ? bookPages[currentPage + 1].GetUpdatedSprite() : background;

        RightPageImage.sprite = (currentPage < TotalPageCount - 2) ? bookPages[currentPage + 2].GetUpdatedSprite() : background;

        LeftNext.transform.SetAsFirstSibling();
        if (enableShadowEffect) Shadow.gameObject.SetActive(true);
        UpdateBookRTLToPoint(f);
    }

    public override void DragLeftPageToPoint(Vector3 point)
    {
        if (currentPage <= 0) return;
        pageDragging = true;
        mode = FlipMode.LeftToRight;
        f = point;

        NextPageClip.rectTransform.pivot = new Vector2(1, 0.12f);
        ClippingPlane.rectTransform.pivot = new Vector2(0, 0.35f);

        Right.gameObject.SetActive(true);
        Right.transform.position = LeftNext.transform.position;
        RightFlipImage.sprite  = bookPages[currentPage - 1].GetUpdatedSprite();
        Right.transform.eulerAngles = new Vector3(0, 0, 0);
        Right.transform.SetAsFirstSibling();

        Left.gameObject.SetActive(true);
        Left.rectTransform.pivot = new Vector2(1, 0);
        Left.transform.position = LeftNext.transform.position;
        Left.transform.eulerAngles = new Vector3(0, 0, 0);
        LeftFlipImage.sprite = (currentPage >= 2) ? bookPages[currentPage - 2].GetUpdatedSprite() : background;

        LeftPageImage.sprite = (currentPage >= 3) ? bookPages[currentPage - 3].GetUpdatedSprite() : background;

        RightNext.transform.SetAsFirstSibling();
        if (enableShadowEffect) ShadowLTR.gameObject.SetActive(true);
        UpdateBookLTRToPoint(f);
    }

    protected override void UpdateSprites()
    {  
        
        LeftPageImage.sprite = (currentPage > 0 && currentPage <= TotalPageCount) ? bookPages[currentPage-1].GetUpdatedSprite() : background;
        RightPageImage.sprite = (currentPage >= 0 && currentPage < TotalPageCount) ? bookPages[currentPage].GetUpdatedSprite() : background;
        
    }

    public override void OnClick_LeftPage()
    {
        OnClickOnButtonImage(GetCurrentBook(1));
    }

    public override void OnClick_RightPage()
    {
        OnClickOnButtonImage(GetCurrentBook(0));
    }
    
    public void OnClickOnButtonImage(DrawingCharacterData drawingCharacterData)
    {
        GameData.returnToFrogBook = isFrogBook;
        GameData.returnToRabbitBook = isRabbitBook;
        DrawingData.drawingCharacterData = drawingCharacterData;
        DrawingData.currentType = CharacterType.VillianFairyTaleBook;
        SceneManager.LoadScene(2 , LoadSceneMode.Additive);
        //LogSystem.LogEvent("duyfsdtfgyudsf");
    }
}
