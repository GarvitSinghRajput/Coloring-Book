using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using StateMachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using CustomEvent = Event.CustomEvent;

public class SangSangColoringImagesUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    
    [SerializeField] private DrawingListPrefab prefab;
    [SerializeField] private Transform content;
    [SerializeField]
    private DrawingCategoryHolder drawingCategoryHolder;
    
    [SerializeField] private Button backButton;
    [SerializeField] private Text nameText;

    [SerializeField] private Button nextButton;
    
    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickOnBackButton);
        nextButton.onClick.AddListener(OnClickNextButton);
    }
    
    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickOnBackButton);
        nextButton.onClick.RemoveListener(OnClickNextButton);
    }
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
    
    public override void Setup()
    {
        base.Setup();
        AddSection();

        switch (DrawingData.currentType)
        {
            case  CharacterType.Godziller :
                if (GameData.language == Language.English)
                {
                    nameText.text = "Birth of Godzilla";
                }
                else
                {
                    nameText.text = "고질러의 탄생";
                }
                break;
            
            case  CharacterType.StarFish :
                if (GameData.language == Language.English)
                {
                    nameText.text = "Starfish Penetration";
                }
                else
                {
                    nameText.text = "불가사리의 침투";
                }
                break;
        }
    }

    public void OnClickNextButton()
    {
        DrawingData.currentType = CharacterType.StarFish;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SangSangToonImageSelection);
    }
    
    public void AddSection()
    {
        ClearPrefabs();
        DrawingCharacterData[] drawingCharacterDatas = drawingCategoryHolder.GetDrawingCharacterData(DrawingData.currentType);
        InstantiateDrawingData(drawingCharacterDatas);
    }

    private void InstantiateDrawingData(DrawingCharacterData[] drawingDatas)
    {
        for (var index = 0; index < drawingDatas.Length; index++)
        {

            if (index >= 8)
            {
                break;
            }
            var drawingData = drawingDatas[index];
            DrawingListPrefab drawingListPrefab = Instantiate(prefab, content);
            drawingListPrefab.SetData(drawingData);
        }
    }


    public void OnClickOnBackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SangSangColoring);
    }
    
    private void ClearPrefabs()
    {
        foreach (Transform prefabs in content)
        {
            Destroy(prefabs.gameObject);
        }
    }
}
