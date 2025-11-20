using System.Collections.Generic;

public class FilterArtData
{
    public string age;
    public string self;
    public string likes;

    public FilterArtData(string age, string self, string like)
    {
        this.age = age;
        this.self = self;
        this.likes = like;
    }
}

public class FilterResponse : ResponseBase
{
    public string filterArt { get; set; }
}