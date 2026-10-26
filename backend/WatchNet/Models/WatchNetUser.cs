using Microsoft.AspNetCore.Identity;


namespace WatchNet.Models;

public class WatchNetUser : IdentityUser 
{
    public int BirthYear { get; set; }
    public string ProfilePicturePath { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public bool SubscribesNewsletter { get; set; }

}
