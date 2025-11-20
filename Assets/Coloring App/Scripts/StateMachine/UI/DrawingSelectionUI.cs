using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using Coloring_App.Scripts.StateMachine.Enums;
using StateMachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Drawing.SaveDrawing;
using Newtonsoft.Json;
using Stickers;
using Unity.VisualScripting;
using CustomEvent = Event.CustomEvent;


public class DrawingSelectionUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private GameObject characterImage;
    [SerializeField] private Button backBtn;

    // [SerializeField] private DrawingCharacterData[] okManDataSpring;
    // [SerializeField] private DrawingCharacterData[] colouringDatas;

    [SerializeField] private DrawingCategoryHolder drawingCategoryHolder;

    [SerializeField] private DrawingListPrefab prefab;

    [SerializeField] private Transform content;
    [SerializeField] private Image[] bgImage;
    [SerializeField] private Image gateImage;
    [SerializeField] private Image chImage;

    [SerializeField, NonReorderable] public SelectionUI[] selectionUI;
    
    
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Text tittleText;

    [SerializeField] private Outline outline;

    [SerializeField] private Color[] color;

    [SerializeField] private GameObject LetterNumber;
    [SerializeField] private GameObject LetterAlphabet;
    [SerializeField] private GameObject LetterKorean;
    [SerializeField] private GameObject TrainNormal;

    [SerializeField] private Transform LetterNumberContent;
    [SerializeField] private Transform LetterAlphabetContent;
    [SerializeField] private Transform LetterKoreanContent;



    [SerializeField] private GameObject spring;
    [SerializeField] private GameObject fall;
    [SerializeField] private GameObject summer;
    [SerializeField] private GameObject winter;


    [SerializeField] private Transform springHolder;
    [SerializeField] private Transform fallHolder;
    [SerializeField] private Transform summerHolder;
    [SerializeField] private Transform winterHolder;

    private List<DrawingListPrefab> drawingBoxes = new List<DrawingListPrefab>();

    private bool isInCharacterColoring = false;

   // [SerializeField] private LocalizeStringEvent stringEventHeader;
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
       
        
    }

  

    public override void Setup()
    {
        base.Setup();
        //ClearPrefabs();
        isInCharacterColoring = false;
       
        scrollRect.horizontalNormalizedPosition = 0f;
        AddSelectionList();
    }

    private void CreateDrawingData()
    {
        ClearPrefabs();
        DrawingCharacterData[] drawingCharacterDatas = drawingCategoryHolder.GetDrawingCharacterData(CharacterType.ColouringGame);
        InstantiateDrawingData(drawingCharacterDatas);
    }


    private void AddSelectionList()
    {
        SelectionUI ui = null;
        bool normal = true;
        DrawingCharacterData[] drawingCharacterDatas = drawingCategoryHolder.GetDrawingCharacterData(DrawingData.currentType);
        TrainNormal.gameObject.SetActive(true);
        LetterNumber.gameObject.SetActive(false);
        LetterKorean.gameObject.SetActive(false);
        LetterAlphabet.gameObject.SetActive(false);
        
        spring.gameObject.SetActive(false);
        fall.gameObject.SetActive(false);
        winter.gameObject.SetActive(false);
        summer.gameObject.SetActive(false);
        
    
        
        switch (DrawingData.currentType)
        {
            case  CharacterType.OkManAutumn :
                //todo change UI
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Ok Man Coloring Game";
                // }
                // else
                // {
                //     tittleText.text = "읏맨 \n 색칠놀이";
                // }
                ui =  GetSelectionUI(CharacterType.OkManAutumn);
               // outline.effectColor = color[0];
                scrollRect.horizontal = true;
                TrainNormal.gameObject.SetActive(false);
                fall.gameObject.SetActive(true);

                normal = false;
                ClearPrefabs(fallHolder);
                InstantiateDrawingData(drawingCharacterDatas,fallHolder);
                
                //  
                //InstantiateDrawingData(okManDataSpring);
                break;
            
            
            case  CharacterType.OkManSpring:
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Ok Man Coloring Game";
                // }
                // else
                // {
                //     tittleText.text = "읏맨 \n 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.OkManSpring);
                //outline.effectColor = color[0];
                scrollRect.horizontal = true;
                TrainNormal.gameObject.SetActive(false);
                spring.gameObject.SetActive(true);
                normal = false;
                ClearPrefabs(springHolder);
                InstantiateDrawingData(drawingCharacterDatas,springHolder);
                // 
                break;
            
            
            case  CharacterType.OkManWinter : 
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Ok Man Coloring Game";
                // }
                // else
                // {
                //     tittleText.text = "읏맨 \n 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.OkManWinter);
                //outline.effectColor = color[0];
               
                normal = false;
                TrainNormal.gameObject.SetActive(false);
                winter.gameObject.SetActive(true);
                ClearPrefabs(winterHolder);
                InstantiateDrawingData(drawingCharacterDatas,winterHolder);
                
                break;
            
            
            case  CharacterType.OkManSummer : 
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Ok Man Coloring Game";
                // }
                // else
                // {
                //     tittleText.text = "읏맨 \n 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.OkManSummer);
                //outline.effectColor = color[0];
             
                normal = false;
                TrainNormal.gameObject.SetActive(false);
                summer.gameObject.SetActive(true);
                ClearPrefabs(summerHolder);
                InstantiateDrawingData(drawingCharacterDatas,summerHolder);
                
                break;
            
            
            case  CharacterType.ColouringGame :
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "character coloring";
                // }
                // else
                // {
                //     tittleText.text = "캐릭터 \n 색칠놀이";
                // }
               
                ui = GetSelectionUI(CharacterType.ColouringGame);
          
                scrollRect.horizontal = true;
                //outline.effectColor = color[1];
                break;
            
            
            case CharacterType.FairyTale:
                
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "letter coloring pages";
                // }
                // else
                // {
                //     tittleText.text = "빌런동화 \n 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.FairyTale);

                break;

            
            case CharacterType.Godziller:
                
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "letter coloring pages";
                // }
                // else
                // {
                //     tittleText.text = "글자 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.Godziller);
              

                break;
            
            
            case CharacterType.StarFish:
                
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "letter coloring pages";
                // }
                // else
                // {
                //     tittleText.text = "글자 \n 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.StarFish);
                break;
            
            
            case CharacterType.LetterColoringPageKorean:

                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Letter Coloring Page";
                // }
                // else
                // {
                //     tittleText.text = "글자 \n 색칠놀이";
                // }

                ui = GetSelectionUI(CharacterType.LetterColoringPageKorean);
                scrollRect.horizontal = true;
                //outline.effectColor = color[1];
                ClearPrefabs(LetterKoreanContent);
                InstantiateDrawingData(drawingCharacterDatas,LetterKoreanContent);
                TrainNormal.gameObject.SetActive(false);
                LetterKorean.gameObject.SetActive(true);
                normal = false;
                break;
            
            
            case CharacterType.LetterColoringPageNumber:
                
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Letter Coloring Page";
                // }
                // else
                // {
                //     tittleText.text = "글자 \n 색칠놀이";
                // }
                TrainNormal.gameObject.SetActive(false);
                LetterNumber.gameObject.SetActive(true);
                normal = false;
                // ui = GetSelectionUI(CharacterType.LetterColouringPageAlphabet);
                scrollRect.horizontal = true;
               // outline.effectColor = color[1];
                
                ClearPrefabs(LetterNumberContent);
                InstantiateDrawingData(drawingCharacterDatas,LetterNumberContent);
                break;
            
            
            case CharacterType.LetterColouringPageAlphabet:
                
                // if (GameData.language == Language.English)
                // {
                //     tittleText.text = "Letter Coloring Page";
                // }
                // else
                // {
                //     tittleText.text = "글자 \n 색칠놀이";
                // }
                ui = GetSelectionUI(CharacterType.LetterColoringPageNumber);
                
                scrollRect.horizontal = true;
               // outline.effectColor = color[1];
                ClearPrefabs(LetterAlphabetContent);
                InstantiateDrawingData(drawingCharacterDatas,LetterAlphabetContent);
                TrainNormal.gameObject.SetActive(false);
                LetterAlphabet.gameObject.SetActive(true);
                normal = false;
                break;
            
            case CharacterType.VillianFairyTaleBook :
                
                Debug.Log("IN VILLIAN");
                break;
        }

        if (normal)
        {
            isInCharacterColoring = true;
            Debug.Log($"UI CHARACTER TYPE : {ui.characterType}");
            Debug.Log($"PreLastState = {GameData.PreLastState}");
            if (GameData.characterDrawingData == null)
            {
                CreateDrawingData();
            }
            SetSelectionUI(ui);
            GetColouringCharacter();
            //InstantiateDrawingData(drawingCharacterDatas);
        }
    }


    private SelectionUI GetSelectionUI(CharacterType characterType)
    {
        foreach (var ui in selectionUI)
        {
            if (ui.characterType == characterType)
            {
                return ui;
            }
        }

        LogSystem.LogErrorEvent("Could not Find UI for type {0}", characterType);
        return null;
    }
    
    private void SetSelectionUI(SelectionUI selectionUI)
    {
        if (selectionUI == null)
        {
            return;
        }

        for (int i = 0; i < bgImage.Length; i++)
        {
            bgImage[i].sprite = selectionUI.Bg[i];
        }
       
       // gateImage.sprite = selectionUI.Gate;
        chImage.sprite = selectionUI.characterImage;
    }
    

    private void InstantiateDrawingData(DrawingCharacterData[] drawingDatas)
    {
        for (var index = 0; index < drawingDatas.Length; index++)
        {
            var drawingData = drawingDatas[index];
            DrawingListPrefab drawingListPrefab = Instantiate(prefab, content);
            drawingBoxes.Add(drawingListPrefab);
            drawingListPrefab.SetData(drawingData , index, drawingDatas.Length / 2);
        }
       // PopUpController.ShowLoading(false);
    }
    
    private void InstantiateDrawingData(DrawingCharacterData[] drawingDatas, Transform parent)
    {
        for (var index = 0; index < drawingDatas.Length; index++)
        {
            var drawingData = drawingDatas[index];
            DrawingListPrefab drawingListPrefab = Instantiate(prefab, parent);
            drawingListPrefab.SetData(drawingData , index,drawingDatas.Length / 2);
        }
    }

    private void ClearPrefabs()
    {
        foreach (Transform prefabs in content)
        {
            Destroy(prefabs.gameObject);
        }
        drawingBoxes.Clear();
    }
    
    private void ClearPrefabs(Transform parent)
    {
        foreach (Transform prefabs in parent)
        {
            Destroy(prefabs.gameObject);
        }
    }


    public override void AddListener()
    {
        base.AddListener();
        backBtn.onClick.AddListener(SwitchPreviousState);
        
    }

    private void SwitchPreviousState()
    {
        scrollRect.horizontalNormalizedPosition = 0f;
       Debug.LogFormat("PreviousState {0}", GameData.PreLastState);

       if (isInCharacterColoring)
       {
           CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
       }
       else
       {
           UIEnums stateEnum = (GameData.PreLastState == UIEnums.DrawingSelection)
               ? UIEnums.MainMenu
               : GameData.PreLastState;
           CustomEvent.EmitEvent(EventEnum.ChangeState, stateEnum);
       }
      
       
       
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backBtn.onClick.RemoveAllListeners();
    }

    public void OnClickCharacterImages()
    {
        Instantiate(characterImage, transform.position, quaternion.identity);
    }
    
    

    private void GetColouringCharacter()
    {

        PopUpController.ShowLoading(true);
        // if (GameData.characterDrawingData != null)
        // {
        //     Debug.Log("Inside Null CHaracter data ");
        //     if (GameData.currentCharacterDrawingID == String.Empty && GameData.currentStickerDrawingID == string.Empty)
        //     {
        //         Debug.Log("Inside Null current character data ");
        //         PopUpController.ShowLoading(false);
        //         return;
        //     }
        //
        //     if (GameData.lastSavedData == string.Empty)
        //     {
        //         PopUpController.ShowLoading(false);
        //         return;
        //     }
        //     Debug.Log("Passed Null current character data :"+GameData.currentCharacterDrawingID);
        //    
        //     string id = String.Empty;
        //
        //     if (GameData.currentCharacterDrawingID != String.Empty)
        //     {
        //         id = GameData.currentCharacterDrawingID;
        //     }
        //     else if (GameData.currentStickerDrawingID != String.Empty)
        //     {
        //         id = GameData.currentStickerDrawingID;
        //     }
        //
        //     if (id == string.Empty)
        //     {
        //         PopUpController.ShowLoading(false);
        //         return;
        //     }
        //
        //
        //     foreach (var box in drawingBoxes)
        //     {
        //         if (box.boxName == id )
        //         {
        //             Debug.Log("Drawing Box matched : " + box.boxName);
        //             var data = JsonConvert.DeserializeObject<DrawingSaveData>(GameData.lastSavedData);
        //             box.SetData(data);
        //             GameData.currentCharacterDrawingID = string.Empty;
        //             break;
        //         }
        //     }
        //
        //     PopUpController.ShowLoading(false);
        //     return;
        // }
       
        StickerGetData stickerGetData = new StickerGetData("ColouringGame");
        GetStickerAPI.GetStickerData(stickerGetData,CallbackGetColouringCharacter);
    }

    private void CallbackGetColouringCharacter(bool succeeded, StickerResponse response)
    {
        if (!succeeded)
        {
            GetColouringCharacter();
            return;
        }
        
        if (!response.succeeded)
        {
            Debug.Log("data" + response.ResponseMessage);
            return;
        }

        if (response.result == null)
        {
            PopUpController.ShowLoading(false);
            return;
        }
       

        DrawingCharacterData[] drawingCharacterDatas = drawingCategoryHolder.GetDrawingCharacterData(DrawingData.currentType);
        
        // if (response.result == null)
        // {
        //     InstantiateDrawingData(drawingCharacterDatas);
        //     return;
        // }
        
        for (int i = 0; i < drawingBoxes.Count; i++)
        {
            DrawingListPrefab drawingListPrefab = drawingBoxes[i];
            
            
            
            foreach (var t in response.result.list)
            {
                if (/*GameData.characterDrawingData == null &&*/ drawingListPrefab.boxName == t.name)
                {
                    drawingListPrefab.setDataFromServer = true;
                    drawingListPrefab.SetStickerData(t,drawingCharacterDatas[i].StickerName,drawingCharacterDatas[i],i,drawingCharacterDatas.Length / 2,t._id);
//                    Debug.Log($"Name matched of {drawingCharacterDatas[i].Name} with {t.name}");
                }
               
            }
            //
            // if (!drawingListPrefab.setDataFromServer)
            // {
            //     drawingListPrefab.SetData(drawingCharacterDatas[i],i,drawingCharacterDatas.Length/2);
            // }
            
        }

        GameData.characterDrawingData = response.result;
        PopUpController.ShowLoading(false);
        
    }
    
 
    
}



