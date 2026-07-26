using CG.Web.MegaApiClient;

namespace SteamScreenshotSync.Services;

public class MegaService
{
    private readonly MegaApiClient _client = new();

    public async Task LoginAsync(string email, string password)
    {
        await _client.LoginAsync(email, password);
    }

    public MegaApiClient Client => _client;
}