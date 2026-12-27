# Primer

AI answers first. Mentors have the final say. Foundation notes are uploaded once for the group.

Primer is a mentorship app. A mentee asks a doubt. An AI model writes a first draft from that group's notes. A mentor then decides whether that draft is good enough. The mentee sees both answers side by side. ChatGPT answers and forgets. Primer keeps the mentor's decision, and it records when the AI was wrong.

## Who uses it

- **Mentee** — asks doubts, including questions that go one step beyond the notes. Sees the AI draft and the mentor's decision.
- **Mentor** — publishes the foundation notes once, then reviews each draft: Agree, Wrong, or Out of scope.
- **Admin** — creates the group, decides who belongs in it, and can see reports.

## What a group contains

A **cohort** is one mentorship group. People outside that group cannot see its questions.

**Foundation notes** are the basics for that group (for example HTTP, APIs, data). The mentor uploads them once. They are the context the AI uses. The mentor does not attach a note to every answer.

## What happens when someone asks

1. The mentee posts a question.
2. AI writes a draft from that group's published notes. The draft is not the official answer yet.
3. The mentor reads the draft and chooses:
   - **Agree** — the draft is good enough.
   - **Wrong** — the mentor writes a short correction. Primer counts this as an AI mistake.
   - **Out of scope** — the topic is outside the current notes. The mentor can still leave a short remark or a short answer, for example "we will cover this next session."
4. The mentee sees a **split view**: what AI said, and what the mentor decided.

If the AI call fails, the question still waits for the mentor. The mentor can still answer.

## What this is not

Primer does not replace ChatGPT. It does not search the public web for answers, and it is not a job board or a helpdesk. The official answer is the mentor's verdict, not the raw model output.

## Run locally

1. Create a Postgres database named `primer`.
2. Copy `src/Primer.Api/appsettings.json` to `src/Primer.Api/appsettings.Development.local.json` and put your Postgres password in the connection string. That local file is not committed.
3. Start the API from the repo root: `dotnet run --project src/Primer.Api/Primer.Api.csproj --urls http://localhost:5164`
4. Start the web app: `cd web` then `node .\node_modules\vite\bin\vite.js --host localhost --port 5173`
5. Open `http://localhost:5173`. Seeded admin: `admin@primer.local` / `Admin123!`. Demo mentor: `mentor@primer.local` / `Demo1234!`. Demo mentee: `mentee@primer.local` / `Demo1234!`.
6. API document: `http://localhost:5164/openapi/v1.json`. Docs UI: `http://localhost:5164/scalar`.

The default draft source is Notes. It writes a first draft from the cohort's published notes, so the mentor queue works without any model.

To use a free local model, install Ollama, pull `llama3.2`, and in `appsettings.Development.local.json` set:

```json
"Ai": {
  "Provider": "Ollama",
  "OllamaBaseUrl": "http://localhost:11434",
  "OllamaModel": "llama3.2"
}
```

That path needs no API key, no account, and no paid service. If Ollama is not running, the question still waits for the mentor.
