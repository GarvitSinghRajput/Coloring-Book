using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ArtLikeData
{
   public string art_id;

   public ArtLikeData(string art_id)
   {
      this.art_id = art_id;
   }
}


public class LikeArt
{
   public string resp { get; set; }
   public bool status { get; set; }
   public string likeCount;
}

public class ArtLikeResponse : ResponseBase
{
   public LikeArt likeArt;
}

