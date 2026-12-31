# Media plan — Deez Fuel Gauge

> DRAFT shot list for README, landing page, worldbuild.io and launch posts.

## Rules (all shots)

1. **Crop to the app only.** The pill and, where needed, a strip of plain desktop around it. No menu bar, taskbar, dock, other windows, browser tabs or file paths.
2. **Nothing private in frame.** No tokens, API keys, emails, account or team names, org IDs, team UUIDs, or billing amounts that are yours. Settings panels showing key fields must show them empty or masked.
3. **Use demo data or blur.** Preferred: a demo account or edited values that look realistic (e.g. Cursor 42%, Codex 5h 18%, Claude weekly 63%). If you capture real data, blur every number that's a dollar amount and every label that names an account. Don't blur percent bars; they're the point.
4. **Dark and light.** Capture every still on both a dark and a light desktop (plain solid or subtle gradient wallpaper, no personal photos). The GIF uses the dark desktop.
5. **Retina / 2×.** Capture at 2× and export at the listed size so text is sharp.
6. **No debug overlays**, no error states (`—` bars) unless the shot is about them.
7. Check every frame of the GIF before publishing, not just the first.

## Hero GIF — `docs/screenshots/demo.gif`

- **Length:** ≤ 8 s, loops cleanly
- **Size:** ≤ 5 MB, 960 px wide (shown at 480), 15–20 fps
- **Framing:** pill in the centre of a ~960×600 crop of a dark desktop

| Time | Frame |
|------|-------|
| 0.0–1.0 s | Full overlay at rest: Cursor, Codex, Claude.ai, Gemini bars visible. |
| 1.0–2.5 s | Cursor drags the pill a short way to the right; it settles. |
| 2.5–3.5 s | Click the refresh (↻) icon; bars update (values move a few percent). |
| 3.5–5.5 s | Right-click → **Compact mode**; pill shrinks to one row: `C 42%  CX 18%  CL 63%  GM 30%`. |
| 5.5–7.0 s | Hover the compact pill; it expands to the full layout. |
| 7.0–8.0 s | Back to compact at rest (loop point). |

<!-- TODO: confirm the hover-expand behaviour in compact mode before recording (CompactHoverController exists; check it looks like this on both OSes). -->

**Capture tools**

- **macOS:** [Kap](https://getkap.co) (free, exports GIF with fps/size control) or CleanShot X. Then `gifski` for a smaller file if needed.
- **Windows:** [ScreenToGif](https://www.screentogif.com) (free, crop + frame editor + GIF export).
- Optimise: `gifski --fps 15 --width 960 -o demo.gif frames/*.png`, or `gifsicle -O3 --lossy=40`.

## Stills

All at 2×, exported as PNG, dark + light variants (`-dark.png` / `-light.png`).

| # | File | Framing | Shows |
|---|------|---------|-------|
| 1 | `hero.png` | Pill centred, 1200×630 crop (works as OG image), ~25% padding of desktop around it | Full overlay with Cursor (+ breakdown: Cursor Models, Cursor API), Codex 5h/weekly, Claude.ai 5h/weekly, Gemini App |
| 2 | `compact.png` | Tight crop, 800×200, pill centred | Compact mode row with 4–6 codes (`C`, `CM`, `CX`, `CL`, `GM`, `OR`). Must match the README abbreviations table. |
| 3 | `settings.png` | Pill + open settings panel, 1200×900 | Settings with one provider expanded showing **Easy setup** and **Test** buttons. Key fields empty or masked; no account names. |
| 4 | `alert.png` | Pill, 1200×630, crop around header | Quota alert: ⚠ badge in the header and the "N quotas expiring soon" summary, tooltip open listing e.g. "Cursor plan: 40% used · resets in 3 days". Use demo values. |

Optional fifth still: system bars (disk / CPU / GPU / RAM) under the provider bars, for the "also does" section.

## Delivery

- Put files in `docs/screenshots/`. README references them via the pinned jsdelivr URL: after committing, update the commit hash in the URLs.
- Keep originals (uncompressed PNG / raw recording) out of Git.
