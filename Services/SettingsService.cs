using SteamScreenshotSync.Models;
using System.IO;
using System.Text.Json;

namespace SteamScreenshotSync.Services;

public class SettingsService
{

    private readonly string _settingsFolder =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SteamScreenshotSync");

    private readonly string _settingsFile;

    public SettingsService()
    {
        _settingsFile = Path.Combine(_settingsFolder, "settings.json");
    }

    public List<GameCard> Load()
    {
        if (!File.Exists(_settingsFile))
            return new();

        string json = File.ReadAllText(_settingsFile);

        return JsonSerializer.Deserialize<List<GameCard>>(json)
               ?? new();
    }

    public void Save(List<GameCard> games)
    {
        Directory.CreateDirectory(_settingsFolder);

        string json = JsonSerializer.Serialize(
            games,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(_settingsFile, json);
    }
}