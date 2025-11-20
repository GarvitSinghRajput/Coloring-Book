using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class LetterColoringUI : UIBase
{
    
    [SerializeField] private UIEnums stateEnum;

    [SerializeField] private Button numberButton;
    [SerializeField] private Button koreanLetter;
    [SerializeField] private Button alfabateButton;
    [SerializeField] private Button backButton;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        Invoke(nameof(DelayedChange),0.0001f);
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        numberButton.onClick.AddListener(OnClickNumberButton);
        koreanLetter.onClick.AddListener(OnClickKoreanLetter);
        alfabateButton.onClick.AddListener(OnClickAlfabateButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        numberButton.onClick.RemoveListener(OnClickNumberButton);
        koreanLetter.onClick.RemoveListener(OnClickKoreanLetter);
        alfabateButton.onClick.RemoveListener(OnClickAlfabateButton);
    }
    
    private void DelayedChange()
    {
        if (GameData.returnToDrawingSelection)
        {
            GameData.returnToDrawingSelection = false;
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.DrawingSelection);
        } 
    }

    public void OnClickNumberButton()
    {
        DrawingData.currentType = CharacterType.LetterColoringPageNumber;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

    }

    public void OnClickKoreanLetter()
    {
        DrawingData.currentType = CharacterType.LetterColoringPageKorean;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public void OnClickAlfabateButton()
    {
        DrawingData.currentType = CharacterType.LetterColouringPageAlphabet;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }



    public void OnClickBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MainMenu);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

   
}
