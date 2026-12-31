# Deez Fuel Gauge

**See how much Cursor, Codex, Claude and Gemini you have left without opening a billing page.**

<p align="center">
  <img src="https://cdn.jsdelivr.net/gh/DeaconDP/Deez-Fuel-Gauge@610e4a40be071f8ec31139429ac307463ea1ebb6/docs/screenshots/hero.png" alt="Deez Fuel Gauge overlay showing Cursor, Codex and Claude usage bars" width="480" />
</p>

<!-- TODO: add docs/screenshots/demo.gif (≤8s, ≤5MB, see docs/launch/MEDIA-PLAN.md), then uncomment:
<p align="center">
  <img src="docs/screenshots/demo.gif" alt="Deez Fuel Gauge: drag, refresh, switch to compact mode" width="480" />
</p>
-->

![License: MIT](https://img.shields.io/badge/license-MIT-blue)
![Platform: Windows · macOS](https://img.shields.io/badge/platform-Windows%20%7C%20macOS-informational)

A small always-on-top pill for **Windows 10/11** and **macOS 12+**. It reads your existing local logins (Cursor IDE, Codex CLI, Claude, Antigravity / Gemini CLI) and shows remaining plan usage as bars. No Cursor API key needed. Free and open source.

## Download

**Ready-to-run builds**: Windows `Setup.exe` and a universal macOS `.app`, from worldbuild.io. **Pay what you want, $0 is fine** (suggested $9):

→ **{{PAYMENT_LINK}}**

<!-- TODO: once the Mac build is notarized, change the line below to "signed & notarized". Until then don't claim notarization. -->
The macOS build is not notarized yet. On first launch, right-click → **Open**.

**Build from source** (always free): see [Quick start](#quick-start-from-source).

## Quick start (from source)

**Requirements:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Cursor IDE signed in on the same user profile.

| Platform | File |
|----------|------|
| Windows | Double-click **`run.bat`** |
| macOS | Double-click **`run.command`** |

This rebuilds from the folder and launches the widget. On Windows, a missing SDK installs to `%USERPROFILE%\.dotnet` via Microsoft's `dotnet-install.ps1` (no admin). On macOS the launcher opens the download page. If **`Deez Fuel Gauge.app`** is blocked after the first build, right-click → **Open**. macOS failures log to `~/Library/Logs/DeezFuelGauge/setup.log`.

## Features

- **Cursor plan usage** from your local IDE login, with optional breakdown (Cursor Models / Auto pool, Cursor API pool, OpenAI / Claude / Gemini via Cursor) and **Grok Bot** allowance
- **Subscription limits:** Codex / ChatGPT (5h + weekly), Claude.ai Pro/Max (5h, weekly, monthly extra-usage spend), Gemini App via Antigravity or Gemini CLI (5h + weekly)
- **Optional API spend / credits:** OpenRouter, OpenCode Zen / Go, fal.ai, xAI, OpenAI API, Anthropic Console
- **Optional system bars:** disk drives, CPU, GPU, RAM, CPU temperature
- **Compact (mini) mode:** one short row of codes and percentages (table below)
- **Quota alerts:** a ⚠ badge when a quota is about to reset with a lot left unused (default: under 75% used within 7 days of reset), so you can use it before it's gone
- **Easy setup** per provider: checks local auth, runs connection tests, opens the right login page
- Draggable, position saved and pinnable; refreshes every 5 minutes; right-click for Refresh / Compact mode / Quit
- Start at login (Windows Run entry / macOS login item)
- API keys you add are stored encrypted under the settings folder, never in `settings.json`

Provider details and auth setup: **[docs/providers.md](docs/providers.md)**.

## Compact mode abbreviations

When compact (mini) mode is on, each enabled source shows as a short code plus percent (or `—` if disconnected):

| Abbr | Meaning |
|------|---------|
| **C** | Cursor plan (overall) |
| **CM** | Cursor Models (Auto pool, when breakdown is on) |
| **CA** | Cursor API pool (when breakdown is on) |
| **CO** | OpenAI via Cursor |
| **CC** | Claude via Cursor |
| **CG** | Gemini via Cursor |
| **CX** | Codex / ChatGPT limits |
| **OA** | OpenAI API |
| **CL** | Claude.ai Pro limits |
| **AC** | Claude API Console |
| **GM** | Gemini App (Antigravity) |
| **OR** | OpenRouter |
| **OZ** | OpenCode Zen |
| **OG** | OpenCode Go |
| **FA** | fal.ai credits |
| **XA** | xAI credits |
| **GB** | Grok Bot |

## Privacy: how it reads usage

- **Cursor:** reads `cursorAuth/accessToken` from Cursor's local `state.vscdb` and calls Cursor's own usage API with it. No API key, no extra login.
- **Codex / Claude.ai / Gemini App:** reuses the local session from `codex login`, Claude sign-in / `claude login`, Antigravity IDE or `gemini login`.
- Tokens are sent **only** over HTTPS to the vendor whose usage is being read. There is no Deez Fuel Gauge server, telemetry or analytics.
- Session tokens are read when needed, not copied elsewhere. API keys you paste in settings are stored encrypted in `credentials/` next to `settings.json`.
- Every request is in the source: start with `DeezFuelGauge/Services/` and the [How it works](docs/providers.md#how-it-works) list.

## Limitations

- Uses **undocumented** Cursor (and some vendor) endpoints that **may change without notice**. When a vendor changes something, that bar can show `—` until the code is updated.
- Not affiliated with or endorsed by Cursor, OpenAI, Anthropic, Google, xAI, OpenRouter, OpenCode or fal.ai.
- Gemini Developer API billing is not metered yet.

## Optional: run at login

Open settings → **Startup** → enable **Start when you sign in**. The app writes a Windows Run entry (or macOS login item) to the executable that is currently running, and rewrites that path on every launch so moves or rebuilds stay healthy.

**Windows fallback:** `Win+R` → `shell:startup` → shortcut to your built `DeezFuelGauge.exe`.

**macOS fallback:** System Settings → General → Login Items → add **`Deez Fuel Gauge.app`**.

## Support the project

The app is MIT and stays that way. If it saves you a trip to a billing page:

- Pay what you want for the ready-to-run builds: {{PAYMENT_LINK}}
- Sponsor on GitHub: {{SPONSORS_LINK}}
- Report a broken provider bar in Issues; vendor endpoint changes are the most common breakage

**Fuel Gauge Pro (coming, not available yet):** usage history and burn-rate forecast, multiple accounts per provider, a macOS menu-bar mode, and priority endpoint fixes. One-time purchase, a separate add-on; the free app doesn't lose anything. Join the waitlist: {{WAITLIST_LINK}}

## Screenshots

<details>
<summary>More screenshots</summary>

<img src="https://cdn.jsdelivr.net/gh/DeaconDP/Deez-Fuel-Gauge@610e4a40be071f8ec31139429ac307463ea1ebb6/docs/screenshots/01-main.png" alt="Main overlay" width="480" />

</details>

## Development

Build and run from the repo with `run.command` / `run.bat`, or open the .NET project under `DeezFuelGauge/`. Settings paths and provider plumbing are documented in [docs/providers.md](docs/providers.md).

## Credit

Created by [deac.online](https://deac.online) @ [worldbuild.io](https://worldbuild.io)

## License

MIT — see [LICENSE](LICENSE).
