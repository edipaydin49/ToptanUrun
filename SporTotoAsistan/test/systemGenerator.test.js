import { test } from "node:test";
import assert from "node:assert/strict";
import {
  fullSystemColumnCount,
  generateFullSystem,
  generateGuaranteedSystem,
  guaranteeLevels,
} from "../src/lib/systemGenerator.js";

// ---------------------------------------------------------------------------
// Bagimsiz bruteforce dogrulayici. Kutuphanenin kendi verifyGuarantee()
// fonksiyonunu KULLANMAZ - amac, uretim kodundaki olasi bir mantik hatasinin
// dogrulama kodunda da tekrarlanip tekrarlanmadigini bagimsiz olarak kontrol
// etmektir (guaranteedmoney ile ilgili kod oldugu icin cift dogrulama sarti).
// ---------------------------------------------------------------------------
function independentCartesian(arrays) {
  return arrays.reduce((acc, arr) => acc.flatMap((p) => arr.map((v) => [...p, v])), [[]]);
}

function correctCount(column, outcome) {
  let n = 0;
  for (let i = 0; i < column.length; i++) if (column[i] === outcome[i]) n++;
  return n;
}

/**
 * selections icindeki her macin isaretli secenekleri arasindan olusabilecek
 * TUM "tamamen kapsanmis" gercek sonuc kombinasyonlarini dener ve bu sonuclarin
 * HERBIRI icin, uretilen kolonlardan en az birinin >= minCorrect tuttugunu
 * dogrular. Bu, "garanti" iddiasinin tam da vaat ettigi seydir.
 */
function assertGuaranteeHoldsForAllCoveredOutcomes(selections, columns, minCorrect) {
  const outcomeSpace = independentCartesian(selections.map((s) => s.signs));
  for (const outcome of outcomeSpace) {
    const best = Math.max(...columns.map((col) => correctCount(col, outcome)));
    assert.ok(
      best >= minCorrect,
      `Garanti ihlali: gercek sonuc ${JSON.stringify(outcome)} icin en iyi kolon sadece ${best} tuttu, ` +
        `en az ${minCorrect} bekleniyordu.`
    );
  }
}

test("fullSystemColumnCount carpim mantigi", () => {
  const selections = [{ signs: ["1"] }, { signs: ["1", "X"] }, { signs: ["1", "X", "2"] }];
  assert.equal(fullSystemColumnCount(selections), 1 * 2 * 3);
});

test("generateFullSystem: hepsi banko ise tek kolon", () => {
  const selections = [{ signs: ["1"] }, { signs: ["X"] }, { signs: ["2"] }];
  const columns = generateFullSystem(selections);
  assert.equal(columns.length, 1);
  assert.deepEqual(columns[0], ["1", "X", "2"]);
});

test("generateFullSystem: kartezyen carpimin tamami uretilir", () => {
  const selections = [{ signs: ["1", "X"] }, { signs: ["1", "2"] }];
  const columns = generateFullSystem(selections);
  const asSet = new Set(columns.map((c) => c.join("")));
  assert.equal(asSet.size, 4);
  for (const combo of ["11", "12", "X1", "X2"]) assert.ok(asSet.has(combo));
});

test("generateFullSystem: gecersiz girdi hata firlatir", () => {
  assert.throws(() => generateFullSystem([]), RangeError);
  assert.throws(() => generateFullSystem([{ signs: [] }]), RangeError);
  assert.throws(() => generateFullSystem([{ signs: ["1", "1"] }]), RangeError);
  assert.throws(() => generateFullSystem([{ signs: ["Y"] }]), RangeError);
});

test("generateGuaranteedSystem missAllowed=0, tam sistemle ayni sonucu verir", () => {
  const selections = [{ signs: ["1", "X"] }, { signs: ["1", "2"] }, { signs: ["X"] }];
  const full = generateFullSystem(selections);
  const guaranteed = generateGuaranteedSystem(selections, 0);
  assert.equal(guaranteed.columnCount, full.length);
  assert.equal(guaranteed.guaranteedMinCorrect, selections.length);
  assert.equal(guaranteed.verification.ok, true);
  assertGuaranteeHoldsForAllCoveredOutcomes(selections, guaranteed.columns, selections.length);
});

test("generateGuaranteedSystem: 15 mac, 5 cift isaretli, 14 Garanti (missAllowed=1) - tam senaryo", () => {
  // 10 banko + 5 cift isaretli mac (klasik Spor Toto boyutu).
  const selections = [
    { signs: ["1"] },
    { signs: ["X"] },
    { signs: ["2"] },
    { signs: ["1"] },
    { signs: ["X"] },
    { signs: ["1"] },
    { signs: ["2"] },
    { signs: ["1"] },
    { signs: ["X"] },
    { signs: ["2"] },
    { signs: ["1", "X"] },
    { signs: ["1", "2"] },
    { signs: ["X", "2"] },
    { signs: ["1", "X"] },
    { signs: ["1", "2"] },
  ];
  const result = generateGuaranteedSystem(selections, 1);
  assert.equal(result.totalMatches, 15);
  assert.equal(result.hedgedMatchCount, 5);
  assert.equal(result.guaranteedMinCorrect, 14);
  assert.equal(result.verification.ok, true);
  // Tam sistem 2^5=32 kolon olurdu; azaltilmis sistem bundan az olmali (asil amac).
  assert.ok(result.columnCount < 32, `beklenenden fazla kolon: ${result.columnCount}`);
  assert.ok(result.columnCount >= 1);
  // Asil garanti iddiasini BAGIMSIZ bruteforce ile dogrula.
  assertGuaranteeHoldsForAllCoveredOutcomes(selections, result.columns, 14);
});

test("generateGuaranteedSystem: uclu isaretli maclarla 13 Garanti (missAllowed=2)", () => {
  const selections = [
    { signs: ["1"] },
    { signs: ["X"] },
    { signs: ["2"] },
    { signs: ["1"] },
    { signs: ["X"] },
    { signs: ["1", "X", "2"] },
    { signs: ["1", "X"] },
    { signs: ["1", "2"] },
    { signs: ["X", "2"] },
  ];
  const result = generateGuaranteedSystem(selections, 2);
  assert.equal(result.guaranteedMinCorrect, 7);
  assert.equal(result.verification.ok, true);
  assertGuaranteeHoldsForAllCoveredOutcomes(selections, result.columns, 7);
});

test("generateGuaranteedSystem: missAllowed >= hedged mac sayisi -> tek kolon", () => {
  const selections = [{ signs: ["1"] }, { signs: ["1", "X"] }, { signs: ["1", "2"] }];
  const result = generateGuaranteedSystem(selections, 2); // hedged=2, missAllowed=2
  assert.equal(result.columnCount, 1);
  assert.equal(result.verification.ok, true);
  assertGuaranteeHoldsForAllCoveredOutcomes(selections, result.columns, 1);
});

test("generateGuaranteedSystem: hic cift/uclu yoksa (hepsi banko) tek kolon", () => {
  const selections = [{ signs: ["1"] }, { signs: ["X"] }, { signs: ["2"] }];
  const result = generateGuaranteedSystem(selections, 1);
  assert.equal(result.columnCount, 1);
  assert.equal(result.verification.ok, true);
});

test("generateGuaranteedSystem: asiri buyuk kapsama uzayinda anlamli hata verir", () => {
  // 11 cift isaretli mac = 2^11 = 2048 > MAX_REDUCED_HEDGE_SPACE(1024)
  const selections = Array.from({ length: 11 }, () => ({ signs: ["1", "X"] }));
  assert.throws(() => generateGuaranteedSystem(selections, 1), RangeError);
});

test("generateGuaranteedSystem: negatif/gecersiz missAllowed reddedilir", () => {
  const selections = [{ signs: ["1"] }];
  assert.throws(() => generateGuaranteedSystem(selections, -1), RangeError);
  assert.throws(() => generateGuaranteedSystem(selections, 1.5), RangeError);
});

test("guaranteeLevels: N=15 icin 15/14/13/12 seviyeleri", () => {
  const levels = guaranteeLevels(15);
  assert.deepEqual(
    levels.map((l) => l.guaranteedMinCorrect),
    [15, 14, 13, 12]
  );
  assert.equal(levels[0].label, "Tam Sistem (15/15)");
  assert.equal(levels[1].label, "14 Garanti");
});

test("guaranteeLevels: kucuk N degerlerinde sadece anlamli seviyeler doner", () => {
  const levels = guaranteeLevels(2);
  assert.deepEqual(
    levels.map((l) => l.guaranteedMinCorrect),
    [2, 1]
  );
});

test("stres testi: 8 cift isaretli mac, tum missAllowed seviyelerinde garanti tutuyor", () => {
  const selections = [
    { signs: ["1"] },
    { signs: ["X"] },
    { signs: ["2"] },
    { signs: ["1"] },
    { signs: ["1", "X"] },
    { signs: ["1", "2"] },
    { signs: ["X", "2"] },
    { signs: ["1", "X"] },
    { signs: ["1", "2"] },
    { signs: ["X", "2"] },
    { signs: ["1", "X"] },
    { signs: ["1", "2"] },
  ];
  for (const missAllowed of [1, 2, 3]) {
    const result = generateGuaranteedSystem(selections, missAllowed);
    assert.equal(result.verification.ok, true, `missAllowed=${missAllowed} dogrulamasi basarisiz`);
    assertGuaranteeHoldsForAllCoveredOutcomes(selections, result.columns, selections.length - missAllowed);
  }
});
