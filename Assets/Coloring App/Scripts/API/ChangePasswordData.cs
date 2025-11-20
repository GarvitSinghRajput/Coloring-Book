public class ChangePasswordData
{
    public string newPassword;
    public string oldPassword;

    public ChangePasswordData(string newPassword, string oldPassword)
    {
        this.newPassword = newPassword;
        this.oldPassword = oldPassword;
    }
}