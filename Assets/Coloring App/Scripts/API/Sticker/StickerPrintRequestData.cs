using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickerPrintRequestData
{
    public string category;
    public string name;
    public string phone_no;
    public string address;
    public string pin_code;

    public StickerPrintRequestData(string _category, string _name, string _phoneNo, string _address,string _pinCode)
    {
        category = _category;
        name = _name;
        phone_no = _phoneNo;
        address = _address;
        pin_code = _pinCode;
    }
}

public class StickerPrintRequestResponse : ResponseBase
{
    public string result;
}
