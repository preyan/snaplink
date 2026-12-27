# SnapLink UI Spec
- **Style:** Strictly minimal monochrome (no gradients, no heavy drop shadows).
- **Layout:** Centered `max-width: 720px` container, `1px solid var(--border)` separators, generous whitespace.
- **Colors:** CSS variables in `styles.scss` (`--bg`, `--surface`, `--border`, `--text-primary`, `--text-secondary`, `--accent`, `--accent-text`, `--hover`). Light default + automatic `prefers-color-scheme: dark`.
- **Typography:** `Inter` for UI text, `JetBrains Mono` (`.mono`) for short URLs, codes, and click counts.
- **Views:** `/` (hero input, collapsible alias/expiry, search, links table, QR modal, toast) and `/analytics/:code` (3 KPI cards, monochrome 7-day bar chart, top referrers, recent clicks).
