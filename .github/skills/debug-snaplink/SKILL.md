---
name: debug-snaplink
description: Verify and debug the SnapLink full-stack app (.NET 10 API with Swagger and Angular frontend on Chrome port 9222). Use when testing endpoints, UI, or fixing runtime bugs.
---
# Debug SnapLink
1. Start the backend using the `.NET 10: SnapLink.Api (Launch)` configuration in `.vscode/launch.json`, which opens `/swagger`.
2. Verify `GET /health` returns HTTP 200.
3. For frontend debugging, use `Angular: Launch Chrome (http://localhost:4200)` with `--remote-debugging-port=9222`.
4. Check `docs/UI_SPEC.md` when inspecting monochrome styling and Tailwind classes.
