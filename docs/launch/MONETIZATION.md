# Monetization recommendation (2026-12-08)

## Recommendation, in order

1. **Now: pay what you want for the ready-to-run builds ($0 minimum, $9 suggested) and GitHub Sponsors.**
   The source stays MIT. People pay for convenience: a signed Windows installer and a notarized universal Mac app, with no .NET SDK and no Gatekeeper warnings. Use one checkout (Lemon Squeezy, Gumroad or Polar; they act as merchant of record and handle VAT) linked from README, the landing page and worldbuild.io.
2. **Later, once there are about 300+ stars or 500+ downloads: "Fuel Gauge Pro", a one-time purchase of about $19, as a separate closed-source add-on.**
   - Usage history and a burn-rate forecast ("at this pace you run out Thursday 3 pm"). This is the feature people would actually pay for.
   - Several accounts or profiles per provider (work and personal Cursor, two Claude seats).
   - macOS menu-bar mode.
   - Fast fixes when vendors change their endpoints. Paying users get the fix build first; the free version gets it in the next public release.
3. **Not recommended: subscriptions or sponsorship ads.** A subscription for a local overlay feels wrong to this audience and invites "just build it from source". Ads or vendor sponsorships would compromise the "no server, no telemetry" trust story, and the vendors themselves are the ones whose undocumented endpoints we call.

## The MIT question

- **MIT undercuts a paid version only if the paid features live in the MIT repo.** So keep the free core MIT, and build Pro as a separate private project (plugin or build flavour) under a commercial licence. Anyone may fork the free part; nobody gets Pro code.
- **The name and branding aren't covered by MIT.** Forks can't sell builds as "Deez Fuel Gauge". A one-line trademark notice in the README covers that.
- **Don't relicense.** The git history shows a single author (you), so switching to GPL or a source-available licence is legally possible. It would still cost goodwill on HN and Reddit, which is exactly where the launch traffic comes from, and the users you'd lose aren't the ones who would pay.
- **Fix now: the repo has no LICENSE file.** The README says MIT but GitHub shows "no licence", which strictly means all rights reserved, and careful users won't touch it. Add the standard MIT `LICENSE` file (needs your OK, because it formalises the licence).
- **Endpoint risk is the selling point for Pro, not a reason against it.** "Paying users fund the fixes when Cursor or OpenAI change something" is an honest pitch. See `ENDPOINT-CHECK.md` for which endpoints are most fragile.

## Expected effect (rough, honest)

Developer-utility PWYW typically converts 1–3% of downloads, averaging $5–10. A decent Show HN plus the two subreddits might bring 2–10k repo visits and 300–1,500 downloads, so **about $30–$150 in the first month from PWYW and Sponsors**. The real value of the launch is stars and a waitlist that make Pro viable: at 2% of a 5k-user base, Pro at $19 is about $1.9k. These numbers are guesses, not a forecast.
