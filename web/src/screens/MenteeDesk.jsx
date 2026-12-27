import { useEffect, useState } from "react";
import { api } from "../api.js";
import { statusClass, useCohorts } from "../hooks.js";

export default function MenteeDesk({ setError }) {
  const { cohorts, cohortId, setCohortId } = useCohorts(setError);
  const [text, setText] = useState("");
  const [editText, setEditText] = useState("");
  const [questions, setQuestions] = useState([]);
  const [notes, setNotes] = useState([]);
  const [editing, setEditing] = useState(null);
  const [asking, setAsking] = useState(false);

  async function load(id) {
    if (!id) return;
    setNotes(await api(`/api/cohorts/${id}/notes`));
    setQuestions(await api(`/api/cohorts/${id}/questions`));
  }

  useEffect(() => { load(cohortId).catch((err) => setError(err.message)); }, [cohortId]);

  return (
    <>
      <div className="toolbar">
        <label>Cohort
          <select value={cohortId} onChange={(e) => setCohortId(e.target.value)}>
            {cohorts.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
          </select>
        </label>
      </div>
      <div className="grid-2">
        <section className="panel">
          <h3>Foundation notes</h3>
          {notes.length === 0 && <p className="muted">No published notes yet.</p>}
          <div className="stack">
            {notes.map((item) => (
              <article key={item.id} className="note-card">
                <strong>{item.title}</strong>
                <p>{item.body}</p>
              </article>
            ))}
          </div>
        </section>
        <form className="panel" onSubmit={async (event) => {
          event.preventDefault();
          if (asking || !text.trim()) return;
          setAsking(true);
          setError("");
          try {
            await api(`/api/cohorts/${cohortId}/questions`, { method: "POST", body: JSON.stringify({ text }) });
            setText("");
            await load(cohortId);
          } catch (err) { setError(err.message); }
          finally { setAsking(false); }
        }}>
          <h3>Ask a question</h3>
          <p className="muted">Ask in your own words. A copied line from the notes is less useful than a real doubt.</p>
          <textarea value={text} onChange={(e) => setText(e.target.value)} placeholder="What should I check first if I get a 404?" disabled={asking} />
          <button className="primary" type="submit" disabled={asking}>{asking ? "Writing draft..." : "Ask"}</button>
          {asking && (
            <p className="ask-wait" role="status">
              <span className="spinner" aria-hidden="true" />
              Primer is writing a first draft from the foundation notes. This can take a little while. The mentor still gives the final verdict.
            </p>
          )}
        </form>
      </div>
      <section className="panel">
        <h3>Your threads</h3>
        {questions.length === 0 && <p className="muted">No questions yet.</p>}
        <div className="stack">
          {questions.map((item) => (
            <article key={item.id} className="thread">
              <div className="panel-head">
                <strong>{item.text}</strong>
                <span className={statusClass(item.status)}>{item.status.replaceAll("_", " ")}</span>
              </div>
              {item.status === "NEEDS_VERDICT" && (
                editing === item.id ? (
                  <form onSubmit={async (event) => {
                    event.preventDefault();
                    try {
                      await api(`/api/questions/${item.id}`, { method: "PUT", body: JSON.stringify({ text: editText }) });
                      setEditing(null);
                      setEditText("");
                      await load(cohortId);
                    } catch (err) { setError(err.message); }
                  }}>
                    <textarea value={editText} onChange={(e) => setEditText(e.target.value)} />
                    <button className="primary" type="submit">Save edit</button>
                  </form>
                ) : (
                  <>
                    <p className="muted">Waiting for the mentor. The draft stays hidden until the verdict.</p>
                    <button className="secondary" onClick={() => { setEditing(item.id); setEditText(item.text); }}>Edit question</button>
                  </>
                )
              )}
              {item.verdict && (
                <div className="split">
                  <div className="card draft">
                    <p className="eyebrow">AI draft</p>
                    <p>{item.draft || "No draft"}</p>
                  </div>
                  <div className="card verdict">
                    <p className="eyebrow">Mentor verdict</p>
                    <p><strong>{verdictLabel(item.verdict)}</strong></p>
                    <p>{verdictDetail(item)}</p>
                  </div>
                </div>
              )}
            </article>
          ))}
        </div>
      </section>
    </>
  );
}

function verdictLabel(verdict) {
  if (verdict === "OUTOFSCOPE" || verdict === "OUT_OF_SCOPE") return "OUT OF SCOPE";
  return String(verdict || "").replaceAll("_", " ");
}

function verdictDetail(item) {
  if (item.correction) return item.correction;
  if (item.remark) return item.remark;
  if (item.verdict === "AGREE") return "The mentor accepted the draft.";
  if (item.verdict === "OUTOFSCOPE" || item.verdict === "OUT_OF_SCOPE") return "The mentor marked this out of scope.";
  return "The mentor posted a verdict.";
}
