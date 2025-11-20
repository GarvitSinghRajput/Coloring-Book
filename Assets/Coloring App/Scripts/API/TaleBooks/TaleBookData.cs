using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TaleBookData : MonoBehaviour
{
    public VillianFairyTaleUI villian;
    [SerializeField] private Button bookButton;
    [SerializeField] private Text countText;
    public GetBook bookData;
    public List<GetPage> pageData;

    private void OnEnable()
    {
        bookButton.onClick.AddListener(OnClick_Book);
    }

    private void OnDestroy()
    {
        bookButton.onClick.RemoveAllListeners();
    }

    private void OnClick_Book()
    {
        //BookTitle.SetTaleBook?.Invoke(bookData.name,bookData.id, pageData);
        string bookName = bookData.name;

        if (bookName == "NewBook")
        {
            bookName = "나만의 그림책";
        }
        
        villian.bookTitle.SetData(bookName,bookData.id, pageData);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.TaleBook);
    }

    public void SetPageText(string _count)
    {
        TurnOnInteractable();
        countText.text = _count + "/8";
        
    }

    public void TurnOnInteractable()
    {
        bookButton.interactable = true;
    }
}
