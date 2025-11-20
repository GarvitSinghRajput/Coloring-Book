using UnityEngine;



public class UpdateArtResponse : ResponseBase
{
    public AddArt addArt;
}

public class AddArt
{
    public bool acknowledged { get; set; }
    public int modifiedCount { get; set; }
    public object upsertedId { get; set; }
    public int upsertedCount { get; set; }
    public int matchedCount { get; set; }
}