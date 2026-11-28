# BinTracker Full Reconciliation Report

## 24 November 2026 — Roadmap corrections merged with current local P4 documentation

**Use the new Local-P4 patch, not the earlier GitHub-baseline patch.** This candidate is based on all 27 Markdown files and two JSON baselines in `BinTracker-current-docs-20261124-143324.zip`. The ZIP captures local uncommitted P4 work ahead of pushed HEAD `69329cd475b603865cc4ae9029469b1199f80ab5`. Local application/test/audit source was not included, so this pass does not independently verify that implementation. Relevant pre-P4 import/security source was inspected at that HEAD earlier; P4's local records are kept distinct from that source evidence.

### High-level position and exact next step

Core tracking, the report catalogue, correction/reversal/native review and the A–H security foundation are implemented with recorded bounded acceptance. The current milestone is Communications. Its operative P4 checkpoint records a passing **integration-repair candidate**, not completion of the entire no-dispatch planning/review feature.

The uploaded checkpoint records manifest `7223305543478daf747e07e0da24c0969243e536dac2299b051c854def728cf0` passing SDK 10.0.404, 322 unit + 715 integration + 47 WinForms = **1084/1084**, zero failed/skipped and zero warnings/errors. The continuation itself was edited afterward; neither that later worktree nor these new documentation changes may claim that tested manifest. Original log/JSON paths and hashes remain in CONTINUATION unchanged.

**Next: complete actual provider-neutral whole-list planning/review.** The P4 continuation explicitly calls for Services/Core planning/refresh with exact eligibility/itemised-preview proof, followed by operational Reminder Runs / History / Needs Attention and preview UI completion in the same no-dispatch slice. Do not insert another preparation-only pass, redesign the settled actor/schema rules, declare the slice accepted from source filenames, or jump to provider dispatch. Whole-slice review and applicable Windows/DPI/migration/recovery acceptance still remain. Real provider connections and safe dispatch come afterward.

### What changed and why

| Correction | Reason |
|---|---|
| Rebuilt Roadmap around one six-feature sequence | Old Priority/number lists competed with the approved order |
| Separated completed foundations, open defects/acceptance and final-release reruns | Checked items under Remaining and empty release boxes made delivered work look unfinished |
| Marked per-type balances, Statement workflow, text header, audit matrix and existing Display Order correctly | These exist; customer analytics, logo/shared branding and deterministic reorder UX are distinct remaining features |
| Condensed alpha correction history while keeping permanent requirement scope | Current plan was obscured by repeated checkpoint narrative; history is retained in dated records and Git |
| Recorded import Review resolution/discovery gap separately from BT-IMP-014 execution diagnostics | Detecting a conflict and blocking is not a usable resolution workflow |
| Corrected stale normal/dormant import language and old0.4 version-policy heading | Accepted lineage is activated; local P4 further extends startup to schema19 |
| Preserved local P4 design/baseline/evidence and corrected stale no-service/actor/schema prerequisite claims | The uploaded docs contain newer shared-business actor/revision/approval/cycle and schema19 rules absent from pushed MD |
| Updated active checklist stale Batch C/G closure claims and undefined marker | Later recorded milestone closure supersedes old pending statements; genuine manual retests remain |
| Changed only BT-SEC-008/011 from PLANNED-V1 to IMPLEMENTED-STATIC | The dedicated hardening workstream ran in the protected order, and the audit source implements the v1 blocker. This is not a new accepted release |

The uploaded active P4 continuation is not replaced by a new ChatGPT handoff. Only a subordinate documentation-overlay note is inserted before its first historical section. Removing that note recovers the uploaded continuation exactly after line-ending normalization. All newer BusinessRules and FunctionalSpecification clauses and both uploaded JSON baselines are preserved; all Communications register rows remain identical to the upload.

### Import warnings and what remains to fix

| Warning | Actual meaning / limitation |
|---|---|
| Source-sheet conflict | A normalized customer has multiple source types. JOP on Cash and Account is this case. Detection occurs before an existing match is selected |
| Customer type mismatch | The one source classification disagrees with its matched BinTracker customer |
| Unresolved customer matching | A balance row has no review match or is blocked by SourceConflict/TypeMismatch; these can be dependent rows rather than more customers |
| Missing B/Fwd | No parsed opening value; no agreed automatic zero/fill policy |
| Excel total mismatch | B/Fwd + OUT - IN disagrees with workbook target |

The screenshot's three unresolved rows may be dependent on the two customer conflicts; their exact identities cannot be inferred from counts. Customer matches and reconciliation expose customer/status, but the current confirmation flow excludes conflict statuses. Reconciliation results carry SourceWorksheet/SourceRow while the inspected grid omits those columns, and there is no issues-only/resolve workflow. Detection tests do not prove resolution.

BT-IMP-014 is genuinely relevant failure-reporting work, but covers failure after execution starts. The pre-execution Review gap is now explicitly open under existing matching/reconciliation acceptance; same-cutover Replace/Correct is a separate implemented feature. Agree which JOP entries, balances/movements and classification should count before coding. Do not silently sum or discard snapshots, merge identities or rewrite type. Expose each affected entry and dependency, offer agreed valid actions/source-correction guidance and revalidate before commit. New business rules require a permanent ID before implementation.

### Project rundown

| Area | Delivered / recorded | Remaining |
|---|---|---|
| Customers, containers and entry | Core management/search/per-type balances/dirty guards, Single/Batch entry and user-owned draft groundwork | Sorting/lifetime totals; detailed entry/async/Esc/edit/remove smoke; full BT-BATCH-010/011 recovery acceptance |
| Reports | Statement, Market Floor, Outstanding/as-of, Daily, both Weekly views, History, Monthly, Print Pack; integrated pages and audited PDF/CSV | Native Excel export decision, final cross-report release pass and high-Yellow-day stress |
| Import | Transactional/provenance/reimport/history foundation | Review conflicts/row discovery; execution failure detail; cosmetics; explicit current-workbook/history acceptance |
| Correction/reversal | Logical immutable mutation/projection/audit/review and bounded Task20 acceptance | BT-CORR-022 mixed/multiple-reversed-line manual proof; separate recovery and release regression |
| Security | A–H/layer audit closed; 37 FIXED / 11 POST-V1 / 2 NOT-APPLICABLE; zero current v1 finding blockers | Continuing blocker/final security/reliability review; no need to restart completed hardening |
| Communications | Local P4 schema19, actor/permission revision, shared-run/approval/cycle groundwork and exact integration-repair gate recorded | Whole-list planning/refresh/preview and operational review UI completion first; full applicable acceptance; then secure providers/dispatch/scheduling/retry/uncertainty/cancel/resume and real delivery |
| Ordering | Configurable Display Order/navigation | Deterministic duplicate/reordering UX |
| Dashboard | Basic four-card summary | Mandatory approved design then useful KPI/attention/drill-through/activity/charts/ageing/forecast hooks/layout |
| Branding | Business text/header; product icon distinct | Business logo and shared generated-output identity/storage/placement/fallback |
| Customer analytics | Search, per-type positions and Customers/Reports Statement | Operational sorting and lifetime OUT/IN |
| Recovery | Developer tools and verified migration-backup rehearsal | Production manual/scheduled backup/retention/restore, stopped-client BT-OPS-012 recovery and real drill |
| Release | Build/audit/package/version infrastructure | Logging/authorization/secrets/integrity/reliability review, audit retention, installer/upgrade/rollback/signing, compliance/notices/SBOM/QuestPDF/native redistribution, activation decision and complete v1 acceptance |

**Approved order:** finish Communications (including later safe real delivery) → Container ordering → Dashboard design/implementation → Business Branding → Customer analytics/polish → Production Recovery → release closure. Existing defects/acceptance and early recovery/compliance design do not reorder feature milestones.

Post-v1 retains API/central suitable SQL provider (likely PostgreSQL), WinUI3 evaluation rather than predetermined rewrite, web/phone clients, portal, barcode/multiple depots, customer-only/import intents/profiles/fuzzy suggestions, report designer/template import, hosted deployment, onboarding, activation/support tooling and high-risk/period-lock policy. All 11 post-v1 Security findings remain. Candidate scope decisions, including BT-AUD-006, are not silently promoted into v1.

### Requirements and evidence

All 265 IDs/scopes/definitions are preserved relative to the uploaded register; only two status fields change. BT-SEC-008 static evidence: accepted layer closure cd53f9c precedes hardening A d883638 through H `94c43d7`, before Communications contract work `02f81b7` / `69329cd`; actual upstream ancestry and order guard were inspected. BT-SEC-011 static evidence: upstream Audit-BinTracker.ps1 checks inventory/dispositions/fixed evidence and rejects version 1.0 with CONFIRMED-V1/REVIEW-V1 rows. No new execution of the guard or final-release acceptance is claimed, and no local modified audit source was supplied.

Totals: **146 IMPLEMENTED-STATIC, 44 IMPLEMENTED-ACCEPTED, 47 PLANNED-V1, 24 POST-V1, 4 NEEDS-CONFIRMATION.** These are not a percentage-complete estimate; static may need manual acceptance and planned includes recurring release gates. The other 263 rows, all 11 Communications rows, protected definitions/overlaps and both uploaded JSON baselines remain unchanged. Old August BT-AUD-006 deferral remains historical; current candidate/NEEDS-CONFIRMATION scope is not silently resolved by that older record.

### Inventory of all 27 Markdown files


Each file was inventoried and checked for roadmap-relevant requirements, current-state claims, gates, evidence and historical context. This is a focused project-status reconciliation, not a claim to re-prove every business/architecture clause or rerun all application tests.

| File | Result |
|---|---|
| AGENTS.md | Reviewed authority/process/security/acceptance gates; unchanged |
| README.md | Added current import Review limitation; retained version/features |
| KNOWN-ISSUES.md | Added Review acceptance blocker; corrected misleading incomplete-report-catalogue heading |
| TECH-DEBT.md | Recorded Review defect separately from cosmetics/execution diagnostics |
| TEST-CHECKLIST.md | Added defect acceptance, corrected stale C/G pending closure and undefined marker; preserved genuine retests |
| docs/Architecture.md | Preserved all P4 actor/revision/cycle semantics; clarified accepted18 versus local19 status and current milestone |
| docs/AuditCoverage.md | Existing coverage matrix confirmed; future/recovery audit gaps remain; unchanged |
| docs/BalanceReconciliation.md | Reviewed B/Fwd/target arithmetic and no double counting; unchanged |
| docs/BusinessRules.md | Reviewed type/per-container/import/replacement/report/correction/Communications invariants; unchanged |
| docs/CHANGELOG.md | New dated change/decision entry; original history preserved |
| docs/CONTINUATION.md | Original P4 checkpoint retained with one subordinate documentation note; next implementation unchanged |
| docs/Database.md | Preserved P4 schema19 model/structural protections; clarified historical schema18 foundation and candidate status |
| docs/DevelopmentWorkflow.md | Reviewed continuity, evidence/status, canonical gate and Git rules; unchanged |
| docs/DocumentationAudit.md | New dated pass/evidence/validation-limits entry; prior records preserved |
| docs/FunctionalSpecification.md | Reviewed migration/report/Communications/Dashboard/branding/compliance clauses; definitions unchanged |
| docs/ImportWizard.md | Corrected resolution overclaim and warnings; distinguished accepted lineage from local schema19 extension |
| docs/LegacyContainerRules.md | Reviewed known/unknown-token rules and legacy scope; unchanged |
| docs/MasterData.md | Confirmed Display Order/header exist and logo absent; unchanged |
| docs/RELEASE-NOTES.md | New documentation-only note; no new version/build acceptance |
| docs/ReconciliationReport.md | This current detailed report; older reports explicitly historical |
| docs/ReimportSafety.md | Corrected normal/compatibility runtime status; replacement semantics unchanged |
| docs/RequirementsAcceptanceRegister.md | Two justified static-status corrections and explicit import acceptance note; other rows unchanged |
| docs/Roadmap.md | Rebuilt current plan, implementation/acceptance/release distinctions and complete retained scope |
| docs/RoadmapCoverageMatrix.md | Synchronized import gap, analytics groundwork and release remainder |
| docs/SecurityHardeningRegister.md | Recounted all 50 rows/dispositions; fixed evidence left unchanged |
| docs/Testing.md | Recorded defect proof boundary/future acceptance and validation limitation; historical test results unchanged |
| docs/Versioning.md | Historical 0.4 transitional rule labelled correctly; current version policy/evidence unchanged |


### Validation and application boundary

Supplementary checks compare every uploaded/new file, the exact two permitted register status deltas, all Communications register rows, protected specification definitions/overlaps against the uploaded baseline, unchanged JSON/security/business clauses, original P4 continuation recovered by removing its one overlay note, historical evidence suffixes, six-feature order/design/release clauses and patch forward/reverse application against a disposable exact-upload worktree. Actual results are recorded in DocumentationAudit. These checks do not certify local application source or substitute for the mandatory PowerShell source/specification/order audit.

PowerShell/dotnet are absent here; no new audit/BAT/product/Windows/retained-data/provider result is claimed. Apply only the new Local-P4 patch with `git apply --check` first. It is bound to the uploaded documentation snapshot; subsequent local edits may require another merge. It does not modify source/tests/scripts/schema/dependencies/credentials/database or stage/commit/push. Run the mandatory documentation/source audit in the Windows repository after application; any failure remains blocking. Do not rerun a full BAT merely to repeat the old integration-repair checkpoint: follow the operative P4 next-implementation/review/candidate gate instructions for final closure.

## Historical reconciliation records — non-operative

The older dated records below describe their own candidates; their statements about current runtime, unfinished correction or Print Pack and scope are historical, not instructions for local P4. No historical facts are rewritten.

## 8 October 2026 BT-RPT-017 fixed-header clarification

Alpha.9.8 passed automated/build gates but failed real Movement History layout acceptance at 1920×1080/150%. Its synthetic `▲99` width reservation preserved the former all-single-line header implementation by inflating structural columns, crushing Notes/Status and still causing horizontal overflow. The Item-8 corrective instruction explicitly permits clean two-line headings such as Movement ID and Entered by while preserving visible multi-sort direction/priority and stable layout.

BT-RPT-017 is therefore narrowed only in presentation geometry: an applicable grid may configure a fixed one- or two-line header layout, and active sort indicators must remain visible inside that configured layout without any sort-driven header/grid height or column-width change. Explicit filled-triangle direction/priority captions and typed multi-sort behavior remain mandatory. This does not authorize dynamic wrapping, hidden indicators or sorting layout shifts. The audit now requires the fixed wrapped-header path for Movement History, preserves established single-line behavior for auto-sized report headers and rejects restoration of the failed synthetic-reservation method. BT-RPT-017 remains `IMPLEMENTED-STATIC`; the separate Task20 Item-8 Windows/display matrix subsequently passed on alpha.9.10.

## 29 August 2026 lineage architecture reconciliation

Alpha.8 physical-MovementBatch correction remains the implemented safety baseline but is insufficient after partial reversal/correction. Planned BT-CORR-018..033 now governs logical roots/lines/full generations. Read-only v16 preflight found 28 deterministic roots, repeated correction chains and two partial-reversal batches with no ambiguous/invalid/cross-import component. BT-CORR-009/015 remain stable with explicit supersession; BT-ARCH-008 central deployment is post-v1 while v1 groundwork remains mandatory.

Reconciliation candidate: **v0.4.0-alpha.23.5.2**

## What was actually inspected

This reconciliation did **not** claim access to a queryable raw transcript of every ChatGPT conversation ever held. The available personal-context history query returned no additional BinTracker entries.

The reconciliation therefore used the strongest sources actually available:

1. all BinTracker requirements/decisions/defects surfaced in the current conversation context;
2. the complete current alpha.23.5.1 source package;
3. **166 BinTracker ZIP archives** present in the working file archive, spanning early v0.1 builds through the current v0.4 line;
4. historical Roadmap/README/Test Checklist/Specification documentation recovered from those archives, including the large alpha.19.8 acceptance checklist and early v0.2 README;
5. the current **125 C# source/test files** and **21 pre-reconciliation Markdown files**;
6. current build/audit scripts and version/package metadata.

This is deliberately narrower than saying “every raw chat turn,” but substantially broader than the previous current-doc-only audits.

## Reconciliation defects found in alpha.23.5.1

The previous “full audit” was not complete. This pass found:

1. `TEST-CHECKLIST.md` baseline and Build gate still said alpha.23.5 rather than alpha.23.5.1.
2. `TEST-CHECKLIST.md` said historical alpha checklists had been removed while still containing many alpha-specific historical sections.
3. Outstanding Containers acceptance still referred to a separate **Run Report** button, contradicting the later agreed live-filter / Customer-on-Enter interaction standard.
4. `docs/Testing.md` still required the header to report an **8.0.x SDK** and a compatible .NET 8 SDK, contradicting the corrected current build policy (net8 targets, compatible installed SDK 10.0.400, no restrictive pin).
5. `TECH-DEBT.md` still said SDK drift was resolved by repository-root `global.json`, directly contradicting the later removal of that invalid pin.
6. `docs/ImportWizard.md` said a changed workbook/same cutover “still needs” the controlled replacement workflow even though Replace/Correct is implemented.
7. `docs/ImportWizard.md` listed **Import Run history/details UI** as remaining even though the current code/docs state says it is implemented.
8. `docs/DocumentationAudit.md` contained corrupted duplicate candidate headings caused by earlier broad version replacements: three unrelated entries all labelled alpha.22.6 and two unrelated entries labelled alpha.23.4.1.
9. `Audit-BinTracker.ps1` only checked a small handful of current-version/roadmap terms and a brittle hard-coded count of 21 Markdown files. It did not protect the acceptance checklist, requirement identity, stale SDK statements or contradictory importer state.
10. Final ZIP identity was documented as mandatory but not backed by a repository packaging/verification script.

These findings are why the new requirements register and stronger mechanical gates were added in this candidate.

## Small/permanent requirements recovered and retained

Historical acceptance material contained small behaviors worth keeping permanently rather than relying on memory:

- Login Enter/default behavior, masked passwords and consistent password-eye behavior.
- Keyboard-first Single Entry and Batch Entry shortcuts.
- Single Entry's complete post-save reset/focus behavior.
- Batch draft-line edit/update/remove/recalculation and Esc edit-mode behavior.
- Customer screen Current Position/Recent History usability and no large blank bands.
- Container Type duplicate-name/short-code protection, rename-link preservation, display-order effects, inactive history, Special Floor flag and audit events.
- Business Information header fallback behavior and Business Information audit.
- Market Floor exact operational page/duplex rules, B/Fwd semantics, credit formatting and historical regeneration.
- Import Review no-write behavior, explicit decisions/mappings and resizable/DPI-safe review behavior.

These are represented in `docs/RequirementsAcceptanceRegister.md` even when they originated in an old alpha-specific checklist.

## Post-v1 details recovered from archived roadmaps

The current roadmap had retained shorthand for several post-v1 ideas but had lost useful detail. Recovered details now remain explicit:

- Customer-list-only import sources: names-only, code+name, CSV/XLSX master lists and custom workbooks.
- Explicit import intents: **Customers only**, **Customers + opening balances**, **Full migration**.
- Customer-only mode must reuse matching/normalisation/merge preview but must not require container mapping/B-Fwd/OUT/IN/reconciliation.
- Import Profiles include legacy/custom profiles, a standard BinTracker import template and configurable mappings for other businesses.
- Legacy token aliases can eventually persist in Import Profiles.
- Fuzzy suggestions remain opt-in suggestions only; never automatic merge.
- Custom Report Designer and legacy report-template/layout import remain separate from data import.

## Historical ideas preserved but not silently promoted

A few items appeared in limited early documentation and are therefore recorded as `NEEDS-CONFIRMATION`, not assumed v1 commitments:

- additional Audit Trail screen filtering/export polish;
- automatic application updates;
- pre-beta README screenshot set;
- expanded developer-documentation set.

This distinction prevents both forms of scope loss: silently forgetting an old idea and silently turning a weak historical mention into a firm v1 requirement.

## Current code-state checks used in reconciliation

Static source inspection confirmed:

- report services remain behind Services + EF Core/`IDbContextFactory` boundaries;
- all current CSV-capable reports contain their report-specific CSV audit event;
- product icon/splash/common Form infrastructure exists;
- email/SMS customer flags and `ReminderDelivery` persistence groundwork exist, but provider delivery is not implemented;
- business text identity exists, but business-logo/output-branding implementation remains planned;
- movement correction/reversal workflow remains planned; current movement model does not yet provide the required full linked correction workflow;
- Daily Print Pack service/UI/audit wiring exists and still requires real Windows print acceptance;
- Batch draft crash/power-loss persistence is implemented; operator restart/kill smoke acceptance remains pending.

## Gate changes made by this reconciliation

- Added permanent `RequirementsAcceptanceRegister.md` with stable IDs, scope, status and provenance.
- Rebuilt `TEST-CHECKLIST.md` as an active acceptance checklist instead of an accidental mixture of active and historical build notes.
- Strengthened `Audit-BinTracker.ps1` to validate the register, checklist version, required documents, stale contradictory phrases and key requirement IDs.
- Added `Package-BinTracker.ps1` to create and reopen the ZIP and verify sole root/version/package identity.
- Reconciled stale SDK, importer and technical-debt statements.
- Repaired identifiable corrupted headings in the historical Documentation Audit and documented the repair.
- Restored detailed post-v1 import requirements to the roadmap/register.

## Remaining verification boundary

This environment can statically inspect source and package structure, but it is not the user's Windows production/test machine. `Build-BinTracker.bat` remains the compile/automated-test gate, and manual WinForms/PDF/print/DPI acceptance remains explicitly human-tested rather than being falsely marked complete.

## 2026-08-24 Import provenance / Audit Trail decision

- BT-IMP-022 added as a v1 requirement after controlled DB-backed testing showed normal new-cutover imports generated opening adjustments without persisting the before/Excel/adjustment comparison once their movement rows were later replaced.
- `Replaces` remains reserved for same-cutover Replace/Correct lineage; normal later cutovers do not falsely replace legitimate historical runs.
- BT-AUD-006 was explicitly resolved from candidate/NEEDS-CONFIRMATION to post-v1/POST-V1: Audit Trail search/filter/export is desired but lower priority and is not a blocker for the current v1 import-provenance correction.
