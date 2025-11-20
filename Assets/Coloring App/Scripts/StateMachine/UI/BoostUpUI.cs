using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class BoostUpUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button newBook;
    [SerializeField] private Button bestBook;
    [SerializeField] private Button myBook;
    [SerializeField] private Button backButton;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
    
    public override void AddListener()
    {
        base.AddListener();
        newBook.onClick.AddListener(OnClickOnNewBook);
        myBook.onClick.AddListener(OnClickOnMyBook);
        backButton.onClick.AddListener(OnClickOnbackButton);
        bestBook.onClick.AddListener(OnClickOnBestButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        newBook.onClick.RemoveListener(OnClickOnNewBook);
        myBook.onClick.RemoveListener(OnClickOnMyBook);
        backButton.onClick.RemoveListener(OnClickOnbackButton);
        bestBook.onClick.RemoveListener(OnClickOnBestButton);
    }
    
    public void OnClickOnNewBook()
    {
        GameData.currentBookSelected = CurrentBookSelected.NewBook;
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.NewBookScreen);
    }
    
    public void OnClickOnMyBook()
    {
        GameData.currentBookSelected = CurrentBookSelected.MyBook;
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.NewBookScreen);
    }
    
    public void OnClickOnbackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MainMenu);
    }
    
    public void OnClickOnBestButton()
    {
        GameData.currentBookSelected = CurrentBookSelected.BestBook;
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.NewBookScreen);
    }
    
}
