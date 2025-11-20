

public class BookUpdateData
{
    public string book_id;
    public string name;
    public string category;
}

public class BookUpdateResponse : ResponseBase
{
    public UpdatedBook updatedBook;
}

public class UpdatedBook
{
    public bool acknowledged;
    public int modifiedCount;
    public object upsertedId;
    public int upsertedCount;
    public int matchedCount;
}

