# Job Copilot
Paste a job description, check how many of your listed skills it mentions.
Built by a job seeker, for job seekers.

## Status: v0.1 demo
What works today:
- Static web demo (`src/job-copilot-web/index.html`): paste a JD + your skills,
  get matched / not-mentioned skills. Runs in the browser, no API key.
- ASP.NET Core 8 API (`src/JobCopilot.Api`): `POST /api/fit` keyword-overlap score.

Not built yet (roadmap): Angular UI, PostgreSQL, Gemini extraction,
tailored bullets, cover-note generator, weighted fit score.

## Run locally
docker compose up --build
Web: http://localhost:4201  API: http://localhost:5001/api/fit (POST)

Built by Arhat Notey — Full Stack Developer (.NET | Angular | AI)
