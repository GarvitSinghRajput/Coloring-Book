using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class OkManSeasonUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button SpringBtn;
    [SerializeField] private Button autumnBtn;
    [SerializeField] private Button summerBtn;
    [SerializeField] private Button winterBtn;
    [SerializeField] private Button backButton;

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
       
       Invoke(nameof(DelayedChange),0.001f);
    }

    private void DelayedChange()
    {
        if (GameData.returnToDrawingSelection)
        {
            GameData.returnToDrawingSelection = false;
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.DrawingSelection);
        } 
        PopUpController.ShowLoading(false);
    }

    public override void AddListener()
    {
        SpringBtn.onClick.AddListener(OnClickSpringBtn);
        autumnBtn.onClick.AddListener(OnClickAutumnBtn);
        summerBtn.onClick.AddListener(OnClickSummerBtn);
        winterBtn.onClick.AddListener(OnClickWinterBtn);
        backButton.onClick.AddListener(SwitchPreviousState);
        LogSystem.LogEvent("Add Listener called");
    }

    public override void RemoveListener()
    {
        SpringBtn.onClick.RemoveListener(OnClickSpringBtn);
        autumnBtn.onClick.RemoveListener(OnClickAutumnBtn);
        summerBtn.onClick.RemoveListener(OnClickSummerBtn);
        winterBtn.onClick.RemoveListener(OnClickWinterBtn);
        backButton.onClick.RemoveAllListeners();
    }

    public void OnClickSpringBtn()
    {
        DrawingData.currentType = CharacterType.OkManSpring;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public void OnClickAutumnBtn()
    {
        
        DrawingData.currentType = CharacterType.OkManAutumn;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

        /*if (GameData.language == Language.English)
        {
            PopUpController.HandleError("This feature is in under the development");
        }

        else
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }*/
    }

    public void OnClickSummerBtn()
    {
        DrawingData.currentType = CharacterType.OkManSummer;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

        /*if (GameData.language == Language.English)
        {
            PopUpController.HandleError("This feature is in under the development");
        }

        else
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }*/
    }

    public void OnClickWinterBtn()
    {
        DrawingData.currentType = CharacterType.OkManWinter;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

        /*if (GameData.language == Language.English)
        {
            PopUpController.HandleError("This feature is in under the development");
        }

        else
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }*/
    }
    
    private void SwitchPreviousState()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

    }
}
