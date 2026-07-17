using Microsoft.Win32;
using SteamScreenshotSync.Models;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Globalization;

namespace SteamScreenshotSync.Services;

public class SteamService
{
    public string? GetSteamPath()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        return key?.GetValue("SteamPath") as string;
    }

    public string GetLoginUsersPath()
    {
        string? steamPath = GetSteamPath();

        if (string.IsNullOrEmpty(steamPath))
            return "";

        return Path.Combine(steamPath, "config", "loginusers.vdf");
    }

    public List<SteamAccount> GetAccounts()
    {
        List<SteamAccount> accounts = new();

        string loginUsers = GetLoginUsersPath();

        if (!File.Exists(loginUsers))
            return accounts;

        string[] lines = File.ReadAllLines(loginUsers);

        SteamAccount? current = null;

        foreach (string line in lines)
        {
            string text = line.Trim();

            if (Regex.IsMatch(text, "^\"\\d+\"$"))
            {
                current = new SteamAccount
                {
                    SteamId = text.Replace("\"", "")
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
                // This should leave avatar blank if Steam cannot be reached. Hopefully.
            }
        });

        await Task.WhenAll(tasks);
    }

    public List<string> GetSteamLibraries()
    {
        List<string> libraries = new();

        string? steamPath = GetSteamPath();

        if (string.IsNullOrEmpty(steamPath))
            return libraries;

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
    public List<SteamGame> GetInstalledGames()
    {
        List<SteamGame> games = new();

        foreach (string library in GetSteamLibraries())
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
                // Skip inaccessible or failing drives.
                continue;
            }
            catch (UnauthorizedAccessException)
            {
                // Skip libraries we cannot access.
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
                    // Skip unreadable manifest.
                    continue;
                }
            }
        }

        return games;
    }
}