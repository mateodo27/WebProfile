using System.Text.Json;
using WebProfile.Models;

namespace WebProfile.Services;

public class PortfolioService
{
    private readonly IWebHostEnvironment _env;
    private PortfolioData? _cache;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public PortfolioService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<PortfolioData> GetDataAsync()
    {
        if (_cache is not null)
            return _cache;

        var path = Path.Combine(_env.WebRootPath, "data", "portfolio.json");
        await using var stream = File.OpenRead(path);
        _cache = await JsonSerializer.DeserializeAsync<PortfolioData>(stream, JsonOptions) ?? new PortfolioData();
        return _cache;
    }
}
