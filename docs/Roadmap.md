# BinTracker Roadmap

Current planning baseline: **v0.5.0-alpha.27.4**

The 25 November reconciliation covered all 27 Markdown files in the operator-supplied `BinTracker-current-docs-20261124-143324.zip`, including its operative P4 checkpoint and protected specification baseline. Repository reality has since advanced: published `master`/`origin/master` `a397f5c` is the exact alpha.26.1 candidate that passed the 1,106-test canonical BAT. Alpha.27 added the bounded Communications schedule-planning proof and passed its exact 1,107-test BAT at manifest `bb6e724e2126964cd8833b03c7ab7a8c3ec87efbb43cb2780325c7b902a332a7`; corrective alpha.27.1 handles only the diagnosed retained cancellation-snapshot gap read-only and its exact candidate passed 1,112 tests. Alpha.27.2 applies only the resulting Windows-smoke Communications presentation corrections and requires a fresh gate. The earlier ZIP reconciliation did not inspect source; later source/focused evidence is recorded in `docs/DocumentationAudit.md` and the operative continuation.

This file provides one execution order and current work, not an alpha-by-alpha history. `docs/RequirementsAcceptanceRegister.md` preserves every permanent requirement and its status. `[x]` means the specifically described implementation/decision/evidence exists; it does not promote an entire requirement to operator-accepted. `[ ]` means pending implementation, decision or explicitly named acceptance. Recurring release checks remain open until the actual release candidate passes them.

### Dashboard milestone design gate

**Do not begin Dashboard implementation immediately.** Before writing Dashboard code, stop and evaluate the design with the operator.

The discussion must cover useful charts/chart types, headline KPIs and their scope, attention/exception detection, recent activity/trends, customer/container comparisons, ageing/days-outstanding rules, drill-through from cards/charts/customers/containers/alerts, forecasting hooks, predictive/ML readiness and anomaly/risk ideas without fabricated predictions. Compare alternative concepts, laptop/large-monitor layouts and typical 4am floor/office use.

Explicitly compare current WinForms with a future WinUI 3 v2 for responsive cards, charts, drill-through, visual states, navigation and large-monitor presentation. Use the current Reports launcher and representative report pages as v1 reference screens: discovery, categorisation, cards, density, search/favourites/recent reports, filters, grids, sorting, summaries, exports and richer visualisation. Separate appropriate v1 work from v2-only polish; do not over-engineer the current UI.

Only implement after a preferred direction is agreed. Dashboard may have its own milestone because experimentation can change scope. The gate applies after Communications and Container Type ordering. Existing import defects and acceptance cleanup remain visible below without creating a second feature sequence.

## Current roadmap structure — reconciled 24 November 2026

### Completed / accepted prerequisites

- **Reporting/history foundation:** the report catalogue, integrated Reports hub/pages, Customer Statement, Monthly Summary and Daily Print Pack exist. Monthly/Statement/Print Pack workflows and the bounded Task20 report/export/real-preview/print/display matrix have recorded acceptance. Native Excel export, final cross-report release regression and high-Yellow-day stress remain open.
- **Movement Correction / Reversal**: normal logical-root correction/reversal/restoration, immutable lineage, native audit/history detail, corrected reporting/PositionAsOf and the bounded Task20 acceptance inventory are complete. Mixed/multiple-Reversed-line operator proof for BT-CORR-022 and stopped-client recovery under BT-OPS-012 remain separate.
- **Whole-codebase layer delineation audit:** Stage A and alpha.10 P1 closed the protected gate at accepted commit `cd53f9ca19de1a10ea9ec375b63e294fdddfad23`, after independent review and the exact-candidate 841/841 BAT.
- **Customer/master-data groundwork:** search, Container-Type-separated balances, Save / Discard / Cancel protection, Container Types navigation and textual Default Report Header are implemented. Remaining customer sorting, lifetime totals, deterministic reorder UX and business logo/shared output branding are not implied.
- **Batch Entry groundwork:** keyboard save/navigation, same-process draft retention and accepted post-add reset exist. Security Batch E implements BT-BATCH-012 stable-user-ID ownership and revisioned Save/Clear/replay integrity. Complete BT-BATCH-010/011 Windows recovery and edit/remove/Enter/Esc regression remain open.

### Completed hardening and continuing release gate

- **Security, Data Integrity & Code Quality Hardening — HARD GATE**: Batches A–H are complete through alpha.21. Accepted application commit `94c43d7` passed independent review and its exact-candidate 1024/1024 BAT. The permanent register retains 50 findings: 37 `FIXED`, 0 `CONFIRMED-V1`, 0 `REVIEW-V1`, 11 `POST-V1`, 2 `NOT-APPLICABLE`. FIX8 governance correction is pushed at `980b30ad`; its separate evidence must not be conflated with the application BAT. No Security-register v1 blocker remains. The final security/audit/reliability review and prohibition on release with unresolved v1 findings continue.

### Current local Communications checkpoint

The earlier operative P4 continuation records integration-repair manifest `7223305543478daf747e07e0da24c0969243e536dac2299b051c854def728cf0` passing 1084/1084. The immediate alpha.21 entry candidate was later mechanically verified at Git-canonical manifest `7aefdc2a44721e6f6a2d75fd4896e32dbb218d87fa76e7e442da5a37c212a0b7`; the operator-supplied ordinary-Windows BAT evidence records 322 unit + 718 integration + 47 WinForms = **1087/1087**, zero failed/skipped and zero warnings/errors. Alpha.22 source, tests, version and documentation are candidate-defining changes after that gate and do not inherit either historical tested manifest.

Schema19 migration/startup, authorization revision, shared-business run/approval semantics, active-cycle guards and provider-neutral whole-list planning/refresh are recorded groundwork. Alpha.22 adds operational persisted-revision History and actionable Needs Attention lists; alpha.23 adds the focused saved-data Customer one-off review/confirmation flow; alpha.23.1 corrects cancellation revision persistence and same-customer Save/Discard restoration; alpha.23.2 corrects dirty customer navigation without weakening stale-selection protection; alpha.25 proves inactive-SMS/status-template reapproval; alpha.27 proves saved Friday 1 pm defaults plus explicit inclusive-Friday review/approval planning; corrective alpha.27.1 exposes the exact diagnosed Cancelled revision-3 gap as read-only/current-snapshot-unavailable; alpha.27.2 corrects run/revision widths, stacked review timestamps and plain-language reason presentation; alpha.27.3 corrects the remaining review widths and Windows preview line rendering; and alpha.27.4 replaces its live-clipped fixed timestamp-row height with effective preferred-size measurement. This does not close P4/manual/retained-data acceptance or the delivery milestone: configured-time occurrence, DST/missed-start and dispatch-time rules, provider execution and renewed Windows/DPI acceptance remain. Provider dispatch is later.

### Post-hardening v1 features

1. **Email, SMS & Customer Communications** — schema19/planning/review groundwork, persisted history/attention, saved-data one-off review, navigation/cancellation corrections, inactive-SMS reapproval, the bounded alpha.27 Friday planning proof and alpha.27.1 read-only retained-snapshot handling are recorded; complete configured-time schedule/acceptance work, then safe real delivery and acceptance.
2. **Deterministic configurable Container Type ordering** — define duplicate-order handling and reorder UX without hard-coded priorities.
3. **Dashboard** — complete the mandatory design gate before implementation.
4. **Business Information & Branding** — business logo, shared output identity and placement/fallback rules.
5. **Customer operational analytics/polish** — useful sorting, lifetime totals and remaining appropriate polish; the Customer Statement workflow already exists.
6. **Production Backup / Restore / Recovery** — user backup, validated restore, scheduling/retention and recovery drill; accepted lineage-migration backup is not a substitute.

Recovery design and commercial/licence investigation may precede their implementation/release milestones. Existing defects and acceptance work do not authorize beginning a later feature first.

### Release closure

- Resolve the import Review dead end and execution failure detail; complete relevant real-workbook acceptance.
- Close BT-RPT-009/010, BT-MF-006, BT-BATCH-010/011, remaining entry interactions, mixed/multiple-line BT-CORR-022 acceptance and BT-OPS-012 recovery.
- Settle BT-AUD-006 search/filter/export scope, BT-AUD-010 ImportRun routing, audit-retention policy and commercial activation. Preserve unresolved decisions rather than guessing.
- Complete final security, audit and reliability review, including secrets, support-safe logging, authorization, transaction/concurrency, integrity/migrations and crash/restart behavior.
- Complete BT-REL-013 third-party/commercial release compliance: dependency/SBOM inventory, licence/notice/asset provenance, explicit QuestPDF eligibility, SQLite/native redistribution, distributable notices/package validation and reviewed signoff.
- Complete installer/upgrade/deployment, full v1 regression and acceptance, and v1.0 release.

BT-PV1-009 remains `POST-V1`; commercial v1 must explicitly choose to ship without technical activation or formally reschedule it into v1. No choice is made here.

## Existing import defects and acceptance

### Implemented import foundation

- [x] Read-only Analyse/Map/Review, worksheet classification and Source-only planning.
- [x] Conservative normalized matching with reasons; new-customer Create/Skip and existing-match confirmation/override for eligible rows; session decisions survive navigation.
- [x] Legacy default Blue / `(Y)` Yellow / `(Bulk)` Bulk parsing and explicit unknown-token mapping.
- [x] Authoritative Excel B/Fwd reconciliation, cutover OUT/IN, transactional writes and live/workbook revalidation.
- [x] ImportRun SHA-256 duplicate protection, relational movement provenance and conservative legacy backfill.
- [x] Changed-workbook/same-cutover Replace / Correct discovery, comparison and atomic replacement; stable configured container identity; preserve legitimate same-day/later non-import activity.
- [x] Forced failure after final SaveChanges/before Commit regression proves rollback and exact-source retry eligibility.
- [x] Administrator Import History with run/replacement/linked-movement/correction details.
- [x] BT-IMP-022 normal-cutover opening-reconciliation snapshot implemented; historical uncaptured detail is labelled honestly. Current real-workbook/UI acceptance remains separate.
- [x] Earlier production-workbook and exact-reimport regression evidence exists; it does not prove every possible conflict can be resolved.

### Open Review workflow defect — reported 24 November 2026

- [ ] Resolve the operator-reported dead end: Review lists customer type/source conflicts and unresolved balance rows while Confirm new / Confirm existing / Map container can all show zero. Existing confirmation excludes conflict rows. `docs/ImportWizard.md` previously overclaimed that customer type conflicts were resolved.
- [ ] Expose each blocking customer, worksheet/source row and reason, connect dependent balance-row errors to their customer conflict, and provide an actionable resolution or precise source-correction route before readiness is claimed. Missing B/Fwd and total mismatches also need intelligible affected-row context. This is existing import acceptance cleanup, not the completed same-cutover Replace / Correct feature.
- [ ] Settle the business/data decisions before implementing cross-sheet resolution: JOP can appear on both Cash and Account sheets because obsolete entries were retained. Do not silently choose a type, sum duplicate snapshots, drop balances/movements, merge identities or rewrite a customer's type. Row-selection/combination/type-change semantics require explicit agreement and service-level enforcement.
- [ ] Retest JOP-style cross-sheet conflict, Excel/BinTracker type mismatch, dependent unresolved rows, missing B/Fwd and total mismatch against the agreed behavior, including Back/Next, no-write/cancel and execution revalidation.

The defect is recorded against the existing matching/review/reconciliation contract (BT-IMP-003/004/007/008). The specific resolution design is not implemented or approved by this documentation correction. A new permanent ID is required before implementing any genuinely additional business rule.

### Other remaining import work

- [ ] **BT-IMP-014:** useful transactional execution failure report identifying row/customer/container. This applies after execution starts; it does not by itself resolve the Step 3 conflict workflow.
- [ ] **BT-IMP-015:** cropped/small Review action icons, especially containers, and approved rounded metric tiles.
- [ ] Real-workbook fresh import/populated merge, read-only review/decision persistence, history readability, repeat/changed-source protection and failure/security acceptance in `TEST-CHECKLIST.md`.

## Feature details in the approved order

### 1. Email, SMS & Customer Communications

Local P4 has recorded Core contracts, Communications service/UI/settings entry points, schema19 startup/migration integration and tests in addition to the accepted preferences/projection/clock/audit groundwork. These files are not by themselves proof of complete planning/review. Live providers, operational credentials, worker dispatch and delivery remain later work.

- [x] Approved local-v1 BT-COMM-001..011 contract and P2 protected-clause/permission clarification. Account/Cash-COD and active/inactive customers qualify from any positive corrected per-type balance, without cross-type credit netting. Administrator authority and independent default-on Operator manual-run/one-off and scheduled-approval capabilities are settled; Viewer has no send/approval authority.
- [x] Local P4 documents business-shared runs, stable actor attribution, per-command current-authority revalidation, authorization-revision invalidation, immutable fresh decisions for unchanged content and separate cross-date active-cycle/same-cycle guards. The uploaded protected specification/baseline/register amendments are preserved.
- [x] P4 integration-repair checkpoint records schema19 structural/startup/replacement protections and the exact 1084-test gate above, with legacy delivery evidence retained rather than synthesized.
- [x] Implement provider-neutral whole-list planning/refresh/itemised preview and operational review UI groundwork. Alpha.22 History/Needs Attention navigate exact immutable message revisions, keep skipped exclusions distinct from actionable blocked/held rows and create no provider/delivery evidence. This check records static/focused implementation only, not whole P4 acceptance.
- [ ] Finish and accept the first coherent implementation: saved-data one-off UI behavior and inactive-SMS/status-template reapproval are implemented at focused evidence level; complete remaining schedule cases, retained migration/recovery evidence, custom icons and Windows/DPI acceptance. Preserve durable planning/review, settings/defaults/permissions without live secrets, corrected eligibility, whole-list change counts and top-level Reminder Runs / History / Needs Attention UI. No provider submission or simulated Accepted/delivery result.
- [ ] Focused tests prove saved-data one-offs require exact persisted preview/confirmation, the automatic opt-out exception never bypasses channel opt-out/provider suppression, and eligible inactive SMS preview/status-template reapproval retains unchanged approvals and immutable earlier decisions. Alpha.27 additionally proves the saved Friday 1 pm/Scheduled-with-approval defaults plus inclusive Friday cutoff and explicit review approval through the existing caller-supplied business-date path. Alpha.27.1 proves the exact diagnosed cancelled gap opens with an unavailable current snapshot and no writes, valid runs remain usable, revision 2 is never substituted, and unexplained/conflicting shapes reject. Still settle execution-time occurrence/DST/missed-start, prove remaining concurrency/rollback boundaries, custom icons and laptop/larger-display UI behavior.
- [ ] Before dispatch: settle live sign-in, unattended worker authentication, credential storage/rotation/backup/recovery, provider capability/suppression verification, DST/shutdown/clock/missed-start behavior and exact wording. These are later gates unless they change the persisted planning contract.
- [ ] Implement business-owned Gmail API / Microsoft Graph / secure SMTP / None and Texto / None; channels independent, no automatic fallback. Enforce three-second baseline pacing, one active submission per mailbox and provider backoff.
- [ ] Implement durable Accepted / Delivered / Failed / Uncertain attempts; reconcile lost responses, retry only definite temporary failures, prevent duplicates/overlap, hold uncertainty, allow authorised same-day safe resume, review later-day remainder and cancel without losing accepted outcomes; audit the complete lifecycle.
- [ ] Final real-provider, template, authorization, history/detail and Windows/DPI acceptance.

Default schedule is Friday 1 pm in configured business time, including Friday activity, no ageing threshold, approval required. Modes remain Manual only / Scheduled with approval / Fully automatic. Email body is itemised by Container Type with no v1 PDF or link; final copy remains pending. Settings uses General / Email / SMS / Schedule / Permissions. Communications navigation remains below Customers; Import remains modal. Dashboard integration remains a seam for its later milestone.

### 2. Deterministic configurable Container Type ordering

- [x] Configurable Display Order and dedicated Containers navigation already exist; they are not the missing feature.
- [ ] Define deterministic duplicate-order handling and useful reorder UX, then implement and accept it. Preserve configurable priorities; do not hard-code Blue/Yellow order.

### 3. Dashboard

- [x] First-pass Returned Today / Taken Today / Outstanding / Requires Attention summary exists.
- [ ] Complete the design gate above and BT-DASH-001..009: useful/scoped metrics, attention list/drill-through, recent activity, by-container summary, useful chart/trends/comparisons, ageing decision, forecasting/anomaly hooks and both display sizes.
- [ ] Implement and accept the agreed design; do not treat an existing quantity threshold or four cards as the completed operational Dashboard.

### 4. Business Information & Branding

- [x] Business Name, Trading Name and configurable textual Default Report Header exist; fallback remains Header → Trading Name → Business Name → BinTracker.
- [x] BinTracker product icon/logo and common Form branding exist separately from the operator's business identity.
- [ ] Business logo and one authoritative branding model/service for PDFs/statements/email/generated output.
- [ ] Agree storage, formats, dimensions/aspect ratio, fallback, header/footer placement, per-output switches and coexistence of names/logo/header without duplicate-looking output. Leave room for HTML email header/signature reuse.

### 5. Customer operational analytics/polish

- [x] Type-ahead code/name search, stale-detail protection and Container-Type-separated balances (BT-ARCH-003) exist.
- [x] Customer Statement save/open/print workflow exists from Customers and Reports.
- [ ] BT-CUST-004: operator-selectable sorting by code/name/outstanding/credit/last movement; default name ordering is not the complete feature.
- [ ] BT-CUST-005: useful lifetime OUT/Taken and IN/Returned totals.
- [ ] Remaining Customer/Container/Business Information usability/audit/retained-link/large-monitor acceptance in the active checklist.

### 6. Production Backup / Restore / Recovery

- [x] Developer backup/load/fresh tools and verified lineage-migration backup/rehearsal exist.
- [ ] User-facing production backup and validated restore with confirmation.
- [ ] Scheduled automatic backup, configurable destination/retention and general pre-upgrade backup.
- [ ] BT-OPS-012 stopped-client recovery: preserve failed DB, validate/stage verified backup, handle SQLite sidecars and rerun read-only integrity/FK/schema/preflight before startup; retain pre-lineage backups in v1.
- [ ] Corrupt/inaccessible database diagnostics, recovery documentation and actual restore/recovery drill. Developer tools and an exact-copy migration rehearsal do not close this milestone.

## Implemented areas with remaining acceptance or decisions

### Reports

The bounded [Incremental simplification plan](../TECH-DEBT.md#incremental-simplification-plan) first consolidated PDF table-cell styling across four reports in alpha.24. Alpha.26 then removed only the Outstanding Containers raw-movement calculation after exact projection-backed result proof and a supported schema16-startup/upgrade/report check; broader migration/recovery and other report compatibility remain. The broader BT-RPT-010 consistency/print/DPI pass remains open, and neither simplification closes Communications P4 or changes the approved product sequence.


- [x] Customer Statement; two-page Market Floor; Outstanding/as-of-date; Daily Movements; both Weekly views; Movement History with persisted Movement ID; Monthly Summary; Daily Print Pack.
- [x] Reports hub + integrated workspace pages/breadcrumb, compact chrome, accepted hosting smoke corrections, typed sorting, live filters/Customer-on-Enter, displayed-order PDF/CSV, optional Notes, source/adjustment controls and current-business-date guards.
- [x] Corrected operational reporting, per-type positions, Market Floor Account/Cash/credit and B/Fwd semantics, audited PDF/CSV and bounded Task20 preview/print/DPI evidence.
- [ ] BT-RPT-009 native Excel export decision; BT-RPT-010 final cross-report consistency/print/DPI release pass; BT-MF-006 genuinely high-Yellow-day stress validation.

Detailed report behavior remains authoritative in BusinessRules/FunctionalSpecification/register; removing duplicate prose here does not remove requirements.

### Single Entry / Batch Entry

- [x] Implemented keyboard-first entry, pending Current/With Draft preview and Dashboard refresh; accepted Batch Ctrl+Enter/Tab and same-process retention/post-add reset.
- [x] Security Batch E BT-BATCH-012 owner-only recovery, no Administrator bypass, bounded parsing/quarantine, revisioned Save/Clear tombstones and durable command replay.
- [ ] BT-BATCH-010/011 full Windows Continue / Save / Discard recovery, removal/failure/same-process clauses; edit/update/remove/Enter/Esc, async-load/cancel, focus and navigation regressions. Implemented behavior is not a new coding task unless acceptance exposes a defect.
- [ ] Current-candidate Single Entry reset/preview/save/audit/role regression and native initial-lineage/receipt acceptance remain as specifically listed in the checklist.

### Correction / reversal and audit

- [x] Bounded Task20 mutation, restored-line continuation, output-anchor/concurrency, native detail/Administrator review, corrected reports/print and Windows 1920x1080/150% plus larger-effective-workspace matrix passed through alpha.9.10.
- [x] Review-state filtering, exact-event acknowledgement, persistent reminder, reviewer/time, immutable originals, permission/transaction/concurrency/idempotency protections and stable lineage authority exist.
- [ ] BT-CORR-022 mixed/multiple-Reversed-line operator acceptance; do not promote from the accepted one-Reversed-line path alone.
- [ ] BT-AUD-006 broader Find/Search + multi-field filtering + filtered/current-sort CSV export scope decision; not implemented. Preserve clear/reset, match navigation, return-from-detail position, UTC/user/action/entity/description/success/review/reviewer/time fields, redaction and audited export if adopted.
- [ ] BT-AUD-010 ImportRun audit-event routing decision; existing movement/batch/acknowledgement routes are accepted.
- [x] Audit-coverage matrix exists in `docs/AuditCoverage.md` (BT-AUD-001).
- [ ] Complete end-to-end coverage for future Communications/production operations, durable upgrade/recovery evidence and explicit audit-retention/archive policy (BT-AUD-012); no retention period is assumed.

## Final v1 release checks — repeat on the actual release candidate

Earlier alpha evidence is retained; these are not claims that nothing has ever been built or tested.

- [ ] Full semantic/current-state/Markdown/roadmap/version reconciliation and mechanical audit (BT-REL-001); clean Release build, zero warnings/errors and all automated tests (BT-REL-008).
- [ ] Whole-product authorization, secrets, support-safe logging, transaction/concurrency/integrity/migration and crash/restart review; no unresolved v1 Security findings.
- [ ] Fresh install/first Administrator → customers/import → balances/entry/correction → reports/Communications/Dashboard/branding → backup/restart/restore/upgrade end-to-end acceptance (BT-OPS-008).
- [ ] Repeat real-workbook fresh/merge/rollback/exact-repeat/changed-workbook tests and correction/report regression on the final candidate; earlier successful tests remain completed evidence above.
- [ ] General 100%/125%/150% DPI and larger-monitor acceptance, including remaining artwork/spacing/button polish. Bounded Task20 DPI acceptance remains accepted, not erased.
- [ ] BT-REL-013 commercial compliance, dependency/SBOM/notices/assets/QuestPDF/SQLite-native review and packaged-material validation.
- [ ] Windows installer/package, database/config-preserving upgrade, versioned rollback guidance, signing decision and configuration permissions.
- [ ] Explicit commercial activation decision; complete all six feature milestones and v1.0 acceptance before production release.

## Post-v1.0 / commercial roadmap

- [ ] Authenticated API/central suitable SQL provider and desktop/web/phone clients. PostgreSQL is likely, not exclusive. Preserve provider/client-neutral Core/Services contracts, request identity/business clock, Data-owned provider mechanics, idempotency and database-enforced concurrency. Inventory SQLite SQL/PRAGMA/migration/local-file/tooling/test assumptions before provider implementation; do not add a generic Repository merely for migration. Then deliver host/provider, configuration, concurrency and central backup/recovery tests.
- [ ] WinUI 3 Windows UI v2 evaluation after v1: responsive/DPI/accessibility/control styling/chart/navigation/large-monitor/longevity benefits versus migration cost. Keep WinForms if fit; no predetermined rewrite. Revisit the tabled fully integrated Reports workspace here.
- [ ] **Customer-list-only import mode**: names-only, code+name, CSV/XLSX/custom sources; reuse matching/normalisation/merge preview without requiring containers/B/Fwd/OUT/IN/reconciliation.
- [ ] Explicit import intents: Customers only / Customers + opening balances / Full migration.
- [ ] Reusable **Import Profiles**: legacy/custom profiles, standard BinTracker template, configurable mappings and persisted token aliases.
- [ ] Optional fuzzy-match suggestions requiring explicit approval; never automatic merging.
- [ ] Custom Report Designer and separate legacy/custom report-template/layout import.
- [ ] Customer portal, barcode scanning, multiple depots, iPhone/Android and hosted/centrally managed deployment.
- [ ] Licensing/activation/support tooling under BT-PV1-009, subject to the commercial-v1 decision above.
- [ ] Onboarding/import workflow for new businesses.
- [ ] BT-CORR-013/014 high-risk/historical correction policy and formal period closing/locking, audited override/reopen and grace period; no invented quantity/age thresholds or automatic close-yesterday rule.
- [ ] Retain the 11 POST-V1 Security findings and their individual register prerequisites.

Candidate ideas needing confirmation remain automatic updates (BT-OPS-010), README screenshots (BT-PV1-011) and expanded developer documentation (BT-PV1-012); they are not silently made v1 promises. Audit search/export remains the explicit BT-AUD-006 decision above.

## Permanent roadmap rules

Milestone numbers follow substantial scope; fixes follow `docs/Versioning.md`. Accepted alpha.4 artifacts and BT-ARCH-008..015 remain protected. Business-rule/architecture/report details live in their authoritative documents; alpha history lives in CHANGELOG and dated evidence records. Every permanent registered requirement remains in the ledger even when grouped here. Full per-build audit discipline, separate manual acceptance and candidate-bound evidence remain mandatory.
