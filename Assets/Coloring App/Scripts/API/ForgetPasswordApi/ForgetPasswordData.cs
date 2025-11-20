

public class ForgetPasswordData
{
   public string email;

   public ForgetPasswordData(string _email)
   {
       email = _email;
   }
}

public class ForgetPasswordResponse : ResponseBase
{
    public string forgetPassword;
    public string otp;
    public int messageCode;
}

public class ForgetPasswordSetData
{
    public string password;

    public ForgetPasswordSetData(string password)
    {
        this.password = password;
    }
}

public class ForgetPasswordSetResponse : ResponseBase
{
    public ChangePassword changePassword;
    public int messageCode;
}

public class ChangePassword
{
    public bool acknowledged;
    public int modifiedCount;
    public object upsertedId;
    public int matchedCount;
}

