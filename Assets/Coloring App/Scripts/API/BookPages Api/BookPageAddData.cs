public class BookPageAddData
{
    public string book_id;
    public string page;
    public string data;
    public string text_data;
    
    public BookPageAddData(string _id, string _page, string _data,string _textData)
    {
        book_id = _id;
        page = _page;
        data = _data;
        text_data = _textData;
    }
}

public class BookPageAddResponse : ResponseBase
{
    public AddPage addPage;
}

public class AddPage
{
    public string id;
    public string page;
    public string data;
    public string text_data;


}
