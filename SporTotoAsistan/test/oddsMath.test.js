import { test } from "node:test";
import assert from "node:assert/strict";
import { isValidOdds, impliedProbabilities, blendConsensus } from "../src/lib/oddsMath.js";

test("isValidOdds kabul/red durumlari", () => {
  assert.equal(isValidOdds(1.85), true);
  assert.equal(isValidOdds(1), false);
  assert.equal(isValidOdds(0.5), false);
  assert.equal(isValidOdds(-2), false);
  assert.equal(isValidOdds(NaN), false);
  assert.equal(isValidOdds(Infinity), false);
  assert.equal(isValidOdds("1.85"), false);
});

test("impliedProbabilities olasiliklar toplami 1'e esit olmali (vig temizlenmis)", () => {
  const { p1, pX, p2, overround } = impliedProbabilities({ odds1: 2.0, oddsX: 3.4, odds2: 3.9 });
  assert.ok(Math.abs(p1 + pX + p2 - 1) < 1e-9);
  assert.ok(overround > 1); // tipik bookmaker marji
  assert.ok(p1 > pX && p1 > p2); // en dusuk oran (2.0) en yuksek olasilik olmali
});

test("impliedProbabilities gecersiz oranlarda hata firlatir", () => {
  assert.throws(() => impliedProbabilities({ odds1: 1, oddsX: 3, odds2: 3 }), RangeError);
  assert.throws(() => impliedProbabilities({ odds1: 2, oddsX: NaN, odds2: 3 }), RangeError);
  assert.throws(() => impliedProbabilities({ odds1: 2, oddsX: 3, odds2: -1 }), RangeError);
});

test("blendConsensus birden fazla siteyi ortalar", () => {
  const result = blendConsensus([
    { bookmakerId: "nesine", odds1: 2.0, oddsX: 3.4, odds2: 3.9 },
    { bookmakerId: "bilyoner", odds1: 2.1, oddsX: 3.3, odds2: 3.7 },
  ]);
  assert.equal(result.sourceCount, 2);
  assert.equal(result.skippedCount, 0);
  assert.ok(Math.abs(result.p1 + result.pX + result.p2 - 1) < 1e-9);
  // Ortalama, iki kaynagin normalize edilmis p1 degerleri arasinda olmali
  const a = impliedProbabilities({ odds1: 2.0, oddsX: 3.4, odds2: 3.9 });
  const b = impliedProbabilities({ odds1: 2.1, oddsX: 3.3, odds2: 3.7 });
  assert.ok(Math.abs(result.p1 - (a.p1 + b.p1) / 2) < 1e-9);
});

test("blendConsensus gecersiz/eksik satirlari atlar", () => {
  const result = blendConsensus([
    { bookmakerId: "nesine", odds1: 2.0, oddsX: 3.4, odds2: 3.9 },
    { bookmakerId: "bos-site", odds1: null, oddsX: null, odds2: null },
  ]);
  assert.equal(result.sourceCount, 1);
  assert.equal(result.skippedCount, 1);
});

test("blendConsensus tumu gecersizse null doner", () => {
  assert.equal(blendConsensus([]), null);
  assert.equal(blendConsensus([{ bookmakerId: "x", odds1: 0, oddsX: 0, odds2: 0 }]), null);
});
