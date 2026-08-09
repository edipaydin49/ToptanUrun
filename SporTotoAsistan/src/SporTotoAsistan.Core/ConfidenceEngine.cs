namespace SporTotoAsistan.Core;

/// <summary>
/// Konsensus (harmanlanmis) olasiliklardan banko / cift / uclu ISARET ONERISI.
///
/// ONEMLI: Bu bir tahmin ya da kazanma garantisi DEGILDIR. Sadece girilen bahis
/// sitelerinin oranlarinin o mac icin ne kadar "tek taraf agirlikli" (favori belirgin)
/// ya da "belirsiz" (yakin ihtimaller) oldugunu yansitir. Karar her zaman kullaniciya
/// aittir; oneriler sadece baslangic noktasi olarak sunulur ve serbestce degistirilebilir.
/// </summary>
public record RankedOutcome(string Sign, double Probability);

public record MatchConfidenceInfo(List<RankedOutcome> Ranked, string TopSign, double Margin, double SecondGap);

public record MatchConsensusInput(string MatchId, ConsensusProbability? Consensus);

public record SuggestionResult(string MatchId, List<string> Signs, string Reason, string ConfidenceLabel, double? Margin);

public static class ConfidenceEngine
{
    private static readonly string[] SignNaturalOrder = { "1", "X", "2" };

    private static double ProbFor(ConsensusProbability c, string sign) => sign switch
    {
        "1" => c.P1,
        "X" => c.PX,
        _ => c.P2,
    };

    private static List<string> SortNatural(IEnumerable<string> signs)
    {
        var set = signs.ToHashSet();
        return SignNaturalOrder.Where(set.Contains).ToList();
    }

    public static List<RankedOutcome> RankOutcomes(ConsensusProbability consensus) =>
        SignNaturalOrder
            .Select(sign => new RankedOutcome(sign, ProbFor(consensus, sign)))
            .OrderByDescending(r => r.Probability)
            .ToList();

    public static MatchConfidenceInfo ComputeConfidence(ConsensusProbability consensus)
    {
        var ranked = RankOutcomes(consensus);
        return new MatchConfidenceInfo(
            ranked,
            ranked[0].Sign,
            ranked[0].Probability - ranked[1].Probability,
            ranked[1].Probability - ranked[2].Probability);
    }

    /// <summary>
    /// bankoCount: kac macin banko (tek isaret) olarak onerilecegi. Verilmezse en guvenilir
    /// (margin'i en yuksek) %60 banko olarak onerilir.
    /// tripleThreshold: 2. ve 3. secenek arasindaki fark bu esigin altindaysa uclu isaret
    /// onerilir, aksi halde cift isaret.
    /// </summary>
    public static List<SuggestionResult> SuggestSelections(
        IReadOnlyList<MatchConsensusInput> matches, int? bankoCount = null, double tripleThreshold = 0.05)
    {
        var withConfidence = matches
            .Select(m => (m.MatchId, Confidence: m.Consensus is null ? null : ComputeConfidence(m.Consensus)))
            .ToList();

        var rankable = withConfidence.Where(m => m.Confidence is not null).ToList();
        var sortedByMargin = rankable.OrderByDescending(m => m.Confidence!.Margin).ToList();

        var effectiveBankoCount = bankoCount.HasValue
            ? Math.Max(0, Math.Min(bankoCount.Value, rankable.Count))
            : (int)Math.Round(rankable.Count * 0.6);

        var bankoSet = sortedByMargin.Take(effectiveBankoCount).Select(m => m.MatchId).ToHashSet();

        var results = new List<SuggestionResult>();
        foreach (var m in withConfidence)
        {
            if (m.Confidence is null)
            {
                results.Add(new SuggestionResult(m.MatchId, new List<string> { "1", "X", "2" }, "oran girilmedi", "bilinmiyor", null));
                continue;
            }

            var ranked = m.Confidence.Ranked;
            if (bankoSet.Contains(m.MatchId))
            {
                results.Add(new SuggestionResult(m.MatchId, new List<string> { ranked[0].Sign }, "yuksek guven", "banko onerisi", m.Confidence.Margin));
                continue;
            }

            var useTriple = m.Confidence.SecondGap < tripleThreshold;
            var signs = useTriple
                ? SortNatural(ranked.Select(r => r.Sign))
                : SortNatural(new[] { ranked[0].Sign, ranked[1].Sign });
            results.Add(new SuggestionResult(
                m.MatchId, signs, useTriple ? "belirsiz" : "orta guven", useTriple ? "uclu onerisi" : "cift onerisi", m.Confidence.Margin));
        }
        return results;
    }
}
