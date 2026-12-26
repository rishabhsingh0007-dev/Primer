import { useState } from "react";
import { api } from "../api.js";

const demos = [
  { role: "Admin", email: "admin@primer.local", password: "Admin123!" },
  { role: "Mentor", email: "mentor@primer.local", password: "Demo1234!" },
  { role: "Mentee", email: "mentee@primer.local", password: "Demo1234!" }
];

export default function AuthScreen({ onSignedIn }) {
  const [mode, setMode] = useState("login");
  const [error, setError] = useState("");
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

  function fillDemo(account) {
    setMode("login");
    setForm({ ...form, email: account.email, password: account.password });
  }

  return (
    <div className="auth-page">
      <section className="auth-story">
        <p className="brand-kicker">Learn and Code</p>
        <h1>Primer</h1>
        <p className="lede">A mentee asks a doubt. Primer drafts from the cohort notes. A mentor then agrees, corrects, or marks the question out of scope.</p>
        <ol className="story-steps">
          <li>The mentor publishes foundation notes once.</li>
          <li>The mentee asks, including questions that go one step further.</li>
          <li>The mentee sees the draft and the mentor verdict side by side.</li>
        </ol>
      </section>
      <section className="auth-panel">
        <h2>{mode === "login" ? "Sign in" : "Create an account"}</h2>
        <p className="muted">{mode === "login" ? "Use a demo account, or your own." : "Public sign-up can create a mentee or a mentor."}</p>
        <form onSubmit={submit}>
          {mode === "register" && (
            <>
              <label>Name<input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} /></label>
              <label>Role
                <select value={form.role} onChange={(e) => setForm({ ...form, role: e.target.value })}>
                  <option value="MENTEE">Mentee</option>
                  <option value="MENTOR">Mentor</option>
                </select>
              </label>
            </>
          )}
          <label>Email<input value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} /></label>
          <label>Password<input type="password" value={form.password} onChange={(e) => setForm({ ...form, password: e.target.value })} /></label>
          {error && <p className="banner error">{error}</p>}
          <button className="primary" type="submit">{mode === "login" ? "Log in" : "Create account"}</button>
          <button className="text" type="button" onClick={() => setMode(mode === "login" ? "register" : "login")}>
            {mode === "login" ? "Need an account" : "Have an account"}
          </button>
        </form>
        <div className="demo-box">
          <p>Demo accounts</p>
          {demos.map((account) => (
            <button key={account.email} type="button" className="demo-chip" onClick={() => fillDemo(account)}>
              <strong>{account.role}</strong>
              <span>{account.email}</span>
            </button>
          ))}
        </div>
      </section>
    </div>
  );
}
