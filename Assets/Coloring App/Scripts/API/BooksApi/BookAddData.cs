using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class BookAddData
{
    public string name;
    public string category;
    public string data;

    public BookAddData(string _name, string _category, string _data)
    {
        name = _name;
        category = _category;
        data = _data;
    }
}

public class BookAddResponse : ResponseBase
{
    public AddBook addBook;
}

public class AddBook
{
    public string id;
    public string name;
    public string category;
}


