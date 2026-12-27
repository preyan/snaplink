# SnapLink UI Spec
- **Style:** Strictly minimal monochrome (no gradients, no heavy drop shadows).
- **Styling Stack:** **Tailwind CSS** paired with CSS variables in `styles.scss` (`--bg`, `--surface`, `--border`, `--text-primary`, `--text-secondary`, `--accent`, `--accent-text`, `--hover`). Light default + automatic `prefers-color-scheme: dark`.
- **Layout:** Centered `max-w-[720px]` container, `1px` borders (`border-zinc-200 dark:border-zinc-800`), generous whitespace.
- **Typography:** `Inter` for UI text, `JetBrains Mono` (`font-mono`) for short URLs, codes, and click counts.
- **Views:** `/` (hero input, collapsible alias/expiry, search, links table, QR modal, toast) and `/analytics/:code` (3 KPI cards, monochrome 7-day bar chart, top referrers, recent clicks).
- **Best Practices:** Accessible `aria-label` attributes on icon buttons, clear focus rings, loading skeletons/empty states, and graceful inline error states.
