namespace SteamScreenshotSync.Models;

public class SteamAccount
{
    public string SteamId { get; set; } = "";
    public string AccountId { get; set; } = "";
    public string AccountName { get; set; } = "";
    public string PersonaName { get; set; } = "";
    public bool MostRecent { get; set; }

    public string AvatarUrl { get; set; } = "";
}

