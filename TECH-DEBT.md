# Technical Debt

## Accepted logical-lineage architecture and residual operations work

- Alpha.8's physical-batch partial-lineage guard is retained only as schema16 compatibility; normal schema17 runtime uses the accepted logical-lineage authority and must never regress to physical MovementBatch identity.
- BT-20-P2/P3/P4 and the corrective passes delivered normal lineage composition, native Audit/History detail and Restore/RemainReversed UI. The complete Task20 acceptance inventory passed through alpha.9.10 Item 8, including 827/827 canonical automation, the 1920×1080/150% and separate 1920×1080/100% matrices, and clean final integrity/FKs/domain counts. BT-CORR-018..033 are reconciled individually to accepted/static status; completed lineage is no longer a current implementation blocker. The distinct stopped-client recovery route BT-OPS-012 and production Backup/Restore remain planned.
- BT-ARCH-018 Stage A and alpha.10 closed the protected whole-codebase layer audit and its four accepted remediations. BT-ARCH-018-P4 is committed/pushed at `9f2e6b6`. Security Batches A–G are accepted through alpha.20. Accepted alpha.21 implements Batch H/BT-SH-047..050 through SDK/dependency locking, fail-closed advisory scanning, SDK security analyzers and verified package checksums; independent review and the exact-candidate 1024/1024 BAT passed at application commit `94c43d7`. Current security totals are 37 `FIXED`, 0 `CONFIRMED-V1`, 0 `REVIEW-V1`, 11 `POST-V1` and 2 `NOT-APPLICABLE`: 0 Security-register findings block v1. FIX8 is committed/pushed at `980b30ad`; final release review remains.
- PostgreSQL/API/portal/handheld/WinUI delivery remains post-v1. v1 debt closure is clean boundaries/provider-neutral semantics, not speculative infrastructure.

Engineering improvements that are not currently user-facing defects. Product work belongs in `docs/Roadmap.md`; active defects/limitations belong in `KNOWN-ISSUES.md`.

## Incremental simplification plan

Use the independently reviewed 0.5.0-alpha.23.2 candidate as the baseline. Its canonical Windows gate passed 1,104 tests. Treat that result as evidence for that candidate only. The simplification plan is separate from Communications acceptance.

1. **Completed in alpha.24: shared PDF table cell styling.** Daily Movements, Weekly Movements, Monthly Summary and Movement History now use one plain internal header/body helper pair. Their layout, columns, data, number formatting and caller-specific null-to-blank behavior are unchanged in source. Four representative alpha.23.2/alpha.24 PDF pairs matched pixel-for-pixel at 144 DPI. The supplied alpha.24 BAT log reports a clean 1,104-test run but contains no candidate manifest, so it does not independently prove exact-candidate identity or close BT-RPT-010.
2. **Completed in alpha.26: Outstanding Containers calculation authority.** The report now requires the operational projection and no longer calculates directly from raw movements. Shipping WinForms already registers that authority and reaches report resolution only after startup migration/readiness. Focused proof covers exact corrected as-of rows, signed per-type balances, last movement dates, inactive/credit/zero/filter/order/total behavior, snapshot failure and schema16 startup followed by the projection-backed report. Direct Outstanding reporting on an unmigrated schema16 service-only composition is retired; historical migration, backup/recovery, ledger evidence and other compatibility routes remain.
3. **Then simplify state and boundaries one workflow at a time.** Prioritize duplicate balance rules, import review state and Communications run versus content revision responsibilities. Remove pass-through wrappers or mappings only when callers and responsibilities show they are redundant. Keep provider-neutral service boundaries and the future API/database direction. Preserve authorization, balances, lineage, transaction safety and recovery. Startup and recovery changes require a demonstrated benefit and equivalent failure protection.
4. **Reduce repeated verification work.** Use focused behavior checks during development and the required canonical gate on the stabilized candidate. Keep migration fixtures distinct from normal runtime fixtures. Reuse the verified operator runner and existing evidence when it applies. Consider duplicated status maintenance separately under the established governance rules.

Measure progress by fewer implementations of a rule, fewer copies of state that must agree and fewer places to edit. Keep each change independently reviewable.

## Architecture

- Continue separating WinForms presentation from reusable Services/domain policy so future mobile/web/CLI clients can reuse business logic.
- Extract large views/forms (especially Import Review) into smaller components.
- Centralise typography, spacing, buttons, cards and DPI-safe UI primitives.
- Keep database provider configuration isolated; avoid SQLite-specific assumptions in core business rules where practical.

## Database / data integrity

- BT-20-P1 corrects the EF client relationship so loaded schema17 MovementBatch deletion cannot null tracked member IDs. Data explicitly preserves schema16 persisted `SET NULL` compatibility while schema17 capability validation requires immutable `RESTRICT/NO ACTION`; later activation/rehearsal must retain both proofs.
- Normal startup and staged developer-marker handling now route through the R4 Data coordinator, and WinForms retains the ready session through host lifetime. Companion leases coordinate participating processes only; old/nonparticipating clients must still be stopped for later retained-data rehearsal/deployment.
- BT-20-P1 fixes exactly the characterized Dashboard/customer/container/Import snapshot gaps by reusing the existing provider-consistent transaction seam. Preserve Task19 Daily Print Pack and provider-neutral application contracts; any later snapshot change requires new result-affecting evidence rather than blanket transactions.

- Add source-row/import-profile metadata needed for changed-workbook correction tooling.
- Review useful database-level constraints/indexes rather than relying only on service validation.
- Preserve the passed exact-copy retained-data rehearsal evidence and later perform an actual stopped-client recovery drill when separately authorized; neither substitutes for the user-facing Backup/Restore workstream.
- Review SQLite concurrency assumptions before production and before any network/shared deployment.
- PostgreSQL remains a candidate for future simultaneous multi-computer deployment; do not enable it until concurrency, migration and deployment are designed/tested.

## Import

- Operator-reported Review conflicts are an acceptance defect, not merely cosmetics: type/source conflict statuses are excluded from existing confirmation and source row metadata is not exposed by reconciliation columns. Link dependent balance issues to their customer conflict and settle safe row/type decisions before implementation. BT-IMP-014 execution failure detail remains separate. See `docs/ImportWizard.md`.

- Older replacement runs created before alpha.19.12.1 cannot have exact correction-difference detail reconstructed if their replaced movement rows are already gone. History explicitly labels these as “not captured by the build that created this run”; do not fabricate/backfill differences.
- Import Run history is intentionally read-only. Do not add deletion/edit controls; corrections flow through Replace/Correct so provenance remains intact.
- Import/replacement comparisons must use stable database identity (`ContainerTypeId`) for configured containers; display names/tokens are presentation only and must never become reconciliation keys.
- Preflight context must include cutover/profile identity whenever UI decisions depend on same-cutover history. Do not rely on execution-time guards to discover state the operator needed to see earlier.
- Same-cutover replacement baseline is historical, not current-state: use legitimate movements strictly before the cutover date while excluding the prior ImportRun. Same-day/later Manual/Batch activity must remain outside the corrected workbook reconciliation and survive on top.
- Replacement comparison currently summarizes changed net customer/container positions and movement counts. A future Import Run details UI can add line/source-row differences without widening the replacement safety boundary.
- Historical alpha.19.x provenance backfill intentionally links only `Adjustment`/`ExcelImport` rows with a strict `IMPORT-<numeric id>` reference that resolves to an existing ImportRun; do not broaden inference to Manual/Batch rows.
- Keep Review/reconciliation planning pure/read-only and reusable.
- Transaction execution must always rebuild/validate against the live database immediately before writes. Under explicit schema-17 composition, corrected projection, eligibility, replacement deletion and import writes share the caller-owned serializable transaction; do not regress to a separate projection snapshot.
- Exact re-import identity uses SHA-256; future Import Profiles should add profile/parser version to provenance.
- Changed-workbook same-cutover correction must operate only on records linked to the prior ImportRun and must never touch legitimate operator movements.
- Manual legacy token aliases are session-scoped today; future Import Profiles should persist reusable aliases per profile.
- Keep no-token Blue default distinct from unknown explicit token. Unknown explicit tokens must never silently become Blue.
- Keep legacy Buyer-prefix parsing inside the legacy profile rather than generic importer behaviour.
- Keep normalization conservative. Fuzzy matching may be offered post-v1.0 as a suggestion only.
- Customer-list-only import should be a post-v1.0 explicit import intent that reuses matching/confirmation but bypasses balances.
- Add broader non-production Excel fixtures covering strange/custom workbook layouts without committing private business workbooks.

## Reports

- Report grids populated with `Rows.Add(...)` must trigger any content-based column sizing explicitly after population; `DataBindingComplete` does not run for manually added rows.

- Integrated detailed report pages must be responsive to the available main-workspace area rather than fixed desktop dimensions. Filters/actions keep their required height; result grids consume the remaining client area.

- Reports page is a launcher. Keep Market Floor inline; detailed/filter-heavy reports use integrated main-workspace pages, with one active hosted page per report. Movement History uses the same host and also remains the operational correction/reversal surface.

- Market Floor is an operational ~4am document: maximise readable type while guaranteeing front + reverse pagination.
- Both Market Floor pages must derive density from actual rendered row load, including extra non-standard container rows and likely wraps.
- Blue is implicit on Market Floor; non-standard regular containers such as Yellow must be explicit.
- `IsSpecialFloorReportContainer` is authoritative for the Special Containers block; Bulk is special in the production configuration.
- Cash/COD credits stay with Cash/COD; only Account credits belong in the separate CREDIT block.
- Adjustment movements change book/opening position and must not be presented as physical Taken/Returned movements.
- Extract reusable report layout/export primitives as the catalogue grows.
- Keep report-specific legacy presentation rules out of core balance semantics.

## Customer UI

- Customer master/detail filtering must suppress async selection events during reload and only display a currently visible result.
- Dirty-state snapshots remain per editor, but the operator-facing **Save / Discard / Cancel** dialog is shared. Consider extracting the remaining navigation/snapshot mechanics if more editable master-data screens are added.
- Consider common validation/error-display helpers for edit forms.
- Save button could visually indicate pending editor changes; this is polish, not a data-loss blocker now that navigation guards are implemented.

## Login UI

- During the bounded alpha.9.10 Item-8 check at 1920x1080/100%, the larger effective workspace made the Login username and password fields look disproportionately wide. Functionality and DPI accessibility were unaffected. Future visual polish should constrain their maximum logical width while preserving DPI scaling and responsive layout; this observation is not a Task20 blocker.

## Communications

- Provider credentials must never be stored in plain text or committed configuration.
- Make reminder sends idempotent/retry-safe to avoid duplicate Email/SMS after timeouts.
- Store enough provider response metadata for support while avoiding sensitive payload leakage.
- Keep reminder eligibility/business rules separate from provider adapters.
- Complete the approved durable planning model alongside retained legacy `ReminderDelivery` evidence. Local P4 schema19 groundwork must preserve legacy rows as legacy/unverified; customer-reminder provider attempts and Accepted/Delivered/Failed/Uncertain delivery evidence belong to later dispatch. The separate BT-COMM-012 Settings-test attempts do not complete that lifecycle. Preserve immutable attempts and link retries/reconciliation rather than overwriting evidence.
- Design background-worker authentication/authorization, secret access/rotation/backup/recovery and crash/restart ownership. Do not reuse an interactive desktop session as implicit scheduled authority.
- P2 settles account/Cash-COD and active/inactive eligibility, prepare/view/approve and one-off authority, automatic/channel/provider suppression, inactive SMS selection and status/template-change reapproval. Local P4 settles shared actor/ownership/authorization-revision and schema19 migration/recovery design and records its integration-repair gate. Complete whole-list planning/review against those decisions; final copy and DST/shutdown/clock-change/missed-run execution boundaries remain later work.
- Prove Gmail API, Graph, secure SMTP and Texto capabilities/outcome mappings with business-owned accounts; approved targets are not provider verification.
- Keep post-v1 API/central SQL hosting and additional provider adapters outside the local-v1 slice while retaining reusable provider/client-neutral contracts.

## Security / operations

- Add structured application error/support logging with redaction.
- Formalise secret storage before Email/SMS or hosted services.
- Review authorization at both UI and service layer.
- Add production backup/restore abstractions separate from Developer Database tooling.
- Define installer/update signing and upgrade rollback strategy.

## Testing

- Keep the Import failure-injection seam test-only/no-op in production; use it for deterministic transaction-boundary regression tests rather than exposing runtime failure controls.
- Continue the regression rule: when a real defect is found, add a reproducing automated test where practical.
- Add Release-build CI/validation in addition to Debug.
- Add high-DPI automated/manual acceptance coverage.
- Keep Windows 11 at 1920x1080/150% as the frequently-used laptop manual acceptance gate while retaining layouts that expand sensibly on the substantially larger primary production display. Do not replace normal DPI scaling with globally smaller fonts or WinForms-specific business rules.
- Add stress fixtures for Market Floor row-density extremes.

## Database provider readiness

- Perform a PostgreSQL readiness audit before central multi-user deployment.
- Inventory SQLite-specific PRAGMA/raw SQL/schema upgrade paths, file-path assumptions and developer backup/reset tooling.
- Avoid adding a generic Repository abstraction solely for provider portability; keep provider-neutral business behaviour in Services and isolate provider-specific infrastructure.

## Reporting foundation

- Historical reporting deliberately derives as-of-date positions from the movement ledger. Do not introduce daily snapshot persistence unless a measured performance/recovery need justifies it.
- Outstanding CSV export is implemented; PDF/print presentation remains part of the Reports phase.


## Dependency wiring

- Constructor dependency changes must be propagated to every manual WinForms construction site. Prefer consistent DI/factory patterns where they reduce the risk of stale constructor calls without obscuring ownership/lifetime.


## Report filter/action layout

- Do not pack all filters and report actions into one FlowLayoutPanel. Use separate filter/action rows in detailed report pages so DPI wrapping cannot hide action buttons.


## Report sorting

- Formatted numeric grid cells (for example `72 OUT` / `3 CREDIT`) must never rely on default string sorting. Keep an authoritative typed row model attached to the grid row and compare the underlying numeric value.


## Report output consistency

- PDF and CSV should use the same displayed-result snapshot helper rather than independently re-reading the service result, otherwise on-screen sorting can diverge from exported output.


## Daily report master-data choices

- Daily Movements currently reuses the Outstanding reporting service to discover configured Container Types for its filter list. A shared report-filter/master-data provider may be worthwhile once more report pages need the same choices; do not duplicate direct DbContext UI queries.


## WinForms button labels

- WinForms treats `&` as a mnemonic marker by default. Literal ampersands in button labels must be escaped as `&&` (or mnemonics explicitly disabled) so labels such as `Generate & Open` render correctly.


## Report filter semantics

- Avoid two controls that appear to select the same semantic concept. Daily Movements separates normal entry Source from the explicit Opening Adjustment inclusion toggle.


## Detailed report control bands

- When detailed reports have many controls, use separate auto-sized semantic rows (filters / options / actions) rather than relying on one or two wrapping FlowLayoutPanels. This prevents DPI-dependent action clipping.


## Report export option semantics

- If one option affects multiple export formats, name it by the shared concept rather than a specific format. Daily Movements uses `Include notes in exports` for both PDF and CSV.


## Report filter master data

- Detailed report Container Type selectors now use `IContainerTypeService` as the authoritative configured master-data source rather than deriving choices from current outstanding balances.
- Include inactive configured types in historical report selectors; deactivation must not make historical activity unfilterable.


## Multi-view report export consistency

- Reports with multiple grids/views must export the **selected report view**, not silently fall back to the detail dataset. Weekly Movements PDF and CSV both follow the selected Daily Detail / Weekly Overview tab and its displayed ordering.


## Business branding assets

- Business Information currently stores textual business details only. Future branding support should avoid scattering logo/header handling across PDF/email code.
- Prefer one reusable branding model/service that supplies logo, custom header text, fallback behaviour and placement rules to reports, emails and other generated output.


## Test/service visibility

- Tests must not depend on internal concrete report services solely to call implementation helpers. Prefer public interfaces/results and independent expected-value calculations.


## Documentation consistency

- Current-state docs must not retain superseded UI semantics after a later patch changes them. Historical behaviour belongs only in `docs/CHANGELOG.md`.
- `docs/RoadmapCoverageMatrix.md` is the cross-check for major pre-v1/post-v1 workstreams; update it whenever roadmap scope moves.


## Documentation/process drift risk

- Past development allowed current-state documentation to drift from implemented behaviour. Treat the mandatory full-build audit as a permanent control, not a temporary cleanup measure.
- If a build changes behaviour without reconciling current-state docs, that build is incomplete even if it compiles/tests successfully.


## Report movement-row duplication

- Daily, Weekly and Movement History currently have closely related movement-row DTO/query projection code. Do not prematurely introduce a generic report abstraction, but consider extracting shared typed movement-report primitives if Monthly/other reports create meaningful maintenance duplication.


## Report refresh concurrency

- Live filter refresh uses asynchronous report queries. If future reports become slow or network-backed, consider cancellation/debouncing so rapidly changed filters cannot waste work or allow an older query to overwrite a newer result.
- Customer free-text deliberately refreshes on Enter rather than every keystroke to avoid unnecessary queries.


## Product-vs-business branding separation

- Keep the BinTracker product logo/icon separate from Business Information branding assets. Report/email identity must not accidentally substitute the BinTracker logo for the operator's own business logo.
- WinForms v1 uses restrained product branding; richer visual treatment belongs in the later WinUI 3 evaluation.


## WinForms docked-Panel autosize

- Avoid using an AutoSize `Panel` as a sizing boundary around docked/wrapping report controls. Weekly demonstrated that the parent can under-measure a docked AutoSize child after FlowLayout wrapping. Prefer AutoSize `TableLayoutPanel` containers when child preferred height must drive following rows.


## Form branding inheritance

- All WinForms windows now inherit `BinTrackerForm` so application icon behaviour is centralized. New forms should inherit `BinTrackerForm`; do not reintroduce per-form icon file loading.


## Sidebar branding width

- Keep product-branding dimensions tied to the real sidebar width rather than relying on a large fixed logo column plus oversized wordmark font. Recheck at non-100% DPI when sidebar branding changes.


## Customer Statement workflow ownership

- `CustomerStatementWorkflow` is the single WinForms orchestration point for statement period selection, save/open path and PDF launching. Keep Customers and Reports entry points thin so future Email Statement support can be added once rather than twice.


## IWin32Window owner typing

- Shared WinForms workflows should accept `IWin32Window` owners, but callers must avoid null-coalescing different concrete control types without first normalising to the interface type.


## Monthly report query scaling

- Monthly Summary currently filters the movement set in EF Core and performs the final customer/container grouping in application memory. This stays provider-neutral for SQLite/PostgreSQL. If movement volume becomes large after central PostgreSQL deployment, benchmark and move grouping into a provider-neutral SQL-translatable LINQ projection where useful.


## Local build SDK selection

- BinTracker targets .NET 8 and currently pins SDK 10.0.404 in `global.json`, with prerelease disabled. Developer and CI machines must have the selected SDK and fail closed on incompatible configuration.


## Build SDK policy correction

- alpha.23.3 incorrectly pinned the repository to an uninstalled .NET 8 SDK. The pin was removed in alpha.23.4.
- BinTracker continues targeting .NET 8 while using a compatible installed SDK as the build host.
- If deterministic SDK pinning is introduced later, first install/standardise that SDK on development/CI machines and test the failure path.


## Full-ZIP overlay semantics

- Full release ZIPs cannot delete stale files when extracted over an older folder. The historical alpha.23.3 SDK-file self-heal is superseded; preserve the current pinned `global.json` and prefer extracting full builds into a clean folder.


## Packaging/version drift prevention

- Source/current-document version consistency is now mechanically checked by `Audit-BinTracker.ps1` before Windows restore/build/test.
- ZIP filename/root-folder identity still requires the packaging step to validate the archive itself before delivery.
- Do not rely on a prose claim that the audit was completed when these checks have not actually run.


## Reports launcher mock-up assets

- alpha.24 embeds the approved report icon artwork directly from the approved Reports mock-up to prevent later icon substitution/drift.
- If the Reports hub is reimplemented in WinUI 3 post-v1, treat these visual assets and hierarchy as design reference unless a new design is explicitly approved.

## Movement correction/reversal workflow placement
- Movement History is the accepted contextual Correct/Reverse entry point for alpha.8 and preserves its reporting behavior.
- Revisit whether correction needs a dedicated Movements operational surface only after Windows/operator acceptance and real usage evidence; avoid duplicating the correction engine.
- Audit Trail review-state visibility/filtering, selection-aware acknowledgement and authoritative movement/batch detail are implemented; preserve their accepted/static distinctions in the requirements register. Broader search/general filtering/CSV export and ImportRun drill-down remain explicit release-decision enhancements (BT-AUD-006/010), not implemented claims.
- Audit retention/archive policy remains a pre-production decision (BT-AUD-012); do not introduce cleanup that weakens append-only evidence or silently assumes indefinite database growth is acceptable.
- Persistent Administrator review reminder is implemented and accepted (BT-AUD-013). Keep review count/state/navigation outside the WinForms panel so a future WinUI 3 native `InfoBar` is a presentation replacement, not a business-logic rewrite.
