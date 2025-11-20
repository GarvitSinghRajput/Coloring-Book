using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using Event;
using IndieStudio.DrawingAndColoring.Logic;
using Newtonsoft.Json;
using StateMachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GamePlayUIManager : MonoBehaviour
{


    [SerializeField] private Button paintTool;
     public Button colorTool;

    [SerializeField] private HandlePopUp handlePopUp;

    [SerializeField] private Button starButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button cameraButton;
    [SerializeField] private Button okButton;
    [SerializeField] private Button deleteButton;
    //[SerializeField] private Button deleteButtonPopup;
    [SerializeField] private Button crossButton;

    [SerializeField] private SaveFileData saveFileData;
    [SerializeField] private Button textButton;
    [SerializeField] private Button iButton;

    [SerializeField] private Animator flapAnimation;
    [SerializeField] private Button arrowButton;
    [SerializeField] private bool isWorking = false;
    [SerializeField] private GameObject flapPopup;

    [SerializeField] private GameManager manager;

    private static UIHolder uiHolder;

    public TakeSS TakeSs;
    [SerializeField] private Transform textFieldHolder;
    [SerializeField] private TextDataHolder textDataHolder;

    [SerializeField] private DrawingCharacterData emptyCharacter;
    

    private void OnValidate()
    {
        saveFileData = FindObjectOfType<SaveFileData>();
    }

    public void Start()
    {   
        
        PopUpManager.Initialise(handlePopUp);
        
        PopUpManager.CloseColorPopUp();

        if (uiHolder == null)
        {
            uiHolder = FindObjectOfType<UIHolder>();
        }
        
        uiHolder.gameObject.SetActive(false);

        if (DrawingData.currentType == CharacterType.ColouringGame)
        {
            iButton.gameObject.SetActive(true);
        }
        else
        {
            iButton.gameObject.SetActive(false);
            textButton.gameObject.SetActive(false);
        }


        // switch (DrawingData.currentType)
        // {
        //     case CharacterType.VillianFairyTaleBook:
        //         iButton.gameObject.SetActive(false);
        //         textButton.gameObject.SetActive(false);
        //         break;
        //     case CharacterType.OkMan :
        //         iButton.gameObject.SetActive(false);
        //         textButton.gameObject.SetActive(false);
        //         break;
        //     case CharacterType.ColouringGame :
        //         iButton.gameObject.SetActive(true);
        //         textButton.gameObject.SetActive(false);
        //         break;
        //     case CharacterType.LetterColoringPageKorean :
        //         iButton.gameObject.SetActive(false);
        //         textButton.gameObject.SetActive(false);
        //         break;
        //     case CharacterType.LetterColoringPageNumber :
        //         iButton.gameObject.SetActive(false);
        //         textButton.gameObject.SetActive(false);
        //         break;
        //     case CharacterType.LetterColouringPageAlphabet :
        //         iButton.gameObject.SetActive(false);
        //         textButton.gameObject.SetActive(false);
        //         break;
        //
        //     case CharacterType.OkManSpring:
        //         break;
        //     case CharacterType.OkManAutumn:
        //         break;
        //     case CharacterType.OkManSummer:
        //         break;
        //     case CharacterType.OkManWinter:
        //         break;
        //     case CharacterType.FairyTale:
        //         break;
        //     case CharacterType.Godziller:
        //         break;
        //     case CharacterType.StarFish:
        //         break;
        //     default:
        //         throw new ArgumentOutOfRangeException();
        // }

        

        switch (DrawingData.DrawingType)
        {
            case DrawingType.PurpleMyBook:
            {
                flapPopup.SetActive(true);
            }
            break;

            case DrawingType.YellowMyStory:
            {
                textButton.gameObject.SetActive(true);
            }
            break;
            
            case DrawingType.TaleBook:
            {
                textButton.gameObject.SetActive(true);
            }
            break;
            
         
        }
        //Debug.Log($"Character Type : {DrawingData.currentType}\nDrawing Type : {DrawingData.DrawingType}");

        // PopUpManager.CloseNotify();
    }

    public void OnEnable()
    {
        paintTool.onClick.AddListener(OnClickPaintTool);
        colorTool.onClick.AddListener(OnClickColorTool);
        saveButton.onClick.AddListener(OnClickSaveButton);
        cameraButton.onClick.AddListener(OnClickCameraButton);
        okButton.onClick.AddListener(OnClickOkButton);
        deleteButton.onClick.AddListener(OnClickDeleteButton);
       // deleteButtonPopup.onClick.AddListener((delegate { manager.ToggleTextHolders(false); }));
        crossButton.onClick.AddListener(OnClickCloseDeletePopUp);
       // textButton.onClick.AddListener(OnClickTextButton);
        starButton.onClick.AddListener(OnClickBoostButton);
        arrowButton.onClick.AddListener(OnClickArrowButton);
        iButton.onClick.AddListener(OnClick_IButton);
        textButton.onClick.AddListener(OnClick_TextButton);
        UIEvents.SetButtonIntractable += HandleButtonEvent;
    }


    public void OnClick_IButton()
    {
        

        if (DrawingData.drawingCharacterData.characterCardEng != null ||
            DrawingData.drawingCharacterData.characterCardKor != null)
        {
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
            Sprite cardImage = GameData.language == Language.English
                ? DrawingData.drawingCharacterData.characterCardEng
                : DrawingData.drawingCharacterData.characterCardKor;
            PopUpManager.ShowInfoCard(cardImage);
            
        }
        else
        {
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Negative);
            string message = string.Empty;
            if (GameData.language == Language.English)
            {
                message = "Character Information\nwill be released soon.";
            }
            else
            {
                message = "이 캐릭터의 정보는 추후 오픈 될 예정이에요.";
            }
            PopUpManager.OnWarningPopUp(message);
            
        }
        
    }

    public void OnClick_TextButton()
    {
       var text =  Instantiate(textDataHolder, textFieldHolder);
       manager.AddTextDataHolder(text); 
    }

    private void HandleButtonEvent(bool obj)
    {
        colorTool.interactable = obj;
    }

    public void OnDisable()
    {
        paintTool.onClick.RemoveListener (OnClickPaintTool);
        colorTool.onClick.RemoveListener(OnClickColorTool);
        saveButton.onClick.RemoveListener(OnClickSaveButton);
        cameraButton.onClick.RemoveListener(OnClickCameraButton);
        okButton.onClick.RemoveListener(OnClickOkButton);
        deleteButton.onClick.RemoveListener(OnClickDeleteButton);
        //deleteButtonPopup.onClick.RemoveAllListeners();
        crossButton.onClick.RemoveListener(OnClickCloseDeletePopUp);
      //  textButton.onClick.RemoveListener(OnClickTextButton);
        starButton.onClick.RemoveListener(OnClickBoostButton);
        arrowButton.onClick.RemoveListener(OnClickArrowButton);
        iButton.onClick.RemoveListener(OnClick_IButton);
        textButton.onClick.RemoveListener(OnClick_TextButton);
        UIEvents.SetButtonIntractable -= HandleButtonEvent;
    }

    public void OnClickArrowButton()
    {
        if (isWorking)
        {
            flapAnimation.Play("Flap Animation Up");
            isWorking = false;
        }

        else
        {
            isWorking = true;
            flapAnimation.Play("Flap Animation Down");
        }
       
    }

    public void OnClickPaintTool()
    {
        //colorTool.interactable = true;
        PopUpManager.CloseColorPopUp();
        PopUpManager.HandleNotify();
    }
    
    public void OnClickColorTool()
    {
        
        PopUpManager.CloseNotify();
        PopUpManager.HandleColorPopUp();
        
    }
    
    
    public void OnClickCameraButton()
    {
        //PopUpManager.OpenNoticePopUp();
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Gliss);
        string message = string.Empty;
        if (GameData.language == Language.English)
        {
            message = "The painted picture \nhas been saved to the album!";
        }
        else
        {
            message = "색칠한 그림이\n앨범에 저장되었어요!";
        }
        handlePopUp.ShowSavePopup(message);
        TakeSs.ClickShare(delegate { handlePopUp.DisableSavePopup(); });
    }

    public void OnClickSaveButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Gliss);
        //PopUpManager.OnShowLoading(true);
        string message = string.Empty;
        if (GameData.language == Language.English)
        {
            message = "I'm saving my\npainted pictures!";
        }
        else
        {
            message = "색칠한 그림을\n저장하고 있어요!";
        }
       
        switch (DrawingData.DrawingType)
        {
            case DrawingType.Normal:
            {
                handlePopUp.ShowSavePopup(message);
                saveFileData.SaveDrawingData(DoneSave);
            } break;
                
            case DrawingType.YellowMyStory:
            {
                handlePopUp.ShowSavePopup(message);
                CallBookPageUpdateYellowBookApi();
            } break;
            case DrawingType.TaleBook:
            {
                handlePopUp.ShowSavePopup(message);
                CallBookPageUpdateTaleBookApi();
            } break;
            case DrawingType.PurpleMyBook:
            {
                
                DoneSave();
                // if (string.IsNullOrEmpty(manager.InstantiatedStickerID) ||
                //     string.IsNullOrWhiteSpace(manager.InstantiatedStickerID))
                // {
                //     string msg = GameData.language == Language.English
                //         ? "We Cannot Save this without Sticker Image"
                //         : "스티커 이미지 없이는 저장할 수 없습니다.";
                //     handlePopUp.WarnPopUpOpen(msg);
                //     return;
                // }
                // handlePopUp.ShowSavePopup(message);
                // CallUpdateStickerAPI();
            } break;
                
        }
       
        
        //todo: check in switchcase which Drawing type is this and save drawing accordingly if yellow story then post in API

    }

    private void CallBookPageUpdateYellowBookApi()
    {
        string textJson = manager.GetTextDataJson();
        manager.SwitchTextParent();
        string base64 = saveFileData.GetArtBase64();
        string lineJson = saveFileData.GetDrawAreaJsonData();

        BookPageUpdateData updateData = new BookPageUpdateData(YellowStoryDrawingData.pageId, base64, lineJson, textJson);
        BookPageApi.BookPageUpdate(updateData, BookPageUpdateCallback);
    }

    private void CallBookPageUpdateTaleBookApi()
    {
        string textJson = manager.GetTextDataJson();
        manager.SwitchTextParent();
        string base64 = saveFileData.GetArtBase64();
        string lineJson = saveFileData.GetDrawAreaJsonData();

        BookPageUpdateData updateData = new BookPageUpdateData(TaleBookDrawingData.pageId, base64, lineJson, textJson);
        BookPageApi.BookPageUpdate(updateData, BookPageUpdateCallback);
    }

    private void CallUpdateStickerAPI()
    {
        string base64 = saveFileData.GetArtBase64();
        string lineJson = saveFileData.GetDrawAreaJsonData();
        UpdateStickerData data = new(manager.InstantiatedStickerID, lineJson, base64);
        UpdateStickerApi.UpdateSticker(data, UpdateStickerCallback);
    }

    private void BookPageUpdateCallback(bool isSucces,BookPageUpdateResponse _response)
    {
        if (!isSucces)
        {
            switch (DrawingData.DrawingType)
            {
                case DrawingType.TaleBook:
                    CallBookPageUpdateTaleBookApi();
                    break;
                case DrawingType.YellowMyStory:
                    CallBookPageUpdateYellowBookApi();
                    break;
            }

            return;
        }
        if (_response.succeeded)
        {
            DoneSave();
        }
    }

    private void UpdateStickerCallback(bool isSuccess,UpdateStickerResponse _response)
    {
        if (!isSuccess)
        {
            CallUpdateStickerAPI();
            return;
        }
        if (_response.succeeded)
        {
            DoneSave();
        }
    }



    private void DoneSave()
    {
        //PopUpController.ShowLoading(false);
        SceneManager.UnloadSceneAsync(2);
        if (DrawingData.DrawingType == DrawingType.TaleBook)
        {
            DrawingData.DrawingType = DrawingType.Normal;
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MyStoryBook);
        }
        else if ( DrawingData.DrawingType == DrawingType.YellowMyStory)
        {
            DrawingData.DrawingType = DrawingType.Normal;
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MyStoryBook);
        }
        else if (DrawingData.DrawingType == DrawingType.PurpleMyBook)
        {
            DrawingData.DrawingType = DrawingType.Normal;
            CustomEvent.EmitEvent(EventEnum.ChangeState, GameData.LastState);
        }
        else
        {
            DrawingData.DrawingType = DrawingType.Normal;

            if (DrawingData.currentType == CharacterType.VillianFairyTaleBook)
            {
                CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.VillianFairyTale);
            }
            else if (DrawingData.currentType == CharacterType.ColouringGame)
            {
                if (GameData.returnToStickerBook)
                {
                    GameData.returnToStickerBook = false;
                    CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SavedImages);
                }
                else
                {
                    CustomEvent.EmitEvent(EventEnum.ChangeState, GameData.LastState);
                }
            }
            else if (DrawingData.currentType is CharacterType.OkManAutumn or CharacterType.OkMan
                     or CharacterType.OkManSpring or CharacterType.OkManSummer or CharacterType.OkManWinter)
            {
                GameData.returnToDrawingSelection = true;
                CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.OkManSeason);
               
            }
            else if (DrawingData.currentType is CharacterType.LetterColoringPageKorean
                     or CharacterType.LetterColoringPageNumber or CharacterType.LetterColouringPageAlphabet)
            {
                GameData.returnToDrawingSelection = true;
                CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.LetterColoring);
            }
            else
            {
                CustomEvent.EmitEvent(EventEnum.ChangeState, GameData.PreLastState);
            }
           // CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
            // if (DrawingData.currentType == CharacterType.VillianFairyTaleBook)
            // {
            //     CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
            // }
            // else
            // {
            //     CustomEvent.EmitEvent(EventEnum.ChangeState, GameData.LastState);
            // }

        }

        if (DrawingData.drawingCharacterData != null)
        {
            DrawingData.drawingCharacterData.JsonData = string.Empty;
            DrawingData.drawingCharacterData = null;
        }

        DrawingData.drawingJsonData = string.Empty;
        uiHolder.gameObject.SetActive(true);

    
    }

    public void OnClickBoostButton()
    {
        Debug.Log("sdjfgdhfdshkvhjbcckjsdbckdbcn");
        if (DrawingData.drawingCharacterData == null)
        {
            // string msg =   (GameData.language == Language.English) ? "This Drawing cannot be saved in boast up." : "이 그림은 자랑에 저장할 수 없습니다." ;
            //
            // PopUpManager.OnWarningPopUp(msg);
            // return;
            DrawingData.drawingCharacterData = emptyCharacter;
        }
        PopUpManager.OnShowLoading(true);
        UploadArtApi.UploadArtUI(saveFileData.GetArtOutput(), DrawingData.drawingCharacterData.Name,
            UploadImageCallback);
    }

    private void UploadImageCallback(bool isSuccess,UpdateArtResponse updateartresponse)
    {
        if (!isSuccess)
        {
            PopUpManager.OnShowLoading(false);
            string msg = String.Empty;
            if (GameData.language == Language.English)
            {
                msg = "Something Went Wrong";
            }
            else if (GameData.language == Language.Korean)
            {
                msg = "문제가 발생했습니다.";
            }
            handlePopUp.WarnPopUpOpen(msg);
            Invoke(nameof(DisableWarnPopup),2f);
            return;
        }
        PopUpManager.OnShowLoading(false);
        
        Debug.Log("fgsdhfsdfj");
        if (updateartresponse.succeeded)
        {
            string msg = GameData.language == Language.English ? "Drawing saved in Boast up." : "자랑에 저장한 그림.";
            handlePopUp.WarnPopUpOpen(msg);
            Debug.Log("Data"+updateartresponse.ResponseMessage);
        }
        else
        {
            Debug.Log("Data"+updateartresponse.ResponseMessage);
        }
    }

    private void DisableWarnPopup()
    {
        handlePopUp.WarnPopUpClose();
    }


    public void OnClickOkButton()
    {
        PopUpManager.CloseNoticePopUp();
    }
    
    public void OnClickDeleteButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Negative);
        PopUpManager.HandleDeletePopUp();
    }
    
    public void OnClickCloseDeletePopUp()
    {
        manager.ToggleTextHolders(true);
        PopUpManager.CloseDeletePopUp();
    }

    public void OnClickInformationButton()
    {
        PopUpManager.OpenNoticePopUp();
    }

    public void OnClickTextButton()
    {
        PopUpManager.OpenNoticePopUp();
    }
    
    
}