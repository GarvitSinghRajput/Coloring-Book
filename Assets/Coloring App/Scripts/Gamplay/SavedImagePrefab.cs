using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class SavedImagePrefab : MonoBehaviour
{
    [SerializeField] private Image drawingImage;
    [SerializeField] private Button popUpButton;
    [SerializeField] private Image rankImage;
    [SerializeField] private RankHolder rankHolder;
    
    
    private LikeControl likeControl;
    private GetArt artData;
    private int rank;


    public int Rank => rank;
    public GetArt GetArt => artData;
    public event Action<SavedImagePrefab> CallBackOnClick;

    public void UpdateArtLike(string count, bool liked)
    {
        artData.like_count = count;
        artData.youLiked = liked;
    }

    public void SetImageData(GetArt getArt, LikeControl likeControl)
    {
        this.artData = getArt;
        GetImageForContent(getArt.path);
        this.likeControl = likeControl;
        rankImage.gameObject.SetActive(false);
        
        
        
    }
    
    public void SetImageData(GetArt getArt, LikeControl likeControl , int rank)
    {
        this.artData = getArt;
        this.rank = rank;
        GetImageForContent(getArt.path);
        this.likeControl = likeControl;

        if (rank < 20)
        {
            rankImage.sprite = rankHolder.rankImage[rank];
            rankImage.gameObject.SetActive(true);
        }
        else
        {
            rankImage.gameObject.SetActive(false);
        }




    }

    private void GetImageForContent(string getArtPath)
    {
        GetAllArtsApi.DownloadPic(getArtPath, CallBack);
    }

    private void CallBack(bool isSucces,Sprite image)
    {
        if (!isSucces)
        {
            GetImageForContent(GetArt.path);
            return;
        }
        if (drawingImage == null)
        {
            return;
        }

        artData.artSprite = image;
        drawingImage.sprite = image;
    }

    public void OnEnable()
    {
        popUpButton.onClick.AddListener(OnClickPopUpButton);
    }

    public void OnDisable()
    {
        popUpButton.onClick.RemoveListener(OnClickPopUpButton);
    }

    public void OnClickPopUpButton()
    {
        CallBackOnClick?.Invoke(this);
    }
}