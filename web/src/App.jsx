import { useEffect, useState } from "react";
import { api } from "./api.js";
import AuthScreen from "./screens/AuthScreen.jsx";
import AdminDesk from "./screens/AdminDesk.jsx";
import MentorDesk from "./screens/MentorDesk.jsx";
import MenteeDesk from "./screens/MenteeDesk.jsx";

export default function App() {
  const [session, setSession] = useState(() => {
    const raw = localStorage.getItem("primer-session");
    return raw ? JSON.parse(raw) : null;
  });
  const [error, setError] = useState("");
  const [notifications, setNotifications] = useState([]);

  useEffect(() => {
    if (!session) return;
    api("/api/notifications").then(setNotifications).catch((err) => setError(err.message));
  }, [session]);

  if (!session) {
    return <AuthScreen onSignedIn={setSession} />;
  }

  function signOut() {
    localStorage.clear();
    setSession(null);
    setError("");
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div>
          <p className="brand-kicker">Learn and Code</p>
          <h1>Primer</h1>
          <p className="sidebar-copy">The draft is a start. The mentor has the last word.</p>
        </div>
        <div className="sidebar-user">
          <strong>{session.name}</strong>
          <span>{roleLabel(session.role)}</span>
        </div>
        <button className="ghost" onClick={signOut}>Log out</button>
      </aside>
      <div className="workspace">
        <header className="topbar">
          <div>
            <p className="eyebrow">{roleLabel(session.role)} desk</p>
            <h2>{deskTitle(session.role)}</h2>
          </div>
          {notifications.length > 0 && (
            <div className="notice-pill">{notifications[0].text}</div>
          )}
        </header>
        {error && <p className="banner error">{error}</p>}
        {session.role === "ADMIN" && <AdminDesk setError={setError} />}
        {session.role === "MENTOR" && <MentorDesk setError={setError} />}
        {session.role === "MENTEE" && <MenteeDesk setError={setError} />}
      </div>
    </div>
  );
}

function roleLabel(role) {
  if (role === "ADMIN") return "Admin";
  if (role === "MENTOR") return "Mentor";
  return "Mentee";
}

function deskTitle(role) {
  if (role === "ADMIN") return "Cohorts, members, and reports";
  if (role === "MENTOR") return "Notes pack and verdict queue";
  return "Ask from the foundation notes";
}
