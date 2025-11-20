using System;

[Serializable]
public class VerifyOtpData
{
    public string otp;

    public VerifyOtpData(string otp)
    {
        this.otp = otp;
    }
}

public class VerifyOtpResponse : ResponseBase
{
    public string varifyOtp { get; set; }
    public int messageCode { get; set; }
}

public class UserDetails
{
    public string id { get; set; }
    public string email { get; set; }
}