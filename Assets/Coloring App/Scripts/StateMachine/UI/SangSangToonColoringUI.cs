using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class SangSangToonColoringUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button sectionOne;
    [SerializeField] private Button sectionTwo;
    [SerializeField] private Button backButton;

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }


    public override void AddListener()
    {
        base.AddListener();
        /*sectionOne.onClick.AddListener((() => ClickedOnCategory(CharacterType.Godziller)));
        sectionTwo.onClick.AddListener((() => ClickedOnCategory(CharacterType.StarFish)));*/
        
        sectionOne.onClick.AddListener(OnClickGodziller);
        sectionTwo.onClick.AddListener(OnClickStarFish);
        backButton.onClick.AddListener(OnClickBackButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        sectionOne.onClick.RemoveAllListeners();
        sectionTwo.onClick.RemoveAllListeners();
        backButton.onClick.RemoveListener(OnClickBackButton);
    }

    public void OnClickGodziller()
    {
        DrawingData.currentType = CharacterType.Godziller;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SangSangToonImageSelection);
    }
    
    
    public void OnClickStarFish()
    {
        DrawingData.currentType = CharacterType.StarFish;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SangSangToonImageSelection);
    }

    public void OnClickBackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MainMenu);
    }
    


    
   
}
