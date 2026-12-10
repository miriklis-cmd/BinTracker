# BinTracker v0.5.0-alpha.29.8

Corrective alpha.29.8 addresses Settings and Google Workspace smoke findings. FIX7 Gmail smoke recorded one provider acceptance and Jack confirmed receipt. FIX8 remains pending independent review, Windows acceptance and its own canonical BAT.

Corrective alpha.29.6 embeds administration pages in Settings, shows setup for saved providers on first open, and saves provider choices only when the operator clicks Save.

Corrective alpha.29.4 prevents interrupted test preparation from blocking the channel and uses fixed diagnostics for unexpected submission errors. It retains alpha.29.3's unsaved Operator permission edits during Settings navigation and refresh.

Local development status, 9 December 2026: corrective alpha.29.2 embeds the approved Settings menu/page redesign and the alpha.29.1 Google Workspace/Texto controls in the main workspace. It preserves the verified OpenID, durable unknown-outcome and environment-scoped credential boundaries; Microsoft 365 and Secure SMTP remain visible but unavailable. Reminder dispatch, bulk/scheduled/background sending and broader P4 acceptance remain separate. Published alpha.28 `40dd8c4` is the source baseline. Independent review, Windows/DPI and operator-only real tests, and a fresh exact-candidate canonical BAT remain required.

BinTracker is a .NET 8 Windows desktop application for tracking reusable container movements, customer/container balances, operational reporting and audited business activity.

## Current functional areas

- Local authentication, roles and user administration.
- Authoritative logout/session clearing before audit or later login attempts.
- Canonical bounded authentication usernames and persisted current-account revalidation at Services boundaries.
- Transactional business/authentication mutation and required-audit persistence for Batch-B workflows.
- Append-only audit trail.
- Customer management with Account / Cash-COD classification.
- Configurable Container Types.
- Customer/Container-Type unsaved-change protection with explicit Save / Discard / Cancel.
- Batch Entry and Single Entry IN/OUT movements.
- Container-specific balances and customer movement history.
- PDF Customer Statements.
- Customer Statement is available from both Customers and Reports with shared save/open workflow.
- Two-page Market Floor report.
- As-of-Date Outstanding Containers query with PDF/CSV export in an integrated main-workspace report page.
- Daily Movements report with Today/Yesterday shortcuts, future-date guard, filters and PDF/CSV export.
- Weekly Movements report with Monday-Sunday selection, Daily Detail / Weekly Overview, filters, PDF/CSV export and current-week activity-through-today semantics.
- Integrated full-size Movement History page with append-only single/whole-persisted-batch correction, reversal, responsive history, and audited PDF/CSV export.
- Monthly Summary report with selected-month OUT/IN/net totals, customer/container breakdown, filters, PDF and CSV.
- Central spreadsheet-formula neutralization across every current report CSV export.
- Daily Print Pack combining selected-date Outstanding Summary and physical Movement Detail in one audited PDF.
- Compact Reports launcher architecture: Market Floor inline, detailed reports in integrated single-instance main-workspace pages.
- Configurable Business Information/report identity.
- Transactional legacy Excel Import Wizard with Analyse, Map, Review, balance reconciliation and Step 4 execution.
- ImportRun SHA-256 exact-reimport protection.
- Relational ImportRun provenance on generated import movements.
- Changed-workbook/same-cutover correction with explicit comparison and atomic replacement.
- Administrator Import Run history/details with replacement-chain and generated-movement provenance.
- Administrator-authorized developer database backup/load/fresh tools for testing, with provider-specific mechanics retained in Data.

## Important current limitations

See `KNOWN-ISSUES.md` and `docs/Roadmap.md`.

Most important remaining items include:

- Excel Import Review can flag Cash/Account source/type conflicts without an actionable resolution; see `docs/ImportWizard.md`;

- Batch Entry edit/remove/Enter/Esc interaction smoke and complete BT-BATCH-010/011 manual recovery acceptance remain; alpha.18 enforces stable-user-ID draft ownership below WinForms;
- dashboard operational pass;
- Business Information branding expansion: logo + shared report/email output identity;
- completion of the local P4 whole-list Communications planning/review slice, followed by real Email/SMS delivery;
- post-hardening Communications after accepted alpha.20 Batch G workbook resource budgets and alpha.21 Batch H build/dependency/artifact integrity;
- production backup/restore;
- the unresolved BT-AUD-006 Audit search/filter/export release decision and commercial-v1 activation decision;
- BT-REL-013 third-party/commercial-release compliance review, required notices/material and package validation;
- installer/deployment and final release hardening.

## Excel Import

The Import Wizard supports `.xlsm` and `.xlsx` legacy migration.

Before ClosedXML parsing, the importer enforces bounded file, ZIP expansion/entry, XML, worksheet, row, cell and rectangular used-range budgets. Oversized, over-expanded, structurally excessive or corrupt workbooks fail before import execution; the desktop also enforces the 32 MiB file limit before whole-file allocation.

Current workflow:

1. **Analyse** workbook.
2. **Map** sheets as Source / Validation / Report / Ignore.
3. **Review** customer matches, create/skip decisions and container mappings.
4. Reconcile Excel B/Fwd against current BinTracker balance.
5. **Import** transactionally.

The workbook's B/Fwd is treated as the authoritative cutover opening position. Cutover-day OUT and IN remain real movements. Exact completed-workbook re-import is blocked using SHA-256.

Changed workbooks for an already completed cutover date use the controlled **Replace / Correct** workflow, with persisted correction provenance and atomic replacement of prior ImportRun-linked movements.

## Database

SQLite is currently used for single-PC operation and development. Configuration is under the local application data area.

Do **not** deploy separate SQLite installations as a simultaneous shared multi-user system. A central database architecture is still required for that scenario.

## Developer database testing

Administrators can use:

**Settings → Developer Tools → Developer Database**

to back up the current SQLite test database, stage/load a previous database on restart, or restart with a fresh database.

These tools are intended for development/import testing and are not the final production Backup/Restore workflow.

## Build

From PowerShell:

```powershell
.\Build-BinTracker.bat
```

A valid local build requires successful restore, build and automated tests.

## Documentation

- `docs/Roadmap.md` — current priority plan.
- `KNOWN-ISSUES.md` — active defects/limitations.
- `TECH-DEBT.md` — engineering debt.
- `TEST-CHECKLIST.md` — current acceptance checklist.
- `docs/FunctionalSpecification.md` — functional requirements.
- `docs/BusinessRules.md` — core rules.
- `docs/ImportWizard.md` — importer behaviour.
- `docs/ReimportSafety.md` — import idempotency/correction rules.
- `docs/CHANGELOG.md` — historical release changes.
- `docs/RELEASE-NOTES.md` — current release notes.

## Versioning

The application version is defined in `Directory.Build.props`.

- Interactive report pages use live filter refresh; Customer free-text applies on Enter and no Run Report button is required.


## Requirements source of truth

See `docs/RequirementsAcceptanceRegister.md` for permanent requirement IDs/status/scope and `docs/ReconciliationReport.md` for the alpha.23.5.2 historical reconciliation.
