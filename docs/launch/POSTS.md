# Launch posts — DRAFT — DO NOT POST

> Everything in this file is a draft. Nothing gets posted without the user's explicit go-ahead.
> Placeholders: `{{PAYMENT_LINK}}`, `{{SPONSORS_LINK}}`, `{{WAITLIST_LINK}}`.
> Before posting: replace placeholders, make sure `demo.gif` exists, and re-check every claim against README.md.

GitHub: https://github.com/DeaconDP/Deez-Fuel-Gauge

---

## 1. Show HN — DRAFT — DO NOT POST

**Title (≤80 chars):**

```
Show HN: Deez Fuel Gauge – Cursor, Codex, Claude, Gemini limits in one overlay
```
<!-- 78 chars. Alternative (61): "Show HN: An always-on-top gauge for your AI coding plan limits" -->

**URL:** the GitHub repo (not the payment page).

**First comment (maker):**

> Hi HN, I made this because I kept opening three billing pages a day to check whether I could still use Cursor, Codex and Claude, or whether I was about to hit a 5-hour window mid-task.
>
> Deez Fuel Gauge is a small always-on-top pill for Windows and macOS (Avalonia, .NET 8). It shows remaining plan usage as bars: Cursor (plan plus model/API pools), Codex/ChatGPT 5h and weekly, Claude.ai 5h, weekly and extra-usage spend, and Gemini App limits via Antigravity or Gemini CLI. Optional meters cover OpenRouter, OpenCode, fal.ai, xAI, OpenAI API and Anthropic Console spend. There's a compact mode that collapses everything to one row of codes, and an alert for quotas that are about to reset with a lot left unused.
>
> How it reads usage: there's no API key for the main plans. It reuses logins already on your machine. For Cursor it reads the access token from Cursor's local `state.vscdb` and calls Cursor's own usage endpoint. Codex uses `~/.codex/auth.json`, Gemini uses the Antigravity / Gemini CLI OAuth session, Claude uses your Claude sign-in. Each token is sent only to its own vendor over HTTPS. No server of mine, no telemetry. API keys you add for the optional meters are stored encrypted locally.
>
> The caveat: several of these endpoints (Cursor, ChatGPT, Google Cloud Code) are undocumented. They can change without notice, and when they do, that bar shows a dash until I ship a fix. The rest keep working.
>
> It's MIT and builds from source with `run.bat` / `run.command`. I also sell the ready-to-run builds (Windows installer, macOS universal app) as pay-what-you-want, $0 included, for people who don't want to install the .NET SDK. The Mac build isn't notarized yet.
>
> Happy to answer questions about the token reading. I'd rather you read `DeezFuelGauge/Services/` than take my word for it.

**HN notes:** no voting asks anywhere, no links to the payment page in the title or URL, reply to every comment in the first 2–3 hours, don't argue about pricing.

---

## 2. r/cursor — DRAFT — DO NOT POST

**Title:**

```
I built a small always-on-top gauge that shows your remaining Cursor usage (free, open source)
```

**Flair:** check the sub's current list; likely "Resources & Tips" or "Showcase". <!-- TODO: verify flair names at posting time -->

**Body:**

> I kept checking the dashboard to see how much of my plan was left, so I made a tiny overlay that sits on top of the editor and shows it.
>
> **Disclosure:** it's my project. Free and open source (MIT): https://github.com/DeaconDP/Deez-Fuel-Gauge
>
> What it does for Cursor:
> - Reads the login from your local Cursor install, so no API key
> - Overall plan usage, plus optional breakdown: Auto/models pool, API pool, and OpenAI / Claude / Gemini usage via Cursor
> - Grok Bot allowance if you're on Ultra or an eligible Premium seat
> - Alerts you when a quota is about to reset with a lot unused
> - Compact mode: one row like `C 42%  CM 30%  CA 12%`
>
> It also shows Codex, Claude.ai and Gemini plan limits if you use those alongside Cursor.
>
> Windows 10/11 and macOS 12+. Build from source with `run.bat` / `run.command`, or grab a prebuilt download (pay what you want, $0 is fine) from the README.
>
> Heads up: it uses Cursor's undocumented usage endpoint, so it can break when Cursor changes things. I'll keep fixing it; issues welcome.
>
> [demo.gif]

---

## 3. r/ClaudeAI — DRAFT — DO NOT POST

**Title:**

```
Open-source desktop gauge for Claude.ai 5-hour, weekly and extra-usage limits (plus Cursor/Codex)
```

**Flair:** check the sub's rules; it has a required flair and a self-promotion / "built with Claude" policy. <!-- TODO: read r/ClaudeAI rules + flair list the day of posting; pick the flair for projects/tools -->

**Body:**

> If you're on Pro or Max and keep running into the 5-hour window, this might help. It's a small always-on-top pill (Windows and macOS) that shows how much of each Claude.ai limit you've used:
>
> - 5-hour window
> - Weekly limit
> - Monthly extra-usage spend, if you have usage credits turned on
>
> It signs in with Claude (or reuses `claude login`), reads your plan usage from Claude's usage API, and sends the token only to Anthropic. No telemetry, no server in between. You can also add an Anthropic Console admin key for API spend against a budget.
>
> **Disclosure:** I made it. Free and open source (MIT): https://github.com/DeaconDP/Deez-Fuel-Gauge
>
> It also covers Cursor, Codex and Gemini if you use several tools. Compact mode collapses it to one row (`CL 63%` for Claude.ai).
>
> Caveat: the usage endpoint isn't a documented public API, so it may break if Anthropic changes it.
>
> [demo.gif]

---

## Posting notes — DRAFT

### Order

1. **r/cursor first** (most direct fit, smallest risk). Watch for a day; fix anything people report.
2. **r/ClaudeAI** 1–2 days later, after confirming the Claude bars work on a fresh install.
3. **Show HN** once the GIF, README and prebuilt downloads are live and the first bug reports are handled. One shot at HN; don't spend it on a rough build.

Space posts at least a day apart. Don't cross-post the same text.

### Timing

- **Show HN:** Tue–Thu, ~8–10am US Eastern. Stay online for the next 3 hours.
- **Reddit:** weekdays, ~9–11am US Eastern (both subs are mostly US/EU traffic). Avoid Friday evening and weekends.

### Rules to check before each post

- **r/ClaudeAI:** required flair; self-promotion rules (they've required disclosure and limited promo frequency); whether projects must be "built with Claude" or go in a megathread. Read the sidebar and pinned posts on the day.
- **r/cursor:** self-promotion rules, any showcase flair or weekly thread.
- **Both:** Reddit's "~10% self-promo" norm; post from an account with real participation history. Link GitHub, not the payment page. Don't edit in sales links after it takes off.
- **HN:** [Show HN guidelines](https://news.ycombinator.com/showhn.html): must be something people can try; no signup walls (the GitHub source satisfies this).

### Prepared replies

**"Reading my session token sounds sketchy."**
> Fair concern. It reads the token that Cursor / Codex / Claude already store locally, and sends it only to that same vendor's usage endpoint over HTTPS, the same call their own UI makes. Nothing goes to me; there's no backend and no telemetry. All the network code is in `DeezFuelGauge/Services/` and `docs/providers.md` lists every source. If you'd rather not trust a prebuilt binary, build it from source with `run.bat` / `run.command`.

**"Isn't this against Cursor's / Anthropic's ToS?"**
> It reads your own usage, for your own account, from your own machine, using the session you're already signed in with. It doesn't share accounts, scrape other users, or use the models. That said, these are undocumented endpoints and I'm not a lawyer; if a vendor asks me to stop, I will, and the bar would just go away. If you're worried, leave that provider off; every source is optional.

**"Cursor already shows this."**
> It does, in its dashboard and settings. This keeps it on screen while you work, and puts Codex, Claude.ai and Gemini limits next to it, which no single vendor will show you. If you only use Cursor and don't mind checking, you don't need this.

**"Why charge for an MIT app?"**
> You don't have to pay. Source is free and builds with one double-click. The pay-what-you-want download ($0 allowed) is for people who don't want to install the .NET SDK. Money goes into keeping the bars working when endpoints change.

**"Is the Mac build notarized?"**
> Not yet. Right-click → Open on first launch, or build it yourself. Notarization is on the list.

**"Will you add X provider?"**
> Open an issue with what the provider exposes (official API or what its dashboard calls). If there's a way to read usage without asking for extra credentials, I'll look at it.

**"Is there a paid version?"**
> Not yet. A Pro add-on is planned (history and burn-rate forecast, multiple accounts, macOS menu-bar mode). The free app keeps everything it has. Waitlist: {{WAITLIST_LINK}}
