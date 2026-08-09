import { Router } from "express";
import { getTeamCatalog, getBookmakerPresets } from "../lib/teamCatalog.js";
import { blendConsensus } from "../lib/oddsMath.js";
import { suggestSelections } from "../lib/confidenceEngine.js";
import { generateGuaranteedSystem, guaranteeLevels, limits } from "../lib/systemGenerator.js";

const router = Router();

function handleError(res, err) {
  if (err instanceof RangeError) {
    res.status(400).json({ error: err.message });
  } else {
    console.error(err);
    res.status(500).json({ error: "Sunucu hatasi olustu." });
  }
}

router.get("/teams", (req, res) => {
  res.json({ teams: getTeamCatalog() });
});

router.get("/bookmakers", (req, res) => {
  res.json({ bookmakers: getBookmakerPresets() });
});

router.get("/system/levels", (req, res) => {
  const matches = Number(req.query.matches);
  if (!Number.isInteger(matches) || matches <= 0) {
    return res.status(400).json({ error: "matches pozitif bir tam sayi olmalidir." });
  }
  res.json({ levels: guaranteeLevels(matches), limits });
});

// Girilen oranlardan konsensus olasilik + banko/cift/uclu onerisi hesaplar.
// body: { matches: [{ matchId, odds: [{bookmakerId, odds1, oddsX, odds2}] }], bankoCount? }
router.post("/suggest", (req, res) => {
  try {
    const { matches, bankoCount } = req.body || {};
    if (!Array.isArray(matches) || matches.length === 0) {
      return res.status(400).json({ error: "matches dizisi bos olamaz." });
    }
    const withConsensus = matches.map((m) => ({
      matchId: m.matchId,
      consensus: blendConsensus(m.odds || []),
    }));
    const suggestions = suggestSelections(withConsensus, { bankoCount });
    const suggestionById = new Map(suggestions.map((s) => [s.matchId, s]));
    res.json({
      matches: withConsensus.map((m) => ({
        matchId: m.matchId,
        consensus: m.consensus,
        suggestion: suggestionById.get(m.matchId),
      })),
    });
  } catch (err) {
    handleError(res, err);
  }
});

// Tam Sistem / Garantili Sistem kolon uretimi.
// body: { selections: [{ matchId, signs: ["1","X"...] }], missAllowed: 0|1|2|3 }
router.post("/system/generate", (req, res) => {
  try {
    const { selections, missAllowed } = req.body || {};
    if (!Array.isArray(selections) || selections.length === 0) {
      return res.status(400).json({ error: "selections dizisi bos olamaz." });
    }
    for (const s of selections) {
      if (!s || typeof s.matchId === "undefined") {
        return res.status(400).json({ error: "Her secimde matchId belirtilmelidir." });
      }
    }
    const plainSelections = selections.map((s) => ({ signs: s.signs }));
    const result = generateGuaranteedSystem(plainSelections, missAllowed);
    const columns = result.columns.map((col) => col.map((sign, i) => ({ matchId: selections[i].matchId, sign })));
    res.json({ ...result, columns });
  } catch (err) {
    handleError(res, err);
  }
});

export default router;
