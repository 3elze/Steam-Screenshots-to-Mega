using Microsoft.Win32;
using SteamScreenshotSync.Models;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace SteamScreenshotSync.Services;

public class SteamService
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(5)
    };
    public string? GetSteamPath()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        return key?.GetValue("SteamPath") as string;
    }

    public List<SteamAccount> GetAccounts(string steamPath)
    {
        List<SteamAccount> accounts = new();

        string loginUsers = Path.Combine(
    steamPath,
    "config",
    "loginusers.vdf");

        if (!File.Exists(loginUsers))
            return accounts;

        string[] lines = File.ReadAllLines(loginUsers);

        SteamAccount? current = null;

        foreach (string line in lines)
        {
            string text = line.Trim();

            if (Regex.IsMatch(text, "^\"\\d+\"$"))
            {
                string steamId = text.Replace("\"", "");

                ulong steamId64 = ulong.Parse(steamId);
                uint accountId = (uint)(steamId64 - 76561197960265728UL);

                current = new SteamAccount
                {
                    SteamId = steamId,
                    AccountId = accountId.ToString()
                };

                accounts.Add(current);
                continue;
            }

            if (current == null)
                continue;

            Match m;

            m = Regex.Match(text, "^\"AccountName\"\\s+\"([^\"]+)\"");
            if (m.Success)
                current.AccountName = m.Groups[1].Value;

            m = Regex.Match(text, "^\"PersonaName\"\\s+\"([^\"]+)\"");
            if (m.Success)
                current.PersonaName = m.Groups[1].Value;

            m = Regex.Match(text, "^\"MostRecent\"\\s+\"([^\"]+)\"");
            if (m.Success)
                current.MostRecent = m.Groups[1].Value == "1";
        }

        return accounts;
    }

    public async Task FillAvatarsAsync(List<SteamAccount> accounts)
    {
        using HttpClient client = new()
        {
            Timeout = TimeSpan.FromSeconds(3)
        };

        var tasks = accounts.Select(async account =>
        {
            try
            {
                string xml = await client.GetStringAsync(
                    $"https://steamcommunity.com/profiles/{account.SteamId}?xml=1");

                Match match = Regex.Match(
                    xml,
                    "<avatarFull><!\\[CDATA\\[(.*?)\\]\\]></avatarFull>");

                if (match.Success)
                    account.AvatarUrl = match.Groups[1].Value;
            }
            catch
            {
                // This should leave avatar blank if Steam cannot be reached. Hopefully. (it stays blank regardless apparently)
            }
        });

        await Task.WhenAll(tasks);
    }

    public List<string> GetSteamLibraries(string steamPath)
    {
        List<string> libraries = new();

        libraries.Add(steamPath);

        string libraryFile = Path.Combine(
            steamPath,
            "steamapps",
            "libraryfolders.vdf");

        if (!File.Exists(libraryFile))
            return libraries;

        string content = File.ReadAllText(libraryFile);

        MatchCollection matches = Regex.Matches(
            content,
            "\"path\"\\s+\"([^\"]+)\"");

        foreach (Match match in matches)
        {
            string path = match.Groups[1].Value.Replace(@"\\", @"\");

            if (!libraries.Contains(path))
                libraries.Add(path);
        }

        return libraries;
    }
    public List<SteamGame> GetInstalledGames(string steamPath)
    {
        List<SteamGame> games = new();

        foreach (string library in GetSteamLibraries(steamPath))
        {
            string steamApps = Path.Combine(library, "steamapps");

            string[] manifests;

            try
            {
                if (!Directory.Exists(steamApps))
                    continue;

                manifests = Directory.GetFiles(
                    steamApps,
                    "appmanifest_*.acf");
            }
            catch (IOException)
            {
                // F:\ is broken, skip broken drives
                continue;
            }
            catch (UnauthorizedAccessException)
            {
                // No access = skip
                continue;
            }

            foreach (string manifest in manifests)
            {
                try
                {
                    string[] lines = File.ReadAllLines(manifest);

                    SteamGame game = new()
                    {
                        ManifestPath = manifest
                    };

                    foreach (string line in lines)
                    {
                        string text = line.Trim();

                        Match appIdMatch = Regex.Match(
                            text,
                            "^\"appid\"\\s+\"(\\d+)\"");

                        if (appIdMatch.Success)
                            game.AppId = int.Parse(appIdMatch.Groups[1].Value);

                        Match nameMatch = Regex.Match(
                            text,
                            "^\"name\"\\s+\"([^\"]+)\"");

                        if (nameMatch.Success)
                            game.Name = nameMatch.Groups[1].Value;
                    }

                    if (game.AppId != 0 &&
                        !games.Any(g => g.AppId == game.AppId))
                    {
                        games.Add(game);
                    }
                }
                catch (IOException)
                {
                    // Skip unreadable manifst.
                    continue;
                }
            }
        }

        return games;
    }

    public Dictionary<int, string> GetInstalledGame(string steamPath)
    {
        return GetInstalledGames(steamPath)
            .ToDictionary(
                game => game.AppId,
                game => game.Name);
    }

    public async Task<string?> GetGameNameOnlineAsync(int appId)
    {

        try
        {
            string json = await _httpClient.GetStringAsync(
    $"https://store.steampowered.com/api/appdetails?appids={appId}");

            Match match = Regex.Match(
                json,
                "\"name\"\\s*:\\s*\"([^\"]+)\"");

            return match.Success
                ? match.Groups[1].Value
                : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<SteamScreenshotCollection>> GetScreenshotCollections(string steamPath, string steamId)
    {
        List<SteamScreenshotCollection> collections = new();
        Dictionary<int, string> installedNames = GetInstalledGame(steamPath);

        string userdata = Path.Combine(steamPath, "userdata");

        if (!Directory.Exists(userdata))
            return collections;

string remote = Path.Combine(
    userdata,
    steamId,
    "760",
    "remote");


        if (!Directory.Exists(remote))
            return collections;


        string[] folders = Directory.GetDirectories(remote);

        //MessageBox.Show(
        //    folders.Length == 0
        //        ? "No app folders found."           Debug
        //        : string.Join("\n", folders));

        foreach (string appFolder in Directory.GetDirectories(remote))
        {
            if (!int.TryParse(
                 Path.GetFileName(appFolder),
                 out int appId))
             {
                 continue;
             }

        int screenshotCount = Directory
    .GetFiles(appFolder, "*.jpg", SearchOption.AllDirectories)
    .Length;


                if (collections.Any(c => c.AppId == appId))
                    continue;
            collections.Add(new SteamScreenshotCollection
            {
                AppId = appId,
                GameName = installedNames.TryGetValue(appId, out string? name)
    ? name
    : null,
                Folder = appFolder,
                ScreenshotCount = screenshotCount,
                CoverUrl = $"https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/{appId}/header.jpg"
            });
        }

        await Task.WhenAll(
    collections
        .Where(c => c.GameName == null)
        .Select(async c =>
        {
            c.GameName = await GetGameNameOnlineAsync(c.AppId);
        }));

        return collections;
    }
}