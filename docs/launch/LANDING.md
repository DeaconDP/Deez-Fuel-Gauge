# Landing page copy — Deez Fuel Gauge

> DRAFT. Placeholders: `{{PAYMENT_LINK}}`, `{{SPONSORS_LINK}}`, `{{WAITLIST_LINK}}`.
> Facts checked against README.md and docs/providers.md. Don't add features that aren't there.

---

## Hero

**Headline:** Know how much AI you have left.

**Subhead:** A small always-on-top gauge for Cursor, Codex, Claude and Gemini plan limits. It reads the logins already on your machine, so there's no API key to set up. Windows and macOS, free and open source.

**CTA 1 (primary):** Download — pay what you want → `{{PAYMENT_LINK}}`
_Small print under button:_ $0 is fine. Suggested $9.

**CTA 2 (secondary):** View on GitHub → `https://github.com/DeaconDP/Deez-Fuel-Gauge`

_Hero visual:_ `docs/screenshots/demo.gif` (see MEDIA-PLAN.md). Fallback: `hero.png`.

---

## Three benefits

### 1. One glance, every plan
Cursor plan and model pools, Codex 5-hour and weekly windows, Claude.ai 5-hour, weekly and extra-usage spend, Gemini App limits. All in one pill that sits on top of your editor. Shrink it to compact mode and it's a single row: `C 42%  CX 18%  CL 63%`.

### 2. No keys for the main plans
Signed in to Cursor? That's the setup. Codex, Claude and Gemini reuse your existing `codex login`, Claude sign-in or Antigravity / Gemini CLI session. API keys are only needed for the optional spend meters (OpenRouter, fal.ai, xAI, OpenAI API, Anthropic Console).

### 3. Use it before it resets
Quota alerts flag plans that are close to resetting with a lot unused, so a weekly or monthly allowance doesn't quietly expire. You pick the threshold and how many days before reset.

---

## Provider strip

Cursor · Grok Bot (via Cursor) · Codex / ChatGPT · Claude.ai · Gemini App (Antigravity / Gemini CLI) · OpenRouter · OpenCode Zen / Go · fal.ai · xAI · OpenAI API · Anthropic Console

Plus optional disk, CPU, GPU, RAM and CPU temperature bars.

_Footnote:_ Not affiliated with or endorsed by any of these companies. Use text names, not their logos, unless each brand's guidelines allow it.

---

## Privacy block

**Your tokens go to the vendor, and nowhere else.**

- The app reads local session tokens (for example Cursor's `state.vscdb`) and sends them over HTTPS only to that vendor's own usage endpoint.
- There is no Deez Fuel Gauge server. No telemetry, no analytics, no account.
- API keys you paste are stored encrypted on your machine.
- It's MIT. Every request is in `DeezFuelGauge/Services/` on GitHub; read it before you run it.

---

## Pro (waitlist)

**Fuel Gauge Pro is coming.** Usage history with a burn-rate forecast ("at this pace you run out Thursday 3pm"), several accounts per provider, a macOS menu-bar mode, and priority fixes when vendors change their APIs. One-time price, separate add-on. The free app keeps everything it has today.

**CTA:** Join the waitlist → `{{WAITLIST_LINK}}`

---

## FAQ

**Why pay if it's MIT?**
You don't have to. The source is free and `run.bat` / `run.command` builds it for you. The paid download is for people who'd rather not install the .NET SDK and build it: a ready-to-run Windows installer and a universal macOS app. Pay what you want, including $0. The money keeps the provider bars working when vendors change things.

**Is it safe? Does it send my tokens anywhere?**
Only to the vendor they belong to. Your Cursor token goes to Cursor, your Codex token to OpenAI, and so on, over HTTPS, to read usage. There's no server of ours in the loop and no telemetry. API keys you add are stored encrypted locally. The code is open; check `DeezFuelGauge/Services/` and the "How it works" list in `docs/providers.md`.

**Will it break when Cursor changes things?**
It can. Several bars use undocumented endpoints (Cursor, ChatGPT, Google Cloud Code). If one changes, that bar shows `—` until the app is updated; the other bars keep working. Report it in GitHub Issues. Faster fixes are part of what sponsorship and Pro pay for.

**Doesn't Cursor already show this?**
Inside Cursor, on its own dashboard, yes. This puts it on top of whatever you're doing, next to Codex, Claude and Gemini limits, without opening a settings page.

**Which platforms?**
Windows 10/11 and macOS 12+.

**Is the Mac build notarized?**
Not yet. On first launch, right-click the app → Open. <!-- TODO: update when notarization lands -->

**Do I need a Cursor subscription?**
The Cursor bar needs a Cursor login. Every other provider is optional and works on its own.

**Is this made by Cursor / OpenAI / Anthropic / Google?**
No. It's an independent project by [deac.online](https://deac.online) @ worldbuild.io.

---

## Footer

Free & open source (MIT) · GitHub · Sponsor `{{SPONSORS_LINK}}` · Made by deac.online @ worldbuild.io
