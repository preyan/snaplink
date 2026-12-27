---
name: snaplink-checkpoint
description: Verify builds, update docs/PROGRESS.md and CHANGELOG.md, and prepare a Conventional Commit. Use after completing a SnapLink phase or milestone.
---
# SnapLink Checkpoint
1. Run `dotnet build` in `src/backend` if backend files changed, and `npm run build` in `src/frontend` if frontend files changed.
2. Update `docs/PROGRESS.md` (mark completed checkboxes and update Active Phase).
3. Add a concise entry under `## [Unreleased]` in `CHANGELOG.md`.
4. Stage only clean project files (never `bin/`, `obj/`, `node_modules/`, or secrets) and suggest a Conventional Commit message (`feat:`, `fix:`, `docs:`, `chore:`).
