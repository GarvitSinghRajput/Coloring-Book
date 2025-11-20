using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LikeControl : MonoBehaviour
{
    [SerializeField] private GameObject pivot;
    [SerializeField] private Image drawingImage;
    [SerializeField] private Image likeImage;
    [SerializeField] private Sprite likedImage;
    [SerializeField] private Sprite unlikeImage;
    [SerializeField] private Button likeButton;
    [SerializeField] private TextMeshProUGUI likeCounter;
    [SerializeField] private TextMeshProUGUI username;
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private Button closeBtn;
    [SerializeField] private Button popupCloseBtn;
    [SerializeField] private Image RankImage;
    [SerializeField] private RankHolder rankHolder;
    
    private SavedImagePrefab art;
    
    

    private void OnEnable()
    {
        closeBtn.onClick.AddListener(Close);
        popupCloseBtn.onClick.AddListener(Close);
        likeButton.interactable = true;
        likeButton.onClick.AddListener(OnClickLikeButton);
    }

    private void OnDisable()
    {  closeBtn.onClick.RemoveListener(Close);
        popupCloseBtn.onClick.RemoveListener(Close);
        
        likeButton.onClick.RemoveListener(OnClickLikeButton);
    }

    private void Close()
    {
        likeCounter.text = string.Empty;
        username.text = string.Empty;
        dateText.text = string.Empty;
        ToggelePivot(false);
        
    }
    

    public void OnClickLikeButton()
    {
        likeButton.interactable = false;

        if (likeImage.sprite == likedImage)
            likeImage.sprite = unlikeImage;
        else
            likeImage.sprite = likedImage;
            
        
        
        CallArtLikeApi();
    }

    private void CallArtLikeApi()
    {
        var artId = art.GetArt.art_id;
        ArtLikeData artLikeData = new ArtLikeData(artId);
        ArtLikeApi.LikeImage(artLikeData, ArtLikeCallBack);
    }

    private void ArtLikeCallBack(bool isSucces,ArtLikeResponse data)
    {
        if (!isSucces)
        {
         CallArtLikeApi();
         return;
        }
        if (data.succeeded)
        {
            Debug.Log("Art like " + data.ResponseMessage);
            // likeImage.sprite = data.likeArt.status ? likedImage : unlikeImage;
            if (data.likeArt.status)
            {
                likeImage.sprite = likedImage;
            }
            else
            {
                likeImage.sprite = unlikeImage;
            }

            // int likeCounterAmount = Convert.ToInt32(data.likeArt.likeCount);
            likeCounter.text = data.likeArt.likeCount;
            art.UpdateArtLike(data.likeArt.likeCount, data.likeArt.status);
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Gliss);
        }
        else
        {
            Debug.Log("Art like " + data.ResponseMessage);
        }
        likeButton.interactable = true;
    }

    public void GetImageDetail(Sprite imageSprite, bool isLiked, string likeCount, string userName, string date)
    {
        username.text = userName;
        dateText.text = date;
    }

    public void ShowArt(SavedImagePrefab artPrefab)
    {
        this.art = artPrefab;
        SetUI(art);
        ToggelePivot(true);
        
    }

    private void SetUI(SavedImagePrefab art)
    {
        string date = art.GetArt.date; 
        string[] dateSplit = date.Split("-");
        string newDate = $"{dateSplit[0]}.{dateSplit[1]}.{dateSplit[2]}";
        dateText.text = newDate;
        username.text = art.GetArt.name;
        drawingImage.sprite = art.GetArt.artSprite;
        likeCounter.text = art.GetArt.like_count;
        likeImage.sprite = art.GetArt.youLiked ? likedImage : unlikeImage;
        if (GameData.currentBookSelected == CurrentBookSelected.BestBook)
        {
            if (art.Rank < 20)
            {
                RankImage.sprite = rankHolder.rankImage[art.Rank];
                RankImage.gameObject.SetActive(true);
                Debug.Log("Art rank : "+art.Rank);
                // if (art.Rank == 0)
                // {
                //     RankImage.rectTransform.sizeDelta = new Vector2(216f,216f);
                // }
                // else
                // {
                //     RankImage.rectTransform.sizeDelta = new Vector2(144f,144f);
                // }
            }
            else
            {
                RankImage.gameObject.SetActive(false);
            }

            
        }
        else
        {
            RankImage.gameObject.SetActive(false);
        }
        
    }

    private void ToggelePivot(bool active)
    {
       // gameObject.SetActive(active);
       pivot.SetActive(active);
       likeButton.interactable = true;
       
       if(active)
           likeButton.onClick.AddListener(OnClickLikeButton);
       else
           likeButton.onClick.RemoveAllListeners();
    }
}