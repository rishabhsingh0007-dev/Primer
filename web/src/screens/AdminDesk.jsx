import { useState } from "react";
import { api } from "../api.js";
import { statusClass, useCohorts } from "../hooks.js";

export default function AdminDesk({ setError }) {
  const { cohorts, refresh } = useCohorts(setError);
  const [cohort, setCohort] = useState({ name: "", description: "", startDate: "2026-12-15", endDate: "2027-03-15" });
  const [member, setMember] = useState({ cohortId: "", email: "", membershipRole: "MENTEE" });
  const [report, setReport] = useState(null);
  const [audit, setAudit] = useState([]);
  const [disableEmail, setDisableEmail] = useState("");

  async function createCohort(event) {
    event.preventDefault();
    try {
      await api("/api/cohorts", { method: "POST", body: JSON.stringify(cohort) });
      setCohort({ ...cohort, name: "", description: "" });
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

  function statusAction(status) {
    if (status === "DRAFT") return { label: "Open", action: "open" };
    if (status === "OPEN") return { label: "Close", action: "close" };
    if (status === "CLOSED") return { label: "Archive", action: "archive" };
    return null;
  }

  return (
    <div className="grid-2">
      <form className="panel" onSubmit={createCohort}>
        <h3>Create cohort</h3>
        <label>Name<input value={cohort.name} onChange={(e) => setCohort({ ...cohort, name: e.target.value })} /></label>
        <label>Description<input value={cohort.description} onChange={(e) => setCohort({ ...cohort, description: e.target.value })} /></label>
        <button className="primary" type="submit">Create draft cohort</button>
      </form>
      <form className="panel" onSubmit={addMember}>
        <h3>Add member</h3>
        <label>Cohort
          <select value={member.cohortId} onChange={(e) => setMember({ ...member, cohortId: e.target.value })}>
            <option value="">Choose a cohort</option>
            {cohorts.filter((item) => item.status !== "ARCHIVED").map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
          </select>
        </label>
        <label>Email<input value={member.email} onChange={(e) => setMember({ ...member, email: e.target.value })} /></label>
        <label>Role
          <select value={member.membershipRole} onChange={(e) => setMember({ ...member, membershipRole: e.target.value })}>
            <option value="MENTEE">Mentee</option>
            <option value="MENTOR">Mentor</option>
          </select>
        </label>
        <button className="primary" type="submit">Add to cohort</button>
      </form>
      <form className="panel" onSubmit={async (event) => {
        event.preventDefault();
        try {
          const user = await api(`/api/users?email=${encodeURIComponent(disableEmail)}`);
          await api(`/api/users/${user.userId}/disable`, { method: "PATCH" });
          setDisableEmail("");
        } catch (err) { setError(err.message); }
      }}>
        <h3>Disable a user</h3>
        <label>Email<input value={disableEmail} onChange={(e) => setDisableEmail(e.target.value)} /></label>
        <button className="secondary" type="submit">Disable account</button>
      </form>
      <section className="panel span-2">
        <div className="panel-head">
          <h3>Cohorts</h3>
          {report && <p className="muted">Needs verdict: {report.needsVerdictCount}. AI marked wrong: {report.aiWrongCount}. Out of scope: {report.outOfScopeCount}.</p>}
          {report?.mentorWorkload?.length > 0 && (
            <p className="muted">Mentor verdicts: {report.mentorWorkload.map((item) => `${item.name} ${item.verdictCount}`).join(", ")}</p>
          )}
        </div>
        <div className="stack">
          {cohorts.filter((item) => item.status !== "ARCHIVED").map((item) => {
            const next = statusAction(item.status);
            return (
              <article key={item.id} className="cohort-row">
                <div>
                  <strong>{item.name}</strong>
                  <p className="muted">{item.description}</p>
                </div>
                <span className={statusClass(item.status)}>{item.status}</span>
                {next ? (
                  <button className="secondary" onClick={() => changeStatus(item.id, next.action)}>{next.label}</button>
                ) : (
                  <span />
                )}
                <button className="secondary" onClick={async () => { try { setReport(await api(`/api/reports/cohort?cohortId=${item.id}`)); } catch (err) { setError(err.message); } }}>Cohort report</button>
              </article>
            );
          })}
        </div>
      </section>
      <section className="panel span-2">
        <div className="panel-head">
          <h3>Audit log</h3>
          <button className="primary" onClick={async () => { try { setAudit(await api("/api/audit")); } catch (err) { setError(err.message); } }}>Load audit</button>
        </div>
        {audit.length === 0 && <p className="muted">Load the log to see question, draft, and verdict events.</p>}
        <div className="stack">
          {audit.map((item) => (
            <p key={item.id} className="audit-row"><strong>{item.action}</strong><span>{item.entity}</span></p>
          ))}
        </div>
      </section>
    </div>
  );
}
