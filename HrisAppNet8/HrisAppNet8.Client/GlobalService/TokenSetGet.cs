namespace HrisAppNet8.Client.GlobalService;

public class TokenSetGet
{
    private static string? UserImage = "./images/icons/avatarorimage.jpg";
    public static void SetUserImage(string obj)
    {
        UserImage = obj;
    }
    public static string GetUserImage()
    {
        return UserImage!;
    }
}
