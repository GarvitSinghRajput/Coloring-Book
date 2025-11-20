using System;

[Serializable]
public class SignUpData
{
    public string email;
    public string password;

    public SignUpData(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}