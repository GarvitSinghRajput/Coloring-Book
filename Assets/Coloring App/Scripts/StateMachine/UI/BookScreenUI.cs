using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Event;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;


public class BookScreenUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Text txt; 
    [SerializeField] private Button backButton;
    
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private Button myAgeButton;
    [SerializeField] private GameObject formPopup;

    [SerializeField] private float speed = 0.01f;

    // [SerializeField] private List<SavedImagePrefab> saveImage;

    [SerializeField] private LikeControl likeControl;
    [SerializeField] private AddUserDetailUI addUserDetailUI;
    
    [SerializeField] private SavedImagePrefab StarContentPrefab;
    [SerializeField] private Transform starContentParent;
    [SerializeField] private TMP_Dropdown filterDropdown;
    [SerializeField] private TextMeshProUGUI myAgeTxt;

    [SerializeField] private Color blueColor;
    [SerializeField] private Color purpleColor;
    [SerializeField] private Color yellowColor;

    [SerializeField] private Image bookImage;
    [SerializeField] private Sprite blueBookSprite;
    [SerializeField] private Sprite purpleBookSprite;
    [SerializeField] private Sprite yellowBookSprite;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }



 
    public override void Setup()
    {
        base.Setup();
        Resources.UnloadUnusedAssets();
        PopUpController.ShowLoading(true);
        SetupFilterDropdown();
        SwitchBookPage();
    }
    
    public override void ClearSetup()
    {
        base.ClearSetup();
        System.GC.Collect();
        ClearPrefabs();
        
    }
    
    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        rightButton.onClick.AddListener(OnClickRightButton);
        leftButton.onClick.AddListener(OnClickLeftButton);
        filterDropdown.onValueChanged.AddListener(FilterChange);
        myAgeButton.onClick.AddListener(OnClick_MyAgeButton);
    }
    
    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        rightButton.onClick.RemoveListener(OnClickRightButton);
        leftButton.onClick.RemoveListener(OnClickLeftButton);
        filterDropdown.onValueChanged.RemoveAllListeners();
        myAgeButton.onClick.RemoveListener(OnClick_MyAgeButton);
        var userage = PlayerPerfHandler.GetInt(PlayerPerfKey.UserAge);
        int age = 0;
        if (age == userage.data)
        {
            age++;
            
        }
        filterDropdown.value = age;
    }
    
    

    private void SwitchBookPage()
    {
        switch (GameData.currentBookSelected)
        {
            case CurrentBookSelected.NewBook:
                filterDropdown.gameObject.SetActive(true);
                myAgeTxt.transform.parent.gameObject.SetActive(false);
                txt.text = "New";
                txt.color = blueColor;
                bookImage.sprite = blueBookSprite;
                ChangeFilterValue();
                //GetAllArtsApi.GetAllArts(GetAllArtCallback);
                break;
            case CurrentBookSelected.BestBook:
                txt.text = "Best";
                txt.color = purpleColor;
                bookImage.sprite = purpleBookSprite;
                filterDropdown.value = 2;
                ChangeFilterValue();
                //FilterChange()
                // FilterArtData dataBest = new FilterArtData(string.Empty,string.Empty,"true");
                // FilterAPI.ArtFilter(dataBest, GetAllArtCallback);
                filterDropdown.gameObject.SetActive(true);
                myAgeTxt.transform.parent.gameObject.SetActive(false);
                break;
            case CurrentBookSelected.MyBook:
                txt.text =  GameData.UserData.boostUpUserName.Length > 10 ?  GameData.UserData.boostUpUserName.Substring(0,10) : GameData.UserData.boostUpUserName;
                txt.color = yellowColor;
                bookImage.sprite = yellowBookSprite;
                filterDropdown.gameObject.SetActive(false);
                SetMyAgeText();
                ChangeFilterValue();
                // FilterArtData dataMyBook = new FilterArtData(string.Empty,"true",string.Empty);
                // FilterAPI.ArtFilter(dataMyBook, GetAllArtCallback);
                break;
        }
    }

    private void ChangeFilterValue()
    {
        var userage = PlayerPerfHandler.GetInt(PlayerPerfKey.UserAge);
        if (userage.hasKey)
        {
            int age = userage.data;
            age--;
            
            filterDropdown.value = age;
        }
    }

    private void SetMyAgeText()
    {
        myAgeTxt.transform.parent.gameObject.SetActive(true);
        var userAge = PlayerPerfHandler.GetInt(PlayerPerfKey.UserAge);
        if (userAge.hasKey)
        {
            string age = string.Empty;
            string elementrySchool = string.Empty;
            if (GameData.language == Language.English)
            {
                age = "AGE";
                elementrySchool = "Elem. school";
            }
            else
            {
                age = "세반";
                elementrySchool = "초등부";
            }
            if (userAge.data > 7)
            {
                myAgeTxt.text = elementrySchool;
            }
            else
            {
                
               myAgeTxt.text = userAge.data + " " + age;
            }
        }
        else
        {
            if (GameData.language == Language.English)
            {
                myAgeTxt.text = "AGE";
                
            }
            else
            {
                myAgeTxt.text = "세반";

            }
        }
        
    }

  
    public void GetAllArtCallback(bool isSuccess,GetAllArtResponse getAllArtResponse)
    {
        PopUpController.ShowLoading(false);
        if (isSuccess)
        {
         
            ClearPrefabs();
            Debug.Log("gdhsdf"+getAllArtResponse.ResponseMessage);

            if (getAllArtResponse.getArt == null)
            {
                string msgKor = "아직 색칠자랑대회에 참여하지 않았습니다.";
                string msgEng = "You haven't participated in the Shadow and Contest yet.";
                PopUpController.HandleError(msgKor,msgEng);
                return;
            }

          

            for (var index = 0; index < getAllArtResponse.getArt.Count; index++)
            {
                
                var art = getAllArtResponse.getArt[index];
                SavedImagePrefab content = Instantiate(StarContentPrefab, starContentParent);
                if (GameData.currentBookSelected == CurrentBookSelected.BestBook)
                {
                    content.SetImageData(art, likeControl , index);
                }

                else
                {
                    content.SetImageData(art, likeControl);    
                }
                
                content.CallBackOnClick += GetArtClick;
            }
            
        }

        else
        {
            PopUpController.OnApiFailed();
            Invoke(nameof(ClosePopupError),2f);
           // SwitchBookPage();
           // Debug.Log("gdhsdf"+getAllArtResponse.ResponseMessage);
        }
    }

    private void ClosePopupError()
    {
        PopUpController.CloseError();
    }

    private void GetArtClick( SavedImagePrefab savedImagePrefab)
    {
        likeControl.ShowArt(savedImagePrefab);
    }


    private void ClearPrefabs()
    {
        foreach (Transform parent in starContentParent)
        {
            Destroy(parent.gameObject);
        }

        Resources.UnloadUnusedAssets();
    }

    

    private void SetupFilterDropdown()
    {
        for (int i = 0; i < filterDropdown.options.Count; i++)
        {
            int age = i + 1;
            string dropdownText = string.Empty;
            if (GameData.language == Language.English)
            {
                if (i == filterDropdown.options.Count - 1)
                {
                    filterDropdown.options[i].text = "Elem. school";
                    return;
                }
                dropdownText = "AGE";
                filterDropdown.options[i].text = age+" "+dropdownText;
            }
            else
            {
                if (i == filterDropdown.options.Count - 1)
                {
                    filterDropdown.options[i].text = "초등부";
                    return;
                }
                dropdownText = "세반";
                filterDropdown.options[i].text = age + " "+dropdownText;
            }
           
        }
    }

    private void FilterChange(int age)
    {
         age++;
         FilterArtData data = null;
         switch (GameData.currentBookSelected)
         {
             case CurrentBookSelected.NewBook:
                 data = new FilterArtData(age.ToString() , string.Empty, string.Empty  );
                 break;
             case CurrentBookSelected.BestBook:
                 data = new FilterArtData(age.ToString() , string.Empty, "true" );
                 break;
             case CurrentBookSelected.MyBook:
                 data = new FilterArtData(age.ToString() , "true", string.Empty  );
                 break;
             
         }
        PopUpController.ShowLoading(true);
        FilterAPI.ArtFilter(data, GetAllArtCallback);
    }

    // private void CallBackFilter(GetAllArtResponse data)
    // {
    //     if (data.succeeded)
    //     {
    //         
    //         
    //         
    //     }
    //     else
    //     {
    //         //todo show popup here saying that there was some issue 
    //     }
    // }

  
    
    

    public void OnClickBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.BoostUp);
    }

    public void OnClickRightButton()
    {
        if (scrollRect.horizontalNormalizedPosition <= 1f)
        {
            scrollRect.horizontalNormalizedPosition += speed;
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Whoosh);
        }
    }

    public void OnClickLeftButton()
    {
        if (scrollRect.horizontalNormalizedPosition >= 0f)
        {
            scrollRect.horizontalNormalizedPosition -= speed;
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Whoosh);
        }
        
    }

    private void OnClick_MyAgeButton()
    {
        formPopup.SetActive(true);
        
    }

    public void OnFilterChange()
    {
        
        /*FilterArtData filterArtData = new FilterArtData();
        FilterAPI.ArtFilter();*/
    }
}


