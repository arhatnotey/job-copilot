# Job Copilot
Paste a job description, get a fit score, missing keywords, tailored resume
bullets and a cover note — built by a job seeker, for job seekers.
## Stack
ASP.NET Core 8 | Angular 17 | PostgreSQL | Gemini API | Docker | GitHub Actions
## Features
- JD parser: skills, experience, location, salary extraction
- Fit score (stack 40 / experience 20 / location 15 / notice 15 / salary 10)
- Missing-keyword report + honest gap list (no fake skills)
- Tailored bullet suggestions from your real projects
- Cover note generator
## Status: v0.1 runnable demo (web UI + .NET API)
## Run locally
docker compose up --build
API: http://localhost:5001/swagger  Web: http://localhost:4201
Built by Arhat Notey — Full Stack Developer (.NET | Angular | AI)
