// Konsensus (harmanlanmis) olasiliklardan banko / cift / uclu ISARET ONERISI.
//
// ONEMLI: Bu bir tahmin ya da kazanma garantisi DEGILDIR. Sadece girilen bahis
// sitelerinin oranlarinin o mac icin ne kadar "tek taraf agirlikli" (favori belirgin)
// ya da "belirsiz" (yakin ihtimaller) oldugunu yansitir. Karar her zaman kullaniciya
// aittir; oneriler sadece baslangic noktasi olarak sunulur ve serbestce degistirilebilir.

const SIGN_NATURAL_ORDER = ["1", "X", "2"];

function probFor(consensus, sign) {
  if (sign === "1") return consensus.p1;
  if (sign === "X") return consensus.pX;
  return consensus.p2;
}

function sortNatural(signs) {
  return SIGN_NATURAL_ORDER.filter((s) => signs.includes(s));
}

export function rankOutcomes(consensus) {
  return SIGN_NATURAL_ORDER.map((sign) => ({ sign, probability: probFor(consensus, sign) })).sort(
    (a, b) => b.probability - a.probability
  );
}

export function matchConfidence(consensus) {
  const ranked = rankOutcomes(consensus);
  return {
    ranked,
    topSign: ranked[0].sign,
    margin: ranked[0].probability - ranked[1].probability,
    secondGap: ranked[1].probability - ranked[2].probability,
  };
}

/**
 * matches: [{ matchId, consensus: {p1,pX,p2} | null }]
 * options.bankoCount: kac macin banko (tek isaret) olarak onerilecegi.
 *   Verilmezse en guvenilir (margin'i en yuksek) %60 banko olarak onerilir.
 * options.tripleThreshold: 2. ve 3. secenek arasindaki fark bu esigin altindaysa
 *   (varsayilan 0.05) uclu isaret onerilir, aksi halde cift isaret.
 */
export function suggestSelections(matches, options = {}) {
  const { bankoCount, tripleThreshold = 0.05 } = options;

  const withConfidence = matches.map((m) => ({
    matchId: m.matchId,
    confidence: m.consensus ? matchConfidence(m.consensus) : null,
  }));

  const rankable = withConfidence.filter((m) => m.confidence !== null);
  const sortedByMargin = [...rankable].sort((a, b) => b.confidence.margin - a.confidence.margin);

  const effectiveBankoCount =
    typeof bankoCount === "number"
      ? Math.max(0, Math.min(bankoCount, rankable.length))
      : Math.round(rankable.length * 0.6);

  const bankoSet = new Set(sortedByMargin.slice(0, effectiveBankoCount).map((m) => m.matchId));

  return withConfidence.map((m) => {
    if (!m.confidence) {
      return {
        matchId: m.matchId,
        signs: ["1", "X", "2"],
        reason: "oran girilmedi",
        confidenceLabel: "bilinmiyor",
      };
    }
    const { ranked, margin, secondGap } = m.confidence;
    if (bankoSet.has(m.matchId)) {
      return {
        matchId: m.matchId,
        signs: [ranked[0].sign],
        reason: "yuksek guven",
        confidenceLabel: "banko onerisi",
        margin,
      };
    }
    const useTriple = secondGap < tripleThreshold;
    const signs = useTriple ? sortNatural(ranked.map((r) => r.sign)) : sortNatural([ranked[0].sign, ranked[1].sign]);
    return {
      matchId: m.matchId,
      signs,
      reason: useTriple ? "belirsiz" : "orta guven",
      confidenceLabel: useTriple ? "uclu onerisi" : "cift onerisi",
      margin,
    };
  });
}
