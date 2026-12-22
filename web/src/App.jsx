import { useEffect, useState } from "react";

const api = async (path, options = {}) => {
  const token = localStorage.getItem("primer-token");
  const response = await fetch(path, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(options.headers || {})
    }
  });
  const text = await response.text();
  const data = text ? JSON.parse(text) : null;
  if (!response.ok) throw new Error(data?.message || "Request failed");
  return data;
};

export default function App() {
  const [session, setSession] = useState(() => {
    const raw = localStorage.getItem("primer-session");
    return raw ? JSON.parse(raw) : null;
  });
  const [error, setError] = useState("");

  if (!session) {
    return <AuthScreen onSignedIn={setSession} error={error} setError={setError} />;
  }

  return (
    <main>
      <header>
        <div>
          <h1>Primer</h1>
          <p className="muted">{session.name} · {session.role}</p>
        </div>
        <button onClick={() => { localStorage.clear(); setSession(null); }}>Log out</button>
      </header>
      {error && <p className="error">{error}</p>}
      <Notifications setError={setError} />
      {session.role === "ADMIN" && <AdminDesk setError={setError} />}
      {session.role === "MENTOR" && <MentorDesk setError={setError} />}
      {session.role === "MENTEE" && <MenteeDesk setError={setError} />}
    </main>
  );
}

function AuthScreen({ onSignedIn, error, setError }) {
  const [mode, setMode] = useState("login");
  const [form, setForm] = useState({ name: "", email: "", password: "", role: "MENTEE" });

  async function submit(event) {
    event.preventDefault();
    setError("");
    try {
      if (mode === "register") {
        await api("/api/auth/register", { method: "POST", body: JSON.stringify(form) });
      }
      const session = await api("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({ email: form.email, password: form.password })
      });
      localStorage.setItem("primer-token", session.token);
      localStorage.setItem("primer-session", JSON.stringify(session));
      onSignedIn(session);
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <main>
      <h1>Primer</h1>
      <p>Ask a doubt. The draft is not the last word. The mentor is.</p>
      <form onSubmit={submit}>
        {mode === "register" && (
          <>
            <label>Name <input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} /></label>
            <label>Role
              <select value={form.role} onChange={(e) => setForm({ ...form, role: e.target.value })}>
                <option>MENTEE</option>
                <option>MENTOR</option>
              </select>
            </label>
          </>
        )}
        <label>Email <input value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} /></label>
        <label>Password <input type="password" value={form.password} onChange={(e) => setForm({ ...form, password: e.target.value })} /></label>
        {error && <p className="error">{error}</p>}
        <button type="submit">{mode === "login" ? "Log in" : "Create account"}</button>
        <button type="button" onClick={() => setMode(mode === "login" ? "register" : "login")}>
          {mode === "login" ? "Need an account" : "Have an account"}
        </button>
      </form>
    </main>
  );
}

function Notifications({ setError }) {
  const [items, setItems] = useState([]);
  useEffect(() => {
    api("/api/notifications").then(setItems).catch((err) => setError(err.message));
  }, []);
  if (items.length === 0) return null;
  return (
    <section>
      <h2>Notifications</h2>
      {items.map((item) => <p key={item.id}>{item.text}</p>)}
    </section>
  );
}

function useCohorts(setError) {
  const [cohorts, setCohorts] = useState([]);
  const [cohortId, setCohortId] = useState("");
  async function refresh() {
    try {
      const list = await api("/api/cohorts");
      setCohorts(list);
      if (!cohortId && list[0]) setCohortId(list[0].id);
    } catch (err) {
      setError(err.message);
    }
  }
  useEffect(() => { refresh(); }, []);
  return { cohorts, cohortId, setCohortId, refresh };
}

function AdminDesk({ setError }) {
  const { cohorts, refresh } = useCohorts(setError);
  const [cohort, setCohort] = useState({ name: "", description: "", startDate: "2026-12-15", endDate: "2027-03-15" });
  const [member, setMember] = useState({ cohortId: "", email: "", membershipRole: "MENTEE" });
  const [report, setReport] = useState(null);
  const [audit, setAudit] = useState([]);

  async function createCohort(event) {
    event.preventDefault();
    try {
      await api("/api/cohorts", { method: "POST", body: JSON.stringify(cohort) });
      await refresh();
    } catch (err) { setError(err.message); }
  }

  async function addMember(event) {
    event.preventDefault();
    try {
      const user = await api(`/api/users?email=${encodeURIComponent(member.email)}`);
      await api(`/api/cohorts/${member.cohortId}/members`, {
        method: "POST",
        body: JSON.stringify({ userId: user.userId, membershipRole: member.membershipRole })
      });
      await refresh();
    } catch (err) { setError(err.message); }
  }

  async function changeStatus(id, action) {
    try {
      await api(`/api/cohorts/${id}/${action}`, { method: "PATCH" });
      await refresh();
    } catch (err) { setError(err.message); }
  }

  return (
    <>
      <form onSubmit={createCohort}>
        <h2>Create cohort</h2>
        <label>Name <input value={cohort.name} onChange={(e) => setCohort({ ...cohort, name: e.target.value })} /></label>
        <label>Description <input value={cohort.description} onChange={(e) => setCohort({ ...cohort, description: e.target.value })} /></label>
        <button type="submit">Create</button>
      </form>
      <form onSubmit={addMember}>
        <h2>Add member</h2>
        <label>Cohort
          <select value={member.cohortId} onChange={(e) => setMember({ ...member, cohortId: e.target.value })}>
            <option value="">Choose</option>
            {cohorts.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
          </select>
        </label>
        <label>Email <input value={member.email} onChange={(e) => setMember({ ...member, email: e.target.value })} /></label>
        <label>Role
          <select value={member.membershipRole} onChange={(e) => setMember({ ...member, membershipRole: e.target.value })}>
            <option>MENTEE</option>
            <option>MENTOR</option>
          </select>
        </label>
        <button type="submit">Add</button>
      </form>
      <section>
        <h2>Cohorts</h2>
        {cohorts.map((item) => (
          <p key={item.id}>
            {item.name} · {item.status}
            {item.status === "DRAFT" && <button onClick={() => changeStatus(item.id, "open")}>Open</button>}
            {item.status === "OPEN" && <button onClick={() => changeStatus(item.id, "close")}>Close</button>}
            {item.status === "CLOSED" && <button onClick={() => changeStatus(item.id, "archive")}>Archive</button>}
            <button onClick={async () => { try { setReport(await api(`/api/reports/ai-wrong?cohortId=${item.id}`)); } catch (err) { setError(err.message); } }}>AI-wrong count</button>
          </p>
        ))}
        {report && <p>AI marked wrong: {report.aiWrongCount}</p>}
      </section>
      <section>
        <h2>Audit log</h2>
        <button onClick={async () => { try { setAudit(await api("/api/audit")); } catch (err) { setError(err.message); } }}>Load audit</button>
        {audit.map((item) => <p key={item.id}>{item.action} · {item.entity}</p>)}
      </section>
    </>
  );
}

function MentorDesk({ setError }) {
  const { cohorts, cohortId, setCohortId } = useCohorts(setError);
  const [notes, setNotes] = useState([]);
  const [queue, setQueue] = useState([]);
  const [note, setNote] = useState({ title: "", body: "" });
  const [selected, setSelected] = useState(null);
  const [correction, setCorrection] = useState("");

  async function load(id) {
    if (!id) return;
    setNotes(await api(`/api/cohorts/${id}/notes`));
    setQueue(await api(`/api/cohorts/${id}/questions?status=NEEDS_VERDICT`));
  }
  useEffect(() => { load(cohortId).catch((err) => setError(err.message)); }, [cohortId]);

  return (
    <>
      <label>Cohort
        <select value={cohortId} onChange={(e) => setCohortId(e.target.value)}>
          {cohorts.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
        </select>
      </label>
      <form onSubmit={async (event) => {
        event.preventDefault();
        try {
          const created = await api(`/api/cohorts/${cohortId}/notes`, { method: "POST", body: JSON.stringify(note) });
          await api(`/api/notes/${created.id}/publish`, { method: "PATCH" });
          setNote({ title: "", body: "" });
          await load(cohortId);
        } catch (err) { setError(err.message); }
      }}>
        <h2>Publish a foundation note</h2>
        <label>Title <input value={note.title} onChange={(e) => setNote({ ...note, title: e.target.value })} /></label>
        <label>Body <textarea value={note.body} onChange={(e) => setNote({ ...note, body: e.target.value })} /></label>
        <button type="submit">Publish</button>
      </form>
      <section>
        <h2>Notes</h2>
        {notes.map((item) => (
          <p key={item.id}>
            {item.title} · {item.status}
            {item.status === "PUBLISHED" && (
              <button onClick={async () => { try { await api(`/api/notes/${item.id}/archive`, { method: "PATCH" }); await load(cohortId); } catch (err) { setError(err.message); } }}>Archive</button>
            )}
          </p>
        ))}
      </section>
      <section>
        <h2>Needs verdict</h2>
        {queue.length === 0 && <p className="muted">No questions waiting.</p>}
        {queue.map((item) => (
          <button key={item.id} onClick={() => setSelected(item)}>{item.text}</button>
        ))}
        {selected && (
          <div className="split">
            <div className="card"><strong>Question</strong><p>{selected.text}</p></div>
            <div className="card"><strong>AI draft</strong><p>{selected.draft || "No draft. The provider did not answer."}</p></div>
            {!selected.draft && (
              <button onClick={async () => { try { setSelected(await api(`/api/questions/${selected.id}/draft/generate`, { method: "POST" })); } catch (err) { setError(err.message); } }}>Retry draft</button>
            )}
            <button onClick={async () => { try { await api(`/api/questions/${selected.id}/verdict`, { method: "POST", body: JSON.stringify({ type: "AGREE" }) }); setSelected(null); await load(cohortId); } catch (err) { setError(err.message); } }}>Agree</button>
            <label>Correction or remark <textarea value={correction} onChange={(e) => setCorrection(e.target.value)} /></label>
            <button onClick={async () => { try { await api(`/api/questions/${selected.id}/verdict`, { method: "POST", body: JSON.stringify({ type: "WRONG", correction }) }); setSelected(null); setCorrection(""); await load(cohortId); } catch (err) { setError(err.message); } }}>Wrong</button>
            <button onClick={async () => { try { await api(`/api/questions/${selected.id}/verdict`, { method: "POST", body: JSON.stringify({ type: "OUT_OF_SCOPE", remark: correction }) }); setSelected(null); setCorrection(""); await load(cohortId); } catch (err) { setError(err.message); } }}>Out of scope</button>
          </div>
        )}
      </section>
    </>
  );
}

function MenteeDesk({ setError }) {
  const { cohorts, cohortId, setCohortId } = useCohorts(setError);
  const [text, setText] = useState("");
  const [questions, setQuestions] = useState([]);
  const [notes, setNotes] = useState([]);
  const [editing, setEditing] = useState(null);

  async function load(id) {
    if (!id) return;
    setNotes(await api(`/api/cohorts/${id}/notes`));
    setQuestions(await api(`/api/cohorts/${id}/questions`));
  }
  useEffect(() => { load(cohortId).catch((err) => setError(err.message)); }, [cohortId]);

  return (
    <>
      <label>Cohort
        <select value={cohortId} onChange={(e) => setCohortId(e.target.value)}>
          {cohorts.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
        </select>
      </label>
      <section>
        <h2>Foundation notes</h2>
        {notes.length === 0 && <p className="muted">No published notes yet.</p>}
        {notes.map((item) => <article key={item.id}><strong>{item.title}</strong><p>{item.body}</p></article>)}
      </section>
      <form onSubmit={async (event) => {
        event.preventDefault();
        try {
          await api(`/api/cohorts/${cohortId}/questions`, { method: "POST", body: JSON.stringify({ text }) });
          setText("");
          await load(cohortId);
        } catch (err) { setError(err.message); }
      }}>
        <h2>Ask a question</h2>
        <textarea value={text} onChange={(e) => setText(e.target.value)} />
        <button type="submit">Ask</button>
      </form>
      <section>
        <h2>Your threads</h2>
        {questions.map((item) => (
          <article key={item.id} className="card">
            <p>{item.text}</p>
            <p className="muted">{item.status}</p>
            {item.status === "NEEDS_VERDICT" && (
              editing === item.id ? (
                <form onSubmit={async (event) => {
                  event.preventDefault();
                  try {
                    await api(`/api/questions/${item.id}`, { method: "PUT", body: JSON.stringify({ text }) });
                    setEditing(null);
                    setText("");
                    await load(cohortId);
                  } catch (err) { setError(err.message); }
                }}>
                  <textarea value={text} onChange={(e) => setText(e.target.value)} />
                  <button type="submit">Save edit</button>
                </form>
              ) : (
                <button onClick={() => { setEditing(item.id); setText(item.text); }}>Edit question</button>
              )
            )}
            {item.verdict && (
              <div className="split">
                <div><strong>AI draft</strong><p>{item.draft || "No draft"}</p></div>
                <div><strong>Mentor</strong><p>{item.verdict}</p><p>{item.correction || item.remark}</p></div>
              </div>
            )}
          </article>
        ))}
      </section>
    </>
  );
}
