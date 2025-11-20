using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BookTitle : MonoBehaviour
{
    [SerializeField] private Text titleTxt;
   // public static  Action<string,string,List<GetPage>> SetTaleBook;
    [SerializeField] private TaleBook book;
    [SerializeField] private StoryBookSectionUI story;
    

    public void SetData(string _title,string _bookId, List<GetPage> _pages)
    {
        titleTxt.text = _title;
        book.bookID = _bookId;
        book.Pages = _pages;
        story.bookID = _bookId;
        GameData.StoryBookID = _bookId;;
        book.UpdateLeftPage();
    }

    public void SetData(string _title, string _bookId)
    {
        titleTxt.text = _title;
        book.bookID = _bookId;
        story.bookID = _bookId;
        GameData.StoryBookID = _bookId;
    }

    private void OnDisable()
    {
        titleTxt.text = string.Empty;
       // SetTaleBook -= SetTaleBook;
    }

    public void ResetBookId() => book.bookID = string.Empty;


}
