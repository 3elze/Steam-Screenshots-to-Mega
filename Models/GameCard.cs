namespace SteamScreenshotSync.Models;

public class GameCard
{
    public int AppId { get; set; }

    public string GameName { get; set; } = "";

    public int ScreenshotCount { get; set; }

    public string ScreenshotFolder { get; set; } = "";

    public string MegaFolder { get; set; } = "";

    public bool IsSteamGame { get; set; } = true;
}