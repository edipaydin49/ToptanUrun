using System.Text.Json.Serialization;

namespace SporTotoAsistan.Core;

/// <summary>
/// Oranlardan (1/X/2) zimni olasilik hesaplama ve birden fazla bahis sitesinin
/// oranlarini tek bir "konsensus" olasiliga harmanlama.
///
/// Not: Bu hesap sadece piyasanin (girilen oranlarin) o mac hakkinda ne dusundugunu
/// yansitir; bir tahmin/kehanet degildir. Oranlar her zaman bookmaker'in kar payini
/// (overround) icerir, bu yuzden ham 1/oran degerleri toplaminin 1'den buyuk cikmasi
/// normaldir - fair olasiliklar bu payi orantili olarak temizler.
/// </summary>
public record OddsEntry(string BookmakerId, double? Odds1, double? OddsX, double? Odds2);

// "PX" gibi cift-buyuk-harfli alanlarin camelCase donusumu belirsiz oldugu icin
// (ornegin "px" mi "pX" mi) JSON alan adlari acikca sabitlenir - frontend app.js
// consensus.p1/pX/p2 seklinde okuyor, bu isimler onunla birebir eslesmelidir.
public record ImpliedProbabilities(
    [property: JsonPropertyName("p1")] double P1,
    [property: JsonPropertyName("pX")] double PX,
    [property: JsonPropertyName("p2")] double P2,
    double Overround);

public record BookmakerProbability(
    string BookmakerId,
    [property: JsonPropertyName("p1")] double P1,
    [property: JsonPropertyName("pX")] double PX,
    [property: JsonPropertyName("p2")] double P2,
    double Overround);

public record ConsensusProbability(
    [property: JsonPropertyName("p1")] double P1,
    [property: JsonPropertyName("pX")] double PX,
    [property: JsonPropertyName("p2")] double P2,
    int SourceCount,
    int SkippedCount,
    List<BookmakerProbability> PerBookmaker);

public static class OddsMath
{
    public static bool IsValidOdds(double? value) =>
        value.HasValue && double.IsFinite(value.Value) && value.Value > 1;

    public static ImpliedProbabilities ComputeImplied(double odds1, double oddsX, double odds2)
    {
        foreach (var (label, value) in new[] { ("1", odds1), ("X", oddsX), ("2", odds2) })
        {
            if (!IsValidOdds(value))
            {
                throw new ArgumentException(
                    $"Gecersiz oran ({label}): {value}. Oranlar 1'den buyuk sonlu bir sayi olmalidir.");
            }
        }

        var raw1 = 1.0 / odds1;
        var rawX = 1.0 / oddsX;
        var raw2 = 1.0 / odds2;
        var overround = raw1 + rawX + raw2;

        return new ImpliedProbabilities(raw1 / overround, rawX / overround, raw2 / overround, overround);
    }

    /// <summary>
    /// Birden fazla bahis sitesinin oranlarini tek bir konsensus olasiliga harmanlar.
    /// Gecersiz/eksik girilen satirlar sessizce atlanir (SkippedCount alaninda raporlanir).
    /// </summary>
    public static ConsensusProbability? BlendConsensus(IEnumerable<OddsEntry> entries)
    {
        var valid = new List<OddsEntry>();
        var skippedCount = 0;
        foreach (var entry in entries)
        {
            if (IsValidOdds(entry.Odds1) && IsValidOdds(entry.OddsX) && IsValidOdds(entry.Odds2))
            {
                valid.Add(entry);
            }
            else
            {
                skippedCount++;
            }
        }

        if (valid.Count == 0)
        {
            return null;
        }

        double s1 = 0, sX = 0, s2 = 0;
        var perBookmaker = new List<BookmakerProbability>();
        foreach (var entry in valid)
        {
            var p = ComputeImplied(entry.Odds1!.Value, entry.OddsX!.Value, entry.Odds2!.Value);
            s1 += p.P1;
            sX += p.PX;
            s2 += p.P2;
            perBookmaker.Add(new BookmakerProbability(entry.BookmakerId, p.P1, p.PX, p.P2, p.Overround));
        }

        var n = valid.Count;
        return new ConsensusProbability(s1 / n, sX / n, s2 / n, n, skippedCount, perBookmaker);
    }
}
