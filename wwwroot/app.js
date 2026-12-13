const $ = id => document.getElementById(id);

const placeholders = {
  dobierz: "np. deszczowy wieczór z książką i kawą",
  przepis: "np. mam jajka, masło i śmietankę",
  polacz: "np. maliny albo zielona herbata",
  pytanie: "np. dlaczego czekolada bieleje?"
};

let controller = null;

// --- tabliczka i suwak ---
$("bar").innerHTML = "<i></i>".repeat(16);

function paint() {
  const v = +$("cocoa").value, t = (v - 30) / 70;
  $("pct").textContent = v + "%";
  $("bar").style.setProperty("--choc", `hsl(${24 - 10 * t} ${55 - 10 * t}% ${46 - 34 * t}%)`);
}
$("cocoa").oninput = paint;
paint();

function setPlaceholder() {
  $("text").placeholder = placeholders[$("mode").value];
}
$("mode").onchange = setPlaceholder;
setPlaceholder();

// --- historia (zapisywana w przeglądarce) ---
function loadHistory() {
  try { return JSON.parse(localStorage.getItem("history")) || []; }
  catch { return []; }
}

function saveHistory(items) {
  try { localStorage.setItem("history", JSON.stringify(items)); } catch { }
  showHistory(items);
}

function showHistory(items) {
  $("history").replaceChildren(...items.map(item => {
    const details = document.createElement("details");
    const summary = document.createElement("summary");
    const answer = document.createElement("p");
    summary.textContent = item.question;
    answer.textContent = item.answer;
    details.append(summary, answer);
    return details;
  }));
  if (items.length === 0) $("history").textContent = "Na razie pusto.";
}

$("clear").onclick = () => saveHistory([]);
showHistory(loadHistory());

// --- rozmowa z AI ---
$("go").onclick = async () => {
  const question = $("text").value.trim();
  if (!question) {
    $("out").textContent = "Najpierw coś wpisz.";
    return;
  }

  controller = new AbortController();
  $("go").disabled = true;
  $("stop").hidden = false;
  $("out").textContent = "Myślę…";
  let answer = "";

  try {
    const response = await fetch("/api/ask", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ mode: $("mode").value, text: question, cocoa: +$("cocoa").value }),
      signal: controller.signal
    });

    const reader = response.body.pipeThrough(new TextDecoderStream()).getReader();
    while (true) {
      const { value, done } = await reader.read();
      if (done) break;
      answer += value;
      $("out").textContent = answer;
    }

    if (response.ok && answer) {
      saveHistory([{ question, answer }, ...loadHistory()].slice(0, 10));
    }
  } catch (error) {
    const message = error.name === "AbortError" ? "Zatrzymano." : "Błąd połączenia z aplikacją.";
    $("out").textContent = answer ? `${answer}\n\n${message}` : message;
  }

  $("go").disabled = false;
  $("stop").hidden = true;
};

$("stop").onclick = () => controller?.abort();
