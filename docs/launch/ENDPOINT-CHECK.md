# Endpoint check — 2026-12-08

Live check of every usage reader against the vendors' current endpoints, run on the
maintainer's Mac (macOS, Apple Silicon) with the maintainer's own accounts.

**Method.** A throwaway console harness (outside the repo, since deleted) referenced
`DeezFuelGauge.csproj` and called each client's real `FetchAsync` once. A logging
`HttpMessageHandler` printed only the method, URL (IDs redacted), status code and the
top-level JSON key names. It **blocked every token-refresh call** (`api2.cursor.sh/oauth/token`,
`oauth2.googleapis.com/token`, `platform.claude.com/v1/oauth/token`), so no session was rotated.
Browser-cookie readers were stubbed out (no Keychain/Chromium access). Endpoints
without local credentials got one **unauthenticated** request to tell "route exists, auth required"
(401/403) apart from "route gone" (404). Then `dotnet test` ran the parser tests.

## Results

| Provider | Endpoint(s) | Auth | Status today | Evidence |
|---|---|---|---|---|
| Cursor (plan / API %) | `POST api2.cursor.sh/aiserver.v1.DashboardService/GetCurrentPeriodUsage`, `…/GetAggregatedUsageEvents`; legacy `GET /auth/usage` | Cursor IDE `state.vscdb` (`cursorAuth/accessToken`) | **OK** | 200 on both, parsed: plan limit $70, auto 2.3%, API 100%, billing cycle start/end, OpenAI/Gemini breakdown. Keys: `billingCycleStart, billingCycleEnd, planUsage, spendLimitUsage, …` / `aggregations, totalCostCents, …`. Tested with the Cursor CLI's Keychain token (same account) because Cursor IDE has never been launched on this Mac, so the IDE DB the app reads does not exist here. |
| Grok Bot (weekly %) | `POST api2.cursor.sh/aiserver.v1.DashboardService/GetSandUsageStatus` | Same Cursor token | **OK** | 200, parsed `usagePercent` 30.2%, `currentPeriodStart`, `nextResetTimestampUtc` (resets 2026-12-09). |
| Codex / ChatGPT (5h + weekly) | `GET chatgpt.com/backend-api/wham/usage` (+ `GET /api/auth/session` for cookie exchange) | `~/.codex/auth.json` → browser `__Secure-next-auth.session-token` → saved cookie | **OK** | 200, parsed Plus plan, 5h 2% (resets 13:27Z), weekly 79% (resets 2026-12-10), credits $0. Keys include `rate_limit, credits, plan_type, additional_rate_limits, spend_control`. `/api/auth/session` answers 200 `{}` without a cookie (still live). |
| Claude Pro/Max (5h + weekly + extra usage) | `GET api.anthropic.com/api/oauth/usage` (`anthropic-beta: oauth-2025-04-20`, UA `claude-code/2.0.14`); fallback `claude.ai/api/account`, `/api/organizations/{org}/usage`, `/overage_spend_limit` | Claude Code Keychain (`Claude Code-credentials[-hash]`) / `~/.claude/.credentials.json` → in-app OAuth → saved `sessionKey` | **UNTESTED (no valid token)** | Default Claude Code login on this Mac is signed out (Keychain entry has an empty `accessToken` plus `loginEnded`); the file fallback expired 2026-10-30. The app's own refresh flow was not run, to avoid rotating tokens. Unauthenticated: `oauth/usage` → 401 `authentication_error` (route alive); `claude.ai/api/account` → 403 Cloudflare challenge (expected without a browser cookie). |
| Gemini / Antigravity (Gemini + third-party quota) | `POST cloudcode-pa.googleapis.com/v1internal:loadCodeAssist`, `:retrieveUserQuotaSummary`, `:retrieveUserQuota` | Antigravity IDE `state.vscdb` (`antigravityUnifiedStateSync.oauthToken`) → `~/.gemini/oauth_creds.json` | **BROKEN reader → FIXED; endpoint UNTESTED** | The token reader returned *no token* from a real current Antigravity DB (see fix below). After the fix it finds the access and refresh tokens, but the access token expired 2026-09-17; a live call would need a Google refresh, so it was skipped. Unauthenticated: all three → 401 (routes alive; a made-up method → 404). |
| OpenRouter | `GET openrouter.ai/api/v1/key`, `GET /api/v1/credits` | API key (app credential store) | **OK** | 200/200, parsed free tier, balance −$0.14, all-time $0.14, daily/weekly/monthly spend. |
| fal.ai | `GET api.fal.ai/v1/account/billing?expand=credits` | API key, `Authorization: Key …` | **OK** | 200, parsed `credits.current_balance` −$0.06 USD. |
| xAI (API credits) | `GET management-api.x.ai/v1/billing/teams/{team}/prepaid/balance`, `…/postpaid/invoice/preview` (+ `/auth/management-keys/validation` when the team ID is unset) | Management API key | **OK** | 200/200, parsed prepaid $3.40, used $0.00 (`total.val`, `coreInvoice.prepaidCreditsUsed.val`). |
| OpenCode Go/Zen | API key: `GET opencode.ai/zen/v1/balance`, `GET /zen/go/v1/usage`. Cookie: HTML scrape of `/workspace/{wrk_…}` and `/workspace/{wrk_…}/go` | `~/.local/share/opencode/auth.json` key → browser `auth` cookie → saved cookie + workspace ID | **BROKEN (API-key path) → FIXED; otherwise UNTESTED** | No OpenCode key or cookie on this Mac. Unauthenticated: `/zen/go/v1/usage` → 401 JSON (exists); **`/zen/v1/balance` → 404, the same as a made-up path**. It is not a published endpoint ([open feature request anomalyco/opencode#10448](https://github.com/anomalyco/opencode/issues/10448)). The client bailed out when balance failed, so it never read Go usage (fix below). |
| OpenAI API platform (spend) | `GET api.openai.com/v1/organization/costs`, `/v1/organization/usage/completions`, `/v1/dashboard/billing/credit_grants` | Admin API key | **UNTESTED (not configured)** | All three → 401 "Missing bearer" (routes alive). `costs` and `usage/completions` are documented Admin API endpoints. `credit_grants` is a legacy, undocumented dashboard route. |
| Anthropic Console (spend) | `GET api.anthropic.com/v1/organizations/cost_report`, `/v1/organizations/usage_report/messages` | Admin API key (`sk-ant-admin…`) | **UNTESTED (not configured)** | Both → 401 "x-api-key header is required" (routes alive). Both are documented Admin API endpoints. |

**Tests:** `dotnet test DeezFuelGauge.sln -c Release`: 517 passed, 1 skipped, 0 failed (includes the 3 new tests).
**App diagnostics:** the only built-in self-test is `DEEZ_COMPACT_SELFTEST` (window geometry, not endpoints).
`origin/cursor/add-resets-probe` has a `tools/ResetsProbe` that dumps every provider through `UsageRefreshService`.
It wasn't used because it runs the token-refresh paths. The harness above covered the same clients with refresh blocked.

## Fixes made

1. **Antigravity token reader** (`DeezFuelGauge/Services/AntigravityTokenReader.cs`, `ProtobufWireReader.cs`).
   Current Antigravity IDE builds store `antigravityUnifiedStateSync.oauthToken` as a *repeated* map. The first
   entry is now `authStateWithContextSentinelKey` (JSON) and the token is in a later
   `oauthTokenInfoSentinelKey` entry. The parser read only the first entry, so every current Antigravity user got
   "Sign in to Antigravity IDE…". It now scans every entry, prefers the `oauthTokenInfoSentinelKey` entry and
   still reads the older single-entry layout. Tests: `ParseOAuthEnvelope_reads_legacy_single_entry`,
   `ParseOAuthEnvelope_skips_auth_state_entry_written_first_by_current_antigravity`.
2. **OpenCode API-key path** (`DeezFuelGauge/Services/OpenCodeUsageClient.cs`). A non-2xx from `/zen/v1/balance`
   no longer aborts the official-API path. Go usage from `/zen/go/v1/usage` is still read. Test:
   `FetchAsync_with_api_key_reads_go_usage_when_balance_endpoint_is_missing`.

## Fragility ranking (most likely to break first)

1. **OpenCode cookie scrape** (`/workspace/{id}` HTML, SolidStart `$R[…]` hydration). Undocumented markup, which changes with any frontend deploy. Highest risk.
2. **Antigravity `cloudcode-pa…/v1internal:*` plus the IDE's protobuf token blob.** "internal" Google RPCs, and the token layout has already changed once (fixed above). Also depends on Gemini CLI/Antigravity OAuth client IDs embedded in the app.
3. **claude.ai session endpoints** (`/api/account`, `/organizations/{id}/usage`, `/overage_spend_limit`). Behind a Cloudflare bot challenge; undocumented.
4. **Claude `api/oauth/usage`.** Undocumented, needs `anthropic-beta: oauth-2025-04-20`, and only works with a `claude-code/*` User-Agent (hard-coded `2.0.14`). It could be gated on newer client versions at any time. Claude Code's Keychain layout (bare vs config-hash service names, `loginEnded` marker) has already shifted.
5. **ChatGPT `backend-api/wham/usage`.** Undocumented web-backend route; the response shape grows often (`spend_control`, `promo`, `additional_rate_limits` are new) but the parsed fields are stable so far.
6. **Cursor `aiserver.v1.DashboardService/*`** (incl. Grok Bot `GetSandUsageStatus`). Undocumented Connect-RPC used by Cursor's own dashboard; fairly stable but unversioned. Token lives in the IDE DB only: users of the Cursor CLI alone (like this Mac) get "Sign in to Cursor" even though the CLI's `cursor-access-token` Keychain item works against the same endpoints.
7. **OpenAI `dashboard/billing/credit_grants`.** Legacy, undocumented; the other two OpenAI routes are documented.
8. **Documented APIs (low risk):** OpenRouter `/key` and `/credits`, fal `/v1/account/billing`, xAI Management API billing, Anthropic Admin `cost_report` and `usage_report`, OpenAI Admin `costs` and `usage`.

## Suggested mitigations

- **Graceful "stale" state.** Keep the last good reading per provider with its timestamp. On a parse failure or an unexpected 4xx/5xx, show it greyed out as "stale · 2h ago" instead of an error or 0%. Errors stay in the tooltip.
- **Shape-drift telemetry, local only.** When a 200 response lacks the expected fields, log the top-level key names (never values) to a local diagnostics file and surface "vendor changed format" in Settings. That turns silent breakage into an actionable report.
- **Remote endpoint config.** Ship the base URLs, paths, the Claude `User-Agent`/`anthropic-beta` values and the OpenCode regexes in a small signed JSON fetched at most daily (embedded defaults as fallback), so a vendor change can be patched without a release.
- **Built-in endpoint probe.** Promote the harness approach into a hidden `--probe-endpoints` mode with refresh calls blocked and output redacted, so this check can be rerun before each release.
- **Cursor CLI fallback.** On macOS, fall back to the `cursor-access-token` Keychain item when the IDE DB is missing.
- **Prefer documented APIs** wherever a vendor offers one, and label undocumented sources as "best effort" in Settings.
