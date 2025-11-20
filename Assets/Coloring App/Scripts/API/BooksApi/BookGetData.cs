using System.Collections.Generic;

[System.Serializable]
public class GetBook
{
    public string id;
    public string name;
    public string category;
}

public class BookGetResponse : ResponseBase
{
    public List<GetBook> getBook;

}
