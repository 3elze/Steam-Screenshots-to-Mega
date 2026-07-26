namespace SteamScreenshotSync.Models;

public class SteamScreenshotCollection
{
    public int AppId { get; set; }

    public string? GameName { get; set; }

    public string Folder { get; set; } = "";

    public int ScreenshotCount { get; set; }

    public string? CoverUrl { get; set; }

    public string MegaFolder { get; set; } = "";
}