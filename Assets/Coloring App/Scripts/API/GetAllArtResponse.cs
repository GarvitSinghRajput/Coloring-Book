using System.Collections.Generic;
using UnityEngine;

public class GetAllArtResponse : ResponseBase
{
    public List<GetArt> getArt;
}

[System.Serializable]
public class GetArt
{
    public string art_id { get; set; }
    public string path { get; set; }
    public string like_count { get; set; }
    public bool youLiked { get; set; }
    public string name { get; set; }
    public string age { get; set; }
    public string date;
    public Sprite artSprite;

}