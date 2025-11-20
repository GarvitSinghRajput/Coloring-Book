using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickerVerifyOtpData
{
   public string phone_no;
   public string otp;

   public StickerVerifyOtpData(string _phone, string _otp)
   {
      phone_no = _phone;
      otp = _otp;
   }
   
}

public class StickerVerifyOtpResponse : ResponseBase
{
   public bool varifyOtp; 
}


