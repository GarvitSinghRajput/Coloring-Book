using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class VillianFairyTaleUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton; 
    [SerializeField] private Button frogBook;
    [SerializeField] private Button rabitBook;
    [SerializeField] private Button addNewBook;


    [SerializeField] private DrawingCategoryHolder holder;
    [SerializeField] private Text frogBookCompleted;
    [SerializeField] private TaleBookData taleBookPrefab;
    [SerializeField] private Transform bookPivot;

    [SerializeField] private List<GetBook> books = new();
    [SerializeField] private List<TaleBookData> taleBooks;
    //private string yellowMyStoryBookID = "63601739cd3fa72228fd1b35";
    
    public BookTitle bookTitle;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }


    public override void Setup()
    {
        base.Setup();
        Invoke(nameof(DelayedChagneScreen),0.001f);
        //ShowCompletedPages();
        //CallGetBookApi();
    }

    private void DelayedChagneScreen()
    {
      

        if (GameData.returnToFrogBook)
        {
            GameData.returnToFrogBook = false;
            GameData.returnToRabbitBook = false;
            OnClickFrogBook();
        }
        else if (GameData.returnToRabbitBook)
        {
            GameData.returnToFrogBook = false;
            GameData.returnToRabbitBook = false;
            OnClickRabitBook();
        }
    }

    private void OnDisable()
    {
       // ClearPrefabs();
    }

    private void ShowCompletedPages()
    {
        DrawingCharacterData[] drawingCharacterDatas = holder.GetDrawingCharacterData(CharacterType.VillianFairyTaleBook);

        int pagesCompleted = 0;
        for (int i = 0; i < drawingCharacterDatas.Length - 1; i += 2)
        {
            if (drawingCharacterDatas[i].HasSavedData && drawingCharacterDatas[i + 1].HasSavedData)
            {
                Debug.LogFormat("Index {0}", i);
                pagesCompleted++;
            }
        }


        frogBookCompleted.text = $"{pagesCompleted}/8";
        Debug.LogFormat("PagesCompleted {0}", pagesCompleted);
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        frogBook.onClick.AddListener(OnClickFrogBook);
        rabitBook.onClick.AddListener(OnClickRabitBook);
        addNewBook.onClick.AddListener(OnClick_AddNewBook);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        frogBook.onClick.RemoveListener(OnClickFrogBook);
        rabitBook.onClick.RemoveListener(OnClickRabitBook);
        addNewBook.onClick.RemoveAllListeners();
    }

    public void OnClickBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MainMenu);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

    }

    public void OnClickFrogBook()
    {
       
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.VillianFairyTaleFilpBook);
    }
    
    public void OnClickRabitBook()
    {
       
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.VillianFairyTaleRabitStory);
    }

    private void OnClick_AddNewBook()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MyStoryBook);
        // if (books.Count < 5)
        // {
        //     PopUpController.ShowLoading(true);
        //     BooksApi.BookAdd(new BookAddData("NewBook","VillianTale","nothing"),BookAddCallback); 
        // }
        // else
        // {
        //     string msgKor = "책을 더 만들 수 없습니다.";
        //     string msgEng = "No more books can be made.";
        //     PopUpController.HandleError(msgKor,msgEng);
        // }
    }

    private void BookAddCallback(bool isSuccess,  BookAddResponse _response)
    {
        if (isSuccess)
        {
            string bookName = _response.addBook.name;
            
            if (bookName == "NewBook" && GameData.language == Language.Korean)
            {
                bookName = "나만의 그림책";
            }
            
            
            bookTitle.SetData(bookName,_response.addBook.id);
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.TaleBook);
            PopUpController.ShowLoading(false);
        }
        else
        {
            OnClick_AddNewBook();
        }
    }
    

    private void CallGetBookApi()
    {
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
            books = _response.getBook;
            
            for (int i = 0; i < books.Count; i++)
            {
                //Debug.Log($"BookID : {books[i].id}");
                if (books[i].category == "yellow coloring book") // YellowStory
                {
                    continue;
                }

                var newBook = Instantiate(taleBookPrefab, bookPivot);
                newBook.bookData = books[i];
                newBook.villian = this;
                //newBook.TurnOnInteractable();
                taleBooks.Add(newBook);
            }

            CallAllGetBookPages();
        }
    }

    private void CallAllGetBookPages()
    {
        for (int i = 0; i < taleBooks.Count; i++)
        {
            var tale = taleBooks[i];
            CallGetBookPages(tale.bookData.id,
                delegate(bool isSuccess, BookPageGetResponse response)
                {
                    // tale.TurnOnInteractable();
                    if (!isSuccess)
                    {
                        CallAllGetBookPages();
                        return;
                    }

                    if (response.succeeded)
                    {
                        tale.pageData = response.getPages;
                        tale.SetPageText(tale.pageData.Count.ToString());
                    }
                    else
                    {
                        tale.TurnOnInteractable();
                    }
                });
        }
    }

    private void CallGetBookPages(string _bookId, BookPageApi.BookPageGetCallback callback)
    {
        BookPageGetData getData = new(_bookId);
        BookPageApi.BookPageGet(getData,callback);
    }

    private void ClearPrefabs()
    {
        if(books.Count == 0)
            return;
        
        if(taleBooks.Count == 0)
            return;
        
        foreach (var book in taleBooks)
        {
            Destroy(book.gameObject);
        }
        taleBooks.Clear();
        books.Clear();
    }
    
    

}
