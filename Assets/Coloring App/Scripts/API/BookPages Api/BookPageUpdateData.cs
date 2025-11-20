public class BookPageUpdateData
{
    public string page_id;
    public string page;
    public string data;
    public string text_data;
    

    public BookPageUpdateData(string _pageId, string _page, string _data,string _text_data)
    {
        page_id = _pageId;
        page = _page;
        data = _data;
        text_data = _text_data;
    }
}

public class BookPageUpdateResponse : ResponseBase
{
    public PageUpdate pageUpdate;
}

public class PageUpdate
{
    public bool acknowledged;
    public int modifiedCount;
    public object upsertedId;
    public int upsertedCount;
    public int matchedCount;
}
