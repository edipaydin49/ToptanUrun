const state = {
  matches: [],
  bookmakers: [],
  oddsByMatch: {},
  signsByMatch: {},
  consensusByMatch: {},
  suggestionByMatch: {},
  teamCatalog: [],
  selectedGuaranteeMiss: 0,
  guaranteeLevels: [],
  lastSystemResult: null,
};

const STORAGE_KEY = "spor-toto-asistan-state-v1";
const DEFAULT_ACTIVE_BOOKMAKERS = ["nesine", "bilyoner"];

function el(sel, root = document) {
  return root.querySelector(sel);
}
function elAll(sel, root = document) {
  return Array.from(root.querySelectorAll(sel));
}

async function fetchJson(url, options) {
  const res = await fetch(url, options);
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(data.error || `İstek başarısız (${res.status})`);
  }
  return data;
}

function saveState() {
  const serializable = {
    matches: state.matches,
    oddsByMatch: state.oddsByMatch,
    signsByMatch: Object.fromEntries(Object.entries(state.signsByMatch).map(([k, v]) => [k, Array.from(v)])),
    bookmakers: state.bookmakers,
  };
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(serializable));
  } catch {
    // localStorage dolu/erisilemez olabilir; sessizce yoksay, uygulama calismaya devam eder.
  }
}

function loadState() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) return false;
    const parsed = JSON.parse(raw);
    state.matches = Array.isArray(parsed.matches) ? parsed.matches : [];
    state.oddsByMatch = parsed.oddsByMatch || {};
    state.signsByMatch = Object.fromEntries(
      Object.entries(parsed.signsByMatch || {}).map(([k, v]) => [k, new Set(v)])
    );
    if (Array.isArray(parsed.bookmakers) && parsed.bookmakers.length) {
      state.bookmakers = parsed.bookmakers;
    }
    return state.matches.length > 0;
  } catch {
    return false;
  }
}

// ---------------------------------------------------------------------------
// Init
// ---------------------------------------------------------------------------

async function init() {
  const [{ teams }, { bookmakers: presets }] = await Promise.all([
    fetchJson("/api/teams"),
    fetchJson("/api/bookmakers"),
  ]);
  state.teamCatalog = teams;
  renderTeamDatalist();

  const hadSavedMatches = loadState();

  if (!state.bookmakers.length) {
    state.bookmakers = presets.map((p) => ({ ...p, active: DEFAULT_ACTIVE_BOOKMAKERS.includes(p.id) }));
  }
  renderBookmakerToggles();

  if (hadSavedMatches) {
    el("#match-count").value = state.matches.length;
    el("#matches-section").hidden = false;
    el("#system-section").hidden = false;
    renderMatches();
    await refreshGuaranteeLevels();
  }

  el("#build-matches-btn").addEventListener("click", onBuildMatches);
  el("#add-bookmaker-btn").addEventListener("click", onAddCustomBookmaker);
  el("#suggest-btn").addEventListener("click", onComputeSuggestions);
  el("#matches-list").addEventListener("input", onMatchesListInput);
  el("#matches-list").addEventListener("change", onMatchesListChange);
}

function renderTeamDatalist() {
  let list = el("#team-catalog-list");
  if (!list) {
    list = document.createElement("datalist");
    list.id = "team-catalog-list";
    document.body.appendChild(list);
  }
  list.innerHTML = state.teamCatalog.map((t) => `<option value="${escapeHtml(t.name)}">`).join("");
}

// ---------------------------------------------------------------------------
// Bookmakers
// ---------------------------------------------------------------------------

function renderBookmakerToggles() {
  const container = el("#bookmaker-toggles");
  container.innerHTML = state.bookmakers
    .map(
      (b) => `
      <label class="bookmaker-toggle" style="border-color:${b.color}">
        <input type="checkbox" data-bookmaker-toggle="${b.id}" ${b.active ? "checked" : ""} />
        <span class="bookmaker-dot" style="background:${b.color}"></span>
        ${escapeHtml(b.name)}
      </label>`
    )
    .join("");
  elAll("[data-bookmaker-toggle]", container).forEach((input) => {
    input.addEventListener("change", () => {
      const bm = state.bookmakers.find((b) => b.id === input.dataset.bookmakerToggle);
      bm.active = input.checked;
      saveState();
      renderMatches();
    });
  });
}

function onAddCustomBookmaker() {
  const nameInput = el("#custom-bookmaker-name");
  const colorInput = el("#custom-bookmaker-color");
  const name = nameInput.value.trim();
  if (!name) return;
  const id = "custom-" + name.toLowerCase().replace(/[^a-z0-9]+/g, "-") + "-" + Date.now().toString(36);
  state.bookmakers.push({ id, name, color: colorInput.value, textColor: "#111111", active: true });
  nameInput.value = "";
  saveState();
  renderBookmakerToggles();
  renderMatches();
}

// ---------------------------------------------------------------------------
// Matches
// ---------------------------------------------------------------------------

function onBuildMatches() {
  const count = Math.max(1, Math.min(30, Number(el("#match-count").value) || 15));
  buildMatches(count);
}

function buildMatches(count) {
  const existing = new Map(state.matches.map((m) => [m.id, m]));
  const next = [];
  for (let i = 1; i <= count; i++) {
    const id = `match-${i}`;
    next.push(existing.get(id) || { id, home: "", away: "" });
    if (!state.signsByMatch[id]) state.signsByMatch[id] = new Set(["1", "X", "2"]);
    if (!state.oddsByMatch[id]) state.oddsByMatch[id] = {};
  }
  state.matches = next;

  const validIds = new Set(next.map((m) => m.id));
  for (const map of [state.signsByMatch, state.oddsByMatch, state.consensusByMatch, state.suggestionByMatch]) {
    for (const id of Object.keys(map)) {
      if (!validIds.has(id)) delete map[id];
    }
  }

  state.selectedGuaranteeMiss = 0;
  state.lastSystemResult = null;
  el("#system-result").innerHTML = "";
  el("#matches-section").hidden = false;
  el("#system-section").hidden = false;
  saveState();
  renderMatches();
  refreshGuaranteeLevels();
}

function activeBookmakers() {
  return state.bookmakers.filter((b) => b.active);
}

function renderMatches() {
  const container = el("#matches-list");
  const actives = activeBookmakers();
  container.innerHTML = state.matches.map((m) => renderMatchRow(m, actives)).join("");
}

function renderMatchRow(m, actives) {
  const odds = state.oddsByMatch[m.id] || {};
  const signs = state.signsByMatch[m.id] || new Set(["1", "X", "2"]);
  const consensus = state.consensusByMatch[m.id];
  const suggestion = state.suggestionByMatch[m.id];

  const oddsBoxes = actives
    .map((b) => {
      const v = odds[b.id] || {};
      return `
      <div class="odds-box" style="background:${b.color}20;border:1px solid ${b.color}">
        <span class="odds-box-label" style="color:${b.color}">${escapeHtml(b.name)}</span>
        <div class="odds-box-inputs">
          <input type="number" step="0.01" min="1.01" placeholder="1" value="${v.odds1 ?? ""}"
            aria-label="${escapeHtml(b.name)} 1 oranı"
            data-match-id="${m.id}" data-bookmaker-id="${b.id}" data-field="odds1" />
          <input type="number" step="0.01" min="1.01" placeholder="X" value="${v.oddsX ?? ""}"
            aria-label="${escapeHtml(b.name)} X oranı"
            data-match-id="${m.id}" data-bookmaker-id="${b.id}" data-field="oddsX" />
          <input type="number" step="0.01" min="1.01" placeholder="2" value="${v.odds2 ?? ""}"
            aria-label="${escapeHtml(b.name)} 2 oranı"
            data-match-id="${m.id}" data-bookmaker-id="${b.id}" data-field="odds2" />
        </div>
      </div>`;
    })
    .join("");

  const consensusBar = consensus
    ? `<div class="consensus-bar">${["1", "X", "2"]
        .map((s) => {
          const p = s === "1" ? consensus.p1 : s === "X" ? consensus.pX : consensus.p2;
          const isBest = suggestion && suggestion.signs.length === 1 && suggestion.signs[0] === s;
          return `<div class="consensus-pill ${isBest ? "best" : ""}"><span class="sign">${s}</span>${(p * 100).toFixed(1)}%</div>`;
        })
        .join("")}</div>`
    : "";

  const signPicker = `
    <div class="sign-picker">
      ${["1", "X", "2"]
        .map(
          (s) => `
        <label class="${signs.has(s) ? "checked" : ""}">
          <input type="checkbox" data-match-id="${m.id}" data-sign="${s}" ${signs.has(s) ? "checked" : ""} />
          ${s}
        </label>`
        )
        .join("")}
      ${suggestion ? `<span class="reason">${escapeHtml(suggestion.confidenceLabel)}</span>` : ""}
    </div>`;

  return `
    <div class="match-row">
      <div class="match-row-head">
        <span class="match-index">${m.id.split("-")[1]}</span>
        <input class="team-input" list="team-catalog-list" placeholder="Ev sahibi takım"
          value="${escapeHtml(m.home)}" data-match-id="${m.id}" data-side="home" />
        <span class="vs">vs</span>
        <input class="team-input" list="team-catalog-list" placeholder="Deplasman takımı"
          value="${escapeHtml(m.away)}" data-match-id="${m.id}" data-side="away" />
      </div>
      <div class="odds-grid">${oddsBoxes}</div>
      ${consensusBar}
      ${signPicker}
    </div>`;
}

function onMatchesListInput(e) {
  const t = e.target;
  const matchId = t.dataset.matchId;
  if (!matchId) return;

  if (t.dataset.side) {
    const m = state.matches.find((mm) => mm.id === matchId);
    if (m) m[t.dataset.side] = t.value;
    saveState();
    return; // yeniden render YOK - yazarken odak kaybini onlemek icin
  }

  if (t.dataset.bookmakerId && t.dataset.field) {
    if (!state.oddsByMatch[matchId]) state.oddsByMatch[matchId] = {};
    if (!state.oddsByMatch[matchId][t.dataset.bookmakerId]) state.oddsByMatch[matchId][t.dataset.bookmakerId] = {};
    state.oddsByMatch[matchId][t.dataset.bookmakerId][t.dataset.field] = t.value === "" ? undefined : Number(t.value);
    saveState();
    return; // yeniden render YOK
  }
}

function onMatchesListChange(e) {
  const t = e.target;
  if (!t.matches("input[data-sign]")) return;
  const matchId = t.dataset.matchId;
  const sign = t.dataset.sign;
  const set = state.signsByMatch[matchId] || new Set();
  if (t.checked) {
    set.add(sign);
  } else if (set.size <= 1) {
    // en az bir isaret kalmali; son isareti kaldirmaya izin verme
    t.checked = true;
    return;
  } else {
    set.delete(sign);
  }
  state.signsByMatch[matchId] = set;
  t.closest("label").classList.toggle("checked", t.checked);
  saveState();
}

// ---------------------------------------------------------------------------
// Suggestions
// ---------------------------------------------------------------------------

async function onComputeSuggestions() {
  const btn = el("#suggest-btn");
  btn.disabled = true;
  btn.textContent = "Hesaplanıyor...";
  try {
    const bankoCount = Number(el("#banko-count").value);
    const payload = {
      bankoCount,
      matches: state.matches.map((m) => ({
        matchId: m.id,
        odds: activeBookmakers().map((b) => ({
          bookmakerId: b.id,
          ...(state.oddsByMatch[m.id]?.[b.id] || {}),
        })),
      })),
    };
    const { matches: results } = await fetchJson("/api/suggest", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });
    for (const r of results) {
      state.consensusByMatch[r.matchId] = r.consensus;
      state.suggestionByMatch[r.matchId] = r.suggestion;
      if (r.suggestion) state.signsByMatch[r.matchId] = new Set(r.suggestion.signs);
    }
    saveState();
    renderMatches();
  } catch (err) {
    alert("Öneriler hesaplanamadı: " + err.message);
  } finally {
    btn.disabled = false;
    btn.textContent = "Önerileri Hesapla";
  }
}

// ---------------------------------------------------------------------------
// System / Garanti
// ---------------------------------------------------------------------------

async function refreshGuaranteeLevels() {
  if (!state.matches.length) return;
  const { levels } = await fetchJson(`/api/system/levels?matches=${state.matches.length}`);
  state.guaranteeLevels = levels;
  renderGuaranteeLevels();
}

function renderGuaranteeLevels() {
  const container = el("#guarantee-levels");
  container.innerHTML = state.guaranteeLevels
    .map(
      (lvl) => `
      <button class="guarantee-btn ${lvl.missAllowed === state.selectedGuaranteeMiss ? "active" : ""}"
        data-miss="${lvl.missAllowed}">
        <span class="lvl-title">${escapeHtml(lvl.label)}</span>
        <span class="lvl-sub">en az ${lvl.guaranteedMinCorrect} doğru garantisi*</span>
      </button>`
    )
    .join("");
  elAll("[data-miss]", container).forEach((btn) => {
    btn.addEventListener("click", () => {
      state.selectedGuaranteeMiss = Number(btn.dataset.miss);
      renderGuaranteeLevels();
      generateSystem();
    });
  });
}

async function generateSystem() {
  const resultBox = el("#system-result");
  resultBox.innerHTML = `<p class="field-hint">Hesaplanıyor...</p>`;
  try {
    const payload = {
      missAllowed: state.selectedGuaranteeMiss,
      selections: state.matches.map((m) => ({
        matchId: m.id,
        signs: Array.from(state.signsByMatch[m.id] || ["1", "X", "2"]),
      })),
    };
    const result = await fetchJson("/api/system/generate", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });
    state.lastSystemResult = result;
    renderSystemResult(result);
  } catch (err) {
    resultBox.innerHTML = `<div class="error-box">${escapeHtml(err.message)}</div>`;
  }
}

function renderSystemResult(result) {
  const resultBox = el("#system-result");
  const teamLabel = (matchId) => {
    const m = state.matches.find((mm) => mm.id === matchId);
    if (!m) return matchId;
    return `${m.home || "Ev"} - ${m.away || "Dep"}`;
  };

  const header = (result.columns[0] || []).map((c) => teamLabel(c.matchId));
  const rows = result.columns
    .map((col, idx) => `<tr><td>${idx + 1}</td>${col.map((c) => `<td>${c.sign}</td>`).join("")}</tr>`)
    .join("");

  resultBox.innerHTML = `
    <div class="result-summary">
      <div class="stat"><div class="value">${result.columnCount}</div><div class="label">kolon</div></div>
      <div class="stat"><div class="value">${result.guaranteedMinCorrect}/${result.totalMatches}</div><div class="label">garanti edilen min. tutturma*</div></div>
      <div class="stat"><div class="value">${result.hedgedMatchCount}</div><div class="label">çift/üçlü işaretli maç</div></div>
      <div class="verified-badge">✓ Doğrulandı (${escapeHtml(result.verification.method)})</div>
    </div>
    <p class="field-hint">
      * Bu garanti YALNIZCA gerçek sonuçlar her maçta işaretlediğiniz seçenekler içinde kaldığında geçerlidir
      (hiçbir maçta tamamen dışında kalınmadığında). Banko (tek işaretli) bir maç yanlış çıkarsa hiçbir sistem
      bunu telafi edemez - bu bir hesaplama kısıtı değil, matematiksel bir sınırdır.
    </p>
    <button class="btn secondary small" id="download-csv-btn">CSV İndir</button>
    <div class="table-wrap">
      <table class="columns-table">
        <thead><tr><th>#</th>${header.map((h) => `<th>${escapeHtml(h)}</th>`).join("")}</tr></thead>
        <tbody>${rows}</tbody>
      </table>
    </div>`;

  el("#download-csv-btn").addEventListener("click", () => downloadCsv(result, header));
}

function downloadCsv(result, header) {
  const lines = [["#", ...header].join(",")];
  result.columns.forEach((col, idx) => {
    lines.push([idx + 1, ...col.map((c) => c.sign)].join(","));
  });
  const blob = new Blob([lines.join("\n")], { type: "text/csv;charset=utf-8;" });
  const url = URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = `sistem-${result.guaranteedMinCorrect}-garanti.csv`;
  a.click();
  URL.revokeObjectURL(url);
}

// ---------------------------------------------------------------------------
// Utils
// ---------------------------------------------------------------------------

function escapeHtml(str) {
  return String(str ?? "").replace(
    /[&<>"']/g,
    (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[c]
  );
}

init().catch((err) => {
  console.error(err);
  document.body.insertAdjacentHTML(
    "afterbegin",
    `<div class="error-box" style="margin:16px">Başlatma hatası: ${escapeHtml(err.message)}</div>`
  );
});
