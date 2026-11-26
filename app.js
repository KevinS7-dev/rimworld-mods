/* QoL Control Console — front-end for the RimWorld mod's action panel.
 * Action definitions load from fixtures/actions.json (sample data, see file header).
 * Toggle state persists in localStorage; keyboard shortcuts mirror the in-game hotkeys.
 */
(() => {
  "use strict";

  const STORAGE_KEY = "qol-console-v1";
  const HOTKEY_MAP = {}; // hotkey -> action id, filled after render

  const els = {
    skeleton: document.getElementById("skeleton"),
    errorState: document.getElementById("error-state"),
    errorDetail: document.getElementById("error-detail"),
    emptyState: document.getElementById("empty-state"),
    emptyQuery: document.getElementById("empty-query"),
    panels: document.getElementById("panels"),
    search: document.getElementById("search-input"),
    searchForm: document.getElementById("search-form"),
    logLine: document.getElementById("log-line"),
    logClock: document.getElementById("log-clock"),
    cta: document.getElementById("cta-open"),
    retry: document.getElementById("retry-btn"),
    clearSearch: document.getElementById("clear-search"),
    statTotal: document.getElementById("stat-total"),
    statHotkeys: document.getElementById("stat-hotkeys"),
  };

  let categories = [];
  let actions = [];
  let state = loadState();

  function loadState() {
    try {
      return JSON.parse(localStorage.getItem(STORAGE_KEY)) || {};
    } catch {
      return {};
    }
  }

  function saveState() {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
    } catch {
      /* private mode: state just won't persist */
    }
  }

  function isEnabled(id, defaultOn) {
    return state[id] !== undefined ? state[id] : Boolean(defaultOn);
  }

  /* ---------- console log ---------- */

  function clock() {
    return new Date().toTimeString().slice(0, 8);
  }

  function tickClock() {
    els.logClock.textContent = clock();
  }

  function log(msg) {
    els.logLine.textContent = msg;
    tickClock();
  }

  /* ---------- data loading ---------- */

  async function loadActions() {
    els.errorState.hidden = true;
    els.skeleton.hidden = false;
    els.skeleton.style.display = "";
    log("Memuat definisi aksi…");
    try {
      const res = await fetch("fixtures/actions.json", { cache: "no-store" });
      if (!res.ok) throw new Error("HTTP " + res.status);
      const data = await res.json();
      if (!Array.isArray(data.actions) || data.actions.length === 0) {
        throw new Error("daftar aksi kosong");
      }
      categories = data.categories;
      actions = data.actions;
      render();
    } catch (err) {
      els.skeleton.style.display = "none";
      els.errorDetail.textContent = "(" + err.message + ")";
      els.errorState.hidden = false;
      log("Gagal memuat definisi aksi. Tekan Coba Lagi.");
    }
  }

  /* ---------- rendering ---------- */

  function actionRow(action) {
    const row = document.createElement("article");
    row.className = "action";
    row.dataset.id = action.id;
    row.dataset.category = action.category;

    const info = document.createElement("div");
    info.className = "action__info";

    const name = document.createElement("h3");
    name.className = "action__name";
    name.textContent = action.name;

    const hotkeyChip = document.createElement("kbd");
    hotkeyChip.className = "action__hotkey";
    hotkeyChip.title = "Hotkey in-game: " + action.hotkey;
    hotkeyChip.textContent = action.hotkey;
    name.appendChild(hotkeyChip);

    const desc = document.createElement("p");
    desc.className = "action__desc";
    desc.id = "desc-" + action.id;
    desc.textContent = action.desc;

    info.append(name, desc);

    const status = document.createElement("span");
    status.className = "status";
    status.title = action.effect;

    const on = isEnabled(action.id, action.defaultOn);

    if (action.type === "toggle") {
      row.append(info, status);

      const sw = document.createElement("button");
      sw.type = "button";
      sw.className = "switch";
      sw.setAttribute("role", "switch");
      sw.setAttribute("aria-checked", String(on));
      sw.id = action.id + "-switch";
      sw.setAttribute("aria-label", action.name + " switch");
      sw.setAttribute("aria-describedby", "desc-" + action.id);
      sw.title = action.effect;
      sw.innerHTML =
        '<span class="switch__track"><span class="switch__thumb"></span></span>';
      sw.addEventListener("click", () => {
        const now = sw.getAttribute("aria-checked") !== "true";
        state[action.id] = now;
        saveState();
        sw.setAttribute("aria-checked", String(now));
        paintStatus(row, action, now);
        flash(row);
        const label = now ? "ON" : "OFF";
        log(action.name + " → " + label + " [" + action.hotkey + "] · " + action.effect);
      });
      row.appendChild(sw);
    } else {
      row.append(info, status);
      const btn = document.createElement("button");
      btn.type = "button";
      btn.className = "btn action__btn";
      btn.textContent = "Jalankan";
      btn.setAttribute("aria-label", "Jalankan " + action.name + " — efek: " + action.effect);
      btn.addEventListener("click", () => {
        flash(row);
        log(action.name + " → DIJALANKAN [" + action.hotkey + "] · " + action.effect);
      });
      row.appendChild(btn);
    }

    paintStatus(row, action, on);
    return row;
  }

  function paintStatus(row, action, on) {
    const status = row.querySelector(".status");
    if (action.type === "toggle") {
      status.textContent = on ? "ON" : "OFF";
      status.classList.toggle("status--on", on);
    } else {
      status.textContent = "ONE-SHOT";
    }
  }

  function flash(row) {
    row.classList.remove("is-match-flash", "status--flash");
    void row.offsetWidth; // restart animation
    row.classList.add("is-match-flash");
    const status = row.querySelector(".status");
    status.classList.add("status--flash");
  }

  function render() {
    els.skeleton.style.display = "none";
    els.emptyState.hidden = true;
    els.panels.querySelectorAll(".panel").forEach((p) => p.remove());

    HOTKEY_MAP_CLEAR();
    for (const cat of categories) {
      const list = actions.filter((a) => a.category === cat.id);
      if (list.length === 0) continue;

      const panel = document.createElement("section");
      panel.className = "panel";
      panel.dataset.category = cat.id;

      const head = document.createElement("header");
      head.className = "panel__head";
      const title = document.createElement("h2");
      title.className = "panel__title";
      title.textContent = cat.name;
      const count = document.createElement("span");
      count.className = "panel__count";
      count.textContent = list.length + " aksi";
      head.append(title, count);

      const body = document.createElement("div");
      body.className = "panel__body";
      for (const action of list) {
        if (action.hotkey) HOTKEY_MAP[action.hotkey.toLowerCase()] = action.id;
        body.appendChild(actionRow(action));
      }

      panel.append(head, body);
      els.panels.appendChild(panel);
    }

    const hotkeyCount = Object.keys(HOTKEY_MAP).length;
    els.statTotal.textContent = actions.length;
    els.statHotkeys.textContent = hotkeyCount;
    log("Console siap. " + actions.length + " aksi dalam " + categories.length + " kategori.");
  }

  function HOTKEY_MAP_CLEAR() {
    for (const k of Object.keys(HOTKEY_MAP)) delete HOTKEY_MAP[k];
  }

  /* ---------- search ---------- */

  function matches(action, q) {
    return (
      action.name.toLowerCase().includes(q) ||
      action.desc.toLowerCase().includes(q) ||
      action.hotkey.toLowerCase() === q
    );
  }

  function applySearch() {
    const q = els.search.value.trim().toLowerCase();
    let total = 0;

    for (const panel of els.panels.querySelectorAll(".panel")) {
      let visible = 0;
      for (const row of panel.querySelectorAll(".action")) {
        const action = actions.find((a) => a.id === row.dataset.id);
        const show = !q || matches(action, q);
        row.hidden = !show;
        if (show) {
          visible++;
          total++;
        }
      }
      panel.hidden = visible === 0;
    }

    els.emptyState.hidden = !(q && total === 0);
    if (q && total === 0) els.emptyQuery.textContent = "“" + els.search.value.trim() + "”";
    log(q ? "Filter: “" + q + "” — " + total + " aksi cocok" : "Console siap. " + actions.length + " aksi dalam " + categories.length + " kategori.");
  }

  /* ---------- global keys ---------- */

  document.addEventListener("keydown", (e) => {
    const inField = /^(INPUT|TEXTAREA|SELECT)$/.test(document.activeElement.tagName);
    if (e.key === "/" && !inField) {
      e.preventDefault();
      els.search.focus();
      return;
    }
    if (inField) return;
    if (e.key === "Escape") {
      els.search.value = "";
      applySearch();
      return;
    }
    const id = HOTKEY_MAP[e.key.toLowerCase()];
    if (id) {
      const row = els.panels.querySelector('.action[data-id="' + id + '"]');
      const btn = row && (row.querySelector(".switch") || row.querySelector(".action__btn"));
      if (btn) btn.click();
    }
  });

  els.searchForm.addEventListener("submit", (e) => e.preventDefault());
  els.search.addEventListener("input", applySearch);
  els.retry.addEventListener("click", loadActions);
  els.clearSearch.addEventListener("click", () => {
    els.search.value = "";
    applySearch();
    els.search.focus();
  });
  els.cta.addEventListener("click", () => {
    els.panels.scrollIntoView({ behavior: "smooth", block: "start" });
    els.search.focus({ preventScroll: true });
    log("Panel kontrol dibuka.");
  });

  tickClock();
  setInterval(tickClock, 1000);
  loadActions();
})();
