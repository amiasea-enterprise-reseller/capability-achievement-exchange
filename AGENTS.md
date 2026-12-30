# capability-achievement-exchange

Active capability. OpenSpec id `capability-achievement-exchange`. Workspace context: `workbench/AGENTS.md`. Detail: `reseller/README.md` (Achievement Exchange spotlight).

Shared, inspectable record of domain achievements. Upstream capabilities emit achievements. Downstream capabilities react and reconcile. This repo does not own sourcing or acquisition policy.

## What this repo owns

- SQL schema `Exchange` on `AchievementExchangeDbContext`, TPT: base `Achievements` plus `QualifiedListingAchievements`.
- No foreign keys to other capabilities. `ListingId` and `CampaignId` are plain values. Callers that need consistency check it themselves.
- Wolverine data handlers for registration, ledger query, and event query, loaded into the shared worker hub.
- GraphQL schema `achievement-exchange` and a read-only UI at `/achievement-exchange` (Events) and `/achievement-exchange/qualified-listings`.
- `Processing` is still a scaffold. API, data, migration, client, worker, and UI are in use.

Other capabilities reference `AchievementExchange.Contract` (in-process messages) or `GQL.Client` (HTTP). They do not reference `AchievementExchange.Data` from production code.

The capability README in this folder still describes the tree as scaffolded. Prefer `reseller/README.md` and this file for current status.

## Assistant notes

- Persist trace id and span id from `Activity.Current` on write.
- Publish `AchievementLoggedInfoMessage` after a successful save so search-campaign and aquisition can schedule reconcile jobs.
- Keep the UI read-only unless a change spec says otherwise. Separate domain payload from correlation and trace identifiers in the Events view.
- Migrations live in `Data.Migration` and run only through the migrations workflow, tracked in `Exchange.__EFMigrationsHistory`.
