// =====================
// CONFIG
// =====================
const API_BASE = "https://localhost:7031";

// ✅ Backend route'ların farklıysa sadece burayı düzelt
const AUTH_LOGIN = "/api/auth/login";

const ME_ASSIGNED_ACTIVE = "/api/me/surveys/assigned-active";
const ME_SURVEY_DETAIL = (id) => `/api/me/surveys/${id}`;
const ME_SURVEY_SUBMIT = (id) => `/api/me/surveys/${id}/submit`;

const ADMIN_TEMPLATES = "/api/admin/answer-templates";
const ADMIN_QUESTIONS = "/api/admin/questions";
const ADMIN_SURVEYS = "/api/admin/surveys";
const ADMIN_USERS = "/api/admin/users";
const ADMIN_REPORT_COMPLETION = (surveyId) => `/api/admin/reports/surveys/${surveyId}/completion`;
const ADMIN_REPORT_DISTRIBUTION = (surveyId) => `/api/admin/reports/surveys/${surveyId}/distribution`;

// =====================
// STATE
// =====================
const state = {
  token: localStorage.getItem("token") || "",
  role: localStorage.getItem("role") || "",
  email: localStorage.getItem("email") || "",
  route: "",
  flash: "",
};

const el = (id) => document.getElementById(id);

// =====================
// JWT helpers
// =====================
function parseJwt(token) {
  const base64 = token.split(".")[1];
  const json = atob(base64.replace(/-/g, "+").replace(/_/g, "/"));
  return JSON.parse(decodeURIComponent(escape(json)));
}
function getRoleFromToken(token) {
  try {
    const p = parseJwt(token);
    return p.role || p["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || "";
  } catch {
    return "";
  }
}
function getToken() {
  return state.token || "";
}

// =====================
// API helper (ApiResponse aware + 401 handling)
// =====================
async function api(path, options = {}) {
  const url = API_BASE + path;
  const headers = { "Content-Type": "application/json", ...(options.headers || {}) };

  const token = getToken();
  if (token) headers["Authorization"] = "Bearer " + token;

  const res = await fetch(url, {
    ...options,
    headers,
    body: options.body ? JSON.stringify(options.body) : undefined,
  });

  if (res.status === 204) return null;

  let json = null;
  try {
    json = await res.json();
  } catch {
    /* ignore */
  }

  if (res.status === 401) {
    logout("Oturum süren doldu. Tekrar giriş yap.");
    throw new Error("Unauthorized");
  }
  if (res.status === 403) {
    throw new Error("Bu işlem için yetkin yok (403).");
  }

  if (!res.ok) {
    const msg = json?.error || json?.message || res.statusText || "Request failed";
    throw new Error(msg);
  }

  // ApiResponse envelope destekle
  return json && typeof json === "object" && "success" in json ? json.data : json;
}

// =====================
// UI helpers
// =====================
function escapeHtml(str) {
  return String(str ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#039;");
}
function val(id) {
  return (document.getElementById(id)?.value || "").trim();
}

function setLoggedInUI() {
  const loggedIn = !!state.token;
  el("viewLogin").classList.toggle("hidden", loggedIn);
  el("viewApp").classList.toggle("hidden", !loggedIn);
  el("btnLogout").classList.toggle("hidden", !loggedIn);
  el("whoami").textContent = loggedIn ? `${state.email} • ${state.role}` : "";
}

function flash(msg) {
  state.flash = msg || "";
  const node = el("flash");
  if (!node) return;
  node.textContent = state.flash;
  node.classList.toggle("hidden", !state.flash);
}

function buildMenu() {
  const menu = el("menu");
  menu.innerHTML = "";

  const items = [];
  if (state.role === "Admin") {
    items.push(["templates", "Answer Templates"]);
    items.push(["questions", "Questions"]);
    items.push(["surveys", "Surveys"]);
    items.push(["reports", "Reports"]);
  } else if (state.role === "User") {
    items.push(["mySurveys", "Assigned Surveys"]);
  }

  for (const [route, label] of items) {
    const a = document.createElement("a");
    a.href = "#";
    a.className = "menuItem" + (state.route === route ? " active" : "");
    a.textContent = label;
    a.onclick = (e) => {
      e.preventDefault();
      navigate(route);
    };
    menu.appendChild(a);
  }
}

async function navigate(route) {
  state.route = route;
  buildMenu();
  await render();
}

async function render() {
  const title = el("title");
  const content = el("content");
  content.innerHTML = "Loading...";
  flash("");

  try {
    if (state.role === "Admin") {
      if (state.route === "templates") { title.textContent = "Answer Templates"; await renderAdminTemplates(); return; }
      if (state.route === "questions")  { title.textContent = "Questions";        await renderAdminQuestions(); return; }
      if (state.route === "surveys")    { title.textContent = "Surveys";          await renderAdminSurveys(); return; }
      if (state.route === "reports")    { title.textContent = "Reports";          await renderReports(); return; }
      title.textContent = "Admin";
      return renderStub("Soldan bir menü seç.");
    }

    if (state.role === "User") {
      if (state.route === "mySurveys") { title.textContent = "Assigned Surveys"; await renderMySurveys(); return; }
      title.textContent = "User";
      return renderStub("Soldan bir menü seç.");
    }

    return renderStub("Role bulunamadı. Tekrar login ol.");
  } catch (e) {
    content.innerHTML = `<div class="error">${escapeHtml(e.message)}</div>`;
  }
}

function renderStub(text) {
  el("content").innerHTML = `<div class="muted">${escapeHtml(text)}</div>`;
}

// =====================
// Modal (global)
// =====================
window.closeModal = function closeModal() {
  const m = document.getElementById("modalBackdrop");
  if (m) m.remove();
};

function modalHtml(title, body) {
  return `
  <div id="modalBackdrop" class="modalBackdrop" onclick="if(event.target.id==='modalBackdrop') closeModal()">
    <div id="modal" class="modal">
      <div class="modalTop">
        <div id="modalTitle" class="modalTitle">${escapeHtml(title)}</div>
        <button class="btn ghost" onclick="closeModal()">✕</button>
      </div>
      <div id="modalBody" class="modalBody">${body}</div>
      <div id="modalError" class="error"></div>
    </div>
  </div>`;
}

function mountModal(title, bodyHtml) {
  const host = document.getElementById("modalHost") || el("content");
  host.insertAdjacentHTML("beforeend", modalHtml(title, bodyHtml));
}

// =====================
// Auth
// =====================
function logout(message) {
  state.token = "";
  state.role = "";
  state.email = "";
  state.route = "";

  localStorage.removeItem("token");
  localStorage.removeItem("role");
  localStorage.removeItem("email");

  setLoggedInUI();
  buildMenu();
  render();

  if (message) {
    flash(message);
    // login view görünürken flash göstermek için:
    const node = el("flash");
    if (node) node.classList.remove("hidden");
  }
}

// =====================
// EVENTS
// =====================
el("btnLogin").onclick = async () => {
  el("loginError").textContent = "";
  flash("");

  const email = el("loginEmail").value.trim();
  const password = el("loginPassword").value;

  try {
    const r = await api(AUTH_LOGIN, { method: "POST", body: { email, password } });

    state.token = r.token;
    state.role = getRoleFromToken(r.token);
    state.email = email;

    localStorage.setItem("token", state.token);
    localStorage.setItem("role", state.role);
    localStorage.setItem("email", state.email);

    setLoggedInUI();
    buildMenu();
    await navigate(state.role === "Admin" ? "templates" : "mySurveys");
  } catch (e) {
    el("loginError").textContent = e.message;
  }
};

el("btnLogout").onclick = () => logout();

// =====================
// USER PAGES
// =====================
async function renderMySurveys() {
  const content = el("content");
  content.innerHTML = "Loading...";

  const surveys = await api(ME_ASSIGNED_ACTIVE);

  if (!surveys || surveys.length === 0) {
    content.innerHTML = `<div class="muted">Atanmış aktif anket yok.</div>`;
    return;
  }

  const rows = surveys.map(s => `
    <tr>
      <td>${escapeHtml(s.title)}</td>
      <td><span class="badge">${new Date(s.startDate).toLocaleString()}</span></td>
      <td><span class="badge">${new Date(s.endDate).toLocaleString()}</span></td>
      <td style="width:180px">
        <button class="btn primary" onclick="openSurveyFill('${s.id}')">Doldur</button>
      </td>
    </tr>
  `).join("");

  content.innerHTML = `
    <table class="table">
      <thead>
        <tr>
          <th>Anket</th>
          <th>Başlangıç</th>
          <th>Bitiş</th>
          <th></th>
        </tr>
      </thead>
      <tbody>${rows}</tbody>
    </table>
    <div id="modalHost"></div>
  `;
}

window.openSurveyFill = openSurveyFill;

async function openSurveyFill(surveyId) {
  const host = document.getElementById("modalHost") || el("content");
  host.insertAdjacentHTML("beforeend", modalHtml("Anket yükleniyor...", "Loading..."));

  const modalTitle = document.getElementById("modalTitle");
  const modalBody = document.getElementById("modalBody");

  try {
    const detail = await api(ME_SURVEY_DETAIL(surveyId));
    modalTitle.textContent = detail.title;

    const questionBlocks = (detail.questions || []).map(q => {
      const opts = (q.options || []).map(o => `
        <label class="opt">
          <input type="radio" name="q_${q.id}" value="${o.id}">
          <span>${escapeHtml(o.text)}</span>
        </label>
      `).join("");

      return `
        <div class="qblock">
          <div class="qtext">${escapeHtml(q.text)}</div>
          <div class="opts">${opts}</div>
        </div>
      `;
    }).join("");

    modalBody.innerHTML = `
      <div class="muted small">${escapeHtml(detail.description || "")}</div>
      <hr/>
      <div>${questionBlocks}</div>
      <hr/>
      <div class="row">
        <button id="btnSubmitSurvey" class="btn primary">Gönder</button>
        <button class="btn" onclick="closeModal()">Vazgeç</button>
        <span id="submitOk" class="muted small"></span>
      </div>
      <div id="modalError" class="error"></div>
    `;

    document.getElementById("btnSubmitSurvey").onclick = async () => {
      const modalError = document.getElementById("modalError");
      modalError.textContent = "";

      const payload = { answers: [] };
      for (const q of (detail.questions || [])) {
        const selected = document.querySelector(`input[name="q_${q.id}"]:checked`);
        if (!selected) {
          modalError.textContent = "Lütfen tüm soruları cevapla.";
          return;
        }
        payload.answers.push({ questionId: q.id, selectedOptionId: selected.value });
      }

      try {
        const submitRes = await api(ME_SURVEY_SUBMIT(surveyId), { method: "POST", body: payload });
        const extra = submitRes?.submittedAt ? ` (${new Date(submitRes.submittedAt).toLocaleString()})` : "";
        document.getElementById("submitOk").textContent = "Kaydedildi ✅" + extra;

        setTimeout(async () => {
          closeModal();
          await renderMySurveys();
        }, 600);
      } catch (e) {
        modalError.textContent = e.message;
      }
    };
  } catch (e) {
    modalBody.innerHTML = `<div class="error">${escapeHtml(e.message)}</div>`;
  }
}

// =====================
// ADMIN: TEMPLATES (CRUD)
// expects: GET -> [{id,name,options:[string]}]
// POST/PUT body: { name, options:[string] }
// =====================
window.openTemplateCreate = openTemplateCreate;
window.openTemplateEdit = openTemplateEdit;
window.deleteTemplate = deleteTemplate;

async function renderAdminTemplates() {
  const content = el("content");
  content.innerHTML = "Loading...";

  const templates = await api(ADMIN_TEMPLATES);

  const rows = (templates || []).map(t => `
    <tr>
      <td>${escapeHtml(t.name)}</td>
      <td>${(t.options || []).map(x => escapeHtml(x)).join(", ")}</td>
      <td style="width:260px">
        <button class="btn" onclick="openTemplateEdit('${t.id}')">Edit</button>
        <button class="btn danger" onclick="deleteTemplate('${t.id}')">Delete</button>
      </td>
    </tr>
  `).join("");

  content.innerHTML = `
    <div class="row">
      <button class="btn primary" onclick="openTemplateCreate()">+ New Template</button>
    </div>
    <hr/>
    <table class="table">
      <thead><tr><th>Name</th><th>Options</th><th></th></tr></thead>
      <tbody>${rows || `<tr><td colspan="3" class="muted">No templates</td></tr>`}</tbody>
    </table>
    <div id="modalHost"></div>
  `;

  window.__templates = templates || [];
}

function openTemplateCreate() {
  const body = `
    <div class="grid2">
      <div style="grid-column:1/-1">
        <label>Name</label>
        <input id="tplName" />
      </div>
      <div style="grid-column:1/-1">
        <label>Options (her satır bir seçenek)</label>
        <textarea id="tplOptions" rows="8" placeholder="Evet\nHayır\nKararsız"></textarea>
      </div>
    </div>
    <hr/>
    <div class="row">
      <button class="btn primary" id="btnTplCreate">Create</button>
      <button class="btn" onclick="closeModal()">Cancel</button>
      <div id="modalError" class="error"></div>
    </div>
  `;

  mountModal("Create Template", body);

  document.getElementById("btnTplCreate").onclick = async () => {
    const err = document.getElementById("modalError");
    err.textContent = "";

    const name = val("tplName");
    const options = val("tplOptions").split("\n").map(x => x.trim()).filter(Boolean);

    if (!name) return (err.textContent = "Name gerekli.");
    if (options.length === 0) return (err.textContent = "En az 1 option gerekli.");

    try {
      await api(ADMIN_TEMPLATES, { method: "POST", body: { name, options } });
      closeModal();
      await renderAdminTemplates();
    } catch (e) {
      err.textContent = e.message;
    }
  };
}

function openTemplateEdit(id) {
  const t = (window.__templates || []).find(x => x.id === id);
  if (!t) return alert("Template not found.");

  const body = `
    <div class="grid2">
      <div style="grid-column:1/-1">
        <label>Name</label>
        <input id="tplName" value="${escapeHtml(t.name)}" />
      </div>
      <div style="grid-column:1/-1">
        <label>Options (her satır bir seçenek)</label>
        <textarea id="tplOptions" rows="8">${escapeHtml((t.options || []).join("\n"))}</textarea>
      </div>
    </div>
    <hr/>
    <div class="row">
      <button class="btn primary" id="btnTplUpdate">Update</button>
      <button class="btn" onclick="closeModal()">Cancel</button>
      <div id="modalError" class="error"></div>
    </div>
  `;

  mountModal("Edit Template", body);

  document.getElementById("btnTplUpdate").onclick = async () => {
    const err = document.getElementById("modalError");
    err.textContent = "";

    const name = val("tplName");
    const options = val("tplOptions").split("\n").map(x => x.trim()).filter(Boolean);

    if (!name) return (err.textContent = "Name gerekli.");
    if (options.length === 0) return (err.textContent = "En az 1 option gerekli.");

    try {
      await api(`${ADMIN_TEMPLATES}/${id}`, { method: "PUT", body: { name, options } });
      closeModal();
      await renderAdminTemplates();
    } catch (e) {
      err.textContent = e.message;
    }
  };
}

async function deleteTemplate(id) {
  if (!confirm("Delete template?")) return;
  await api(`${ADMIN_TEMPLATES}/${id}`, { method: "DELETE" });
  await renderAdminTemplates();
}

// =====================
// ADMIN: QUESTIONS (CRUD)
// expects GET -> [{id,text,answerTemplate:{id,name}}]  OR {answerTemplateId,name}
// POST/PUT body: { text, answerTemplateId }
// =====================
window.openQuestionCreate = openQuestionCreate;
window.openQuestionEdit = openQuestionEdit;
window.deleteQuestion = deleteQuestion;

async function renderAdminQuestions() {
  const content = el("content");
  content.innerHTML = "Loading...";

  const [questions, templates] = await Promise.all([
    api(ADMIN_QUESTIONS),
    api(ADMIN_TEMPLATES),
  ]);

  window.__questions = questions || [];
  window.__templates = templates || [];

  const rows = (questions || []).map(q => {
    const tplId = q.answerTemplate?.id || q.answerTemplateId;
    const tplName = q.answerTemplate?.name || q.answerTemplateName || q.answerTemplate?.Name || "";
    return `
      <tr>
        <td>${escapeHtml(q.text)}</td>
        <td>${escapeHtml(tplName || tplId || "")}</td>
        <td style="width:260px">
          <button class="btn" onclick="openQuestionEdit('${q.id}')">Edit</button>
          <button class="btn danger" onclick="deleteQuestion('${q.id}')">Delete</button>
        </td>
      </tr>
    `;
  }).join("");

  content.innerHTML = `
    <div class="row">
      <button class="btn primary" onclick="openQuestionCreate()">+ New Question</button>
    </div>
    <hr/>
    <table class="table">
      <thead><tr><th>Text</th><th>Template</th><th></th></tr></thead>
      <tbody>${rows || `<tr><td colspan="3" class="muted">No questions</td></tr>`}</tbody>
    </table>
    <div id="modalHost"></div>
  `;
}

function templateSelectHtml(selectedId) {
  const templates = window.__templates || [];
  if (templates.length === 0) return `<div class="error">Önce template oluşturman lazım.</div>`;

  const opts = templates.map(t => {
    const sel = (t.id === selectedId) ? "selected" : "";
    return `<option value="${t.id}" ${sel}>${escapeHtml(t.name)}</option>`;
  }).join("");

  return `<select id="qTpl">${opts}</select>`;
}

function openQuestionCreate() {
  const body = `
    <div class="grid2">
      <div style="grid-column:1/-1">
        <label>Text</label>
        <input id="qText" />
      </div>
      <div style="grid-column:1/-1">
        <label>Answer Template</label>
        ${templateSelectHtml("")}
      </div>
    </div>
    <hr/>
    <div class="row">
      <button class="btn primary" id="btnQCreate">Create</button>
      <button class="btn" onclick="closeModal()">Cancel</button>
      <div id="modalError" class="error"></div>
    </div>
  `;

  mountModal("Create Question", body);

  document.getElementById("btnQCreate").onclick = async () => {
    const err = document.getElementById("modalError");
    err.textContent = "";

    const text = val("qText");
    const answerTemplateId = val("qTpl");

    if (!text) return (err.textContent = "Text gerekli.");
    if (!answerTemplateId) return (err.textContent = "Template seç.");

    try {
      await api(ADMIN_QUESTIONS, { method: "POST", body: { text, answerTemplateId } });
      closeModal();
      await renderAdminQuestions();
    } catch (e) {
      err.textContent = e.message;
    }
  };
}

function openQuestionEdit(id) {
  const q = (window.__questions || []).find(x => x.id === id);
  if (!q) return alert("Question not found.");

  const selectedTplId = q.answerTemplate?.id || q.answerTemplateId || "";

  const body = `
    <div class="grid2">
      <div style="grid-column:1/-1">
        <label>Text</label>
        <input id="qText" value="${escapeHtml(q.text)}" />
      </div>
      <div style="grid-column:1/-1">
        <label>Answer Template</label>
        ${templateSelectHtml(selectedTplId)}
      </div>
    </div>
    <hr/>
    <div class="row">
      <button class="btn primary" id="btnQUpdate">Update</button>
      <button class="btn" onclick="closeModal()">Cancel</button>
      <div id="modalError" class="error"></div>
    </div>
  `;

  mountModal("Edit Question", body);

  document.getElementById("btnQUpdate").onclick = async () => {
    const err = document.getElementById("modalError");
    err.textContent = "";

    const text = val("qText");
    const answerTemplateId = val("qTpl");

    if (!text) return (err.textContent = "Text gerekli.");
    if (!answerTemplateId) return (err.textContent = "Template seç.");

    try {
      await api(`${ADMIN_QUESTIONS}/${id}`, { method: "PUT", body: { text, answerTemplateId } });
      closeModal();
      await renderAdminQuestions();
    } catch (e) {
      err.textContent = e.message;
    }
  };
}

async function deleteQuestion(id) {
  if (!confirm("Delete question?")) return;
  await api(`${ADMIN_QUESTIONS}/${id}`, { method: "DELETE" });
  await renderAdminQuestions();
}

// =====================
// ADMIN: SURVEYS (List + Create + Delete)
// expects survey list items at GET /api/admin/surveys
// POST body: { title, description, startDate, endDate, isActive, questionIdsInOrder:[Guid], assignedUserIds:[Guid] }
// =====================
window.openSurveyCreate = openSurveyCreate;
window.deleteSurvey = deleteSurvey;

async function renderAdminSurveys() {
  const content = el("content");
  content.innerHTML = "Loading...";

  const [surveys, users, questions] = await Promise.all([
    api(ADMIN_SURVEYS),
    api(ADMIN_USERS),
    api(ADMIN_QUESTIONS),
  ]);

  window.__users = users || [];
  window.__questions = questions || [];
  window.__surveys = surveys || [];

  const rows = (surveys || []).map(s => `
    <tr>
      <td>${escapeHtml(s.title)}</td>
      <td>${new Date(s.startDate).toLocaleString()}</td>
      <td>${new Date(s.endDate).toLocaleString()}</td>
      <td>${s.isActive ? "✅" : "—"}</td>
      <td style="width:220px">
        <button class="btn danger" onclick="deleteSurvey('${s.id}')">Delete</button>
      </td>
    </tr>
  `).join("");

  content.innerHTML = `
    <div class="row">
      <button class="btn primary" onclick="openSurveyCreate()">+ New Survey</button>
    </div>
    <hr/>
    <table class="table">
      <thead>
        <tr><th>Title</th><th>Start</th><th>End</th><th>Active</th><th></th></tr>
      </thead>
      <tbody>${rows || `<tr><td colspan="5" class="muted">No surveys</td></tr>`}</tbody>
    </table>
    <div id="modalHost"></div>
  `;
}

function openSurveyCreate() {
  const users = window.__users || [];
  const questions = window.__questions || [];

  const body = `
    <div class="grid2">
      <div>
        <label>Title</label>
        <input id="svTitle" />
      </div>
      <div>
        <label>Active</label>
        <select id="svActive">
          <option value="true">true</option>
          <option value="false">false</option>
        </select>
      </div>
      <div>
        <label>Start (UTC)</label>
        <input id="svStart" placeholder="yyyy-mm-dd" />
      </div>
      <div>
        <label>End (UTC)</label>
        <input id="svEnd" placeholder="yyyy-mm-dd" />
      </div>
      <div style="grid-column:1/-1">
        <label>Description</label>
        <textarea id="svDesc" rows="3"></textarea>
      </div>
    </div>

    <hr/>

    <div class="grid2">
      <div>
        <label>Questions (order matters)</label>
        <div class="box" style="max-height:220px;overflow:auto">
          ${(questions || []).map(q => `
            <label class="opt">
              <input type="checkbox" value="${q.id}" class="svQ" />
              <span>${escapeHtml(q.text)}</span>
            </label>
          `).join("")}
        </div>
      </div>

      <div>
        <label>Assign Users</label>
        <div class="box" style="max-height:220px;overflow:auto">
          ${(users || []).filter(u => u.role === "User").map(u => `
            <label class="opt">
              <input type="checkbox" value="${u.id}" class="svU" />
              <span>${escapeHtml(u.email)}</span>
            </label>
          `).join("")}
        </div>
      </div>
    </div>

    <hr/>
    <div class="row">
      <button class="btn primary" id="btnCreateSurvey">Create</button>
      <button class="btn" onclick="closeModal()">Cancel</button>
      <div id="modalError" class="error"></div>
    </div>
  `;

  mountModal("Create Survey", body);

  // order-sensitive: checkbox click order
  const chosenQ = [];
  document.querySelectorAll(".svQ").forEach(cb => {
    cb.addEventListener("change", () => {
      const id = cb.value;
      if (cb.checked) {
        if (!chosenQ.includes(id)) chosenQ.push(id);
      } else {
        const idx = chosenQ.indexOf(id);
        if (idx >= 0) chosenQ.splice(idx, 1);
      }
    });
  });

  document.getElementById("btnCreateSurvey").onclick = async () => {
    const err = document.getElementById("modalError");
    err.textContent = "";

    const title = val("svTitle");
    const desc = val("svDesc");
    const start = val("svStart");
    const end = val("svEnd");
    const isActive = val("svActive") === "true";

    const uIds = Array.from(document.querySelectorAll(".svU:checked")).map(x => x.value);

    if (!title) return (err.textContent = "Title gerekli.");
    if (!start || !end) return (err.textContent = "Start/End gerekli.");
    if (chosenQ.length === 0) return (err.textContent = "En az 1 soru seç.");

    try {
      await api(ADMIN_SURVEYS, {
        method: "POST",
        body: {
          title,
          description: desc || null,
          startDate: start,
          endDate: end,
          isActive,
          questionIdsInOrder: chosenQ,
          assignedUserIds: uIds
        }
      });

      closeModal();
      await renderAdminSurveys();
    } catch (e) {
      err.textContent = e.message;
    }
  };
}

async function deleteSurvey(id) {
  if (!confirm("Delete survey?")) return;
  await api(`${ADMIN_SURVEYS}/${id}`, { method: "DELETE" });
  await renderAdminSurveys();
}

// =====================
// ADMIN: REPORTS
// expects completion: {assignedCount,completedCount,notCompletedCount,completed[],notCompleted[]}
// expects distribution: {totalResponses,questions:[{questionText,options:[{text,count}]}]}
// =====================
async function renderReports() {
  const content = el("content");
  content.innerHTML = "Loading...";

  const surveys = await api(ADMIN_SURVEYS);
  if (!surveys || surveys.length === 0) {
    content.innerHTML = `<div class="muted">Henüz survey yok.</div>`;
    return;
  }

  const options = surveys.map(s => `<option value="${s.id}">${escapeHtml(s.title)}</option>`).join("");

  content.innerHTML = `
    <div class="row">
      <div style="flex:1">
        <label>Survey seç</label>
        <select id="selSurvey">${options}</select>
      </div>
      <div>
        <label>&nbsp;</label>
        <button class="btn primary" id="btnLoadReport">Raporu Getir</button>
      </div>
    </div>
    <hr/>
    <div id="reportArea" class="muted">Bir survey seçip “Raporu Getir”e bas.</div>
  `;

  document.getElementById("btnLoadReport").onclick = async () => {
    const id = document.getElementById("selSurvey").value;
    await loadReport(id);
  };

  await loadReport(surveys[0].id);
}

async function loadReport(surveyId) {
  const area = document.getElementById("reportArea");
  area.innerHTML = "Loading report...";

  const completion = await api(ADMIN_REPORT_COMPLETION(surveyId));
  const dist = await api(ADMIN_REPORT_DISTRIBUTION(surveyId));

  const completedRows = (completion.completed || []).map(x => `
    <tr><td>${escapeHtml(x.email)}</td><td>${new Date(x.submittedAt).toLocaleString()}</td></tr>
  `).join("");

  const notCompletedRows = (completion.notCompleted || []).map(x => `
    <tr><td>${escapeHtml(x.email)}</td></tr>
  `).join("");

  const distBlocks = (dist.questions || []).map(q => {
    const rows = (q.options || []).map(o => `
      <tr><td>${escapeHtml(o.text)}</td><td>${o.count}</td></tr>
    `).join("");

    return `
      <div class="qblock">
        <div class="qtext">${escapeHtml(q.questionText)}</div>
        <table class="table">
          <thead><tr><th>Option</th><th>Count</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
    `;
  }).join("");

  area.innerHTML = `
    <div class="row">
      <span class="badge">Assigned: ${completion.assignedCount}</span>
      <span class="badge">Completed: ${completion.completedCount}</span>
      <span class="badge">Not Completed: ${completion.notCompletedCount}</span>
      <span class="badge">Total Responses: ${dist.totalResponses}</span>
    </div>

    <hr/>

    <h3 style="margin:0 0 8px 0;">Completed</h3>
    <table class="table">
      <thead><tr><th>Email</th><th>SubmittedAt</th></tr></thead>
      <tbody>${completedRows || `<tr><td colspan="2" class="muted">Yok</td></tr>`}</tbody>
    </table>

    <hr/>

    <h3 style="margin:0 0 8px 0;">Not Completed</h3>
    <table class="table">
      <thead><tr><th>Email</th></tr></thead>
      <tbody>${notCompletedRows || `<tr><td class="muted">Yok</td></tr>`}</tbody>
    </table>

    <hr/>

    <h3 style="margin:0 0 8px 0;">Distribution</h3>
    ${distBlocks || `<div class="muted">Henüz cevap yok.</div>`}
  `;
}

// =====================
// INIT
// =====================
(function init() {
  setLoggedInUI();
  if (state.token) {
    state.route = state.role === "Admin" ? "templates" : "mySurveys";
    buildMenu();
    render();
  } else {
    buildMenu();
    render();
  }
})();