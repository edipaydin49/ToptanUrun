using SporTotoAsistan.Core;
using Xunit;

namespace SporTotoAsistan.Core.Tests;

public class SystemGeneratorTests
{
    // -------------------------------------------------------------------------
    // Bagimsiz bruteforce dogrulayici. Kutuphanenin kendi VerifyGuarantee()
    // fonksiyonunu KULLANMAZ - amac, uretim kodundaki olasi bir mantik hatasinin
    // dogrulama kodunda da tekrarlanip tekrarlanmadigini bagimsiz olarak kontrol
    // etmektir (gercek para ile ilgili kod oldugu icin cift dogrulama sarti).
    // -------------------------------------------------------------------------
    private static List<List<string>> IndependentCartesian(IReadOnlyList<IReadOnlyList<string>> arrays)
    {
        var result = new List<List<string>> { new() };
        foreach (var arr in arrays)
        {
            var next = new List<List<string>>();
            foreach (var prefix in result)
                foreach (var v in arr)
                    next.Add(new List<string>(prefix) { v });
            result = next;
        }
        return result;
    }

    private static int CorrectCount(IReadOnlyList<string> column, IReadOnlyList<string> outcome)
    {
        var n = 0;
        for (var i = 0; i < column.Count; i++)
            if (column[i] == outcome[i]) n++;
        return n;
    }

    private static void AssertGuaranteeHoldsForAllCoveredOutcomes(
        IReadOnlyList<MatchSelection> selections, List<List<string>> columns, int minCorrect)
    {
        var outcomeSpace = IndependentCartesian(selections.Select(s => (IReadOnlyList<string>)s.Signs).ToList());
        foreach (var outcome in outcomeSpace)
        {
            var best = columns.Max(col => CorrectCount(col, outcome));
            Assert.True(
                best >= minCorrect,
                $"Garanti ihlali: gercek sonuc [{string.Join(",", outcome)}] icin en iyi kolon sadece {best} tuttu, " +
                $"en az {minCorrect} bekleniyordu.");
        }
    }

    [Fact]
    public void FullSystemColumnCount_CarpimMantigi()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "1", "X" }),
            new("m3", new List<string> { "1", "X", "2" }),
        };
        Assert.Equal(1 * 2 * 3, SystemGenerator.FullSystemColumnCount(selections));
    }

    [Fact]
    public void GenerateFullSystem_HepsiBankoIseTekKolon()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "X" }),
            new("m3", new List<string> { "2" }),
        };
        var columns = SystemGenerator.GenerateFullSystem(selections);
        Assert.Single(columns);
        Assert.Equal(new[] { "1", "X", "2" }, columns[0]);
    }

    [Fact]
    public void GenerateFullSystem_KartezyenCarpiminTamamiUretilir()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1", "X" }),
            new("m2", new List<string> { "1", "2" }),
        };
        var columns = SystemGenerator.GenerateFullSystem(selections);
        var asSet = columns.Select(c => string.Join("", c)).ToHashSet();
        Assert.Equal(4, asSet.Count);
        foreach (var combo in new[] { "11", "12", "X1", "X2" })
            Assert.Contains(combo, asSet);
    }

    [Fact]
    public void GenerateFullSystem_GecersizGirdiHataFirlatir()
    {
        Assert.Throws<ArgumentException>(() => SystemGenerator.GenerateFullSystem(new List<MatchSelection>()));
        Assert.Throws<ArgumentException>(() => SystemGenerator.GenerateFullSystem(new List<MatchSelection> { new("m1", new List<string>()) }));
        Assert.Throws<ArgumentException>(() => SystemGenerator.GenerateFullSystem(new List<MatchSelection> { new("m1", new List<string> { "1", "1" }) }));
        Assert.Throws<ArgumentException>(() => SystemGenerator.GenerateFullSystem(new List<MatchSelection> { new("m1", new List<string> { "Y" }) }));
    }

    [Fact]
    public void GenerateGuaranteedSystem_MissAllowed0_TamSistemleAyniSonucuVerir()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1", "X" }),
            new("m2", new List<string> { "1", "2" }),
            new("m3", new List<string> { "X" }),
        };
        var full = SystemGenerator.GenerateFullSystem(selections);
        var guaranteed = SystemGenerator.GenerateGuaranteedSystem(selections, 0);

        Assert.Equal(full.Count, guaranteed.ColumnCount);
        Assert.Equal(selections.Count, guaranteed.GuaranteedMinCorrect);
        Assert.True(guaranteed.Verification.Ok);
        AssertGuaranteeHoldsForAllCoveredOutcomes(selections, guaranteed.Columns, selections.Count);
    }

    [Fact]
    public void GenerateGuaranteedSystem_15Mac5CiftIsaretli14Garanti_TamSenaryo()
    {
        // 10 banko + 5 cift isaretli mac (klasik Spor Toto boyutu).
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "X" }),
            new("m3", new List<string> { "2" }),
            new("m4", new List<string> { "1" }),
            new("m5", new List<string> { "X" }),
            new("m6", new List<string> { "1" }),
            new("m7", new List<string> { "2" }),
            new("m8", new List<string> { "1" }),
            new("m9", new List<string> { "X" }),
            new("m10", new List<string> { "2" }),
            new("m11", new List<string> { "1", "X" }),
            new("m12", new List<string> { "1", "2" }),
            new("m13", new List<string> { "X", "2" }),
            new("m14", new List<string> { "1", "X" }),
            new("m15", new List<string> { "1", "2" }),
        };

        var result = SystemGenerator.GenerateGuaranteedSystem(selections, 1);

        Assert.Equal(15, result.TotalMatches);
        Assert.Equal(5, result.HedgedMatchCount);
        Assert.Equal(14, result.GuaranteedMinCorrect);
        Assert.True(result.Verification.Ok);
        Assert.True(result.ColumnCount < 32, $"beklenenden fazla kolon: {result.ColumnCount}");
        Assert.True(result.ColumnCount >= 1);

        AssertGuaranteeHoldsForAllCoveredOutcomes(selections, result.Columns, 14);
    }

    [Fact]
    public void GenerateGuaranteedSystem_UcluIsaretliMaclarla13Garanti()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "X" }),
            new("m3", new List<string> { "2" }),
            new("m4", new List<string> { "1" }),
            new("m5", new List<string> { "X" }),
            new("m6", new List<string> { "1", "X", "2" }),
            new("m7", new List<string> { "1", "X" }),
            new("m8", new List<string> { "1", "2" }),
            new("m9", new List<string> { "X", "2" }),
        };

        var result = SystemGenerator.GenerateGuaranteedSystem(selections, 2);
        Assert.Equal(7, result.GuaranteedMinCorrect);
        Assert.True(result.Verification.Ok);
        AssertGuaranteeHoldsForAllCoveredOutcomes(selections, result.Columns, 7);
    }

    [Fact]
    public void GenerateGuaranteedSystem_MissAllowedBuyukEsitHedgedSayisi_TekKolon()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "1", "X" }),
            new("m3", new List<string> { "1", "2" }),
        };
        var result = SystemGenerator.GenerateGuaranteedSystem(selections, 2); // hedged=2, missAllowed=2
        Assert.Equal(1, result.ColumnCount);
        Assert.True(result.Verification.Ok);
        AssertGuaranteeHoldsForAllCoveredOutcomes(selections, result.Columns, 1);
    }

    [Fact]
    public void GenerateGuaranteedSystem_HicCiftUcluYoksa_TekKolon()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "X" }),
            new("m3", new List<string> { "2" }),
        };
        var result = SystemGenerator.GenerateGuaranteedSystem(selections, 1);
        Assert.Equal(1, result.ColumnCount);
        Assert.True(result.Verification.Ok);
    }

    [Fact]
    public void GenerateGuaranteedSystem_AsiriBuyukKapsamaUzayindaAnlamliHataVerir()
    {
        // 11 cift isaretli mac = 2^11 = 2048 > MaxReducedHedgeSpace(1024)
        var selections = Enumerable.Range(0, 11)
            .Select(i => new MatchSelection($"m{i}", new List<string> { "1", "X" }))
            .ToList();
        Assert.Throws<ArgumentException>(() => SystemGenerator.GenerateGuaranteedSystem(selections, 1));
    }

    [Fact]
    public void GenerateGuaranteedSystem_NegatifMissAllowedReddedilir()
    {
        var selections = new List<MatchSelection> { new("m1", new List<string> { "1" }) };
        Assert.Throws<ArgumentException>(() => SystemGenerator.GenerateGuaranteedSystem(selections, -1));
    }

    [Fact]
    public void GuaranteeLevels_N15Icin15_14_13_12Seviyeleri()
    {
        var levels = SystemGenerator.GuaranteeLevels(15);
        Assert.Equal(new[] { 15, 14, 13, 12 }, levels.Select(l => l.GuaranteedMinCorrect));
        Assert.Equal("Tam Sistem (15/15)", levels[0].Label);
        Assert.Equal("14 Garanti", levels[1].Label);
    }

    [Fact]
    public void GuaranteeLevels_KucukNDegerlerindeSadeceAnlamliSeviyeler()
    {
        var levels = SystemGenerator.GuaranteeLevels(2);
        Assert.Equal(new[] { 2, 1 }, levels.Select(l => l.GuaranteedMinCorrect));
    }

    [Fact]
    public void StresTesti_8CiftIsaretliMac_TumMissAllowedSeviyelerindeGarantiTutuyor()
    {
        var selections = new List<MatchSelection>
        {
            new("m1", new List<string> { "1" }),
            new("m2", new List<string> { "X" }),
            new("m3", new List<string> { "2" }),
            new("m4", new List<string> { "1" }),
            new("m5", new List<string> { "1", "X" }),
            new("m6", new List<string> { "1", "2" }),
            new("m7", new List<string> { "X", "2" }),
            new("m8", new List<string> { "1", "X" }),
            new("m9", new List<string> { "1", "2" }),
            new("m10", new List<string> { "X", "2" }),
            new("m11", new List<string> { "1", "X" }),
            new("m12", new List<string> { "1", "2" }),
        };

        foreach (var missAllowed in new[] { 1, 2, 3 })
        {
            var result = SystemGenerator.GenerateGuaranteedSystem(selections, missAllowed);
            Assert.True(result.Verification.Ok, $"missAllowed={missAllowed} dogrulamasi basarisiz");
            AssertGuaranteeHoldsForAllCoveredOutcomes(selections, result.Columns, selections.Count - missAllowed);
        }
    }
}
