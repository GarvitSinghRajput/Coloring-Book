using System.Collections;
using System.Collections.Generic;
using StateMachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using CustomEvent = Event.CustomEvent;

public class MyStoryBookUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button paintButton;
   // [SerializeField] private DrawingCharacterData drawingCategoryHolder;
    //[SerializeField] private Button paintButton;
    [SerializeField] private Sprite paintSprite;
    [SerializeField] private Sprite blankImage;
    [SerializeField] private StoryBook storyBook;
    [SerializeField] private TaleBook taleBook;
    [SerializeField] private string bookID;
    [SerializeField] private InputField titleInputField;
    [SerializeField] private StoryBookSectionUI myStoryBookUi;

    private bool clickedOnPaint = false;
    public List<GetPage> Pages = new ();

    public override void Setup()
    {
        base.Setup();
        paintButton.image.sprite = paintSprite;
        var title = PlayerPerfHandler.GetString(PlayerPerfKey.YellowBookTitle);
        if (title.hasKey)
        {
            titleInputField.text = title.data;
        }

        Invoke(nameof(DelayedChange),0.001f);
    }

    private void DelayedChange()
    {
        if (GameData.returnToStoryBook)
        {
            GameData.returnToStoryBook = false;
            nextButton.onClick.Invoke();
        }
        else
        {
            CallGetBookApi();
        }
    }

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        nextButton.onClick.AddListener(OnClickOnNextButton);
        paintButton.onClick.AddListener(OnClick_PaintButton);
        //paintButton.onClick.AddListener( OnClickOnPainbtButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        nextButton.onClick.RemoveListener(OnClickOnNextButton);
        paintButton.onClick.RemoveAllListeners();
        //paintButton.onClick.RemoveAllListeners();
    }

    public void OnClickBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MyScreenPage);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public void OnClickOnNextButton()
    {
        if (!string.IsNullOrEmpty(titleInputField.text) || !string.IsNullOrWhiteSpace(titleInputField.text))
        {
            //myStoryBookUi.text = titleInputField.text;
            PlayerPerfHandler.Save(PlayerPerfKey.YellowBookTitle,titleInputField.text);
           // myStoryBookUi.SetTitle(titleInputField.text);
            //titleInputField.text = string.Empty;
        }
        
       
        CallGetBookApi();
        //CallGetBookPageApi();
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.StoryBook);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }
    
    public void OnClickOnPainbtButton()
    {
        DrawingCharacterData drawingCharacterData = ScriptableObject.CreateInstance<DrawingCharacterData>();
        drawingCharacterData.sprite = blankImage;
        DrawingData.drawingCharacterData = drawingCharacterData;
        SceneManager.LoadScene(2 , LoadSceneMode.Additive);
    }
    
    private void CallGetBookApi()
    {
        PopUpController.ShowLoading(true);
        BooksApi.BookGet(BookGetCallback);
    }

    private void BookGetCallback(bool isSuccess,BookGetResponse _response)
    {
        if (!isSuccess)
        {
           CallGetBookApi();
            return;
        }
        if (_response.succeeded)
        {
            for (int i = 0; i < _response.getBook.Count; i++)
            {
                if (_response.getBook[i].category == "yellow coloring book")
                {
                    bookID = _response.getBook[i].id;
                    storyBook.bookID = bookID;
                    taleBook.bookID = bookID;
                    storyBook.SetBookInStorySection(bookID);
                    CallGetBookPageApi();
                    
                    break;
                    
                }
            }

            if (string.IsNullOrEmpty(bookID) || string.IsNullOrWhiteSpace(bookID))
            {
                for (int i = 0; i < _response.getBook.Count; i++)
                {
                 
                    bookID = _response.getBook[i].id;
                    storyBook.bookID = bookID;
                    taleBook.bookID = bookID;
                    storyBook.SetBookInStorySection(bookID);
                    CallGetBookPageApi();
                    break;
                }
            }
          
         

            
        }
    }
    
    public void CallGetBookPageApi()
    {
        BookPageGetData pageData = new BookPageGetData(bookID);
        BookPageApi.BookPageGet(pageData,BookPageCallback);
    }
    
    private void BookPageCallback(bool isSucces,BookPageGetResponse _response)
    {
        if (!isSucces)
        {
            CallGetBookPageApi();
            return;
        }
        if (_response.succeeded)
        {
            storyBook.Pages = _response.getPages;
            taleBook.Pages = _response.getPages;
            GameData.storyPages = _response.getPages;
            Pages = _response.getPages;
            Debug.Log("Count of gamedata page : "+GameData.storyPages.Count);
            storyBook.bookID = bookID;
            taleBook.bookID = bookID;
            storyBook.UpdateLeftPage();
            // if (Pages.Count > 0)
            // {
            //     paintButton.image.sprite = Pages[0].GetSprite();
            // }
            // if (clickedOnPaint)
            // {
            //     clickedOnPaint = false;
            //     storyBook.OnClick_RightPage();
            // }
        }

        if (!clickedOnPaint)
        {
            PopUpController.ShowLoading(false);
        }
    }

    public void OnClick_PaintButton()
    {
        Debug.Log("Clicked on PaintButton");
       // clickedOnPaint = true;
        taleBook.OnClick_LeftPage();
        //CallGetBookApi();
    }
}


