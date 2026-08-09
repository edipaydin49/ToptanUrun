using System.Text.Json;

namespace SporTotoAsistan.Api.Services;

public record TeamInfo(string Name, string Country);

public record BookmakerPreset(string Id, string Name, string Color, string TextColor);

/// <summary>Data/teams.json ve Data/bookmakers.json dosyalarini okuyup once bellege alir.</summary>
public class CatalogService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly string _dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
    private List<TeamInfo>? _teams;
    private List<BookmakerPreset>? _bookmakers;

    private record TeamCatalogFile(string? Note, List<TeamInfo> Teams);
    private record BookmakerCatalogFile(List<BookmakerPreset> Presets);

    public List<TeamInfo> GetTeams()
    {
        if (_teams is null)
        {
            var json = File.ReadAllText(Path.Combine(_dataDir, "teams.json"));
            _teams = JsonSerializer.Deserialize<TeamCatalogFile>(json, JsonOptions)!.Teams;
        }
        return _teams;
    }

    public List<BookmakerPreset> GetBookmakers()
    {
        if (_bookmakers is null)
        {
            var json = File.ReadAllText(Path.Combine(_dataDir, "bookmakers.json"));
            _bookmakers = JsonSerializer.Deserialize<BookmakerCatalogFile>(json, JsonOptions)!.Presets;
        }
        return _bookmakers;
    }
}
