public class UserDetailData
{
   public string parents;
   public string name;
   public string age;

   public UserDetailData(string parents, string name, string age)
   {
      this.parents = parents;
      this.name = name;
      this.age = age;
   }
}


public class AddUsrDetails
{
   public string parents;
   public string name;
   public string age;
}

public class AddUserResponse : ResponseBase
{
   public AddUserDetail addUserDetail;
}