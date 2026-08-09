// Tam Sistem ve Garantili (eksik) Sistem kolon uretimi.
//
// Bir mac icin "signs" o macta isaretlenen sonuc kumesidir (bos olmayan alt kumesi {"1","X","2"}).
//   - Tek isaret (banko): sadece 1 secenek -> butun kolonlarda sabittir.
//   - Cift/uclu isaret: 2 veya 3 secenek -> "hedge edilmis" (belirsiz/surprizli) mac.
//
// TAM SISTEM: her macin isaretli secenekleri uzerinden kartezyen carpim, yani butun
//   kombinasyonlar. Gercek sonuclar HER macta isaretlenen secenekler icinde kaldiginda
//   (hicbir macta tamamen disinda kalinmadiginda), tam eslesen kolon daima kumenin
//   icindedir -> N/N (tam) tutturma garanti edilir.
//
// N-k GARANTI (orn. 15 mactan "14 Garanti", k=1): sadece cift/uclu isaretli maclarin
//   olusturdugu alt uzayda RADIUS=k olan bir "kapsama kodu" (covering code) hesaplanir.
//   Banko (tek isaretli) maclar butun kolonlarda sabittir ve garantinin dogal olarak
//   disindadir: bir banko yanlis ciktiginda TUM kolonlar o maci kaybeder, hicbir sistem
//   bunu telafi edemez - bu sistem kisitlamasi degil, matematiksel bir zorunluluktur.
//
//   Garanti: gercek sonuclar HER macta isaretli secenekler icinde kaldigi surece
//   (yani hicbir macta - banko dahil - tamamen disinda kalinmadigi surece), uretilen
//   kolonlardan EN AZ BIRI cift/uclu maclarin en fazla k tanesinde "yanlis secenegi"
//   secmis olur; yani o kolon toplamda en az (N-k) dogru tutturur.
//
//   Bu garanti, uretimden BAGIMSIZ olarak verifyGuarantee() ile bruteforce/analitik
//   olarak yeniden dogrulanir. Dogrulama basarisiz olursa fonksiyon SESSIZCE yanlis
//   sonuc dondurmek yerine hata firlatir (gercek para ile bahis kararini etkileyen bir
//   hesaplama oldugu icin "yanlis ama sessiz" kabul edilemez).

const VALID_SIGNS = ["1", "X", "2"];
const MAX_MATCHES = 60;
const MAX_FULL_SYSTEM_COLUMNS = 200_000;
const MAX_REDUCED_HEDGE_SPACE = 1024;

function cartesianProduct(arrays) {
  return arrays.reduce((acc, arr) => acc.flatMap((prefix) => arr.map((v) => [...prefix, v])), [[]]);
}

function hammingDistance(a, b) {
  let d = 0;
  for (let i = 0; i < a.length; i++) {
    if (a[i] !== b[i]) d++;
  }
  return d;
}

function validateSelections(selections) {
  if (!Array.isArray(selections) || selections.length === 0) {
    throw new RangeError("En az bir mac secimi gereklidir.");
  }
  if (selections.length > MAX_MATCHES) {
    throw new RangeError(`En fazla ${MAX_MATCHES} mac desteklenir.`);
  }
  selections.forEach((sel, idx) => {
    const signs = sel && sel.signs;
    if (!Array.isArray(signs) || signs.length === 0) {
      throw new RangeError(`${idx + 1}. mac icin en az bir isaret (1/X/2) secilmelidir.`);
    }
    if (new Set(signs).size !== signs.length) {
      throw new RangeError(`${idx + 1}. macta tekrarlanan isaret var.`);
    }
    for (const s of signs) {
      if (!VALID_SIGNS.includes(s)) {
        throw new RangeError(`${idx + 1}. macta gecersiz isaret: "${s}". Sadece 1, X, 2 kullanilabilir.`);
      }
    }
  });
}

export function fullSystemColumnCount(selections) {
  validateSelections(selections);
  return selections.reduce((acc, sel) => acc * sel.signs.length, 1);
}

export function generateFullSystem(selections) {
  validateSelections(selections);
  const perMatchOptions = selections.map((sel) => sel.signs);
  const expectedCount = perMatchOptions.reduce((acc, opts) => acc * opts.length, 1);
  if (expectedCount > MAX_FULL_SYSTEM_COLUMNS) {
    throw new RangeError(
      `Tam sistem kolon sayisi cok fazla (${expectedCount}, sinir ${MAX_FULL_SYSTEM_COLUMNS}). ` +
        `Lutfen mac sayisini veya cift/uclu isaretli mac sayisini azaltin.`
    );
  }
  return cartesianProduct(perMatchOptions);
}

function buildCoveringColumns(selections, hedgedIdx, bankoIdx, missAllowed) {
  const hedgeOptions = hedgedIdx.map((i) => selections[i].signs);
  const hedgePoints = cartesianProduct(hedgeOptions);
  const n = hedgePoints.length;
  const covered = new Array(n).fill(false);
  let remaining = n;
  const chosenHedgeColumns = [];

  while (remaining > 0) {
    let bestIdx = -1;
    let bestCovers = null;
    for (let c = 0; c < n; c++) {
      const covers = [];
      for (let p = 0; p < n; p++) {
        if (!covered[p] && hammingDistance(hedgePoints[c], hedgePoints[p]) <= missAllowed) {
          covers.push(p);
        }
      }
      if (!bestCovers || covers.length > bestCovers.length) {
        bestIdx = c;
        bestCovers = covers;
      }
    }
    chosenHedgeColumns.push(hedgePoints[bestIdx]);
    for (const p of bestCovers) covered[p] = true;
    remaining -= bestCovers.length;
  }

  return chosenHedgeColumns.map((hedgeChoice) => {
    const full = new Array(selections.length);
    hedgedIdx.forEach((matchIdx, k) => (full[matchIdx] = hedgeChoice[k]));
    bankoIdx.forEach((matchIdx) => (full[matchIdx] = selections[matchIdx].signs[0]));
    return full;
  });
}

/**
 * missAllowed = 0  -> Tam Sistem (N/N garanti)
 * missAllowed = 1  -> N-1 Garanti (orn. 15 mactan "14 Garanti")
 * missAllowed = 2  -> N-2 Garanti ("13 Garanti")
 * missAllowed = 3  -> N-3 Garanti ("12 Garanti")
 */
export function generateGuaranteedSystem(selections, missAllowed) {
  validateSelections(selections);
  if (!Number.isInteger(missAllowed) || missAllowed < 0) {
    throw new RangeError("missAllowed negatif olmayan bir tam sayi olmalidir.");
  }

  const hedgedIdx = [];
  const bankoIdx = [];
  selections.forEach((sel, i) => (sel.signs.length > 1 ? hedgedIdx : bankoIdx).push(i));

  let columns;
  if (hedgedIdx.length === 0 || missAllowed === 0) {
    columns = generateFullSystem(selections);
  } else if (missAllowed >= hedgedIdx.length) {
    // Kayip payi, cift/uclu mac sayisina esit veya fazla: tek kolon her noktayi kapsar
    // (iki kolon arasindaki en fazla uzaklik = hedgedIdx.length <= missAllowed).
    columns = [selections.map((sel) => sel.signs[0])];
  } else {
    const hedgeSpaceSize = hedgedIdx.reduce((acc, i) => acc * selections[i].signs.length, 1);
    if (hedgeSpaceSize > MAX_REDUCED_HEDGE_SPACE) {
      throw new RangeError(
        `Cift/uclu isaretli maclarin olusturdugu kombinasyon uzayi bu hesaplama icin cok buyuk ` +
          `(${hedgeSpaceSize}, sinir ${MAX_REDUCED_HEDGE_SPACE}). Lutfen birden fazla isaretli mac ` +
          `sayisini azaltin ya da daha yuksek bir kayip payi (ornegin 13/12 Garanti) secin.`
      );
    }
    columns = buildCoveringColumns(selections, hedgedIdx, bankoIdx, missAllowed);
  }

  return finalizeGuaranteedResult(selections, hedgedIdx, missAllowed, columns);
}

function finalizeGuaranteedResult(selections, hedgedIdx, missAllowed, columns) {
  const verification = verifyGuarantee(selections, hedgedIdx, missAllowed, columns);
  if (!verification.ok) {
    // Bu asla gerceklesmemelidir. Gerceklesirse hesaplamada bir hata var demektir;
    // kullaniciya gercek parayla ilgili YANLIS bir garanti sunmaktansa hata firlatmak
    // her zaman daha guvenlidir.
    throw new Error(
      "Ic dogrulama basarisiz: uretilen sistem garanti kosulunu karsilamiyor. Bu bir hesaplama hatasidir " +
        "(kullanici girdisi degil) - lutfen bu durumu bildirin ve sonuclari kullanmayin."
    );
  }
  const hedgeSpaceSize = hedgedIdx.reduce((acc, i) => acc * selections[i].signs.length, 1);
  return {
    columns,
    columnCount: columns.length,
    totalMatches: selections.length,
    hedgedMatchCount: hedgedIdx.length,
    hedgeSpaceSize,
    missAllowed,
    guaranteedMinCorrect: selections.length - missAllowed,
    verification,
  };
}

/**
 * uretimden bagimsiz dogrulama. Kucuk/orta buyuklukteki (<=1024 kombinasyon) azaltilmis
 * sistemlerde noktasal bruteforce yapar; tam sistem (missAllowed=0) ve "tek kolon her
 * seyi kapsar" (missAllowed>=hedgedIdx.length) durumlarinda buyuk girdilerde de guvenli
 * kalan analitik kisayollari kullanir.
 */
export function verifyGuarantee(selections, hedgedIdx, missAllowed, columns) {
  const hedgeSpaceSize = hedgedIdx.reduce((acc, i) => acc * selections[i].signs.length, 1);

  if (hedgedIdx.length === 0) {
    return { ok: columns.length >= 1, worstCoverDistance: 0, checkedPoints: 1, method: "analitik-banko" };
  }

  if (missAllowed >= hedgedIdx.length) {
    // Herhangi iki nokta arasindaki Hamming mesafesi en fazla hedgedIdx.length olabilir,
    // bu da missAllowed'dan kucuk esittir - enumerasyona gerek yok (buyuk uzaylarda guvenli).
    return {
      ok: columns.length >= 1,
      worstCoverDistance: hedgedIdx.length,
      checkedPoints: hedgeSpaceSize,
      method: "analitik-tek-kolon",
    };
  }

  if (missAllowed === 0) {
    const ok = columns.length === hedgeSpaceSize;
    return { ok, worstCoverDistance: ok ? 0 : null, checkedPoints: hedgeSpaceSize, method: "esitlik-tam-sistem" };
  }

  const hedgeOptions = hedgedIdx.map((i) => selections[i].signs);
  const hedgePoints = cartesianProduct(hedgeOptions);
  const hedgeColumns = columns.map((col) => hedgedIdx.map((i) => col[i]));

  let worstCoverDistance = 0;
  for (const point of hedgePoints) {
    let minDist = Infinity;
    for (const col of hedgeColumns) {
      const d = hammingDistance(col, point);
      if (d < minDist) minDist = d;
      if (minDist === 0) break;
    }
    if (minDist > worstCoverDistance) worstCoverDistance = minDist;
    if (minDist > missAllowed) {
      return { ok: false, worstCoverDistance: minDist, checkedPoints: hedgePoints.length, method: "bruteforce" };
    }
  }
  return { ok: true, worstCoverDistance, checkedPoints: hedgePoints.length, method: "bruteforce" };
}

/** N mac icin standart "15 / 14 Garanti / 13 Garanti / 12 Garanti" seviyelerini genellestirir. */
export function guaranteeLevels(totalMatches) {
  const levels = [];
  for (let miss = 0; miss <= 3; miss++) {
    const guaranteedMin = totalMatches - miss;
    if (guaranteedMin <= 0) break;
    levels.push({
      missAllowed: miss,
      guaranteedMinCorrect: guaranteedMin,
      label: miss === 0 ? `Tam Sistem (${totalMatches}/${totalMatches})` : `${guaranteedMin} Garanti`,
    });
  }
  return levels;
}

export const limits = { MAX_MATCHES, MAX_FULL_SYSTEM_COLUMNS, MAX_REDUCED_HEDGE_SPACE };
