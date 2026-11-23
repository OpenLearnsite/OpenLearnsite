// TypeAloud — core practice engine.
// Multi-sensory loop: speak the word/sentence aloud, show it on screen
// (or hide it in Listen & Type mode), the learner types it, mistakes are
// blocked in place and the word is queued again later in the session.

const SETTINGS_KEY = 'typealoud_settings_v1';
// 机房同一台电脑可能多人登录：所有统计 key 都必须带学号，
// 否则 A 的累计/今日数据会被下一个登录的 B 读到（换账号串数据）。
const LS_STU = (typeof window !== 'undefined' && window.LS_STUDENT) ? window.LS_STUDENT : null;
const STU_TAG = (LS_STU && LS_STU.snum) ? '_' + LS_STU.snum : '';
const PROGRESS_KEY = 'typealoud_progress_v1' + STU_TAG;
const LIFETIME_STATS_KEY = 'typealoud_lifetime_stats_v1' + STU_TAG;
// v2: v1 double-counted every missed letter (a miss AND a success once it
// was fixed), inflating per-key accuracy; that data can't be corrected
// after the fact, so v2 starts clean and v1 is discarded on load.
const KEY_STATS_KEY = 'typealoud_key_stats_v2' + STU_TAG;
// 今日统计：按自然日一份，切课/刷新/换设备都延续，跨天清零。
// 旧的无后缀 key 不迁移——归属无法判定，宁可丢测试数据也不串人。
const DAY_STATS_KEY = 'typealoud_day_stats_v1' + STU_TAG;
const LEGACY_KEY_STATS_KEYS = ['typealoud_key_stats_v1'];

const state = {
  levelId: null,
  lessonId: null,
  customLesson: null, // {title, words} — set when practicing an AI-generated lesson
  queue: [],
  currentWord: '',
  expectedIndex: 0,
  currentWordHadError: false,
  active: false,
  mode: 'see', // 'see' | 'listen'
  stats: { correct: 0, total: 0, startTime: null, wordsCompleted: 0, totalWords: 0 },
  wordMisses: {}
};

let settings = { rate: 0.9, voiceURI: null, contrast: false, easyRead: false, autoSpeak: true, showLiveStats: true };
let fingerTapTimer = null;

function loadSettings() {
  try { settings = Object.assign(settings, JSON.parse(localStorage.getItem(SETTINGS_KEY) || '{}')); }
  catch (e) { /* ignore corrupt settings */ }
}
function saveSettings() {
  try { localStorage.setItem(SETTINGS_KEY, JSON.stringify(settings)); } catch (e) { /* storage unavailable */ }
}
function loadProgress() {
  try { return JSON.parse(localStorage.getItem(PROGRESS_KEY) || '{}'); } catch (e) { return {}; }
}
function saveProgress(progress) {
  try { localStorage.setItem(PROGRESS_KEY, JSON.stringify(progress)); } catch (e) { /* storage unavailable */ }
  scheduleServerSync();
}

// ---------- 服务端进度同步（LearnSite 集成） ----------
// 只动数据层，不动练习逻辑：进度仍先写 localStorage（离线兜底），
// 再按 8 秒节流同步到 typeraloud.ashx；关闭/切走页面时立即 flush。
const LS_SYNC_DELAY = 8000;
let lsSyncTimer = null;

function lsAshx() {
  return (typeof window !== 'undefined' && window.LS_ASHX) ? window.LS_ASHX : 'typeraloud.ashx';
}

function scheduleServerSync() {
  if (!LS_STU || LS_STU.sid <= 0) return;
  if (lsSyncTimer) return;
  lsSyncTimer = setTimeout(function () {
    lsSyncTimer = null;
    flushServerSync(false);
  }, LS_SYNC_DELAY);
}

function buildSyncPayload() {
  if (!state.levelId || !state.lessonId) return null;
  const key = state.levelId + ':' + state.lessonId;
  const progress = loadProgress();
  const entry = progress[key];
  if (!entry) return null;
  const words = entry.words || {};
  const total = Object.keys(words).length;
  let mastered = 0;
  Object.keys(words).forEach(function (w) {
    if (words[w] && words[w].mastered) mastered++;
  });
  const sessions = entry.sessions || [];
  let bestWpm = 0, bestAcc = 0;
  sessions.forEach(function (s) {
    if (s.wpm > bestWpm) bestWpm = s.wpm;
    if (s.accuracy > bestAcc) bestAcc = s.accuracy;
  });
  const rows = (state.stats && state.stats.itemsCompleted) ? state.stats.itemsCompleted : 0;
  return {
    level: state.levelId,
    lesson: state.lessonId,
    words: JSON.stringify(words),
    mastered: mastered,
    total: total,
    rows: rows,
    wpm: bestWpm,
    acc: Math.round(bestAcc)
  };
}

function flushServerSync(useBeacon) {
  if (!LS_STU || LS_STU.sid <= 0) return;
  const payload = buildSyncPayload();
  if (!payload) return;
  const body = JSON.stringify(payload);
  try {
    if (useBeacon && navigator.sendBeacon) {
      navigator.sendBeacon(lsAshx(), new Blob([body], { type: 'application/json' }));
      return;
    }
    fetch(lsAshx() + '?action=save', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: body,
      keepalive: true
    }).catch(function () { });
  } catch (e) { /* 网络问题不阻断练习 */ }
}

// ---------- 今日统计同步（按天一行；服务端覆盖式保存） ----------
let daySyncTimer = null;

function buildDayPayload() {
  const keys = (dayStats && dayStats.keys) ? dayStats.keys : {};
  const names = Object.keys(keys);
  if (!names.length) return null;
  let total = 0;
  names.forEach(function (k) { total += (keys[k].attempts || 0); });
  if (!total) return null;
  const stats = {
    date: dayStats.date,
    keys: keys,
    mistakes: dayStats.mistakes || {},
    correct: dayStats.correct || 0,
    total: dayStats.total || 0,
    lessons: dayStats.lessons || 0
  };
  return JSON.stringify({ stats: JSON.stringify(stats), total: total });
}

function syncDayNow(useBeacon) {
  if (!LS_STU || LS_STU.sid <= 0) return;
  const body = buildDayPayload();
  if (!body) return;
  try {
    if (useBeacon && navigator.sendBeacon) {
      navigator.sendBeacon(lsAshx() + '?action=day', new Blob([body], { type: 'application/json' }));
      return;
    }
    fetch(lsAshx() + '?action=day', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: body,
      keepalive: true
    }).catch(function () { });
  } catch (e) { /* 网络问题不阻断练习 */ }
}

function scheduleDaySync() {
  if (!LS_STU || LS_STU.sid <= 0) return;
  if (daySyncTimer) return;
  daySyncTimer = setTimeout(function () {
    daySyncTimer = null;
    syncDayNow(false);
  }, 10000);
}

function saveDayStats() {
  try { localStorage.setItem(DAY_STATS_KEY, JSON.stringify(dayStats)); } catch (e) { }
  scheduleDaySync();
}

// 按课程结构找「第一个还没全部掌握」的课；服务端只存进度，不需要知道 240 课的划分。
function findNextLesson(progress) {
  if (typeof LEVELS === 'undefined') return null;
  for (let li = 0; li < LEVELS.length; li++) {
    const lv = LEVELS[li];
    for (let i = 0; i < lv.lessons.length; i++) {
      const lesson = lv.lessons[i];
      const entry = progress[lv.id + ':' + lesson.id];
      const words = lesson.words || [];
      const allDone = words.length > 0 && words.every(function (w) {
        return entry && entry.words && entry.words[w] && entry.words[w].mastered;
      });
      if (!allDone) return { level: lv.id, lesson: lesson.id };
    }
  }
  return null;
}

function applyResumeTarget(next) {
  const lvSel = document.getElementById('levelSelect');
  const lsSel = document.getElementById('lessonSelect');
  if (!lvSel || !lsSel || !next) return;
  lvSel.value = String(next.level);
  if (typeof populateLessonSelectForLevel === 'function') {
    populateLessonSelectForLevel(next.level);
  }
  lsSel.value = String(next.lesson);
  const desc = document.getElementById('lessonDesc');
  if (desc && !state.active) {
    desc.textContent = (desc.textContent || '') + '（上次练到这里，点“开始”继续本课）';
  }
}

// 服务端今日统计合并到本地：同一天按「每个键取较大值」，
// 换设备不会把旧机的 231 次冲成 3 次，也不会重复累加翻倍。
function toTs(v) {
  if (typeof v === 'number') return v;
  const t = Date.parse((v || '').replace(' ', 'T'));
  return isNaN(t) ? 0 : t;
}

function mergeDayStat(serverJson) {
  let s = null;
  try { s = JSON.parse(serverJson); } catch (e) { return; }
  if (!s || s.date !== todayStr()) return;

  const local = dayStats || emptyDay(todayStr());
  const names = {};
  Object.keys(s.keys || {}).forEach(function (k) { names[k] = true; });
  Object.keys(local.keys || {}).forEach(function (k) { names[k] = true; });
  const keys = {};
  Object.keys(names).forEach(function (k) {
    const a = (s.keys && s.keys[k]) ? s.keys[k] : { attempts: 0, errors: 0 };
    const b = (local.keys && local.keys[k]) ? local.keys[k] : { attempts: 0, errors: 0 };
    keys[k] = {
      attempts: Math.max(a.attempts || 0, b.attempts || 0),
      errors: Math.max(a.errors || 0, b.errors || 0)
    };
  });

  const types = {};
  Object.keys(s.mistakes || {}).forEach(function (k) { types[k] = true; });
  Object.keys(local.mistakes || {}).forEach(function (k) { types[k] = true; });
  const mistakes = {};
  Object.keys(types).forEach(function (k) {
    const a = (s.mistakes && s.mistakes[k]) ? s.mistakes[k] : 0;
    const b = (local.mistakes && local.mistakes[k]) ? local.mistakes[k] : 0;
    mistakes[k] = Math.max(a, b);
  });

  dayStats = {
    date: todayStr(),
    keys: keys,
    mistakes: mistakes,
    correct: Math.max(s.correct || 0, local.correct || 0),
    total: Math.max(s.total || 0, local.total || 0),
    lessons: Math.max(s.lessons || 0, local.lessons || 0)
  };
  try { localStorage.setItem(DAY_STATS_KEY, JSON.stringify(dayStats)); } catch (e) { }
}

// 服务端流水合并进本地 history（同一天/同课/同分视为同一条）
function mergeHistory(list) {
  if (!list || !list.length) return;
  const s = loadLifetimeStats();
  const seen = {};
  const out = [];
  function keyOf(x) {
    const d = (typeof x.date === 'number') ? new Date(x.date).toISOString().slice(0, 10) : (x.date || '').slice(0, 10);
    return [d, x.levelId, x.lessonId, x.wpm, x.accuracy].join('|');
  }
  function push(x) {
    const k = keyOf(x);
    if (seen[k]) return;
    seen[k] = true;
    out.push(x);
  }
  (s.history || []).forEach(push);
  list.forEach(function (x) {
    push({
      date: toTs(x.date),
      levelId: x.level,
      lessonId: x.lesson,
      wpm: x.wpm,
      accuracy: x.acc,
      rawAccuracy: x.acc,
      wordsCompleted: x.perfect || 0,
      durationMs: (x.seconds || 0) * 1000,
      meta: x.meta || ''
    });
  });
  s.history = out.slice(-200);
  saveLifetimeStats(s);
}

// 服务端累计键位回灌：逐键取较大值（不累加、不覆盖），
// 换电脑/清缓存后「累计」三块才有数据。
// 服务端累计错误类型合并（逐类取较大值）
function mergeMistakeTypes(server) {
  if (!server) return;
  const local = loadMistakeTypes();
  const types = {};
  Object.keys(server).forEach(function (k) { types[k] = true; });
  Object.keys(local).forEach(function (k) { types[k] = true; });
  const merged = {};
  Object.keys(types).forEach(function (k) {
    merged[k] = Math.max(server[k] || 0, local[k] || 0);
  });
  try { localStorage.setItem(MISTAKE_TYPES_KEY, JSON.stringify(merged)); } catch (e) { }
}

function mergeKeyStats(serverJson) {
  let s = null;
  try { s = JSON.parse(serverJson); } catch (e) { return; }
  if (!s) return;
  // __mistakes 是保留键，先摘出来，别混进键位统计
  const serverMistakes = s.__mistakes || null;
  try { delete s.__mistakes; } catch (e) { }
  const local = loadKeyStats();
  const names = {};
  Object.keys(s).forEach(function (k) { names[k] = true; });
  Object.keys(local).forEach(function (k) { names[k] = true; });
  const merged = {};
  Object.keys(names).forEach(function (k) {
    const a = s[k] || { attempts: 0, errors: 0 };
    const b = local[k] || { attempts: 0, errors: 0 };
    const useServer = (a.attempts || 0) > (b.attempts || 0);
    merged[k] = {
      attempts: Math.max(a.attempts || 0, b.attempts || 0),
      errors: Math.max(a.errors || 0, b.errors || 0),
      // w / errEwma 只能整份采用，混用会让近期正确率失真
      w: useServer ? (a.w || 0) : (b.w || 0),
      errEwma: useServer ? (a.errEwma || 0) : (b.errEwma || 0)
    };
  });
  saveKeyStats(merged);
  if (serverMistakes) mergeMistakeTypes(serverMistakes);
}

// 从回灌/本地 history 重建累计摘要（此前只合并条目，totalSessions 还是 0）
function rebuildLifetimeTotals() {
  const s = loadLifetimeStats();
  const h = s.history || [];
  if (!h.length) return;
  s.totalSessions = Math.max(s.totalSessions || 0, h.length);
  let bestW = s.bestWpmEver || 0;
  let bestA = s.bestAccuracyEver || 0;
  h.forEach(function (x) {
    if ((x.wpm || 0) > bestW) bestW = x.wpm;
    if ((x.accuracy || 0) > bestA) bestA = x.accuracy;
  });
  s.bestWpmEver = bestW;
  s.bestAccuracyEver = bestA;
  saveLifetimeStats(s);
}

function bootstrapServerProgress() {
  if (!LS_STU || LS_STU.sid <= 0) return;
  Promise.all([
    fetch(lsAshx() + '?action=load&_=' + Date.now())
      .then(function (r) { return r.json(); })
      .catch(function () { return null; }),
    fetch(lsAshx() + '?action=keystats&_=' + Date.now())
      .then(function (r) { return r.json(); })
      .catch(function () { return null; })
  ]).then(function (arr) {
    const d = arr[0];
    const k = arr[1];

    // 今日统计与趋势：换设备/换浏览器时从服务器回灌
    if (d && d.day && d.day.json) mergeDayStat(d.day.json);
    if (d && d.history && d.history.length) mergeHistory(d.history);
    // 累计键位：这次补上，否则换机后「累计」三块永远空
    if (k && k.json) mergeKeyStats(k.json);
    rebuildLifetimeTotals();

    if (d && d.progress) {
      const local = loadProgress();
      const merged = {};
      Object.keys(d.progress).forEach(function (pk) { merged[pk] = d.progress[pk]; });
      Object.keys(local).forEach(function (pk) { merged[pk] = local[pk]; });
      try { localStorage.setItem(PROGRESS_KEY, JSON.stringify(merged)); } catch (e) { }
      const next = findNextLesson(merged);
      if (next) applyResumeTarget(next);
    }
    renderDashboard();
  }).catch(function () { });
}

window.addEventListener('pagehide', function () {
  if (lsSyncTimer) { clearTimeout(lsSyncTimer); lsSyncTimer = null; }
  if (daySyncTimer) { clearTimeout(daySyncTimer); daySyncTimer = null; }
  flushServerSync(true);
  syncDayNow(true);
});
function loadLifetimeStats() {
  try {
    return Object.assign({
      totalSessions: 0, totalKeystrokes: 0, totalCorrect: 0, totalErrors: 0,
      totalTimeMs: 0, bestWpmEver: 0, bestAccuracyEver: 0, history: []
    }, JSON.parse(localStorage.getItem(LIFETIME_STATS_KEY) || '{}'));
  } catch (e) {
    return { totalSessions: 0, totalKeystrokes: 0, totalCorrect: 0, totalErrors: 0, totalTimeMs: 0, bestWpmEver: 0, bestAccuracyEver: 0, history: [] };
  }
}
function saveLifetimeStats(s) {
  try { localStorage.setItem(LIFETIME_STATS_KEY, JSON.stringify(s)); } catch (e) { /* storage unavailable */ }
}

// ---------- Per-key accuracy engine ----------
// Lifetime layer, separate from the live session score (sessionAccuracy()):
// attempts/errors per physical key, persisted immediately on every
// keystroke (not batched at session end) so it survives a crashed tab or a
// closed browser mid-word.
function loadKeyStats() {
  try { return JSON.parse(localStorage.getItem(KEY_STATS_KEY) || '{}'); } catch (e) { return {}; }
}
function saveKeyStats(s) {
  try { localStorage.setItem(KEY_STATS_KEY, JSON.stringify(s)); } catch (e) { /* storage unavailable */ }
}

// ---------- 今日统计（按自然日；本地优先，10 秒节流上传） ----------
function todayStr() {
  const d = new Date();
  const m = d.getMonth() + 1;
  const day = d.getDate();
  return d.getFullYear() + '-' + (m < 10 ? '0' + m : m) + '-' + (day < 10 ? '0' + day : day);
}
function emptyDay(date) {
  return { date: date, keys: {}, mistakes: {}, correct: 0, total: 0, lessons: 0 };
}
function loadDayStats() {
  let d = null;
  try { d = JSON.parse(localStorage.getItem(DAY_STATS_KEY) || 'null'); } catch (e) { d = null; }
  if (!d || d.date !== todayStr()) return emptyDay(todayStr());
  if (!d.keys) d.keys = {};
  if (!d.mistakes) d.mistakes = {};
  return d;
}
let dayStats = loadDayStats();
function ensureToday() {
  const t = todayStr();
  if (!dayStats || dayStats.date !== t) dayStats = emptyDay(t);
  return dayStats;
}
// Recency weighting: each key also keeps an exponentially-weighted error
// rate so improvement shows up — a key you struggled with a month ago but
// now hit reliably shouldn't sit on the trouble list forever on the
// strength of old mistakes. Bias-corrected (errEwma / w) so a key with only
// a few attempts isn't dragged toward 0 by the EWMA's zero starting value.
const RECENCY_ALPHA = 0.1; // roughly "the last ~10 presses of this key"

function ensureRecency(entry) {
  if (entry.w === undefined) {
    // Seed older entries (recorded before recency tracking existed) from
    // their lifetime counts, as if those attempts had been spread evenly.
    entry.w = 1 - Math.pow(1 - RECENCY_ALPHA, entry.attempts);
    entry.errEwma = entry.attempts > 0 ? entry.w * (entry.errors / entry.attempts) : 0;
  }
  return entry;
}

// Dashboard panels (trouble keys / finger accuracy / mistake types) were only
// rendered on init, lesson completion and reset — so they looked stale until a
// page refresh. Refresh them live, throttled so we don't rebuild the DOM on
// every keystroke.
let dashboardRefreshTimer = null;
function scheduleDashboardRefresh() {
  if (dashboardRefreshTimer) return;
  dashboardRefreshTimer = setTimeout(function () {
    dashboardRefreshTimer = null;
    renderTroubleKeys(dashScope);
    renderFingerAccuracy(dashScope);
    renderMistakeTypes(dashScope);
    renderProgressAnalysis();
  }, 500);
}

function recordKeyResult(char, correct) {
  const key = char.toLowerCase();
  const stats = loadKeyStats();
  const entry = ensureRecency(stats[key] || { attempts: 0, errors: 0 });
  entry.attempts++;
  if (!correct) entry.errors++;
  entry.errEwma = entry.errEwma * (1 - RECENCY_ALPHA) + (correct ? 0 : RECENCY_ALPHA);
  entry.w = entry.w * (1 - RECENCY_ALPHA) + RECENCY_ALPHA;
  stats[key] = entry;
  saveKeyStats(stats);

  // 今日维度：记录原始 attempts/errors，不套 95% 平滑 —— 今日就该看到真实失误
  const day = ensureToday();
  const de = day.keys[key] || { attempts: 0, errors: 0 };
  de.attempts++;
  if (!correct) de.errors++;
  day.keys[key] = de;
  day.total++;
  if (correct) day.correct++;

  // 会话维度（趋势流水用）：与今日分开；切课不重置今日，但流水按「一次练习」记
  state.stats.sessionKeys = state.stats.sessionKeys || {};
  const se = state.stats.sessionKeys[key] || { attempts: 0, errors: 0 };
  se.attempts++;
  if (!correct) se.errors++;
  state.stats.sessionKeys[key] = se;

  saveDayStats();

  scheduleDashboardRefresh();
  scheduleKeyStatsSync();
}

// Recent accuracy: the EWMA converted back into "effective keystrokes"
// (weight / alpha) so the same 95% prior applies on the same scale as the
// lifetime figure.
function recentKeyAccuracy(entry) {
  const e = ensureRecency({ ...entry });
  const effectiveTotal = e.w / RECENCY_ALPHA;
  const effectiveErrors = e.errEwma / RECENCY_ALPHA;
  return shrunkAccuracy(effectiveTotal - effectiveErrors, effectiveTotal);
}

// ---------- Mistake classification ----------
// A wrong key says more than "wrong": which finger/hand you used instead
// is the real touch-typing lesson. Classified from FINGER_MAP.
const MISTAKE_TYPES_KEY = 'typealoud_mistake_types_v1' + STU_TAG;
const MISTAKE_INFO = {
  shift: { label: 'Shift 失误', tip: '键按对了但大小写错了 —— 用另一只手的小指按住 Shift。' },
  reach: { label: '手指对、键按错', tip: '手指对了但伸错了键 —— 多练习从基准键伸出再回位。' },
  finger: { label: '手指用错', tip: '同一只手但用错了手指 —— 注意看手指图示里哪根手指亮起。' },
  hand: { label: '手用错', tip: '用了另一只手 —— 每只手只负责自己那一半键盘。' },
  spacing: { label: '空格失误', tip: '空格按早了或按晚了 —— 打完整个单词再按拇指。' },
  other: { label: '其他', tip: '按到了练习范围之外的键。' }
};

// Shifted symbols live on the same physical key as their base character
// (US layout). Without this, typing "1" for "!" was classified as "right
// finger, wrong key" when it's really a missed Shift.
const SHIFTED_TO_BASE = {
  '!': '1', '@': '2', '#': '3', '$': '4', '%': '5', '^': '6', '&': '7', '*': '8',
  '(': '9', ')': '0', '_': '-', '+': '=', '{': '[', '}': ']', ':': ';', '"': "'",
  '<': ',', '>': '.', '?': '/', '~': '`', '|': '\\'
};
function physicalKeyOf(ch) {
  const lower = ch.toLowerCase();
  return SHIFTED_TO_BASE[lower] || lower;
}

function classifyMistake(expected, pressed) {
  if (physicalKeyOf(pressed) === physicalKeyOf(expected)) return 'shift';
  if (expected === ' ' || pressed === ' ') return 'spacing';
  const ef = FINGER_MAP[physicalKeyOf(expected)];
  const pf = FINGER_MAP[physicalKeyOf(pressed)];
  if (!ef || !pf) return 'other';
  if (ef === pf) return 'reach';
  return ef[0] === pf[0] ? 'finger' : 'hand';
}

function loadMistakeTypes() {
  try { return JSON.parse(localStorage.getItem(MISTAKE_TYPES_KEY) || '{}'); } catch (e) { return {}; }
}
function recordMistakeType(type) {
  const counts = loadMistakeTypes();
  counts[type] = (counts[type] || 0) + 1;
  try { localStorage.setItem(MISTAKE_TYPES_KEY, JSON.stringify(counts)); } catch (e) { /* storage unavailable */ }
  state.stats.mistakeTypes[type] = (state.stats.mistakeTypes[type] || 0) + 1;

  const day = ensureToday();
  day.mistakes[type] = (day.mistakes[type] || 0) + 1;
  state.stats.sessionMistakes = state.stats.sessionMistakes || {};
  state.stats.sessionMistakes[type] = (state.stats.sessionMistakes[type] || 0) + 1;
  saveDayStats();

  scheduleDashboardRefresh();
}

// Lifetime accuracy per finger, aggregated from per-key stats.
function fingerAccuracies() {
  const stats = loadKeyStats();
  const totals = {};
  Object.keys(stats).forEach((char) => {
    const finger = FINGER_MAP[char];
    if (!finger) return;
    totals[finger] = totals[finger] || { attempts: 0, errors: 0 };
    totals[finger].attempts += stats[char].attempts;
    totals[finger].errors += stats[char].errors;
  });
  return Object.keys(FINGER_LABELS).map((finger) => {
    const t = totals[finger] || { attempts: 0, errors: 0 };
    return { finger, label: FINGER_LABELS[finger], attempts: t.attempts, accuracy: t.attempts ? smoothedKeyAccuracy(t) : null };
  });
}

// Per-key/per-finger accuracy is shrunk toward a typical typing accuracy
// (95%) with the weight of two keystrokes: (correct + 2*0.95) / (n + 2).
// A raw ratio is overconfident on small samples — 1 attempt, 1 error reads
// as a stark "0%" — while smoothing toward 50% (plain Laplace) is far too
// pessimistic for typing, where a key hit perfectly 10 times would still
// read ~92%. This is a Beta prior centered on realistic accuracy; it
// washes out after a few dozen presses. Session accuracy is NOT smoothed —
// a session with zero mistakes should read exactly 100%.
const PRIOR_MEAN = 0.95;
const PRIOR_WEIGHT = 2;
function shrunkAccuracy(correct, total) {
  return Math.round(((correct + PRIOR_WEIGHT * PRIOR_MEAN) / (total + PRIOR_WEIGHT)) * 100);
}
function smoothedKeyAccuracy(entry) {
  return shrunkAccuracy(entry.attempts - entry.errors, entry.attempts);
}

// Weakest keys with enough attempts to be meaningful, worst first — ranked
// by RECENT accuracy so keys you've since improved on fall off the list.
// Only keys recently below 95% count as "trouble."
function troubleKeys(minAttempts = 3, n = 6) {
  const stats = loadKeyStats();
  return Object.keys(stats)
    .map((char) => {
      const recent = recentKeyAccuracy(stats[char]);
      const lifetime = smoothedKeyAccuracy(stats[char]);
      const trend = recent - lifetime >= 5 ? 'up' : lifetime - recent >= 5 ? 'down' : 'flat';
      return { char, ...stats[char], accuracy: recent, lifetime, trend };
    })
    // 单个键按满 3 次、且近期正确率低于 95% 才算「易错键」
    .filter((k) => k.attempts >= minAttempts && k.char !== ' ' && k.accuracy < 95)
    .sort((a, b) => a.accuracy - b.accuracy)
    .slice(0, n);
}
function shuffle(arr) {
  const a = arr.slice();
  for (let i = a.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [a[i], a[j]] = [a[j], a[i]];
  }
  return a;
}

// ---------- Speech ----------

function populateVoices() {
  if (!('speechSynthesis' in window)) return;
  const voices = speechSynthesis.getVoices().filter(v => v.lang.startsWith('en'));
  const select = document.getElementById('voiceSelect');
  if (!select) return; // 音频选择控件已从界面移除，但语音功能本身保留
  select.innerHTML = '';
  voices.forEach(v => {
    const opt = document.createElement('option');
    opt.value = v.voiceURI;
    opt.textContent = v.name;
    select.appendChild(opt);
  });
  if (settings.voiceURI && voices.some(v => v.voiceURI === settings.voiceURI)) {
    select.value = settings.voiceURI;
  }
}

function speak(text) {
  if (!('speechSynthesis' in window) || typeof SpeechSynthesisUtterance === 'undefined') return;
  // A speech failure (missing voices, an autoplay-policy throw, etc.) must
  // never block the rest of word setup (highlighting, stats) that follows
  // this call — that would look exactly like "Start does nothing."
  try {
    speechSynthesis.cancel();
    const utter = new SpeechSynthesisUtterance(text);
    utter.rate = settings.rate;
    const voice = speechSynthesis.getVoices().find(v => v.voiceURI === settings.voiceURI);
    if (voice) utter.voice = voice;
    speechSynthesis.speak(utter);
  } catch (e) { /* speech is a bonus channel, not a requirement to keep practicing */ }
}

// A drilled line ("cat cat cat cat") is the same word repeated — see
// repeatedLineFor(). Speaking the whole concatenated string at once
// reads as nonsense ("cat cat cat cat" in one breath); it should
// announce just "cat" each time a new repetition starts instead.
function isDrilledRepeat(text) {
  const parts = text.split(' ');
  return parts.length > 1 && parts.every(p => p === parts[0]);
}

function currentSegmentText() {
  return isDrilledRepeat(state.currentWord) ? baseWordOf(state.currentWord) : state.currentWord;
}

// Auto-fires on a new word/repetition, gated by the autoSpeak setting.
function speakCurrentSegment() {
  if (settings.autoSpeak) speak(currentSegmentText());
}

// ---------- Keyboard + finger-position hands ----------

function buildKeyboard() {
  const kb = document.getElementById('keyboard');
  kb.innerHTML = '';
  KEYBOARD_ROWS.forEach(row => {
    const rowEl = document.createElement('div');
    rowEl.className = 'kb-row';
    row.forEach(ch => rowEl.appendChild(makeKeyEl(ch)));
    kb.appendChild(rowEl);
  });
  const spaceRow = document.createElement('div');
  spaceRow.className = 'kb-row';
  const spaceKey = makeKeyEl(' ');
  spaceKey.classList.add('space');
  spaceKey.textContent = '空格';
  spaceRow.appendChild(spaceKey);
  kb.appendChild(spaceRow);
}

function makeKeyEl(ch) {
  const el = document.createElement('div');
  const finger = FINGER_MAP[ch] || 'thumb';
  el.className = `key f-${finger}`;
  el.dataset.key = ch;
  el.textContent = ch === ' ' ? '' : ch;
  return el;
}

function cssEscape(s) {
  return s.replace(/["\\]/g, '\\$&');
}

function keyElFor(char) {
  return document.querySelector(`.key[data-key="${cssEscape(char.toLowerCase())}"]`);
}

function fingerVisualElsFor(fingerName) {
  return document.querySelectorAll(`.finger-limb[data-finger="${cssEscape(fingerName)}"]`);
}

function clearActiveKeys() {
  document.querySelectorAll('.key.active').forEach(k => k.classList.remove('active'));
}

function clearReadyFingers() {
  document.querySelectorAll('.finger-limb.ready').forEach(f => f.classList.remove('ready'));
}

let currentHighlightChar = null;

// Fixed anchor point for each finger/palm — where it sits when resting,
// in pixels relative to #keyboardWrap. Recomputed only on init and resize
// (real key positions don't otherwise change), not on every keystroke.
let fingerBase = {};

function computeHandLayout() {
  const wrap = document.getElementById('keyboardWrap');
  if (!wrap) return;
  const wrapRect = wrap.getBoundingClientRect();
  if (wrapRect.width === 0) return; // not laid out yet (e.g. hidden tab)

  const spaceKey = keyElFor(' ');
  if (!spaceKey) return;
  const spaceRect = spaceKey.getBoundingClientRect();
  const spaceX = spaceRect.left + spaceRect.width / 2 - wrapRect.left;
  const spaceY = spaceRect.top + spaceRect.height / 2 - wrapRect.top;
  const baseY = spaceY + 34; // knuckle line, just below the space row

  fingerBase = {};
  ['l-pinky', 'l-ring', 'l-middle', 'l-index', 'r-index', 'r-middle', 'r-ring', 'r-pinky'].forEach(finger => {
    const keyEl = keyElFor(FINGER_HOME_KEY[finger]);
    if (!keyEl) return;
    const r = keyEl.getBoundingClientRect();
    fingerBase[finger] = { x: r.left + r.width / 2 - wrapRect.left, y: baseY };
  });
  fingerBase['thumb-left'] = { x: spaceX - 34, y: baseY };
  fingerBase['thumb-right'] = { x: spaceX + 34, y: baseY };

  const avg = (arr) => arr.reduce((a, b) => a + b, 0) / arr.length;
  const leftX = avg(['l-pinky', 'l-ring', 'l-middle', 'l-index'].map((f) => fingerBase[f].x));
  const rightX = avg(['r-index', 'r-middle', 'r-ring', 'r-pinky'].map((f) => fingerBase[f].x));
  const palmLeft = document.getElementById('palmLeft');
  const palmRight = document.getElementById('palmRight');
  if (palmLeft) palmLeft.style.transform = `translate(${leftX}px, ${baseY + 10}px)`;
  if (palmRight) palmRight.style.transform = `translate(${rightX}px, ${baseY + 10}px)`;
}

// Stretches every finger-limb from its fixed base to whichever key it
// should be at right now — its own home key by default, or activeChar for
// the one finger reaching for it. This is what makes the hand look like a
// real hand (a limb connecting palm to key) instead of a floating block.
function positionFingers(activeFinger, activeChar) {
  const wrap = document.getElementById('keyboardWrap');
  if (!wrap) return;
  const wrapRect = wrap.getBoundingClientRect();
  if (wrapRect.width === 0) return;

  document.querySelectorAll('.finger-limb').forEach((limbEl) => {
    const finger = limbEl.dataset.finger;
    const baseKey = finger === 'thumb' ? `thumb-${limbEl.dataset.side}` : finger;
    const base = fingerBase[baseKey];
    if (!base) return;
    const targetChar = (finger === activeFinger) ? activeChar : FINGER_HOME_KEY[finger];
    const keyEl = keyElFor(targetChar);
    if (!keyEl) return;
    const r = keyEl.getBoundingClientRect();
    const tx = r.left + r.width / 2 - wrapRect.left;
    const ty = r.top + r.height / 2 - wrapRect.top;
    const dx = tx - base.x;
    const dy = ty - base.y;
    const length = Math.max(18, Math.sqrt(dx * dx + dy * dy));
    const angle = (Math.atan2(dy, dx) * 180) / Math.PI;
    limbEl.style.width = `${length}px`;
    limbEl.style.transform = `translate(${base.x}px, ${base.y}px) rotate(${angle}deg)`;
  });
}

function relayoutHands() {
  computeHandLayout();
  const finger = currentHighlightChar ? (FINGER_MAP[currentHighlightChar.toLowerCase()] || 'thumb') : null;
  positionFingers(finger, currentHighlightChar);
}

// Steady "press this next" glow on both the key and the finger that should
// stretch out to press it; every other finger stays resting on home row.
function highlightKey(char) {
  clearActiveKeys();
  clearReadyFingers();
  currentHighlightChar = char === undefined ? null : char;
  vkHighlight(char);
  if (char === undefined) { positionFingers(null, null); return; }
  const keyEl = keyElFor(char);
  if (keyEl) keyEl.classList.add('active');
  const finger = FINGER_MAP[char.toLowerCase()] || 'thumb';
  positionFingers(finger, char);
  fingerVisualElsFor(finger).forEach(f => f.classList.add('ready'));
  if (char !== char.toLowerCase() && char !== ' ') {
    // Uppercase letter: nudge the opposite pinky toward Shift too.
    const shiftSide = finger.startsWith('l-') ? 'r-pinky' : 'l-pinky';
    fingerVisualElsFor(shiftSide).forEach(f => f.classList.add('ready-shift'));
    clearTimeout(fingerTapTimer);
    fingerTapTimer = setTimeout(() => {
      document.querySelectorAll('.finger.ready-shift').forEach(f => f.classList.remove('ready-shift'));
    }, 400);
  }
}

// Brief "tap" animation on the finger that just pressed a correct key.
function tapFinger(char) {
  const finger = FINGER_MAP[char.toLowerCase()] || 'thumb';
  fingerVisualElsFor(finger).forEach(f => {
    f.classList.add('tap');
    setTimeout(() => f.classList.remove('tap'), 160);
  });
}

function flashErrorKey(char) {
  const keyEl = keyElFor(char);
  if (keyEl) {
    // Each key clears its OWN error flash independently. A single shared
    // timer here used to be the bug: clearTimeout(errorFlashTimer) would
    // cancel the previous wrong key's pending removal without ever
    // replacing it, so if you mashed two different wrong keys in a row,
    // the first one's red highlight never got cleared — permanently stuck.
    keyEl.classList.add('error');
    setTimeout(() => keyEl.classList.remove('error'), 300);
  }
  const finger = FINGER_MAP[char.toLowerCase()] || 'thumb';
  fingerVisualElsFor(finger).forEach(f => {
    f.classList.add('tap-error');
    setTimeout(() => f.classList.remove('tap-error'), 300);
  });
}

function renderLegend() {
  const legend = document.getElementById('fingerLegend');
  legend.innerHTML = '';
  Object.keys(FINGER_LABELS).forEach(key => {
    const span = document.createElement('span');
    const swatch = document.createElement('span');
    swatch.className = 'legend-swatch';
    swatch.style.background = `var(--f-${key})`;
    span.appendChild(swatch);
    span.appendChild(document.createTextNode(FINGER_LABELS[key]));
    legend.appendChild(span);
  });
}

// ---------- vkeyboardhand (SVG finger keyboard) integration ----------
// An alternative, more visual keyboard: a real SVG keyboard plus an SVG
// hand diagram whose matching finger extends for the pressed key. Driven
// by the same lesson logic; the classic CSS keyboard is kept and can be
// switched back to at any time. Both are MIT-licensed.
let vkInstance = null;
let vkReady = false;
let vkMode = 'vk'; // 'vk' | 'classic'
const VK_MODE_KEY = 'typealoud_keyboard_mode_v1';

// TypeAloud works in characters; vkeyboardhand works in physical key names.
// Map a character to the key name understood by the SVG component.
function charToVkKey(char) {
  if (char === undefined || char === null || char === '') return null;
  if (char === ' ') return 'space';
  const map = {
    ';': 'semicolon', "'": 'quote', ',': 'comma', '.': 'dot', '/': 'slash',
    '-': 'minus', '=': 'equal', '[': 'left-center-bracket', ']': 'right-center-bracket',
    '\\': 'backslash', '`': 'tilda'
  };
  const lower = char.toLowerCase();
  return map[lower] || lower;
}

function initVirtualKeyboard() {
  if (typeof window.VKeyboardHand === 'undefined') return;
  // 在 LearnSite 里页面 URL 是 /student/typeraloud.aspx，
  // SVG 的相对路径必须带上 typeraloud/ 前缀，否则会去 /student/vendor/ 找（404）。
  const vkBase = (typeof window !== 'undefined' && window.LS_ASHX) ? 'typeraloud/' : '';
  try {
    vkInstance = window.VKeyboardHand.create('#vkContainer', {
      keyboard: vkBase + 'vendor/vkeyboardhand/keyboard.svg',
      hand: vkBase + 'vendor/vkeyboardhand/hand.svg',
      theme: 'colorful',
      listenKeyboard: false,  // the lesson engine drives it, not raw key events
      enableClick: true,      // 允许点击键位演示（只做亮键与手指提示，不影响打字判定）
      showBanner: false,
      // 去掉「基准键双手 + 按键手势」重影：待机双手在基准键，
      // 引导高亮下一键时该侧换成按键手势、对侧仍留在基准键。
      // 引导逻辑（vkHighlight / listenKeyboard:false）一行不动
      showHandBoth: false,
      onReady: () => {
        vkReady = true;
        layoutVirtualKeyboard();
        // SVG may finish loading after a lesson has already started.
        if (currentHighlightChar) vkHighlight(currentHighlightChar);
      }
    });
    window.addEventListener('resize', layoutVirtualKeyboard);
  } catch (e) {
    // If SVG loading fails for any reason, fall back to the classic keyboard.
    vkInstance = null;
    vkReady = false;
    setKeyboardMode('classic');
  }
}

// The component lays out the keyboard and the overlaid hands at a fixed
// 685px design width. Scale the whole root so the fingers stay on their keys,
// biased slightly larger than 1:1 on wide screens. A small top offset gives
// the hand layer room without leaving a big empty gap above the keyboard.
function layoutVirtualKeyboard() {
  const c = document.getElementById('vkContainer');
  if (!c) return;
  const root = c.querySelector('.vk-hand');
  if (!root) return;
  const scale = Math.min(1.2, Math.max(0.72, c.clientWidth / 600));
  root.style.transform = `scale(${scale})`;
  // Hands are clipped just below the palm (see style.css .vk-hand-layer),
  // so the container only needs the keyboard plus a little palm overflow.
  c.style.height = `${Math.ceil(8 + 305 * scale)}px`;
}

// Keep the next key lit until the lesson advances — a timed release made
// the "next key" hint vanish and look like it only reacted after a keypress.
function vkHighlight(char) {
  if (!vkInstance || !vkReady || vkMode !== 'vk') return;
  try {
    vkInstance.reset();
    const key = charToVkKey(char);
    if (key) vkInstance.press(key);
  } catch (e) { /* keep classic keyboard as fallback */ }
}

function vkClear() {
  if (!vkInstance || !vkReady) return;
  try { vkInstance.reset(); } catch (e) { /* ignore */ }
}

function setKeyboardMode(mode) {
  vkMode = mode === 'classic' ? 'classic' : 'vk';
  const showVk = vkMode === 'vk';
  const vkWrap = document.getElementById('vkWrap');
  const classicWrap = document.getElementById('keyboardWrap');
  const btnVk = document.getElementById('keyboardModeVk');
  const btnClassic = document.getElementById('keyboardModeClassic');
  if (vkWrap) vkWrap.hidden = !showVk;
  if (classicWrap) classicWrap.hidden = showVk;
  if (btnVk) btnVk.classList.toggle('active', showVk);
  if (btnClassic) btnClassic.classList.toggle('active', !showVk);
  try { localStorage.setItem(VK_MODE_KEY, vkMode); } catch (e) { /* ignore */ }
  if (showVk) {
    layoutVirtualKeyboard();
    vkHighlight(currentHighlightChar);
  } else {
    vkClear();
    relayoutHands();
  }
}

function loadKeyboardMode() {
  let saved = 'vk';
  try { saved = localStorage.getItem(VK_MODE_KEY) || 'vk'; } catch (e) { /* ignore */ }
  setKeyboardMode(saved === 'classic' ? 'classic' : 'vk');
}

function wireKeyboardModeButtons() {
  const btnVk = document.getElementById('keyboardModeVk');
  const btnClassic = document.getElementById('keyboardModeClassic');
  if (btnVk) btnVk.addEventListener('click', () => setKeyboardMode('vk'));
  if (btnClassic) btnClassic.addEventListener('click', () => setKeyboardMode('classic'));
}

// ---------- Level / lesson selection ----------

function populateLevelSelect() {
  const select = document.getElementById('levelSelect');
  select.innerHTML = '';
  LEVELS.forEach(l => {
    const opt = document.createElement('option');
    opt.value = l.id;
    opt.textContent = `第 ${l.id} 级：${l.title}`;
    select.appendChild(opt);
  });
}

function populateLessonSelectForLevel(levelId) {
  const level = LEVELS.find(l => l.id === levelId);
  const select = document.getElementById('lessonSelect');
  select.innerHTML = '';
  level.lessons.forEach((lesson, i) => {
    const opt = document.createElement('option');
    opt.value = lesson.id;
    opt.textContent = `第 ${i + 1} 课`;
    select.appendChild(opt);
  });
}

function currentLevel() {
  return LEVELS.find(l => l.id === state.levelId);
}

// Preview the selected level/lesson in the info card as soon as either
// dropdown changes — users should see what they picked without pressing Start.
function previewSelectedLesson() {
  const levelId = Number(document.getElementById('levelSelect').value) || LEVELS[0].id;
  const level = LEVELS.find(l => l.id === levelId);
  if (!level) return;
  const lessonId = Number(document.getElementById('lessonSelect').value) || 1;
  document.getElementById('lessonTitle').textContent =
    `第 ${level.id} 级 · 第 ${lessonId} 课：${level.title}`;
  document.getElementById('lessonDesc').textContent = level.description;
  const fill = document.getElementById('progressFill');
  if (fill) fill.style.width = '0%';
  const display = document.getElementById('wordDisplay');
  if (display) display.textContent = '选择好级别和课程后，点击“开始”。';
  // 切了不同的课 → 按钮改成「▶ 开始」，提示点下去是开新课而不是暂停/继续
  syncStartBtnForSelection(levelId, lessonId);
}

// 按钮文字跟随「所选课」：选的是别的课显示 ▶ 开始；选回当前课按状态显示 暂停/继续
function syncStartBtnForSelection(levelId, lessonId) {
  const btn = document.getElementById('startBtn');
  if (!btn) return;
  const sameLesson = state.levelId !== null && state.levelId === levelId && state.lessonId === lessonId;
  if (!sameLesson) {
    btn.textContent = '▶ 开始';
    return;
  }
  btn.textContent = state.active ? '⏸ 暂停' : (state.paused ? '▶ 继续' : '▶ 开始');
}

// ---------- Lesson flow ----------

function startLesson(levelId, lessonId) {
  state.levelId = levelId;
  state.lessonId = lessonId;
  state.customLesson = null;
  const level = currentLevel();
  const lesson = level.lessons.find(l => l.id === lessonId);
  beginSession(lesson.words, `第 ${level.id} 级 · 第 ${lessonId} 课：${level.title}`, level.description);
}

function startCustomLesson(lessonMeta) {
  state.levelId = null;
  state.lessonId = null;
  state.customLesson = lessonMeta;
  beginSession(lessonMeta.words, `AI 课程：${lessonMeta.title}`, '本机生成 —— 不属于核心课程。');
}

// TTRS-style drilling: a single word gets typed 3-4 times in a row on one
// line ("cat cat cat") before moving on, to actually build the muscle
// memory rather than seeing each word once and moving on. Multi-word
// phrases/sentences are left as-is — repeating a whole sentence 3-4 times
// would make the line unreasonably long.
function repeatedLineFor(word) {
  if (word.includes(' ')) return word;
  const reps = 3 + Math.floor(Math.random() * 2); // 3 or 4
  return Array(reps).fill(word).join(' ');
}

// Recovers the original curriculum word from a drilled line ("cat cat cat"
// -> "cat") so mastery/progress tracking stays keyed by the same words
// LEVELS actually lists — the dashboard's mastery check compares against
// lesson.words directly. A genuine multi-word phrase/sentence (parts
// aren't all identical) is returned unchanged, matching prior behavior.
function baseWordOf(line) {
  const parts = line.split(' ');
  return parts.length > 1 && parts.every(p => p === parts[0]) ? parts[0] : line;
}

function beginSession(words, titleText, descText) {
  // 按词表顺序出词（教材单词课需配合教学顺序）；打错重排机制不变。
  // 原版这里是 shuffle(words) —— 背键位场景防「背位置」，教材课不需要。
  // 严格按本课词表顺序出词；打错的词排到队尾补练，不插回前面
  // （原版 splice(3,0,word) 会让前几个词反复循环，列表高亮跳回第 1 行）。
  state.queue = words.map(repeatedLineFor);
  state.wordMisses = {};
  const seenWord = {};
  let uniqueTotal = 0;
  for (let wi = 0; wi < words.length; wi++) {
    const wk = String(words[wi]);
    if (!seenWord[wk]) { seenWord[wk] = 1; uniqueTotal++; }
  }
  state.stats = { correct: 0, total: 0, missed: 0, startTime: Date.now(), wordsCompleted: 0, cleanWords: 0, itemsCompleted: 0, totalWords: words.length, uniqueTotal: uniqueTotal, lessonDone: 0, doneWords: {}, mistakeTypes: {}, sessionKeys: {}, sessionMistakes: {} };
  state.active = true;
  document.getElementById('lessonTitle').textContent = titleText;
  document.getElementById('lessonDesc').textContent = descText;
  state.paused = false;
  document.getElementById('startBtn').textContent = '⏸ 暂停';
  // Bringing the practice card into view (instead of focusing the hidden
  // capture input at the page bottom, which made the browser jump to the
  // very end of the page). preventScroll keeps the keyboard in frame.
  const practiceArea = document.querySelector('.practice-area');
  if (practiceArea) practiceArea.scrollIntoView({ behavior: 'smooth', block: 'center' });
  document.getElementById('typeCapture').focus({ preventScroll: true });
  fetchWordMap(words);
  renderLessonWords(words, null);
  nextWord();
}

// ---------- 单词学习展示（词库字典） ----------
// 词库查不到的词自动降级：不显示音标，翻译位显示灰字提示，打字不受任何影响。
let lessonWordMap = {};
let lessonWordList = [];

function fetchWordMap(words) {
  lessonWordMap = {};
  lessonWordList = (words || []).map((w) => String(w));
  if (!window.LS_ASHX || !lessonWordList.length) { renderLessonWords(lessonWordList, null); return; }
  fetch(window.LS_ASHX + '?action=wordmap', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ keys: lessonWordList })
  }).then((r) => r.json()).then((d) => {
    if (d && d.ok && d.map) lessonWordMap = d.map;
    // state.currentWord 是重复练习行（add add add），词表键是词条；
    // 传原串会让异步重建列表时所有行都无法标 cur。
    renderLessonWords(lessonWordList, baseWordOf(state.currentWord || ''));
    renderWordMeta();
  }).catch(() => { /* 查词库失败只影响展示 */ });
}

// 翻译行里把开头的词性（v./adj./n. …）染蓝
function transHtml(tr) {
  if (!tr) return '<span class="cn-miss">词库暂无释义 —— 不影响打字</span>';
  const text = String(tr);
  const m = text.match(/^\s*((?:v|n|adj|adv|prep|pron|conj|interj|int|art|num|pl)\.?)\s+(.*)$/i);
  if (m) return '<span class="cn-pos">' + m[1] + '</span>' + m[2];
  return text;
}

function renderWordMeta() {
  const ph = document.getElementById('phRow');
  const cn = document.getElementById('cnRow');
  if (!ph || !cn) return;
  // state.currentWord 是练习行（单词重复 3~4 次或句子），
  // 词库键是词条目 —— 用原版 baseWordOf 还原（句子原样返回）。
  const raw = state.currentWord || '';
  const w = (typeof baseWordOf === 'function') ? baseWordOf(raw) : raw;
  const meta = lessonWordMap[w] || lessonWordMap[raw];
  const isSentence = /\s/.test(w);
  // 音标：句子整行隐藏；单词有音标才显示
  if (!isSentence && meta && meta.ph) {
    ph.textContent = meta.ph;
    ph.hidden = false;
  } else {
    ph.hidden = true;
  }
  // 翻译：句子也显示（整句翻译）；无数据显示灰字提示
  if (meta && meta.tr) {
    cn.innerHTML = transHtml(meta.tr);
    cn.hidden = false;
  } else {
    cn.innerHTML = '<span class="cn-miss">词库暂无释义 —— 不影响打字</span>';
    cn.hidden = false;
  }
  // 右栏当前词高亮 + 滚动定位
  const list = document.querySelectorAll('#lessonWordList .witem');
  for (let i = 0; i < list.length; i++) {
    const isCur = lessonWordList[i] === w;
    list[i].className = 'witem' + (isCur ? ' cur' : '');
    if (isCur && list[i].scrollIntoView) {
      try { list[i].scrollIntoView({ block: 'nearest', behavior: 'smooth' }); } catch (e) { /* ignore */ }
    }
  }
}

function renderLessonWords(words, currentWord) {
  const box = document.getElementById('lessonWordList');
  if (!box) return;
  lessonWordList = (words || []).map((w) => String(w));
  document.getElementById('lessonWordCnt').textContent = lessonWordList.length + ' 行';
  const first = currentWord || (lessonWordList[0] || '');
  let html = '';
  for (let i = 0; i < lessonWordList.length; i++) {
    const w = lessonWordList[i];
    const meta = lessonWordMap[w] || {};
    const isSent = /\s/.test(w);
    const short = w.length > 18 ? w.slice(0, 18) + '…' : w;
    html += '<div class="witem' + (w === first ? ' cur' : '') + '" title="' + w.replace(/"/g, '&quot;') + '">'
      + '<span class="no">' + (i + 1) + '</span>'
      + '<span class="w">' + short + '</span>'
      + (meta.ph && !isSent ? '<span class="ph">' + meta.ph + '</span>' : '')
      + '<span class="cn">' + (meta.tr ? String(meta.tr).slice(0, 12) : '—') + '</span>'
      + '</div>';
  }
  box.innerHTML = html;
}

function pauseLesson() {
  state.active = false;
  state.paused = true;
  document.getElementById('startBtn').textContent = '▶ 继续';
  document.getElementById('wordDisplay').textContent = '已暂停。点击“继续”接着练。';
  highlightKey(undefined);
}

function resumeLesson() {
  state.paused = false;
  state.active = true;
  document.getElementById('startBtn').textContent = '⏸ 暂停';
  renderWord();
  renderWordMeta();
  highlightKey(state.currentWord ? state.currentWord[state.expectedIndex] : undefined);
  document.getElementById('typeCapture').focus({ preventScroll: true });
}

// One button, three states: start (idle) → pause (running) → resume (paused).
// Previously "暂停" swapped back to a "开始" button whose handler called
// startLesson(), which reshuffles the queue and resets stats — i.e. pausing
// silently threw away the current session.
function toggleStartPause() {
  // 学生改了下拉（与正在练的课不同）→ 点按钮就是「开始新课」，
  // 不再走暂停/继续 —— 否则切了课点按钮却还在练旧课，意图对不上。
  const pickedLevel = Number(document.getElementById('levelSelect').value) || LEVELS[0].id;
  const pickedLesson = Number(document.getElementById('lessonSelect').value) || 1;
  const switched = state.levelId !== null
    && (state.levelId !== pickedLevel || state.lessonId !== pickedLesson);
  if (switched) {
    startLesson(pickedLevel, pickedLesson);
    return;
  }
  if (state.active) { pauseLesson(); return; }
  if (state.paused) { resumeLesson(); return; }
  startLesson(pickedLevel, pickedLesson);
}

function nextWord() {
  if (state.queue.length === 0) {
    finishSession();
    return;
  }
  state.currentWord = state.queue.shift();
  state.expectedIndex = 0;
  state.currentWordHadError = false;
  state.currentCharErrored = false;
  // Whether the word currently being typed (the space-delimited segment,
  // not the whole line) has had a mistake yet — see gradeCurrentWord().
  state.segmentHadError = false;
  state.awaitingAdvance = false;
  document.getElementById('advanceHint').hidden = true;
  renderWord();
  renderWordMeta();
  speakCurrentSegment();
  highlightKey(state.currentWord[0]);
  updateStatsUI();
}

function renderWord() {
  const el = document.getElementById('wordDisplay');
  const listenHint = document.getElementById('listenHint');
  const isListen = state.mode === 'listen';
  listenHint.hidden = !isListen;
  // Consecutive non-space characters are grouped into one inline-block
  // "word-group" so a long word wraps to the next line as a whole unit
  // instead of the browser splitting it mid-word between two independent
  // letter spans -- no more orphaned single letters stranded on a line.
  // Spaces stay outside any group as normal breakable text, so wrapping
  // only ever happens at real word boundaries.
  let html = '';
  let buffer = '';
  const flushBuffer = () => { if (buffer) { html += `<span class="word-group">${buffer}</span>`; buffer = ''; } };

  state.currentWord.split('').forEach((c, i) => {
    const classes = ['ch'];
    if (i < state.expectedIndex) classes.push('done');
    if (i === state.expectedIndex) classes.push('current');
    if (c === ' ') {
      flushBuffer();
      html += `<span class="${classes.join(' ')} space-ch"> </span>`;
    } else {
      const shown = (isListen && i >= state.expectedIndex) ? '•' : c;
      buffer += `<span class="${classes.join(' ')}">${shown}</span>`;
    }
  });
  flushBuffer();
  el.innerHTML = html;
}

function shakeCurrentChar() {
  const current = document.querySelector('#wordDisplay .ch.current');
  if (!current) return;
  current.classList.add('shake');
  setTimeout(() => current.classList.remove('shake'), 250);
}

function completeWord() {
  const word = state.currentWord;
  const clean = !state.currentWordHadError;

  gradeCurrentWord(); // the last word on the line (earlier ones were graded at each space)
  state.stats.itemsCompleted++;
  // 进度条只认「本课词表里已完成的词条」，补练同一个词不再重复计数。
  state.stats.doneWords = state.stats.doneWords || {};
  const doneKey = baseWordOf(word);
  if (!state.stats.doneWords[doneKey]) {
    state.stats.doneWords[doneKey] = true;
    state.stats.lessonDone = (state.stats.lessonDone || 0) + 1;
  }

  // Mastery/retry still require the WHOLE line clean (every word perfect)
  // — a stricter bar than the accuracy scores, and deliberately so; it's
  // what "mastered" should mean.
  let retiredAfterMisses = false;
  if (!clean) {
    state.wordMisses[word] = (state.wordMisses[word] || 0) + 1;
    // Cap it at 3 misses — endless re-queuing of the same stuck word/sentence
    // is discouraging, not helpful. After the 3rd miss it moves on instead;
    // it's still recorded as unmastered so it can come back next session.
    if (state.wordMisses[word] < 3) {
      // 队尾补练：保证「本课单词」列表从第 1 行顺序走到最后一行，
      // 不会打到第 5、6 个词又跳回第 1 个词。
      state.queue.push(word);
    } else {
      retiredAfterMisses = true;
    }
  }
  if (!state.customLesson) recordWordResult(baseWordOf(word), clean);
  // Wait for the learner to press Enter instead of auto-advancing — gives
  // them a moment to see the result rather than getting swept into the
  // next word/sentence. Space isn't used for this since many items
  // (multi-word phrases, full sentences) contain real space characters.
  state.awaitingAdvance = true;
  const hint = document.getElementById('advanceHint');
  hint.textContent = retiredAfterMisses
    ? "继续 —— 这个下次练习还会出现。按回车 ↵ 或空格键继续。"
    : '按回车 ↵ 或空格键继续。';
  hint.hidden = false;
  updateStatsUI(); // 打完当前词条进度条立刻推进，不用等按回车进下一行
}

// ---------- Session accuracy engine ----------
// Primary score: first-try letter accuracy. Every letter position counts
// exactly once — either typed right the first time, or missed. Mashing
// wrong keys on one letter is still a single miss (never five), and it
// updates on every keystroke: it dips the moment you slip and climbs back
// as you keep typing correctly.
//
// The old primary score was word-level (clean words / words), which made
// one slip cost an entire word — 4 slips across a short drill could read
// ~45% even with nearly every letter right. Word-level grading still
// exists as "Perfect words", every word graded as you finish it.
//
// A letter that's currently being retried after a miss counts as attempted
// right away, so the score reflects a mistake the instant it happens
// instead of waiting for the letter to be completed.
function lettersAttempted() {
  return state.stats.correct + (state.currentCharErrored ? 1 : 0);
}
function sessionAccuracy() {
  const attempted = lettersAttempted();
  if (attempted === 0) return 100;
  return Math.round(((attempted - state.stats.missed) / attempted) * 100);
}

// How sure the accuracy number is. 95% Wilson score interval — the
// standard interval for a success rate, well-behaved at small sample sizes
// and near 100% (where the simpler "normal approximation" gives nonsense
// like 98–102%). After 12 letters the true rate could plausibly be quite
// different from what's shown; after 400 it's pinned down to a few points.
function accuracyRange(successes, n) {
  if (n === 0) return null;
  const z = 1.96;
  const p = successes / n;
  const denom = 1 + (z * z) / n;
  const center = (p + (z * z) / (2 * n)) / denom;
  const margin = (z * Math.sqrt((p * (1 - p)) / n + (z * z) / (4 * n * n))) / denom;
  return [Math.max(0, Math.round((center - margin) * 100)), Math.min(100, Math.round((center + margin) * 100))];
}
function accuracyExplanation() {
  const n = lettersAttempted();
  if (n === 0) return 'First-try letter accuracy — starts once you type.';
  const [lo, hi] = accuracyRange(n - state.stats.missed, n);
  return `First-try letter accuracy over ${n} letter${n === 1 ? '' : 's'} (${state.stats.missed} missed). ` +
    `With this many letters, your true accuracy is likely between ${lo}% and ${hi}%.`;
}
// Perfect words: every space-delimited word graded on its own the moment
// it's finished — in drill lines and full sentences alike.
function perfectWordRate() {
  return state.stats.wordsCompleted > 0
    ? Math.round((state.stats.cleanWords / state.stats.wordsCompleted) * 100)
    : 100;
}
function gradeCurrentWord() {
  state.stats.wordsCompleted++;
  if (!state.segmentHadError) state.stats.cleanWords++;
  state.segmentHadError = false;
}
function rawKeystrokeAccuracy() {
  return state.stats.total > 0 ? Math.round((state.stats.correct / state.stats.total) * 100) : 100;
}
function topSessionMistake() {
  const entries = Object.entries(state.stats.mistakeTypes);
  if (entries.length === 0) return null;
  entries.sort((a, b) => b[1] - a[1]);
  return { type: entries[0][0], count: entries[0][1] };
}

// Industry-standard WPM: one "word" = 5 characters, not a literal word —
// counting literal words (the old formula) made a home-row lesson full of
// 2-3 letter words look unrealistically fast, and a full-sentence lesson
// look unrealistically slow, at the exact same real typing speed, since
// every item counted as "1 word" regardless of length. Timed from the
// first keystroke of the session rather than the Start click, so
// thinking/reading time before you begin doesn't drag your speed down —
// this is how real typing-speed tests measure too. Clamped to a sane
// human ceiling so a near-zero elapsed time right after the first
// keystroke can't produce an absurd spike.
function currentWpm() {
  if (!state.stats.firstKeystrokeTime || state.stats.correct === 0) return 0;
  const elapsedMinutes = (Date.now() - state.stats.firstKeystrokeTime) / 60000;
  if (elapsedMinutes < 1 / 60) return 0; // under ~1 second elapsed — not measurable yet
  return Math.min(200, Math.round((state.stats.correct / 5) / elapsedMinutes));
}

function finishSession() {
  const wpm = currentWpm();
  const accuracy = sessionAccuracy();

  // Recorded unconditionally, regardless of whether live stats are shown.
  const sessionMeta = buildSessionMeta();
  recordLifetimeSession({ wpm, accuracy, rawAccuracy: rawKeystrokeAccuracy(), durationMs: Date.now() - state.stats.startTime, wordsCompleted: state.stats.wordsCompleted, meta: sessionMeta });
  postSessionRecord(wpm, accuracy, sessionMeta);
  if (!state.customLesson) saveSessionResult(state.levelId, state.lessonId, wpm, accuracy);

  const top = topSessionMistake();
  const lettersN = lettersAttempted();
  const details = [`${lettersN - state.stats.missed}/${lettersN} 个字母一次打对`, `${state.stats.cleanWords}/${state.stats.wordsCompleted} 个单词全对`];
  if (top) details.push(`最常见失误：${MISTAKE_INFO[top.type].label}（${top.count} 次）`);
  document.getElementById('wordDisplay').innerHTML =
    `<span class="session-message">本课完成！${wpm} 词/分钟，正确率 ${accuracy}% 🎉</span>` +
    `<div class="session-detail">${details.join(' · ')}</div>` +
    (top ? `<div class="session-detail session-tip">提示：${MISTAKE_INFO[top.type].tip}</div>` : '');
  document.getElementById('listenHint').hidden = true;
  highlightKey(undefined);
  state.active = false;
  state.paused = false;
  document.getElementById('startBtn').textContent = '▶ 开始';
  renderDashboard();
}

function updateStatsUI() {
  const accuracy = sessionAccuracy();
  const wpm = currentWpm();
  // Stats are always computed here; only the DOM section's visibility is toggled by settings.showLiveStats.
  document.getElementById('accuracyStat').textContent = `${accuracy}%`;
  document.getElementById('accuracyStat').parentElement.title = accuracyExplanation();
  document.getElementById('wpmStat').textContent = `${wpm}`;
  document.getElementById('queueStat').textContent = `${state.queue.length + 1}`;
  document.getElementById('perfectWordsStat').textContent = `${state.stats.cleanWords}/${state.stats.wordsCompleted}`;
  // 进度 = 本课词表已完成的「不同词条」数 / 词表词条数。
  // 不能用 itemsCompleted（完成行数）：一个词连打 3~4 遍、打错还要补练，
  // 行数远大于词数，打到第 5、6 个词进度条就已经 100%。
  const total = state.stats.uniqueTotal || state.stats.totalWords || 0;
  if (total) {
    const done = state.stats.lessonDone || 0;
    const pct = Math.min(100, Math.round((done / total) * 100));
    document.getElementById('progressFill').style.width = `${pct}%`;
  }
}

// ---------- Progress / mastery / lifetime-stats persistence ----------

function recordWordResult(word, clean) {
  const progress = loadProgress();
  const key = `${state.levelId}:${state.lessonId}`;
  progress[key] = progress[key] || { words: {}, sessions: [] };
  const w = progress[key].words[word] || { cleanStreak: 0, mastered: false, attempts: 0 };
  w.attempts++;
  if (clean) {
    w.cleanStreak++;
    if (w.cleanStreak >= 2) w.mastered = true;
  } else {
    w.cleanStreak = 0;
  }
  progress[key].words[word] = w;
  saveProgress(progress);
}

function saveSessionResult(levelId, lessonId, wpm, accuracy) {
  const progress = loadProgress();
  const key = `${levelId}:${lessonId}`;
  progress[key] = progress[key] || { words: {}, sessions: [] };
  progress[key].sessions.push({ wpm, accuracy, date: Date.now() });
  saveProgress(progress);
}

function recordLifetimeSession({ wpm, accuracy, rawAccuracy, durationMs, wordsCompleted, meta }) {
  const s = loadLifetimeStats();
  s.totalSessions++;
  s.totalKeystrokes += state.stats.total;
  s.totalCorrect += state.stats.correct;
  s.totalErrors += (state.stats.total - state.stats.correct);
  s.totalTimeMs += durationMs;
  s.bestWpmEver = Math.max(s.bestWpmEver, wpm);
  s.bestAccuracyEver = Math.max(s.bestAccuracyEver, accuracy);
  // rawAccuracy (raw keystroke ratio) is kept for detailed/future reference
  // only — it is never what's shown live, since it's unfairly punishing.
  s.history.push({ date: Date.now(), levelId: state.levelId, lessonId: state.lessonId, wpm, accuracy, rawAccuracy, wordsCompleted, durationMs, meta: meta || '' });
  if (s.history.length > 200) s.history = s.history.slice(-200);
  saveLifetimeStats(s);
}

// 本次练习的手指/错误类型/易错键聚合（只存聚合，不存每个键的完整流水）
function buildSessionMeta() {
  const keys = state.stats.sessionKeys || {};
  const fingers = {};
  Object.keys(keys).forEach(function (ch) {
    const f = (typeof FINGER_MAP !== 'undefined') ? FINGER_MAP[ch] : null;
    if (!f) return;
    const t = fingers[f] || { a: 0, e: 0 };
    t.a += (keys[ch].attempts || 0);
    t.e += (keys[ch].errors || 0);
    fingers[f] = t;
  });
  const weak = Object.keys(keys).map(function (ch) {
    const s = keys[ch];
    const acc = s.attempts ? Math.round((s.attempts - s.errors) / s.attempts * 100) : 100;
    return { k: ch, a: s.attempts, e: s.errors, acc: acc };
  }).filter(function (x) { return x.a >= 3 && x.acc < 95; })
    .sort(function (a, b) { return a.acc - b.acc; })
    .slice(0, 5);
  return JSON.stringify({ fingers: fingers, mistakes: state.stats.sessionMistakes || {}, weak: weak });
}

// 写一条练习流水到服务端（趋势/进步分析跨设备用）
function postSessionRecord(wpm, accuracy, meta) {
  if (!LS_STU || LS_STU.sid <= 0) return;
  const body = JSON.stringify({
    level: state.levelId,
    lesson: state.lessonId,
    wpm: wpm,
    acc: accuracy,
    perfect: state.stats.cleanWords || 0,
    rows: state.stats.itemsCompleted || 0,
    seconds: Math.round((Date.now() - state.stats.startTime) / 1000),
    meta: meta || ''
  });
  try {
    fetch(lsAshx() + '?action=session', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: body,
      keepalive: true
    }).catch(function () { });
  } catch (e) { }
}

function renderDashboard() {
  const progress = loadProgress();
  const grid = document.getElementById('dashboardTable');
  grid.innerHTML = LEVELS.map(level => {
    let masteredLessons = 0, bestWpm = 0, bestAcc = 0, any = false;
    level.lessons.forEach(lesson => {
      const data = progress[`${level.id}:${lesson.id}`];
      if (!data) return;
      any = true;
      const allMastered = lesson.words.length > 0 && lesson.words.every(w => data.words[w] && data.words[w].mastered);
      if (allMastered) masteredLessons++;
      data.sessions.forEach(s => { bestWpm = Math.max(bestWpm, s.wpm); bestAcc = Math.max(bestAcc, s.accuracy); });
    });
    const pct = Math.round((masteredLessons / level.lessons.length) * 100);
    const done = masteredLessons === level.lessons.length;
    return `
      <div class="level-card${done ? ' level-card-done' : ''}${any ? '' : ' level-card-untouched'}">
        <div class="level-card-top">
          <span class="level-card-num">${level.id}</span>
          <span class="level-card-title">${level.title}</span>
          ${done ? '<span class="level-card-crown" title="已完全掌握">👑</span>' : ''}
        </div>
        <div class="level-card-bar"><div style="width:${pct}%"></div></div>
        <div class="level-card-stats">
          <span>已掌握 ${masteredLessons}/${level.lessons.length}</span>
          <span>${any ? `${bestWpm} 词/分 · ${bestAcc}%` : '未开始'}</span>
        </div>
      </div>`;
  }).join('');

  const lifetime = loadLifetimeStats();
  const summaryEl = document.getElementById('lifetimeSummary');
  if (summaryEl) {
    if (dashScope === 'day') {
      const d = ensureToday();
      const total = d.total || 0;
      const acc = total ? Math.round((d.correct || 0) / total * 100) : 0;
      summaryEl.textContent = total
        ? `今日：已打 ${total} 个字母，错 ${total - (d.correct || 0)} 个 · 正确率 ${acc}%`
        : '今天还没开始练 —— 点「开始」后这里会实时统计。';
    } else {
      // 没有整课流水时，用累计键位兜底（换设备只回灌了键位，也能显示数据）
      const ks = loadKeyStats();
      let ksTotal = 0, ksErrors = 0;
      Object.keys(ks).forEach(function (k) {
        ksTotal += ks[k].attempts || 0;
        ksErrors += ks[k].errors || 0;
      });
      if (lifetime.totalSessions > 0) {
        summaryEl.textContent = `累计：${lifetime.totalSessions} 次练习，最佳 ${lifetime.bestWpmEver} 词/分，最高正确率 ${lifetime.bestAccuracyEver}%，练习 ${Math.round(lifetime.totalTimeMs / 60000)} 分钟。`;
      } else if (ksTotal > 0) {
        summaryEl.textContent = `累计：已打 ${ksTotal} 个字母，错 ${ksErrors} 个 · 正确率 ${Math.round((ksTotal - ksErrors) / ksTotal * 100)}%`;
      } else {
        summaryEl.textContent = '还没有练习记录。';
      }
    }
  }

  renderTroubleKeys(dashScope);
  renderFingerAccuracy(dashScope);
  renderMistakeTypes(dashScope);
  renderProgressAnalysis();
}

let dashScope = 'day'; // day | lifetime

function keyStatsFor(scope) {
  return scope === 'lifetime' ? loadKeyStats() : ((dayStats && dayStats.keys) ? dayStats.keys : {});
}
function keyRawAccuracy(entry) {
  if (!entry || !entry.attempts) return 100;
  return Math.round((entry.attempts - entry.errors) / entry.attempts * 100);
}
function troubleKeysFor(scope, minAttempts, n) {
  if (!minAttempts) minAttempts = 3;
  if (!n) n = 6;
  const stats = keyStatsFor(scope);
  return Object.keys(stats).map(function (char) {
    const entry = stats[char];
    const recent = scope === 'lifetime' ? recentKeyAccuracy(entry) : keyRawAccuracy(entry);
    const lifetime = smoothedKeyAccuracy(entry);
    const trend = recent - lifetime >= 5 ? 'up' : lifetime - recent >= 5 ? 'down' : 'flat';
    return { char: char, attempts: entry.attempts, errors: entry.errors, accuracy: recent, lifetime: lifetime, trend: trend };
  }).filter(function (k) {
    // 今日与累计统一口径：单键满 3 次且 <95%
    return k.attempts >= minAttempts && k.char !== ' ' && k.accuracy < 95;
  }).sort(function (a, b) { return a.accuracy - b.accuracy; })
    .slice(0, n);
}

function renderTroubleKeys(scope) {
  const panel = document.getElementById('troubleKeys');
  if (!panel) return;
  if (!scope) scope = dashScope;
  const weak = troubleKeysFor(scope, 3, 6);
  const anyStats = Object.keys(keyStatsFor(scope)).length > 0;
  if (weak.length === 0) {
    panel.innerHTML = anyStats
      ? '<p class="muted">' + (scope === 'day' ? '今天' : '累计') + '没有易错键 —— 单个键按满 3 次、正确率低于 95% 才会显示。</p>'
      : '<p class="muted">' + (scope === 'day' ? '今天还没开始练 —— 打几个词后这里会显示最需要加强的键。' : '继续练习 —— 每个键按过几次后，这里会显示最需要加强的键。') + '</p>';
    return;
  }
  panel.innerHTML = weak.map(function (k) {
    const label = k.char === ',' ? 'comma' : k.char === '.' ? 'period' : k.char === ';' ? 'semicolon'
      : k.char === "'" ? 'apostrophe' : k.char === '"' ? 'quote' : k.char;
    const trend = k.trend === 'up' ? '<span class="trend trend-up" title="Improving recently">▲</span>'
      : k.trend === 'down' ? '<span class="trend trend-down" title="Slipping recently">▼</span>' : '';
    const tail = scope === 'day' ? (' ' + k.errors + '/' + k.attempts) : '';
    return '<span class="trouble-key" title="' + (scope === 'day' ? '今日' : '累计') + ' ' + k.accuracy + '% · 按了 ' + k.attempts + ' 次"><b>' + label + '</b>' + k.accuracy + '%' + tail + trend + '</span>';
  }).join('');
}

function fingersFor(scope) {
  const stats = keyStatsFor(scope);
  const totals = {};
  Object.keys(stats).forEach(function (char) {
    const finger = FINGER_MAP[char];
    if (!finger) return;
    totals[finger] = totals[finger] || { attempts: 0, errors: 0 };
    totals[finger].attempts += stats[char].attempts;
    totals[finger].errors += stats[char].errors;
  });
  return Object.keys(FINGER_LABELS).map(function (finger) {
    const t = totals[finger] || { attempts: 0, errors: 0 };
    const acc = t.attempts ? (scope === 'lifetime' ? smoothedKeyAccuracy(t) : keyRawAccuracy(t)) : null;
    return { finger: finger, label: FINGER_LABELS[finger], attempts: t.attempts, accuracy: acc };
  });
}

function renderFingerAccuracy(scope) {
  const panel = document.getElementById('fingerAccuracy');
  if (!panel) return;
  if (!scope) scope = dashScope;
  const rows = fingersFor(scope);
  if (rows.every(function (r) { return r.attempts === 0; })) {
    panel.innerHTML = '<p class="muted">' + (scope === 'day' ? '今天还没开始练。' : '开始打字后，这里会显示每根手指的正确率。') + '</p>';
    return;
  }
  panel.innerHTML = rows.map(function (r) {
    return '<div class="finger-acc-row" title="按了 ' + r.attempts + ' 次">'
      + '<span class="finger-acc-label"><span class="legend-swatch" style="background: var(--f-' + r.finger + ')"></span>' + r.label + '</span>'
      + '<span class="finger-acc-bar"><span style="width:' + (r.accuracy === null ? 0 : r.accuracy) + '%; background: var(--f-' + r.finger + ')"></span></span>'
      + '<span class="finger-acc-value">' + (r.accuracy === null ? '—' : r.accuracy + '%') + '</span></div>';
  }).join('');
}

function mistakeCountsFor(scope) {
  if (scope === 'lifetime') return loadMistakeTypes();
  return (dayStats && dayStats.mistakes) ? dayStats.mistakes : {};
}

function renderMistakeTypes(scope) {
  const panel = document.getElementById('mistakeTypes');
  if (!panel) return;
  if (!scope) scope = dashScope;
  const counts = mistakeCountsFor(scope);
  let total = 0;
  Object.keys(counts).forEach(function (k) { total += counts[k]; });
  if (total === 0) {
    panel.innerHTML = '<p class="muted">' + (scope === 'day' ? '今天还没有错误记录。' : '还没有错误记录。打错时，这里会分析是哪种失误。') + '</p>';
    return;
  }
  panel.innerHTML = Object.keys(counts).sort(function (a, b) { return counts[b] - counts[a]; }).map(function (type) {
    const info = MISTAKE_INFO[type] || MISTAKE_INFO.other;
    return '<div class="mistake-row"><div class="mistake-head"><b>' + info.label + '</b><span>' + counts[type] + ' · ' + Math.round(counts[type] / total * 100) + '%</span></div>'
      + '<div class="mistake-tip">' + info.tip + '</div></div>';
  }).join('');
}

// ---------- 进步分析：最近 N 次趋势 + 今日 vs 累计 ----------
function renderProgressAnalysis() {
  const svg = document.getElementById('trendSvg');
  const kpis = document.getElementById('paKpis');
  const say = document.getElementById('paSay');
  const cmp = document.getElementById('fingerCompare');
  if (!svg || !kpis || !say || !cmp) return;

  const hist = (loadLifetimeStats().history || []).slice(-10);
  const n = hist.length;

  // 手指：今日 vs 累计（今日无数据时退回累计，避免整块空白）
  const today = fingersFor('day');
  const life = fingersFor('lifetime');
  const hasToday = today.some(function (r) { return r.attempts > 0; });
  const left = hasToday ? today : life;
  cmp.innerHTML = left.map(function (r, i) {
    const h = life[i];
    const a = r.accuracy === null ? 0 : r.accuracy;
    const b = h.accuracy === null ? 0 : h.accuracy;
    return '<div class="fy-row">'
      + '<span class="fy-label"><i style="background: var(--f-' + r.finger + ')"></i>' + r.label + '</span>'
      + '<span class="fy-bars">'
      + '<span class="fy-bar now"><i style="width:' + a + '%"></i></span>'
      + '<span class="fy-bar hist"><i style="width:' + b + '%"></i></span>'
      + '</span>'
      + '<span class="fy-val">' + (hasToday ? a + '%' : '—') + ' <em>累计 ' + (h.accuracy === null ? '—' : b + '%') + '</em></span>'
      + '</div>';
  }).join('');

  // 不足 3 次：不画趋势、不出结论
  if (n < 3) {
    kpis.innerHTML = '';
    svg.setAttribute('viewBox', '0 0 560 60');
    svg.innerHTML = '<text x="280" y="34" text-anchor="middle" font-size="12" fill="#94a3b8">还没有足够的练习记录</text>';
    say.innerHTML = '再练 <b>' + (3 - n) + '</b> 次就能看到趋势（至少 3 次练习）。';
    return;
  }

  // 趋势折线（正确率 + 速度）
  const accs = hist.map(function (x) { return Math.round(x.accuracy || 0); });
  const wpms = hist.map(function (x) { return Math.round(x.wpm || 0); });
  const maxW = Math.max.apply(null, wpms.concat([10]));
  svg.setAttribute('viewBox', '0 0 560 176');
  const x0 = 38, x1 = 528, step = (x1 - x0) / Math.max(1, n - 1);
  function px(i) { return x0 + i * step; }
  function py(v, min, max, top, h) { return top + h - (v - min) / (max - min) * h; }
  function line(vals, min, max, top, h) {
    return vals.map(function (v, i) { return px(i) + ',' + py(v, min, max, top, h); }).join(' ');
  }
  function dots(vals, min, max, top, h, color) {
    return vals.map(function (v, i) {
      return '<circle cx="' + px(i) + '" cy="' + py(v, min, max, top, h) + '" r="3" fill="#fff" stroke="' + color + '" stroke-width="2"></circle>';
    }).join('');
  }
  function lastLabel(v, min, max, top, h, color) {
    return '<text x="' + px(n - 1) + '" y="' + (py(v, min, max, top, h) - 8) + '" text-anchor="end" font-size="11" font-weight="700" fill="' + color + '">' + v + '</text>';
  }
  let s = '';
  [0, 0.5, 1].forEach(function (t) {
    const v = 75 + 25 * t;
    const y = py(v, 75, 100, 14, 62);
    s += '<line x1="' + x0 + '" y1="' + y + '" x2="' + x1 + '" y2="' + y + '" stroke="#e8ecf3" stroke-width="1"></line>';
    s += '<text x="' + (x0 - 8) + '" y="' + (y + 3.5) + '" text-anchor="end" font-size="9.5" fill="#94a3b8">' + Math.round(v) + '%</text>';
  });
  s += '<polyline points="' + line(accs, 75, 100, 14, 62) + '" fill="none" stroke="#2e9e5b" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"></polyline>';
  s += dots(accs, 75, 100, 14, 62, '#2e9e5b');
  s += lastLabel(accs[n - 1], 75, 100, 14, 62, '#2e9e5b');
  [0, 0.5, 1].forEach(function (t) {
    const v = maxW * t;
    const y = py(v, 0, maxW, 98, 46);
    s += '<line x1="' + x0 + '" y1="' + y + '" x2="' + x1 + '" y2="' + y + '" stroke="#e8ecf3" stroke-width="1"></line>';
    s += '<text x="' + (x0 - 8) + '" y="' + (y + 3.5) + '" text-anchor="end" font-size="9.5" fill="#94a3b8">' + Math.round(v) + '</text>';
  });
  s += '<polyline points="' + line(wpms, 0, maxW, 98, 46) + '" fill="none" stroke="#3a6ff7" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"></polyline>';
  s += dots(wpms, 0, maxW, 98, 46, '#3a6ff7');
  s += lastLabel(wpms[n - 1], 0, maxW, 98, 46, '#3a6ff7');
  s += '<line x1="' + x0 + '" y1="152" x2="' + x1 + '" y2="152" stroke="#e8ecf3" stroke-width="1"></line>';
  hist.forEach(function (x, i) {
    const d = new Date(x.date || 0);
    const lab = (d.getMonth() + 1) + '-' + d.getDate();
    s += '<text x="' + px(i) + '" y="168" text-anchor="middle" font-size="9.5" fill="#94a3b8">' + lab + '</text>';
  });
  svg.innerHTML = s;

  // 近 3 次 vs 前 3 次（不足 6 次只给近 3 次均值，不编对比）
  function avg(arr) { return arr.reduce(function (a, b) { return a + b; }, 0) / arr.length; }
  const last3 = hist.slice(-3);
  const prev3 = hist.slice(-6, -3);
  const lastAcc = Math.round(avg(last3.map(function (x) { return x.accuracy || 0; })));
  const lastWpm = Math.round(avg(last3.map(function (x) { return x.wpm || 0; })) * 10) / 10;

  if (prev3.length < 3) {
    kpis.innerHTML = '<div class="pa-kpi"><span class="lab">最近 3 次平均正确率</span><span class="val">' + lastAcc + '%</span></div>'
      + '<div class="pa-kpi"><span class="lab">最近 3 次平均速度</span><span class="val">' + lastWpm + ' <span style="font-size:11.5px;color:var(--muted)">词/分</span></span></div>';
    say.innerHTML = '已经有 ' + n + ' 次记录，再练 <b>' + (6 - n) + '</b> 次就能看到「最近 vs 之前」的进步对比。';
    return;
  }

  const prevAcc = Math.round(avg(prev3.map(function (x) { return x.accuracy || 0; })));
  const prevWpm = Math.round(avg(prev3.map(function (x) { return x.wpm || 0; })) * 10) / 10;
  const dAcc = lastAcc - prevAcc;
  const dWpm = Math.round((lastWpm - prevWpm) * 10) / 10;

  kpis.innerHTML = '<div class="pa-kpi"><span class="lab">正确率（最近 3 次 vs 之前 3 次）</span><span class="val"><s>' + prevAcc + '%</s> → ' + lastAcc + '%</span><span class="delta">' + (dAcc >= 0 ? '▲ ' + dAcc : '▼ ' + Math.abs(dAcc)) + ' 个点</span></div>'
    + '<div class="pa-kpi"><span class="lab">速度（最近 3 次 vs 之前 3 次）</span><span class="val"><s>' + prevWpm + '</s> → ' + lastWpm + ' <span style="font-size:11.5px;color:var(--muted)">词/分</span></span><span class="delta">' + (dWpm >= 0 ? '▲ ' + dWpm : '▼ ' + Math.abs(dWpm)) + '</span></div>';

  let best = null;
  today.forEach(function (r, i) {
    const h = life[i];
    if (r.accuracy === null || h.accuracy === null) return;
    const gap = r.accuracy - h.accuracy;
    if (!best || gap > best.gap) best = { gap: gap, label: r.label, now: r.accuracy, before: h.accuracy };
  });
  if (best && best.gap > 0) {
    kpis.innerHTML += '<div class="pa-kpi best"><span class="lab">今日进步最大的手指</span><span class="val">' + best.label + ' <s>' + best.before + '%</s> → ' + best.now + '%</span><span class="delta">▲ ' + best.gap + ' 个点</span></div>';
  }

  say.innerHTML = '最近 3 次正确率 <b>' + lastAcc + '%</b>，比之前 3 次' + (dAcc >= 0 ? '高 <b>' + dAcc + '</b> 个点' : '低 <b>' + Math.abs(dAcc) + '</b> 个点')
    + '；速度 <b>' + lastWpm + '</b> 词/分' + (dWpm >= 0 ? '，提升 <b>' + dWpm + '</b>' : '，下降 <b>' + Math.abs(dWpm) + '</b>')
    + (best && best.gap > 0 ? '；' + best.label + '进步最大（+' + best.gap + ' 个点）' : '') + '。';
}

// 今日 / 累计：标题角标跟随切换
function applyScopeTags() {
  const tag = dashScope === 'day' ? '今日' : '累计';
  const cls = dashScope === 'day' ? 'scope-tag' : 'scope-tag acc';
  ['tagTrouble', 'tagFinger', 'tagMistake'].forEach(function (id) {
    const el = document.getElementById(id);
    if (!el) return;
    el.textContent = tag;
    el.className = cls;
  });
  const sub = document.getElementById('troubleSub');
  if (sub) sub.textContent = dashScope === 'day' ? '今日失误' : '近期正确率';
}

// ---------- Caps Lock detection ----------

function capsLockOn(e) {
  return typeof e.getModifierState === 'function' && e.getModifierState('CapsLock');
}
function isLetter(ch) {
  return ch.toLowerCase() !== ch.toUpperCase();
}
function updateCapsLockWarning(e) {
  const el = document.getElementById('capsWarning');
  if (el && typeof e.getModifierState === 'function') el.hidden = !e.getModifierState('CapsLock');
}
function flashCapsLockWarning() {
  const el = document.getElementById('capsWarning');
  if (!el) return;
  el.hidden = false;
  el.classList.remove('caps-warning-flash');
  void el.offsetWidth; // restart the animation
  el.classList.add('caps-warning-flash');
}

// ---------- Input handling ----------

// Keystrokes that aren't a real attempt at a letter never reach scoring.
// Each of these used to be counted and made accuracy measurably wrong.
const CHATTER_MS = 30;          // one physical press registering twice
const REFLEX_ADVANCE_MS = 300;  // a second reflex Space right after advancing

function handleKeydown(e) {
  if (!state.active || !state.currentWord) return;
  const active = document.activeElement;
  if (active && (active.tagName === 'SELECT' || active.tagName === 'INPUT' && active.id !== 'typeCapture')) return;
  updateCapsLockWarning(e);
  if (e.ctrlKey || e.metaKey || e.altKey) return;
  if (e.key === 'Shift' || e.key === 'Tab') return;

  // Holding a key down fires auto-repeat keydowns. They aren't new
  // keystrokes: previously a held key could log a string of misses, or a
  // held Space/Enter could skip several lines at once.
  if (e.repeat) { e.preventDefault(); return; }
  // Mid-composition input (IME, dead-key accents) isn't a finished character.
  if (e.isComposing || e.key === 'Process' || e.key === 'Dead') return;

  if (state.awaitingAdvance) {
    // Once a word/sentence is complete there's nothing left to type, so
    // Space is no longer ambiguous with "part of the word" here — accept
    // it alongside Enter, since plenty of fast typists reflexively hit
    // Space between words out of habit.
    e.preventDefault();
    if (e.key === 'Enter' || e.key === ' ') {
      state.advancedAt = Date.now();
      nextWord();
    }
    return;
  }
  if (e.key === 'Enter') { e.preventDefault(); return; }
  if (e.key.length !== 1 && e.key !== ' ') { e.preventDefault(); return; }
  e.preventDefault();

  const expectedChar = state.currentWord[state.expectedIndex];
  const now = Date.now();

  if (e.key !== expectedChar) {
    // A reflex double-tap of Space to move on shouldn't land as a miss on
    // the first letter of the next line.
    if (e.key === ' ' && state.advancedAt && now - state.advancedAt < REFLEX_ADVANCE_MS) return;
    // Switch chatter: the same key registering again within a few ms of
    // itself is one physical press, not a second (wrong) one. Correct
    // presses are never discarded — only a would-be miss.
    if (e.key === state.lastKey && now - state.lastKeyTime < CHATTER_MS) return;
    // Caps Lock on turns every right letter into "wrong case." That's a
    // setting, not a typing mistake — warn instead of scoring it.
    if (capsLockOn(e) && isLetter(e.key) && e.key.toLowerCase() === expectedChar.toLowerCase()) {
      flashCapsLockWarning();
      return;
    }
  }
  state.lastKey = e.key;
  state.lastKeyTime = now;

  if (e.key === expectedChar) {
    if (!state.stats.firstKeystrokeTime) state.stats.firstKeystrokeTime = Date.now();
    // A letter already recorded as a miss must not ALSO be recorded as a
    // success when it's finally typed. It used to be both, so a key you
    // missed every single time read as 50% in trouble keys / per-finger
    // accuracy instead of 0%.
    const alreadyRecordedAsMiss = state.currentCharErrored;
    state.expectedIndex++;
    state.stats.total++;
    state.stats.correct++;
    state.currentCharErrored = false;
    if (!alreadyRecordedAsMiss) recordKeyResult(expectedChar, true);
    tapFinger(e.key);
    if (state.expectedIndex >= state.currentWord.length) {
      renderWord();
      completeWord();
    } else {
      renderWord();
      highlightKey(state.currentWord[state.expectedIndex]);
      if (expectedChar === ' ') {
        // A space just finished a word — grade it now, so the score moves
        // word by word instead of waiting for the whole line. In a drilled
        // line, also announce the word again for the next repetition.
        gradeCurrentWord();
        if (isDrilledRepeat(state.currentWord)) speakCurrentSegment();
      }
    }
  } else {
    // Only the first wrong press on a given letter counts — mashing the
    // same wrong key five times while distracted counts as one mistake,
    // not five. The error is recorded against expectedChar (the key that
    // was supposed to be pressed), not e.key (whatever was actually
    // mashed) — "trouble keys" means keys you fail to hit when they're
    // the target, not keys you accidentally hit instead.
    if (!state.currentCharErrored) {
      state.stats.total++;
      state.stats.missed++;
      state.currentCharErrored = true;
      recordKeyResult(expectedChar, false);
      recordMistakeType(classifyMistake(expectedChar, e.key));
    }
    state.segmentHadError = true;
    state.currentWordHadError = true;
    flashErrorKey(e.key);
    shakeCurrentChar();
  }
  updateStatsUI();
}

// ---------- AI Lesson Lab ----------
// Two backends, chosen automatically, both ship with the app — no API key
// required either way:
//   'server'       — server.js is running (localhost/self-hosted). Uses its
//                     local open-source model by default (or Anthropic/
//                     OpenAI if a key is set), all server-side.
//   'browser-local' — no server (e.g. GitHub Pages). Runs a smaller
//                     open-source model directly in this tab via
//                     ai-local-browser.js / transformers.js.

// ---------- Settings UI wiring ----------

function applySettingsToUI() {
  document.body.classList.toggle('contrast', settings.contrast);
  // 功能保留：易读模式与实时统计仍按 settings 生效，只是不再提供切换按钮。
  document.body.classList.toggle('easy-read', settings.easyRead);
  const statsEl = document.getElementById('stats');
  if (statsEl) statsEl.classList.toggle('hidden', !settings.showLiveStats);
  const contrastBtn = document.getElementById('contrastToggle');
  if (contrastBtn) contrastBtn.classList.toggle('active', settings.contrast);
}

function init() {
  try { LEGACY_KEY_STATS_KEYS.forEach((k) => localStorage.removeItem(k)); } catch (e) { /* storage unavailable */ }
  loadSettings();
  buildKeyboard();
  computeHandLayout();
  positionFingers(null, null); // rest every finger on home row before anything starts
  renderLegend();
  initVirtualKeyboard();
  wireKeyboardModeButtons();
  loadKeyboardMode();
  populateLevelSelect();
  populateLessonSelectForLevel(Number(document.getElementById('levelSelect').value) || LEVELS[0].id);
  previewSelectedLesson();
  applySettingsToUI();
  applyScopeTags();
  const scopeSeg = document.getElementById('scopeSeg');
  if (scopeSeg) {
    scopeSeg.addEventListener('click', function (e) {
      let btn = e.target;
      while (btn && btn !== scopeSeg && btn.getAttribute('data-scope') == null) btn = btn.parentNode;
      if (!btn || btn === scopeSeg) return;
      dashScope = btn.getAttribute('data-scope') === 'lifetime' ? 'lifetime' : 'day';
      const btns = scopeSeg.querySelectorAll('button');
      for (let i = 0; i < btns.length; i++) btns[i].className = btns[i] === btn ? 'active' : '';
      applyScopeTags();
      renderDashboard();
    });
  }
  renderDashboard();

  // Key positions depend on the rendered layout (responsive sizing, font
  // changes from Easy Read), so re-anchor the hands whenever that can shift.
  let resizeTimer = null;
  window.addEventListener('resize', () => {
    clearTimeout(resizeTimer);
    resizeTimer = setTimeout(relayoutHands, 100);
  });

  if ('speechSynthesis' in window) {
    populateVoices();
    speechSynthesis.onvoiceschanged = populateVoices;
  }

  document.getElementById('levelSelect').addEventListener('change', (e) => {
    populateLessonSelectForLevel(Number(e.target.value));
    previewSelectedLesson();
  });
  document.getElementById('lessonSelect').addEventListener('change', previewSelectedLesson);
  document.getElementById('startBtn').addEventListener('click', toggleStartPause);
  document.getElementById('replayBtn').addEventListener('click', () => {
    // Manual replay always speaks, regardless of the autoSpeak setting.
    if (state.currentWord) speak(currentSegmentText());
  });
  document.getElementById('modeToggle').addEventListener('click', () => {
    state.mode = state.mode === 'see' ? 'listen' : 'see';
    document.getElementById('modeToggle').textContent = state.mode === 'see' ? '👁️ 看词打字' : '👂 听音打字';
    document.getElementById('modeToggle').classList.toggle('active', state.mode === 'listen');
    if (state.currentWord) renderWord();
  });
  document.getElementById('contrastToggle').addEventListener('click', () => {
    settings.contrast = !settings.contrast;
    applySettingsToUI();
    saveSettings();
  });
  // 注：易读模式 / 实时统计 / 语速 / 音频选择的切换控件已从界面移除，
  // 但功能保留 —— settings 里的默认值（rate 0.9、默认语音、统计常显、
  // easyRead 关）继续在 speak()/applySettingsToUI()/计分逻辑中生效。
  document.getElementById('resetProgressBtn').addEventListener('click', () => {
    if (confirm('清除所有进度和累计统计？服务端记录也会一并清除，确定吗？')) {
      localStorage.removeItem(PROGRESS_KEY);
      localStorage.removeItem(LIFETIME_STATS_KEY);
      localStorage.removeItem(KEY_STATS_KEY);
      localStorage.removeItem(MISTAKE_TYPES_KEY);
      localStorage.removeItem(DAY_STATS_KEY);
      dayStats = emptyDay(todayStr());
      if (LS_STU && LS_STU.sid > 0) {
        fetch(lsAshx() + '?action=reset', { method: 'POST' }).catch(function () { });
      }
      renderDashboard();
    }
  });

  window.addEventListener('keydown', handleKeydown);
  const capture = document.getElementById('typeCapture');
  capture.addEventListener('blur', () => {
    if (state.active) capture.focus({ preventScroll: true });
  });

  // 中文输入法：输入法激活时浏览器会把聚焦的隐藏输入框滚入视野。
  // 输入框已固定在视口顶部（.sr-only），这里再拦截 composition 期间的
  // 任何页面滚动，并给出"切换英文输入法"的可见提示。
  let imeWarnTimer = null;
  let imeComposing = false;
  let imeScrollY = 0;
  const imeWarn = () => {
    const el = document.getElementById('imeWarning');
    if (!el) return;
    el.hidden = false;
    clearTimeout(imeWarnTimer);
    imeWarnTimer = setTimeout(() => { el.hidden = true; }, 2500);
  };
  capture.addEventListener('compositionstart', () => {
    imeComposing = true;
    imeScrollY = window.scrollY;
    imeWarn();
  });
  capture.addEventListener('compositionupdate', imeWarn);
  capture.addEventListener('compositionend', () => { imeComposing = false; });
  // 输入法弹候选词/按方向键可能触发滚动，composition 期间拉回原位。
  window.addEventListener('scroll', () => {
    if (imeComposing && window.scrollY !== imeScrollY) window.scrollTo(0, imeScrollY);
  }, { passive: true });

  // 登录后拉一次服务端进度，恢复上次练到的课；失败则继续用本地缓存。
  bootstrapServerProgress();
}

// ---------- 课程配置（服务端注入） ----------
// 只处理「与内置 240 课不同」的部分：停用 / 改标题 / 改词表 / 后台新增。
// levels = 后台新增的级别定义（第 11 级起），必须先建级再挂课。
// 原地修改 LEVELS，保证下拉、进度、断点续学、排行榜看到的是同一份课程。
function applyCourseConfig(list, levels) {
  // 0) 先建自定义级别（否则它的课没地方挂；空级别在最后会被移除）
  if (levels && levels.length) {
    levels.forEach(function (lv) {
      let exists = false;
      for (let i = 0; i < LEVELS.length; i++) {
        if (LEVELS[i].id === lv.level) { exists = true; break; }
      }
      if (!exists) {
        LEVELS.push({ id: lv.level, title: lv.title, newKeys: [], description: '', lessons: [] });
      }
    });
    LEVELS.sort(function (a, b) { return a.id - b.id; });
  }

  if (!list || !list.length) return;
  const cfg = {};
  list.forEach(function (c) { cfg[c.level + ':' + c.lesson] = c; });

  // 1) 覆盖 + 停用
  for (let i = LEVELS.length - 1; i >= 0; i--) {
    const lv = LEVELS[i];
    for (let j = lv.lessons.length - 1; j >= 0; j--) {
      const les = lv.lessons[j];
      const c = cfg[lv.id + ':' + les.id];
      if (!c) continue;
      if (c.status === 0) { lv.lessons.splice(j, 1); continue; }
      if (c.title) les.title = c.title;
      if (c.words) les.words = c.words.split('|').map(function (x) { return x.trim(); }).filter(Boolean);
    }
  }

  // 2) 后台新增的课
  list.forEach(function (c) {
    if (!c.custom || c.status === 0 || !c.words) return;
    let lv = null;
    for (let i = 0; i < LEVELS.length; i++) {
      if (LEVELS[i].id === c.level) { lv = LEVELS[i]; break; }
    }
    if (!lv) return;
    let exists = false;
    for (let k = 0; k < lv.lessons.length; k++) {
      if (lv.lessons[k].id === c.lesson) { exists = true; break; }
    }
    if (exists) return;
    lv.lessons.push({
      id: c.lesson,
      title: c.title || ('第 ' + c.lesson + ' 课'),
      words: c.words.split('|').map(function (x) { return x.trim(); }).filter(Boolean)
    });
    lv.lessons.sort(function (a, b) { return a.id - b.id; });
  });

  // 3) 整级课程被停空 → 去掉这一级
  for (let i = LEVELS.length - 1; i >= 0; i--) {
    if (!LEVELS[i].lessons || !LEVELS[i].lessons.length) LEVELS.splice(i, 1);
  }
}

// ---------- 键位统计同步（教师端要看到「易错键 / 各手指正确率」） ----------
// 这些数据原先只存在浏览器 localStorage，教师端无从查看。
// 每 10 秒最多同步一次，关页面时用 sendBeacon 兜底补传。
let keyStatsSyncTimer = null;

function buildKeyStatsBody() {
  const stats = loadKeyStats();
  const keys = Object.keys(stats);
  if (!keys.length) return null;
  let total = 0;
  keys.forEach(function (k) { total += (stats[k].attempts || 0); });
  if (!total) return null;
  // 累计错误类型跟键位一起上传，用保留键 __mistakes：
  // 教师端 weakKeys 会因为没 attempts 跳过它，fingerRows 会因为 FINGER_MAP 查不到跳过它。
  const payload = {};
  keys.forEach(function (k) { payload[k] = stats[k]; });
  const mistakes = loadMistakeTypes();
  if (mistakes && Object.keys(mistakes).length) payload.__mistakes = mistakes;
  return JSON.stringify({ stats: JSON.stringify(payload), total: total });
}

function syncKeyStatsNow() {
  if (!window.LS_ASHX) return;
  const body = buildKeyStatsBody();
  if (!body) return;
  fetch(window.LS_ASHX + '?action=keystats', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: body
  }).catch(function () { /* 离线时静默，下次再传 */ });
}

function scheduleKeyStatsSync() {
  if (keyStatsSyncTimer) return;
  keyStatsSyncTimer = setTimeout(function () {
    keyStatsSyncTimer = null;
    syncKeyStatsNow();
  }, 10000);
}

// 内置课程加载完成后立刻合并后台配置（服务端已注入，无额外请求）
if (window.LS_COURSE && window.LS_COURSE.length || window.LS_LEVELS && window.LS_LEVELS.length) {
  try { applyCourseConfig(window.LS_COURSE, window.LS_LEVELS); } catch (e) { /* 配置异常时退回原版课程 */ }
}

// 关页面/切后台时把键位统计补传一次，避免最后 10 秒的数据丢失
window.addEventListener('pagehide', function () {
  if (!window.LS_ASHX || !navigator.sendBeacon) return;
  const body = buildKeyStatsBody();
  if (!body) return;
  try {
    const blob = new Blob([body], { type: 'application/json' });
    navigator.sendBeacon(window.LS_ASHX + '?action=keystats', blob);
  } catch (e) { /* ignore */ }
});

document.addEventListener('DOMContentLoaded', init);
