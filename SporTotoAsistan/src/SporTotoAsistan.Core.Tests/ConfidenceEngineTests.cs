using SporTotoAsistan.Core;
using Xunit;

namespace SporTotoAsistan.Core.Tests;

public class ConfidenceEngineTests
{
    private static ConsensusProbability Consensus(double p1, double pX, double p2) =>
        new(p1, pX, p2, 1, 0, new List<BookmakerProbability>());

    [Fact]
    public void RankOutcomes_BuyuktenKucugeSiralar()
    {
        var ranked = ConfidenceEngine.RankOutcomes(Consensus(0.6, 0.25, 0.15));
        Assert.Equal(new[] { "1", "X", "2" }, ranked.Select(r => r.Sign));
    }

    [Fact]
    public void ComputeConfidence_MarginHesaplamasi()
    {
        var c = ConfidenceEngine.ComputeConfidence(Consensus(0.7, 0.2, 0.1));
        Assert.Equal("1", c.TopSign);
        Assert.True(Math.Abs(c.Margin - 0.5) < 1e-9);
    }

    [Fact]
    public void SuggestSelections_NetFavoriMaclarBankoOnerilir()
    {
        var matches = new List<MatchConsensusInput>
        {
            new("m1", Consensus(0.75, 0.15, 0.1)), // net favori
            new("m2", Consensus(0.36, 0.33, 0.31)), // cok belirsiz
        };
        var suggestions = ConfidenceEngine.SuggestSelections(matches, bankoCount: 1);
        var m1 = suggestions.First(s => s.MatchId == "m1");
        var m2 = suggestions.First(s => s.MatchId == "m2");
        Assert.Equal(new List<string> { "1" }, m1.Signs);
        Assert.True(m2.Signs.Count >= 2);
    }

    [Fact]
    public void SuggestSelections_OranGirilmemisMacIcinUcluOnerilir()
    {
        var suggestions = ConfidenceEngine.SuggestSelections(new List<MatchConsensusInput> { new("m1", null) });
        Assert.Equal(new List<string> { "1", "X", "2" }, suggestions[0].Signs);
        Assert.Equal("bilinmiyor", suggestions[0].ConfidenceLabel);
    }

    [Fact]
    public void SuggestSelections_SignsHerZamanDogalSiradaDoner()
    {
        var suggestions = ConfidenceEngine.SuggestSelections(
            new List<MatchConsensusInput> { new("m1", Consensus(0.34, 0.33, 0.33)) }, bankoCount: 0);
        Assert.Equal(new List<string> { "1", "X", "2" }, suggestions[0].Signs);
    }

    [Fact]
    public void SuggestSelections_BankoCountSinirlariAsarsaKirpilir()
    {
        var matches = new List<MatchConsensusInput>
        {
            new("m1", Consensus(0.8, 0.1, 0.1)),
            new("m2", Consensus(0.5, 0.3, 0.2)),
        };
        var suggestions = ConfidenceEngine.SuggestSelections(matches, bankoCount: 99);
        Assert.Equal(2, suggestions.Count(s => s.Signs.Count == 1));
    }
}
