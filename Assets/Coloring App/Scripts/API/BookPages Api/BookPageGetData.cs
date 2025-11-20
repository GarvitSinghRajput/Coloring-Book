using System;
using System.Collections.Generic;
using UnityEngine;

public class BookPageGetData
{
    public string book_id;

    public BookPageGetData(string _bookID)
    {
        book_id = _bookID;
    }
}

public class BookPageGetResponse : ResponseBase
{
    public List<GetPage> getPages;
}

[System.Serializable]
public class GetPage
{
    public string page_id;
    public string page; //Base64data
    public string data; //Linerenderer jsondata
    public string text_data; //Linerenderer jsondata

    public Sprite sprite;

    public Sprite GetSprite()
    {
        Texture2D tex = new Texture2D(2, 2);
        byte[] bytes = Convert.FromBase64String(page);
        tex.LoadImage(bytes);
        Sprite sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f),
            100.0f);
        return sprite;
    }

}
