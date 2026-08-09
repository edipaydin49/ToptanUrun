using SporTotoAsistan.Core;
using Xunit;

namespace SporTotoAsistan.Core.Tests;

public class OddsMathTests
{
    [Fact]
    public void IsValidOdds_KabulRedDurumlari()
    {
        Assert.True(OddsMath.IsValidOdds(1.85));
        Assert.False(OddsMath.IsValidOdds(1));
        Assert.False(OddsMath.IsValidOdds(0.5));
        Assert.False(OddsMath.IsValidOdds(-2));
        Assert.False(OddsMath.IsValidOdds(double.NaN));
        Assert.False(OddsMath.IsValidOdds(double.PositiveInfinity));
        Assert.False(OddsMath.IsValidOdds(null));
    }

    [Fact]
    public void ComputeImplied_OlasiliklarToplami1eEsitOlmali()
    {
        var p = OddsMath.ComputeImplied(2.0, 3.4, 3.9);
        Assert.True(Math.Abs(p.P1 + p.PX + p.P2 - 1) < 1e-9);
        Assert.True(p.Overround > 1); // tipik bookmaker marji
        Assert.True(p.P1 > p.PX && p.P1 > p.P2); // en dusuk oran (2.0) en yuksek olasilik olmali
    }

    [Fact]
    public void ComputeImplied_GecersizOranlardaHataFirlatir()
    {
        Assert.Throws<ArgumentException>(() => OddsMath.ComputeImplied(1, 3, 3));
        Assert.Throws<ArgumentException>(() => OddsMath.ComputeImplied(2, double.NaN, 3));
        Assert.Throws<ArgumentException>(() => OddsMath.ComputeImplied(2, 3, -1));
    }

    [Fact]
    public void BlendConsensus_BirdenFazlaSiteyiOrtalar()
    {
        var result = OddsMath.BlendConsensus(new[]
        {
            new OddsEntry("nesine", 2.0, 3.4, 3.9),
            new OddsEntry("bilyoner", 2.1, 3.3, 3.7),
        });

        Assert.NotNull(result);
        Assert.Equal(2, result!.SourceCount);
        Assert.Equal(0, result.SkippedCount);
        Assert.True(Math.Abs(result.P1 + result.PX + result.P2 - 1) < 1e-9);

        var a = OddsMath.ComputeImplied(2.0, 3.4, 3.9);
        var b = OddsMath.ComputeImplied(2.1, 3.3, 3.7);
        Assert.True(Math.Abs(result.P1 - (a.P1 + b.P1) / 2) < 1e-9);
    }

    [Fact]
    public void BlendConsensus_GecersizSatirlariAtlar()
    {
        var result = OddsMath.BlendConsensus(new[]
        {
            new OddsEntry("nesine", 2.0, 3.4, 3.9),
            new OddsEntry("bos-site", null, null, null),
        });

        Assert.NotNull(result);
        Assert.Equal(1, result!.SourceCount);
        Assert.Equal(1, result.SkippedCount);
    }

    [Fact]
    public void BlendConsensus_TumuGecersizseNullDoner()
    {
        Assert.Null(OddsMath.BlendConsensus(Array.Empty<OddsEntry>()));
        Assert.Null(OddsMath.BlendConsensus(new[] { new OddsEntry("x", 0, 0, 0) }));
    }
}
