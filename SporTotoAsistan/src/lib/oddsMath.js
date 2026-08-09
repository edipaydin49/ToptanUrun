// Oranlardan (1/X/2) zimni olasilik hesaplama ve birden fazla bahis sitesinin
// oranlarini tek bir "konsensus" olasiliga harmanlama.
//
// Not: Bu hesap sadece piyasanin (girilen oranlarin) o mac hakkinda ne dusundugunu
// yansitir; bir tahmin/kehanet degildir. Oranlar her zaman bookmaker'in kar payini
// (overround) icerir, bu yuzden ham 1/oran degerleri toplaminin 1'den buyuk cikmasi
// normaldir - fairProbabilities bu payi orantili olarak temizler.

export function isValidOdds(value) {
  return typeof value === "number" && Number.isFinite(value) && value > 1;
}

export function impliedProbabilities({ odds1, oddsX, odds2 }) {
  for (const [label, value] of [["1", odds1], ["X", oddsX], ["2", odds2]]) {
    if (!isValidOdds(value)) {
      throw new RangeError(`Gecersiz oran (${label}): ${value}. Oranlar 1'den buyuk sonlu bir sayi olmalidir.`);
    }
  }
  const raw1 = 1 / odds1;
  const rawX = 1 / oddsX;
  const raw2 = 1 / odds2;
  const overround = raw1 + rawX + raw2;
  return {
    p1: raw1 / overround,
    pX: rawX / overround,
    p2: raw2 / overround,
    overround,
  };
}

/**
 * Birden fazla bahis sitesinin oranlarini tek bir konsensus olasiliga harmanlar.
 * entries: [{ bookmakerId, odds1, oddsX, odds2 }, ...]
 * Gecersiz/eksik girilen satirlar sessizce atlanir (skippedCount alaninda raporlanir).
 */
export function blendConsensus(entries) {
  const valid = [];
  const skipped = [];
  for (const entry of entries || []) {
    if (isValidOdds(entry?.odds1) && isValidOdds(entry?.oddsX) && isValidOdds(entry?.odds2)) {
      valid.push(entry);
    } else {
      skipped.push(entry);
    }
  }
  if (valid.length === 0) {
    return null;
  }
  let s1 = 0;
  let sX = 0;
  let s2 = 0;
  const perBookmaker = [];
  for (const entry of valid) {
    const { p1, pX, p2, overround } = impliedProbabilities(entry);
    s1 += p1;
    sX += pX;
    s2 += p2;
    perBookmaker.push({ bookmakerId: entry.bookmakerId, p1, pX, p2, overround });
  }
  const n = valid.length;
  return {
    p1: s1 / n,
    pX: sX / n,
    p2: s2 / n,
    sourceCount: n,
    skippedCount: skipped.length,
    perBookmaker,
  };
}
