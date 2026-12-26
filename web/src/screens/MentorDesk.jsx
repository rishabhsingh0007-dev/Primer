import { useEffect, useState } from "react";
import { api } from "../api.js";
import { statusClass, useCohorts } from "../hooks.js";

export default function MentorDesk({ setError }) {
  const { cohorts, cohortId, setCohortId } = useCohorts(setError);
  const [notes, setNotes] = useState([]);
  const [queue, setQueue] = useState([]);
  const [note, setNote] = useState({ title: "", body: "" });
  const [selected, setSelected] = useState(null);
  const [correction, setCorrection] = useState("");
  const [shortAnswer, setShortAnswer] = useState("");
  const [editingNote, setEditingNote] = useState(null);
  const [savingVerdict, setSavingVerdict] = useState(false);

  async function load(id) {
    if (!id) return;
    setNotes(await api(`/api/cohorts/${id}/notes`));
    setQueue(await api(`/api/cohorts/${id}/questions?status=NEEDS_VERDICT`));
  }

  useEffect(() => { load(cohortId).catch((err) => setError(err.message)); }, [cohortId]);

  async function verdict(type) {
    if (!selected || savingVerdict) return;
    setSavingVerdict(true);
    setError("");
    try {
      const body = type === "WRONG"
        ? { type, correction }
        : type === "OUT_OF_SCOPE"
          ? { type, remark: correction, shortAnswer }
          : { type };
      await api(`/api/questions/${selected.id}/verdict`, { method: "POST", body: JSON.stringify(body) });
      setSelected(null);
      setCorrection("");
      setShortAnswer("");
      await load(cohortId);
    } catch (err) { setError(err.message); }
    finally { setSavingVerdict(false); }
  }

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
        <form className="panel" onSubmit={async (event) => {
          event.preventDefault();
          try {
            const created = await api(`/api/cohorts/${cohortId}/notes`, { method: "POST", body: JSON.stringify(note) });
            await api(`/api/notes/${created.id}/publish`, { method: "PATCH" });
            setNote({ title: "", body: "" });
            await load(cohortId);
          } catch (err) { setError(err.message); }
        }}>
          <h3>Publish a foundation note</h3>
          <label>Title<input value={note.title} onChange={(e) => setNote({ ...note, title: e.target.value })} /></label>
          <label>Body<textarea value={note.body} onChange={(e) => setNote({ ...note, body: e.target.value })} /></label>
          <button className="primary" type="submit">Publish note</button>
        </form>
        <section className="panel">
          <h3>Notes pack</h3>
          {notes.length === 0 && <p className="muted">No notes yet.</p>}
          <div className="stack">
            {notes.map((item) => (
              <article key={item.id} className="note-card">
                <div className="panel-head">
                  <strong>{item.title}</strong>
                  <span className={statusClass(item.status)}>{item.status}</span>
                </div>
                {editingNote?.id === item.id ? (
                  <form onSubmit={async (event) => {
                    event.preventDefault();
                    try {
                      await api(`/api/notes/${item.id}`, { method: "PUT", body: JSON.stringify({ title: editingNote.title, body: editingNote.body }) });
                      setEditingNote(null);
                      await load(cohortId);
                    } catch (err) { setError(err.message); }
                  }}>
                    <label>Title<input value={editingNote.title} onChange={(e) => setEditingNote({ ...editingNote, title: e.target.value })} /></label>
                    <label>Body<textarea value={editingNote.body} onChange={(e) => setEditingNote({ ...editingNote, body: e.target.value })} /></label>
                    <button className="primary" type="submit">Save note</button>
                  </form>
                ) : (
                  <p>{item.body}</p>
                )}
                <div className="row-actions">
                  {item.status !== "ARCHIVED" && editingNote?.id !== item.id && (
                    <button className="secondary" onClick={() => setEditingNote({ id: item.id, title: item.title, body: item.body })}>Edit note</button>
                  )}
                  {item.status === "PUBLISHED" && (
                    <button className="secondary" onClick={async () => { try { await api(`/api/notes/${item.id}/archive`, { method: "PATCH" }); await load(cohortId); } catch (err) { setError(err.message); } }}>Archive</button>
                  )}
                </div>
              </article>
            ))}
          </div>
        </section>
      </div>
      <section className="panel">
        <h3>Needs verdict</h3>
        {queue.length === 0 && <p className="muted">No questions waiting.</p>}
        <div className="queue">
          {queue.map((item) => (
            <button key={item.id} className={selected?.id === item.id ? "queue-item active" : "queue-item"} onClick={() => setSelected(item)}>
              {item.text}
            </button>
          ))}
        </div>
        {selected && (
          <div className="review">
            <div className="split">
              <article className="card">
                <p className="eyebrow">Question</p>
                <p>{selected.text}</p>
              </article>
              <article className="card draft">
                <p className="eyebrow">AI draft</p>
                <p>{selected.draft || "No draft. The provider did not answer."}</p>
              </article>
            </div>
            {!selected.draft && (
              <button className="secondary" onClick={async () => { try { setSelected(await api(`/api/questions/${selected.id}/draft/generate`, { method: "POST" })); } catch (err) { setError(err.message); } }}>Retry draft</button>
            )}
            <label>Correction or remark<textarea value={correction} onChange={(e) => setCorrection(e.target.value)} /></label>
            <label>Short answer, if out of scope<textarea value={shortAnswer} onChange={(e) => setShortAnswer(e.target.value)} placeholder="Optional hint. The mentor is not blocked if this stays empty." /></label>
            <div className="row-actions">
              <button className="primary" disabled={savingVerdict} onClick={() => verdict("AGREE")}>Agree</button>
              <button className="danger" disabled={savingVerdict} onClick={() => verdict("WRONG")}>Wrong</button>
              <button className="secondary" disabled={savingVerdict} onClick={() => verdict("OUT_OF_SCOPE")}>Out of scope</button>
            </div>
          </div>
        )}
      </section>
    </>
  );
}
