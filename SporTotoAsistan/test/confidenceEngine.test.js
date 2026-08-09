import { test } from "node:test";
import assert from "node:assert/strict";
import { rankOutcomes, matchConfidence, suggestSelections } from "../src/lib/confidenceEngine.js";

test("rankOutcomes buyukten kucuge siralar", () => {
  const ranked = rankOutcomes({ p1: 0.6, pX: 0.25, p2: 0.15 });
  assert.deepEqual(ranked.map((r) => r.sign), ["1", "X", "2"]);
});

test("matchConfidence margin hesaplamasi", () => {
  const c = matchConfidence({ p1: 0.7, pX: 0.2, p2: 0.1 });
  assert.equal(c.topSign, "1");
  assert.ok(Math.abs(c.margin - 0.5) < 1e-9);
});

test("suggestSelections: net favori maclar banko olarak onerilir", () => {
  const matches = [
    { matchId: "m1", consensus: { p1: 0.75, pX: 0.15, p2: 0.1 } }, // net favori
    { matchId: "m2", consensus: { p1: 0.36, pX: 0.33, p2: 0.31 } }, // cok belirsiz
  ];
  const suggestions = suggestSelections(matches, { bankoCount: 1 });
  const m1 = suggestions.find((s) => s.matchId === "m1");
  const m2 = suggestions.find((s) => s.matchId === "m2");
  assert.deepEqual(m1.signs, ["1"]);
  assert.ok(m2.signs.length >= 2);
});

test("suggestSelections: oran girilmemis mac icin uclu onerilir", () => {
  const suggestions = suggestSelections([{ matchId: "m1", consensus: null }]);
  assert.deepEqual(suggestions[0].signs, ["1", "X", "2"]);
  assert.equal(suggestions[0].confidenceLabel, "bilinmiyor");
});

test("suggestSelections: signs her zaman dogal sirada (1,X,2) doner", () => {
  const suggestions = suggestSelections(
    [{ matchId: "m1", consensus: { p1: 0.34, pX: 0.33, p2: 0.33 } }],
    { bankoCount: 0 }
  );
  assert.deepEqual(suggestions[0].signs, ["1", "X", "2"]);
});

test("suggestSelections: bankoCount sinirlari asarsa kirpilir", () => {
  const matches = [
    { matchId: "m1", consensus: { p1: 0.8, pX: 0.1, p2: 0.1 } },
    { matchId: "m2", consensus: { p1: 0.5, pX: 0.3, p2: 0.2 } },
  ];
  const suggestions = suggestSelections(matches, { bankoCount: 99 });
  assert.equal(suggestions.filter((s) => s.signs.length === 1).length, 2);
});
