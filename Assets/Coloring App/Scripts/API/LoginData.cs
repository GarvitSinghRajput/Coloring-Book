public class LoginData
{
    public string username;
    public string password;

    public LoginData(string username, string password)
    {
        this.username = username;
        this.password = password;
    }
}



public class LoginResponse : ResponseBase
{
    public string loginUser;
    public int messageCode;
    public string boostUpUserReg;
    public string boostUpUserName;
    public string boostUpUserAge;
}