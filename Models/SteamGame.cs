namespace SteamScreenshotSync.Models;

public class SteamGame
{
    public int AppId { get; set; }
    public string Name { get; set; } = "";
    public string ManifestPath { get; set; } = "";

    public string? CoverUrl { get; set; }

}