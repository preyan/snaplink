---
applyTo: "src/backend/**/*.cs"
---
- Use C# file-scoped namespaces, primary constructors where clean, and async/await with `CancellationToken` on DB calls.
- Return proper HTTP status codes (`201 Created`, `302 Redirect`, `400 Bad Request`, `404 Not Found`, `410 Gone`).
