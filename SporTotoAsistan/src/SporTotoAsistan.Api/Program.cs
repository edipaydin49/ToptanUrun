using SporTotoAsistan.Api.Dto;
using SporTotoAsistan.Api.Services;
using SporTotoAsistan.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<CatalogService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/teams", (CatalogService catalog) => Results.Ok(new { teams = catalog.GetTeams() }));

app.MapGet("/api/bookmakers", (CatalogService catalog) => Results.Ok(new { bookmakers = catalog.GetBookmakers() }));

app.MapGet("/api/system/levels", (int matches) =>
{
    if (matches <= 0)
    {
        return Results.BadRequest(new { error = "matches pozitif bir tam sayi olmalidir." });
    }
    return Results.Ok(new
    {
        levels = SystemGenerator.GuaranteeLevels(matches),
        limits = new
        {
            SystemGenerator.MaxMatches,
            SystemGenerator.MaxFullSystemColumns,
            SystemGenerator.MaxReducedHedgeSpace,
        },
    });
});

// Girilen oranlardan konsensus olasilik + banko/cift/uclu onerisi hesaplar.
app.MapPost("/api/suggest", (SuggestRequestDto req) =>
{
    try
    {
        if (req.Matches is null || req.Matches.Count == 0)
        {
            return Results.BadRequest(new { error = "matches dizisi bos olamaz." });
        }

        var withConsensus = req.Matches
            .Select(m => new MatchConsensusInput(
                m.MatchId,
                OddsMath.BlendConsensus((m.Odds ?? new List<OddsInputDto>())
                    .Select(o => new OddsEntry(o.BookmakerId, o.Odds1, o.OddsX, o.Odds2)))))
            .ToList();

        var suggestions = ConfidenceEngine.SuggestSelections(withConsensus, req.BankoCount);
        var suggestionById = suggestions.ToDictionary(s => s.MatchId);

        var result = withConsensus.Select(m => new
        {
            matchId = m.MatchId,
            consensus = m.Consensus,
            suggestion = suggestionById.GetValueOrDefault(m.MatchId),
        });

        return Results.Ok(new { matches = result });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// Tam Sistem / Garantili Sistem kolon uretimi.
app.MapPost("/api/system/generate", (SystemGenerateRequestDto req) =>
{
    try
    {
        if (req.Selections is null || req.Selections.Count == 0)
        {
            return Results.BadRequest(new { error = "selections dizisi bos olamaz." });
        }

        var plainSelections = req.Selections.Select(s => new MatchSelection(s.MatchId, s.Signs)).ToList();
        var result = SystemGenerator.GenerateGuaranteedSystem(plainSelections, req.MissAllowed);

        var columns = result.Columns
            .Select(col => col.Select((sign, i) => new { matchId = req.Selections[i].MatchId, sign }).ToList())
            .ToList();

        return Results.Ok(new
        {
            columns,
            result.ColumnCount,
            result.TotalMatches,
            result.HedgedMatchCount,
            result.HedgeSpaceSize,
            result.MissAllowed,
            result.GuaranteedMinCorrect,
            result.Verification,
        });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

app.Run();

// Entegrasyon testlerinde WebApplicationFactory'nin bulabilmesi icin.
public partial class Program { }
