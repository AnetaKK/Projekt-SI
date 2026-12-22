const $ = id => document.getElementById(id);

const MAX_ITEMS = 20;
const CONTEXT_TURNS = 3;
const STATUS_INTERVAL = 30000;

let controller = null;
<<<<<<< HEAD
let modes = [];
let onlyFavorites = false;

const newId = () => Date.now().toString(36) + Math.random().toString(36).slice(2, 8);

function read(key, fallback) {
  try { return JSON.parse(localStorage.getItem(key)) ?? fallback; }
  catch { return fallback; }
}

function write(key, value) {
  try { localStorage.setItem(key, JSON.stringify(value)); } catch { }
}

function loadSettings() {
  const settings = read("settings", {});
  return settings && typeof settings === "object" ? settings : {};
}

function saveSettings() {
  write("settings", {
    mode: $("mode").value,
    cocoa: +$("cocoa").value,
    context: $("context").checked
  });
}

=======
>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
$("bar").innerHTML = "<i></i>".repeat(16);

function paint() {
  const v = +$("cocoa").value, t = (v - 30) / 70;
  $("pct").textContent = v + "%";
  $("bar").style.setProperty("--choc", `hsl(${24 - 10 * t} ${55 - 10 * t}% ${46 - 34 * t}%)`);
}

function setPlaceholder() {
  const mode = modes.find(m => m.id === $("mode").value);
  $("text").placeholder = mode ? mode.placeholder : "";
}

function updateCount() {
  $("count").textContent = `${$("text").value.length}/1000`;
}

function loadHistory() {
  const items = read("history", []);
  if (!Array.isArray(items)) return [];
  return items
    .filter(item => item && item.question && item.answer)
    .map(item => ({ ...item, id: item.id ?? newId(), fav: !!item.fav }));
}

function trimHistory(items) {
  let count = 0;
  return items.filter(item => item.fav || ++count <= MAX_ITEMS);
}

function saveHistory(items) {
  const trimmed = trimHistory(items);
  write("history", trimmed);
  showHistory(trimmed);
}

function updateHistory(change) {
  saveHistory(change(loadHistory()));
}

function actionButton(label, title, onclick) {
  const button = document.createElement("button");
  button.className = "link";
  button.textContent = label;
  button.title = title;
  button.onclick = onclick;
  return button;
}

function reuse(item) {
  if (modes.some(m => m.id === item.mode)) $("mode").value = item.mode;
  if (item.cocoa) $("cocoa").value = item.cocoa;
  $("text").value = item.question;
  paint();
  setPlaceholder();
  updateCount();
  saveSettings();
  $("text").focus();
  window.scrollTo({ top: 0, behavior: "smooth" });
}

function showHistory(items) {
  const visible = onlyFavorites ? items.filter(item => item.fav) : items;

  if (visible.length === 0) {
    $("history").textContent = items.length === 0 ? "Na razie pusto." : "Brak ulubionych.";
    return;
  }

  $("history").replaceChildren(...visible.map(item => {
    const details = document.createElement("details");
    const summary = document.createElement("summary");
    const answer = document.createElement("p");
    const actions = document.createElement("div");

    summary.textContent = (item.fav ? "★ " : "") + item.question;
    answer.textContent = item.answer;
    actions.className = "actions";
    actions.append(
      actionButton(item.fav ? "Usuń z ulubionych" : "Do ulubionych", "Przełącz ulubione", () =>
        updateHistory(all => all.map(x => x.id === item.id ? { ...x, fav: !x.fav } : x))),
      actionButton("Użyj ponownie", "Wstaw zapytanie do formularza", () => reuse(item)),
      actionButton("Usuń", "Usuń wpis", () =>
        updateHistory(all => all.filter(x => x.id !== item.id)))
    );

    details.append(summary, answer, actions);
    return details;
  }));
}

function exportHistory() {
  const items = loadHistory();
  if (items.length === 0) return;

  const text = items.map(item => {
    const label = modes.find(m => m.id === item.mode)?.label;
    const date = item.ts ? new Date(item.ts).toLocaleString("pl-PL") : "";
    const header = [date, label, item.cocoa ? `kakao ${item.cocoa}%` : ""].filter(Boolean).join(" | ");
    return `${header ? header + "\n" : ""}Pytanie: ${item.question}\n\n${item.answer}`;
  }).join("\n\n----------\n\n");

  const link = document.createElement("a");
  link.href = URL.createObjectURL(new Blob([text], { type: "text/plain;charset=utf-8" }));
  link.download = "historia-kakaowy-doradca.txt";
  link.click();
  URL.revokeObjectURL(link.href);
}

async function checkStatus() {
  const badge = $("status");
  try {
    const response = await fetch("/api/health", { cache: "no-store" });
    const data = await response.json();

    if (data.available && data.modelInstalled) {
      badge.dataset.state = "ok";
      badge.textContent = `Ollama działa · ${data.model}`;
    } else if (data.available) {
      badge.dataset.state = "warn";
      badge.textContent = `Brak modelu: ollama pull ${data.model}`;
    } else {
      badge.dataset.state = "bad";
      badge.textContent = "Ollama niedostępna";
    }
  } catch {
    badge.dataset.state = "bad";
    badge.textContent = "Brak połączenia z aplikacją";
  }
}

async function loadModes() {
  try {
    const response = await fetch("/api/modes");
    modes = await response.json();
  } catch {
    $("out").textContent = "Nie udało się wczytać trybów. Odśwież stronę.";
    $("go").disabled = true;
    return;
  }

  $("mode").replaceChildren(...modes.map(mode => new Option(mode.label, mode.id)));

  const settings = loadSettings();
  if (modes.some(m => m.id === settings.mode)) $("mode").value = settings.mode;
  setPlaceholder();
}

async function copyAnswer() {
  try {
    await navigator.clipboard.writeText($("out").textContent);
    $("copy").textContent = "Skopiowano";
  } catch {
    $("copy").textContent = "Nie udało się skopiować";
  }
  setTimeout(() => { $("copy").textContent = "Kopiuj odpowiedź"; }, 1500);
}

async function ask() {
  if (controller) return;

<<<<<<< HEAD
=======
$("go").onclick = async () => {
>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
  const question = $("text").value.trim();
  if (!question) {
    $("out").textContent = "Najpierw coś wpisz.";
    $("copy").hidden = true;
    return;
  }

  const mode = $("mode").value;
  const cocoa = +$("cocoa").value;
  const history = $("context").checked
    ? loadHistory().slice(0, CONTEXT_TURNS).reverse().map(({ question, answer }) => ({ question, answer }))
    : [];

  controller = new AbortController();
  $("go").disabled = true;
  $("stop").hidden = false;
  $("copy").hidden = true;
  $("out").textContent = "Myślę…";
  let answer = "";
  let ok = false;

  try {
    const response = await fetch("/api/ask", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ mode, text: question, cocoa, history }),
      signal: controller.signal
    });
    ok = response.ok;

    const reader = response.body.pipeThrough(new TextDecoderStream()).getReader();
    while (true) {
      const { value, done } = await reader.read();
      if (done) break;
      answer += value;
      $("out").textContent = answer;
    }

    if (ok && answer) {
      updateHistory(all => [{ id: newId(), mode, cocoa, question, answer, ts: Date.now(), fav: false }, ...all]);
    }
  } catch (error) {
    const message = error.name === "AbortError" ? "Zatrzymano." : "Błąd połączenia z aplikacją.";
    $("out").textContent = answer ? `${answer}\n\n${message}` : message;
  } finally {
    controller = null;
    $("go").disabled = false;
    $("stop").hidden = true;
    $("copy").hidden = !(ok && answer);
    checkStatus();
  }
}

$("cocoa").oninput = () => { paint(); saveSettings(); };
$("mode").onchange = () => { setPlaceholder(); saveSettings(); };
$("context").onchange = saveSettings;
$("text").oninput = updateCount;
$("text").onkeydown = event => {
  if ((event.ctrlKey || event.metaKey) && event.key === "Enter") {
    event.preventDefault();
    ask();
  }
};
$("go").onclick = ask;
$("stop").onclick = () => controller?.abort();
$("copy").onclick = copyAnswer;
$("export").onclick = exportHistory;
$("clear").onclick = () => {
  if (loadHistory().length === 0 || confirm("Usunąć całą historię, także ulubione?")) saveHistory([]);
};
$("favorites").onclick = () => {
  onlyFavorites = !onlyFavorites;
  $("favorites").setAttribute("aria-pressed", onlyFavorites);
  $("favorites").classList.toggle("active", onlyFavorites);
  showHistory(loadHistory());
};

const settings = loadSettings();
if (settings.cocoa >= 30 && settings.cocoa <= 100) $("cocoa").value = settings.cocoa;
$("context").checked = !!settings.context;
paint();
updateCount();
showHistory(loadHistory());
loadModes();
checkStatus();
setInterval(checkStatus, STATUS_INTERVAL);
