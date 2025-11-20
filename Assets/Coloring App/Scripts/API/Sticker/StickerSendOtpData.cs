using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StickerSendOtpData
{
    public string phone_no;

    public StickerSendOtpData(string _phone)
    {
        phone_no = _phone;
    }
}

public class StickerSendOtpResponse : ResponseBase
{
    public StickerSendOtp.SendOtp sendOtp;
}

namespace StickerSendOtp
{
    public class SendOtp
    {
        public string otp;
    }
}
