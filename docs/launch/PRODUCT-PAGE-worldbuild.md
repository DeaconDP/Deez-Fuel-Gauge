# worldbuild.io product page — Deez Fuel Gauge

> DRAFT. Placeholders: `{{PAYMENT_LINK}}`, `{{SPONSORS_LINK}}`, `{{WAITLIST_LINK}}`.

**URL slug:** `/fuel-gauge`
**Page title (`<title>`):** Deez Fuel Gauge — AI plan usage overlay for Windows & macOS
**Meta description (≤155):** Always-on-top gauge for Cursor, Codex, Claude and Gemini plan limits. Reads your local logins, no API key. Free, open source, pay what you want.
<!-- 144 chars -->
**OG image:** `hero.png` (1200×630 crop, see MEDIA-PLAN.md still #1)

---

## Deez Fuel Gauge

**Tagline:** Your AI plan limits, always on screen.

A small draggable pill that shows how much Cursor, Codex, Claude and Gemini usage you have left. Runs on Windows 10/11 and macOS 12+.

[ Download — pay what you want ]({{PAYMENT_LINK}})  [ Source on GitHub ](https://github.com/DeaconDP/Deez-Fuel-Gauge)

---

## What it shows

- **Cursor:** plan usage, model and API pools, Grok Bot allowance
- **Codex / ChatGPT:** 5-hour and weekly limits
- **Claude.ai:** 5-hour, weekly and monthly extra-usage spend
- **Gemini App:** 5-hour and weekly limits via Antigravity or Gemini CLI
- **Optional:** OpenRouter, OpenCode Zen / Go, fal.ai, xAI, OpenAI API, Anthropic Console spend; disk, CPU, GPU, RAM

## How it works

It reuses the sign-ins already on your machine (Cursor IDE, `codex login`, Claude, Antigravity / Gemini CLI) and asks each vendor for your usage. Tokens go only to that vendor. No account, no telemetry, no server of ours.

## Also in the box

- Compact mode: one row of short codes and percentages
- Quota alerts before an unused allowance resets
- Start at login, position pinning, 5-minute refresh

---

## Price

| | |
|---|---|
| **Ready-to-run download** (Windows Setup.exe, macOS universal .app) | **Pay what you want** — $0 minimum, suggested **$9** |
| **Build from source** | Free, MIT |
| **Fuel Gauge Pro** (history + burn-rate forecast, multiple accounts, macOS menu-bar mode, priority fixes) | Coming — about $19 one-time. [Join the waitlist]({{WAITLIST_LINK}}) |

[ Download ]({{PAYMENT_LINK}})  ·  [ Sponsor on GitHub ]({{SPONSORS_LINK}})

<!-- TODO: The Mac build is not notarized yet. Until it is, keep this note on the page. After notarization, replace with "Signed and notarized builds." -->
_macOS: the build isn't notarized yet; right-click → Open on first launch._

---

## Fine print

Uses undocumented vendor endpoints that may change without notice. Not affiliated with Cursor, OpenAI, Anthropic, Google or any other listed provider.
