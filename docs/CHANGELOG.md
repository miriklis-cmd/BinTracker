## v0.5.0-alpha.29.8

- Adds cancellable Google browser sign-in and clear timeout recovery. An explicit Gmail API-disabled response points to the OAuth client's Cloud project.
- Restores the embedded Settings headings, aligns top-level menu chevrons and keeps normal-height Email and SMS Save buttons visible. Google setup help wraps and keeps Close inside the scrolling content.
- Lists edited Settings field names in the discard prompt and uses successfully saved sender fields as the new baseline. Uses the supplied Communications, Containers and Batch Entry sidebar artwork.
- Corrected native draft menu disposal, initial draft focus and selection, customer-scope labelling and the Current run card border. History now shows each saved revision and labels the run status separately from channel results.

## v0.5.0-alpha.29.7

- Corrected Settings save isolation, channel status ordering, pre-stage departure checks and commercial Gmail setup guidance. Updated only the Containers and Batch Entry sidebar glyphs.

## v0.5.0-alpha.29.6

- Corrected Settings navigation cues, embedded administration content, first-open provider setup and the explicit provider Save workflow.

## v0.5.0-alpha.29.5

- Added Settings navigation indicators, a Communications sidebar icon, compact channel layouts, and save-on-choice provider selection with error recovery.

## v0.5.0-alpha.29.4

- Fixed cancelled or unauthorized test-send preparation leaving an interrupted submission claim. Gateway exception diagnostics are fixed text, and Settings uses one read for the latest attempt and backoff.

## v0.5.0-alpha.29.3

- Fixed loss of unsaved Operator permission checkbox edits when returning to Permissions or refreshing the Operator list.

## v0.5.0-alpha.29.2 (9 December 2026)

- Replaced the Settings card/button layout and Communications tabbed dialog with the approved embedded menu plus single-page workspace, without duplicating alpha.29.1 services or provider paths.
- Added plain-language enum presentation, provider-specific setup visibility, explicit connection evidence states, sentence-case test actions, direct Email/SMS pages and independent Operator permission checkboxes with no raw revisions/booleans.
- Retained the established profile, business, users, Import Excel/History, audit and developer workflows. In-Settings navigation retains edits; leaving with unsaved settings requires explicit discard confirmation.

## v0.5.0-alpha.29.1 (9 December 2026)

- Replaced the scope-incompatible Gmail profile call with OpenID userinfo verification and deterministic browser/provider seams; the verified account email must match the configured sender before any credential write, while Gmail permission remains `gmail.send`.
- Made the committed Submitting transition the cross-process ownership claim, exposed interrupted attempts after restart as Outcome unknown, blocked fresh tests until explicit no-send/no-retry Administrator acknowledgement, and preserved active ownership plus append-only evidence.
- Replaced fixed provider credential targets with installation/physical-database-environment scopes and connection identities that invalidate old confirmations. Fresh/copy/managed replacement requires reconnection; separate test/live scopes cannot overwrite each other.

## Historical v0.5.0-alpha.29 (8 December 2026)

- Implemented BT-COMM-012 as a bounded Settings test-send workflow. Google Workspace uses interactive Desktop OAuth with PKCE/loopback callback, the least-privilege `gmail.send` scope and Gmail `messages.send`; Texto uses bearer authentication, `/balance` verification and `/send` acceptance.
- Added Windows Credential Manager storage for OAuth client/refresh-token material and Texto API keys. Provider configuration and submission remain Data-owned; WinForms only gathers intent and confirms the exact fixed test.
- Added durable append-only `CommunicationTestAttempt` evidence, current persisted Administrator checks, exact operation/fingerprint replay protection, three-second email pacing, persisted provider backoff and explicit Accepted/Failed/Uncertain classification. No customer/run/revision identity is fabricated and no uncertain submission is retried.
- Preserved None, Microsoft 365, Secure SMTP and Texto provider choices. Only Google Workspace and Texto are enabled in this candidate; there is no fallback. Customer reminder dispatch and unattended scheduling remain pending.

## v0.5.0-alpha.28 (4 December 2026)

- Added the Excel Import Review **Resolve issues** workflow for exact-existing type mismatches, safe cross-sheet selection, dependent unresolved rows and verified missing B/Fwd values.
- Bound repair decisions to the execution fingerprint and live transactional re-planning; stored verified value/reason/source provenance even when deliberate zero generates no opening-adjustment movement.
- Added exact KAY (177 of 178 balance rows ready), combined multi-issue/unsafe-source and SQLite verified-zero regressions. Windows/operator acceptance and the canonical BAT remain pending.
- FIX1 binds type repair to the exact live ID/saved type across reconciliation, replacement comparison and execution; validates source selection before filtering; and restores the pre-alpha.28 fingerprint for requests without issue resolutions while fingerprinting non-empty repairs.
- FIX2 consumes included populated duplicates one-to-one and retains all rows when matching exclusions exceed them. Step 3 now shows stale type repairs, clears them explicitly and discards their old ordinary confirmation so the live match must be reconfirmed.

## v0.5.0-alpha.27.4 (3 December 2026)

- Removed the fixed 48-pixel History/Needs Attention timestamp-row height that clipped alpha.27.3's second Prepared line at 150% scaling.
- Sized every populated review row from the greater of its WinForms preferred row height and formatted Prepared-cell preferred height, including initial handle/font/width changes and list reloads.
- Replaced the stale exact-height contract with populated pre/post-reload preferred-size checks in both tabs. Existing column widths, typed sorting, preview formatting and service/data behavior are unchanged.

## v0.5.0-alpha.27.3 (3 December 2026)

- Corrected the shared History/Needs Attention grid after live alpha.27.2 smoke: Prepared/Run/Channel now receive 155/120/95 effective pixels, timestamp rows receive 48 pixels for exactly two lines and flexible Reason yields space first.
- Normalized existing CRLF/LF/CR separators only for lower-preview Windows rendering, preserving blank lines, separator-free bodies and every persisted communication identity/content field.
- Added focused contracts for both review grids, full Manual/Scheduled labels, typed chronological sorting and both multiline/verbatim preview bodies. Alpha.27.2's 1,113-test BAT remains historical; alpha.27.3 requires a fresh exact-candidate gate.

## v0.5.0-alpha.27.2 (2 December 2026)

- Corrected Communications widths/order from the alpha.27.1 1920×1080/150% smoke: Reminder Runs now shows a compact persisted current revision, preserves flexible Issues/Reason space and gives the fixed operational fields the operator-adjusted widths.
- History and Needs Attention retain one typed record per row while formatting Prepared UTC as date plus full time-with-seconds on two lines. Their shared grid keeps typed timestamp sorting, manual resizing and full clipped-value access.
- Added one presentation-only reason formatter across current runs, History, Needs Attention and persisted preview diagnostics. Skipped, blocked and held states remain distinct; raw stored codes remain available without changing stored reasons, eligibility, approval, audit or delivery behavior.
- Investigated the reported generic running taskbar icon against the exact alpha.27.1 Debug executable and a disposable database. The icon file has nine 32-bit 16–256 px frames and login publishes the branded window icon; renewed direct/operator launch shows the correct taskbar icon, so approved artwork and startup/icon code are unchanged.
- Alpha.27.1's exact candidate passed the canonical BAT with 1,112 tests before these candidate-defining corrections. Alpha.27.2 requires independent review, a fresh exact-candidate BAT and renewed Windows/DPI acceptance.

## v0.5.0-alpha.27.1 (1 December 2026)

- Diagnosed the one retained pre-alpha.23.1 cancellation snapshot gap and retained the finding that schema19 cannot independently prove the original balances because the historical content-fingerprint call did not bind the balance enumerable.
- Added a narrow read-only exception for exactly one Cancelled run at stored revision 3 with saved revisions 1/2 and matching successful 2→3 cancellation receipt/audit evidence. The current snapshot, counts, approval, preview and actions are explicitly unavailable; intact historical revision previews/approvals remain available and revision 2 is never substituted.
- Removed the proposed recovery service and Developer Database Tools entry point. An independent-review correction makes each saved revision validate its own counts/fingerprint rather than all run message IDs; the strengthened add-customer-between-revisions fixture preserves both historical previews without writes while active, unexplained and conflicting missing-revision evidence remains fail closed. Alpha.27's exact 1,107-test BAT remains historical evidence; independent review and a fresh gate are required.

## v0.5.0-alpha.27 (1 December 2026)

- Added one focused Communications regression over the existing persisted planning/review path. It proves the saved Friday 1 pm/Scheduled-with-approval defaults, an explicit inclusive Friday business-date cutoff, durable review and explicit scheduled approval, with no attempt/delivery writes.
- Production code, schema and public contracts are unchanged. The direct planning contract still takes caller-supplied business date/cycle identity; configured-time occurrence, DST/missed-start behavior and background authentication remain later unsettled worker decisions and are not inferred by this proof.
- Advanced Version/InformationalVersion to alpha.27; AssemblyVersion/FileVersion remain `0.5.0.0`. The complete Communications planning class passes 17/17 with zero failed/skipped. Independent review and a fresh exact-candidate canonical BAT remain required; no acceptance/status promotion is claimed.

## v0.5.0-alpha.26.1 (30 November 2026)

- Corrected two Integration fixture-composition regressions exposed by the failed alpha.26 canonical BAT. The shared schema17 harness no longer eagerly resolves Daily Print Pack/Outstanding for unrelated tests, and Security Batch A's throwing projection is scoped to Outstanding rather than globally redirecting Daily.
- Preserved the Outstanding projection-only production implementation, exact report assertions, schema16 migration/recovery coverage, authorization behavior and Communications P4 resume point. No production source changed in this correction.
- The required focused selection passed 226/226 with zero failed/skipped. Alpha.26 remains failed historical BAT evidence. Alpha.26.1 subsequently passed independent review and its exact-candidate canonical BAT with 1,106 tests, then was committed/pushed as `a397f5c`.

## v0.5.0-alpha.26 (29 November 2026)

- Removed `OutstandingReportService`'s optional projection/raw-`BinMovements` branch. The required operational projection is now the sole Outstanding balance and last-movement-date authority, including shared transactional Print Pack participation.
- Added exact projection-backed cutoff proof for a correction moved earlier, with an unaffected credit control, and moved five ordinary report fixtures plus normal Print Pack characterization to the supported startup/mutation composition.
- Kept schema16 correction/reversal tests at their effective-ledger boundary and added supported schema16 startup -> current migration -> exact Outstanding report proof. Backup/recovery, migration catalogue, retained history, other reports and their compatibility branches are unchanged.
- Advanced Version/InformationalVersion to alpha.26; AssemblyVersion/FileVersion remain `0.5.0.0`. Focused affected integration coverage passes 41/41 with zero failed/skipped. Independent review and a fresh exact-candidate canonical BAT remain required; no acceptance/status promotion is claimed.

## v0.5.0-alpha.25 (28 November 2026)

- Added one focused Communications planning regression over the existing service/persistence path. It proves persisted inactive SMS preview/template identity, approval retention when content is unchanged, SMS-only approval invalidation after a saved template-changing status update, fresh approval, immutable historical revision/decision evidence and zero attempt/delivery writes.
- Production Communications behavior, schema and contracts were already correct and are unchanged. Permanent requirement statuses remain unchanged and P4 remains unfinished.
- Advanced Version/InformationalVersion to alpha.25; AssemblyVersion/FileVersion remain `0.5.0.0`. This candidate requires independent review and its own exact-candidate canonical BAT.
- Recorded the supplied alpha.24 report evidence accurately: four representative PDF pairs matched pixel-for-pixel at 144 DPI; its BAT log reports exit 0, passing audit/security, zero warnings/errors and 1,104 passed with zero failed/skipped, but no candidate manifest. That log does not independently prove exact-candidate identity or close BT-RPT-010.

## v0.5.0-alpha.24 (27 November 2026)

- Replaced the four duplicate Daily/Weekly/Monthly/Movement History PDF table header/body styling implementations with one internal helper pair.
- Preserved report data, column definitions, layout, numeric formatting, caller-specific null-to-blank behavior and balance calculations. BT-RPT-010 and Communications P4 remain open.
- Advanced Version/InformationalVersion to alpha.24. The alpha.23.2 1,104-test BAT remains historical pre-documentation evidence; this candidate still requires independent review, rendered visual comparison and the full canonical BAT.

## v0.5.0-alpha.23.2 (26 November 2026)

- Corrected the alpha.23.1 dirty-customer navigation regression: navigation Save/Discard no longer reloads and reselects source A before the outer destination-B handler resumes.
- The selection handler now reads the captured target and commits its ID/revision/fields only if that target is still selected, so a newer user selection remains authoritative.
- Added revision-enforcing two-customer behavioral coverage for Save, Discard, Cancel, failed Save, destination-only subsequent saves and deterministic in-flight stale-selection handling.
- Advanced Version/InformationalVersion to alpha.23.2. Alpha.23 and alpha.23.1 remain historical unaccepted evidence; P4 remains unfinished/unaccepted.

## v0.5.0-alpha.23.1 (26 November 2026)

- Corrected cancellation to copy the current persisted run/message/balance plan into the new cancellation revision, preserving optimistic concurrency, exact historical preview and readable current run/list state without rebuilding from live customer data.
- Corrected the Customer one-off dirty guard so Save and Discard both reload authoritative persisted fields and revision before planning continues. A later editor save now uses the actual saved revision, while discarded values are neither retained nor persisted.
- Added persistence-backed cancellation/read/replay/authorization/concurrency/zero-dispatch assertions and a revision-enforcing customer fake covering Save-before-one-off and Discard-before-one-off behavior.
- Advanced Version/InformationalVersion to alpha.23.1. P4 remains unfinished/unaccepted; no full suite, canonical BAT, provider, dispatch, package or deployment evidence is claimed.

## v0.5.0-alpha.23 (25 November 2026)

- Implemented the saved-data Customer one-off planning/review UI flow with governed Save/Discard/Cancel handling, exact persisted preview identity/content and itemised positive Container Type balances.
- Replaced the impossible pre-preview confirmation flag with prepare-for-review followed by exact revision/channel approval. Existing service authorization, approval-time revalidation and stale-review publication remain authoritative.
- Added focused failed-save/cancel/discard, exact-preview/confirmation, automatic-opt-out exception, channel opt-out, Operator/Viewer authority, stale review and zero provider-attempt/legacy-delivery regressions.
- Advanced Version/InformationalVersion to alpha.23. This is unaccepted P4 source/focused evidence only; no provider, worker, scheduling, dispatch, package, deployment or delivery result was added.

## Unreleased — Roadmap and current-document reconciliation (24 November 2026)

- Rebuilt Roadmap as one current execution plan; removed duplicated alpha checkpoint narrative and misleading competing Priority/number sequences while retaining permanent requirements, feature order, Dashboard design gate and full post-v1 scope.
- Marked already-implemented per-type balances, statement workflow, audit-coverage matrix, textual header, configurable ordering groundwork and historical importer rollback/provenance evidence accurately. Kept genuinely incomplete features, specific acceptance and recurring final release gates open.
- Recorded the real Import Review source/type conflict and dependent-row resolution gap; distinguished it from BT-IMP-014 execution failure detail. No aggregation, row discard, customer merge or type-change policy is invented and no application fix is claimed.
- Corrected stale Import/Reimport dormant-schema wording and current-versus-historical status context across affected Markdown files. Reconciled against the operator-supplied local P4 ZIP; preserved all newer shared-business actor/revision/approval/cycle clauses, protected specification/baseline and original P4 continuation. The recorded 1084-test repair gate does not close whole-list planning/review, which remains next.
- Criterion reconciliation changes only BT-SEC-008/011 from PLANNED-V1 to IMPLEMENTED-STATIC, retaining IDs/scopes/definitions and the continuing v1 prohibition. All other register rows and protected specification baseline remain unchanged. Detailed rationale/evidence is in ReconciliationReport; no manual acceptance is promoted.
- Documentation-only, uncommitted; no version bump, application/test/script/schema/dependency/package change or Git commit/push. Product tests/canonical BAT are not claimed for this candidate.

## v0.5.0-alpha.22 (24 November 2026)

- Added operational Communications History and Needs Attention persisted-record lists with exact selected revision preview/context, actionable blocked/held inclusion and explicit non-failure treatment for skipped opt-outs/no-balance exclusions.
- Added compound run/revision/message identity checks, immutable historical-content retrieval, exact persisted aggregate validation that accepts Held as the schema19 residual state, complete approval channel/list-integrity guards, Services authorization and no-attempt/no-legacy-delivery proof.
- Added typed timestamp/status/revision/channel sorting with semantic customer/channel/revision tie-breakers, stable selection preservation, stale-detail clearing and compact resizable detail panes.
- Focused Release evidence passes 14 Communications planning integration cases and 4 WinForms contract tests with zero failed/skipped and zero build warnings/errors. P4, manual Windows/DPI acceptance and the exact-candidate canonical BAT remain pending; no provider dispatch, credential, scheduling or delivery lifecycle is claimed.

## Unreleased — Communications v1 contract reconciliation (16 November 2026)

- Independently approved and applied the protected Communications amendments for specification-local `BT-COMM-007..009` and permanent `BT-COMM-003..009`, including the matching specification-identity baseline entries; IDs, scopes and statuses remain unchanged.
- Settled planning/review eligibility and authority for account/Cash-COD, active/inactive, positive/zero per-type balances, Administrator/Operator/Viewer capabilities, one-offs, channel/provider suppression, inactive SMS selection and template-changing status reapproval. Exact copy, persisted actor/ownership/recovery, schema/migration/recovery and dispatch prerequisites remain pending; custom icons remain a UI-pass deliverable.
- Updated the fail-closed supported build SDK pin from unavailable 10.0.403 to installed 10.0.404 without changing .NET 8 application targets, dependency locks, version or security policy. The prior candidate BAT passed the source audit but stopped before compilation/tests because its exact SDK was unavailable; independent review and a fresh exact-candidate BAT remain required.
- Recorded the approved local-v1 Communications design and mapped the nine specification-local clauses to permanent `BT-COMM-001..011` by actual meaning, including the `BT-COMM-006` secure-credential-versus-send-workflow collision.
- P1 preserved the specification identity baseline pending independent review; P2 supplies that approval and updates only the exact protected entries mapped above.
- Materially resolved permanent `BT-COMM-011` under its stable ID: weekly email contains itemised outstanding balances by Container Type in the body, with no PDF or links in v1; final wording remains deferred.
- Defined the first implementation slice as durable provider-neutral planning/review with additive SQLite evidence and no provider submission. Persisted actor/ownership/recovery, schema/migration/recovery, provider/worker execution, authentication/secrets/schedule-execution details and all implementation/operator acceptance remain pending.
- No application code, tests, schema, dependency, version, database, provider account, package or accepted artifact changed. The accepted v0.5.0-alpha.4 artifact and 8/8 manual result remain historical evidence.

## v0.5.0-alpha.21 (6 November 2026)

- Repaired the source-audit governance path after pushed bookkeeping commit `1b0c200` exposed a PowerShell 5.1 UTF-8 decoding false positive and an impossible committed-HEAD self-reference. Strict UTF-8/LF-normalized historical comparison and exact accepted-application/bookkeeping validation remain; FIX8 separates no-write BAT evidence from later independently authorized Git closure, permits governed topic-branch/reintegration history, and binds the actual staged blobs/tree to the reviewed candidate without changing product behavior or version.
- Implemented Security Hardening Batch H (BT-SH-047/048/049/050): exact supported SDK pin, committed dependency locks, fail-closed online direct/transitive vulnerability scanning, SDK security-category analyzer enforcement and external verified package SHA-256 manifests. The first scan blocked GHSA-2m69-gcr7-jv3q in SQLitePCLRaw native 2.1.6; compatible 2.1.14 is now pinned directly.
- Corrected vulnerability-scan completeness so exactly seven expected project/framework pairs must be proven and the advisory result must independently cover those same seven projects; empty, partial, duplicate, malformed or unexpected results fail closed while legitimate zero-vulnerability output remains accepted.
- Kept checksum integrity explicitly separate from publisher identity/signing; no certificate or signature is claimed.
- Preserved .NET 8 targets and application/business/database behavior.

## v0.5.0-alpha.20 (5 November 2026)

- Fixed BT-SH-005 by bounding workbook file bytes, ZIP directory/entries, declared and actual expansion, XML parts/elements, worksheets, rows, cells and rectangular used ranges before ClosedXML parsing.
- Corrected package-part classification so binary printer settings are bounded binary content while `.xml`, `.rels`, `.vml` and genuine XML media types retain streamed XML/DTD protection.
- Added bounded desktop file reading plus Services and execution byte enforcement without changing supported `.xlsx`/`.xlsm` import semantics or transactional execution.
- Added deterministic real-workbook and hostile-input coverage for ordinary/boundary workbooks, excessive sheets, sparse ranges, row/cell budgets, compressed expansion and corruption.

## v0.5.0-alpha.19 (2 November 2026)

- Completed Security Hardening Batch F in source: BT-SH-027/033/034/035 are fixed by Data-owned connection-string construction, Windows physical-file identity, unconditional no-overwrite backup publication and leased flushed atomic settings/pending-marker publication.
- Added real Windows/SQLite coverage for hostile valid path characters, quote/delimiter builder round-trip, direct/hard-link/reparse aliases, existing and racing destinations, concurrent backup/settings/marker writers, interruption, locked/read-only targets, retained prior evidence, startup interpretation and normal Load staging.
- Advanced Version/InformationalVersion from accepted alpha.18 to alpha.19 while retaining AssemblyVersion/FileVersion `0.5.0.0`. Independent review found no blocking source defect; Jack/operator's exact-candidate canonical BAT passed audit/restore/build and 1011/1011 automated tests with 0 failed/skipped under SDK 10.0.403. The accepted candidate was committed and pushed as `1b95e5b`; no real/customer data, retained-database rehearsal, production Backup/Restore, package or deployment acceptance is implied.

## v0.5.0-alpha.18 (26 October 2026)

- Corrected the Batch E Save/Clear race with schema-4 owner envelopes, expected-revision compare-and-swap under one owner lease and atomic payload-free clear tombstones. Accepted Clear fences stale Save; newer accepted Save fences stale Clear; different owners remain independent.
- Persisted one `ClientOperationId` per logical draft and routed both WinForms Save paths through it. A committed batch whose recovery cleanup fails now survives restart as an idempotent replay of the original database batch/audit, while accepted Clear creates a distinct identity for genuine new work. Schema-3 owned recovery upgrades before execution.
- Added deterministic concurrency/failure/restart and schema-4 adversarial coverage. Corrective focused Release results pass 43/43 draft unit, 22/22 movement-entry SQLite and 43/43 adjacent WinForms cases; full operator BAT and manual BT-BATCH-010/011 acceptance remain pending.
- Completed Security Hardening Batch E in source: BT-SH-012/013/014/036/037 are fixed and BT-BATCH-012 is implemented-static through stable persisted-user-ID ownership below WinForms.
- Replaced the shared draft slot with owner-specific files, now schema-4 after FIX3. Services detach on account changes; owner-only Continue/Save/Discard uses exact stable ID; movement save rechecks owner after operational authorization; username/display/role/Administrator status cannot take over another draft.
- Preserved legacy ownerless and corrupt evidence through collision-resistant no-overwrite quarantine, including truthful diagnostics when quarantine fails. Added exact malformed-graph validation plus 16 MiB, 10,000-line and depth-8 recovery budgets with no partial recovery or silent truncation.
- Replaced the fixed `.tmp` with create-new GUID temporary files, durable flush, exclusive publication ownership and atomic replacement. Concurrent/stale temp and locked publication/discard failures preserve a valid prior draft or return controlled failure.
- Initial P6 evidence added cross-user, stable-ID, Administrator, malformed/ambiguous ownership, legacy, malformed graph, resource-bound, concurrency, interruption and quarantine regression coverage: 35/35 unit, 20/20 integration and 43/43 adjacent WinForms. FIX3's expanded final focused counts and additional integrity cases are recorded above.
- Advanced Version/InformationalVersion from alpha.17 to alpha.18 while retaining AssemblyVersion/FileVersion `0.5.0.0`. Independent review passed; the exact-candidate canonical BAT passed 998/998 with zero failed/skipped and a zero-warning/error build; commit `9bbb01a` is pushed. No real/customer data was changed.

## v0.5.0-alpha.17 (23 October 2026)

- Completed Security Hardening Batch D in source: BT-SH-038 and BT-SH-043 are fixed by the governed schema18 SQLite integrity migration.
- Added exact database `CHECK` enforcement for mapped string maxima using a deterministic .NET UTF-16 code-unit function, including nullable fields, `ContainerType.NameKey` and supplementary characters; retained text is never truncated, normalized or rewritten.
- Added database enforcement that every `ApplicationSettings` row has ID 1, while preserving normal singleton creation/update behavior.
- Extended startup/replacement classification, preflight, verified backup, atomic migration, postflight and retry behavior from schema17 to schema18 without changing accepted lineage identities, relationships, projection/mutation semantics, indexes, foreign keys, audit or business rows.
- Added focused real-SQLite tests for exact/oversize writes, Unicode, singleton corruption, fresh/upgrade paths, malformed retained data, constraint weakening, interruption rollback, postcommit recovery and preservation.
- Advanced Version/InformationalVersion from alpha.16 to alpha.17 while retaining AssemblyVersion/FileVersion `0.5.0.0`. Independent FIX2 review/input/handoff validation and the accepted exact-candidate operator BAT passed 959/959 under SDK 10.0.402; commit `462266c1adbfc741dcc957fe7d267406cf915fd3` is the pushed alpha.17 checkpoint.

## v0.5.0-alpha.16 (20 October 2026)

- Completed Security Hardening Batch C in source: BT-SH-015/016/039/040/044 now fail closed on undefined public/service enum inputs, arithmetic overflow, oversize master data and invalid report filters.
- Added provider-neutral `MasterDataLimits`, enum guards and checked quantity helpers; applied them across customer/container mutation, reports, balances, import/reconciliation, correction, Single/Batch entry and operational projection paths.
- Preserved accepted Unicode customer/container identifiers under the existing trim/invariant-uppercase rules without compatibility normalization, transliteration or retained-data migration.
- Added focused boundary/no-write/overflow/Unicode regression coverage, including invalid persisted draft direction quarantine and the prior Market Floor wraparound.
- Corrected the remaining import snapshot calculated-total boundary to accumulate in `long` and narrow only the final established `int` result; focused report/planner/import regressions cover both cancelled intermediate range crossings and atomic failure for a genuinely unrepresentable persisted adjustment.
- Advanced Version/InformationalVersion from alpha.15 to alpha.16 while retaining AssemblyVersion/FileVersion `0.5.0.0`. Independent review and the operator-owned canonical BAT remain pending.

## v0.5.0-alpha.15 (16 October 2026)

- Reconciled accepted P3 repository truth on 17 October without a version or runtime change: promoted only the specified permanent requirement rows, retained BT-AUD-010/CORR-026/CORR-031 at mixed/static status, and recorded BT-AUD-006 as unresolved.
- Moved BT-BATCH-012's implementation into Security Batch E with BT-SH-012, made Communications the first post-hardening feature, recorded normal `master` development governance and corrected the accepted master/final-BAT checkpoint.
- Added planned release/productisation requirement BT-REL-013 for third-party/commercial-release compliance and retained BT-PV1-009 post-v1 while recording the unresolved commercial-v1 activation choice. No legal/licence conclusion was made.
- Closed BT-ARCH-018-P4 after its exact-candidate BAT passed under SDK 10.0.402 with 265 permanent IDs across 27 Markdown files and 901/901 tests, 0 failed/skipped; commit `9f2e6b6` was pushed and `master` matched `origin/master`.
- Corrected unsupported acceptance promotions: BT-CORR-022 and BT-BATCH-010/011 return to `IMPLEMENTED-STATIC` because recorded operator evidence does not cover their complete permanent contracts. The narrower historical observations and automated evidence remain recorded.
- Fixed BT-SH-006 and BT-SH-030 by replacing separate master/user/auth mutation and required-audit commits with one Data-owned transaction boundary using the existing `TransactionAuditAppender`.
- Covered business-information save; customer/container create, update and activation; user create, activation, password reset, lock and role; initial-administrator creation; own-password change; failed-login increment/lock; and successful-login state. Successful login publishes `UserSession` only after commit; self-reset still invalidates its desktop session on failure.
- Added deterministic audit-insert failure, success pairing, threshold lockout, actor-attribution, stale-revision/no-false-audit and password rollback tests. Preserved public provider-neutral contracts, database-side failed-login concurrency, role checks and alpha.14 authorization behavior.
- Advanced Version/InformationalVersion from alpha.14 to alpha.15 while retaining AssemblyVersion/FileVersion `0.5.0.0`. The pre-P4 checkpoint BAT passed under SDK 10.0.401 at 264 permanent IDs and 901/901 tests; the later exact-P4-candidate closure BAT and commit are recorded above.

## v0.5.0-alpha.14 (15 October 2026)

- Corrected the unaccepted candidate's Operator/Viewer post-login crash by preventing MainForm from invoking Administrator-only review startup work for non-Administrator roles; Services authorization remains unchanged and Windows retest is pending.
- Completed Security Hardening Batch A: fixed BT-SH-008/017/018/019/022/028/032 with canonical bounded authentication usernames, shared Services current-account authorization, persisted account revalidation, anonymous report/audit denial and Administrator self-reset invalidation.
- Bounded login username/password inputs before database or PBKDF2 work, canonicalized every newly created username and made ambiguous legacy canonical matches fail authentication closed without rewriting persisted identities or credentials.
- Replaced cached/UI-only role checks at affected Services entry points with stable-ID account reload and policy evaluation. Missing, inactive, locked, password-change-required and undefined-role accounts are denied; desktop sessions are invalidated where appropriate, while infrastructure/cancellation failures propagate.
- Kept BT-SH-040 open only for customer/container operational-identifier normalization and maxima in Batch C with BT-SH-039; no operational identifiers or accepted data were rewritten.
- Added focused Batch-A characterization/regression coverage. Final focused coverage passes 14/14; a compact adjacent session/audit/admin/report rerun passes 25/25; unchanged-source broader adjacent evidence remains 152/152. Release builds with zero warnings/errors; the canonical operator BAT remains pending.
- Advanced Version/InformationalVersion from alpha.13 to alpha.14 while retaining AssemblyVersion/FileVersion `0.5.0.0`.

## v0.5.0-alpha.13 (15 October 2026)

- Fixed BT-SH-003 by making the desktop `UserSession` replace its complete authenticated state atomically and by clearing it before logout auditing or any new login attempt.
- Logout now preserves trusted prior-actor audit attribution without allowing cancellation/audit failure to retain user ID, username, display name, role, password-change state or login time. Repeated logout writes no duplicate logout audit.
- Failed and cancelled login attempts remain anonymous; successful re-login installs only the new identity. Administrator-only Services reject immediately after logout, while ordinary authenticated login behavior remains unchanged.
- Added focused lifecycle/security integration coverage. The pre-fix run reproduced six stale-session failures; the post-fix suite passes 8/8 and the adjacent authentication/authorization regression set passes 37/37.
- Advanced Version/InformationalVersion from accepted alpha.12 to alpha.13 while retaining AssemblyVersion/FileVersion `0.5.0.0`.
- Reconciled BT-SH-004..050 against current alpha.13 source without production changes. Four later-work findings are now evidenced `FIXED`, two are `NOT-APPLICABLE`, eleven have concrete `POST-V1` rationales, and the 30 remaining v1 blockers are grouped into eight coherent implementation batches. Security Hardening remains open.

## v0.5.0-alpha.12 (15 October 2026)

- Fixed BT-SH-002 by centralizing strict pending database-operation marker parsing and semantic validation at its sole Data-owned reader before any marker transition, database replacement or cleanup.
- Active database authority now comes from trusted coordinator configuration. The only Load stage is derived as `pending-database-load.db` beside the configured marker and that derived path alone is used for execution/deletion; Fresh cannot supply a stage and publication-ready cleanup cannot bypass validation.
- Added hostile-marker coverage for arbitrary absolute and relative/traversal cleanup redirection, wrong active identity, missing Load stage, undefined enums and malformed/duplicate/extended JSON, with unchanged marker/database/protected-file assertions. Existing valid Load/Fresh, cleanup retry and recovery-required behavior remain green.
- Preserved the marker JSON shape/backward-compatible defaults, interrupted-operation evidence, backup/migration/publication sequencing, Services authorization, Task20 lineage and BT-ARCH-018 behavior. Advanced the feature/development version from accepted alpha.11 to alpha.12; BT-SH-003..050 remain unchanged.

## v0.5.0-alpha.11 (14 October 2026)

- Fixed BT-SH-001 by replacing five duplicated report-form CSV escaping helpers with one structured `ReportCsvExportContract.WriteRows` serialization boundary used by all six current export branches.
- Formula-leading text (`=`, `+`, `-`, `@`) is apostrophe-neutralized even after leading whitespace/control/Unicode-format characters, then composed with existing comma/quote/CR/LF escaping. Numeric primitives remain invariant typed output so negative report quantities/totals are not converted to text.
- Added focused characterization and regression/security coverage for legacy escaping, the pre-fix vulnerability, all required dangerous prefixes and bypass forms, structural escaping, numeric/date preservation, report routing and row/column ordering. No PDF, screen, filter, audit, filename, lineage or report-business semantics changed.
- Advanced the feature/development version from accepted alpha.10 to alpha.11 without rewriting alpha.10's architecture-review/canonical-build evidence. At that checkpoint BT-SH-002 and all later findings remained unchanged.

## v0.5.0-alpha.10 (13 October 2026)

- Completed BT-ARCH-018 Stage A and implemented only accepted findings F02, F01, F03 and F04: credential-safe user administration DTOs; authenticated Services authority above unchanged Data-owned developer database mechanics; internal trusted audit append/authentication seams plus DTO public queries and bounded CSV-export intent; and presentation retention of Services-supplied Monthly Summary/Movement History totals.
- Preserved stable user IDs and all user mutation workflows, developer-tool confirmation/automatic-backup/staging/restart behavior, established audit action/description/payload and authentication attribution, Task20 audit/review/detail evidence, report row ordering/filters/PDF/CSV semantics and accepted Task20 lineage behavior.
- Added focused authorization/no-side-effect, contract-shape, authentication/audit, report-export mapping and authoritative-total regression coverage. Status is implemented-static only; independent review and the exact-candidate operator BAT remain pending.

## v0.5.0-alpha.9.10 (9 October 2026)

- Preserves alpha.9.9 as the candidate whose canonical BAT passed 826/826 before renewed real Windows Item-8 acceptance found the Resolve Reversed Batch Lines Date value truncated to `28/08/2...` at 1920×1080/150%.
- Keeps the existing dialog layout, evidence and decision columns, action controls and vertical-only scrolling while changing Date from a preformatted string in a 105-pixel column to a typed value with explicit `dd/MM/yyyy` formatting and a 125-pixel width/minimum.
- Adds focused WinForms coverage for full date rendering, formatting, minimum width, column count and scroll contract. No workflow, mutation, lineage, business or data semantics changed. At the initial source checkpoint, Item 8 still required real Windows re-acceptance.
- The final alpha.9.10 candidate passed the canonical source/package-state audit, build and 827/827 automated tests with 0 failed/skipped under .NET SDK 10.0.401.
- Task20 Item 8 then passed its complete Windows/display matrix at Windows 11 1920×1080/150% and on a separate Windows PC at 1920×1080/100%. All required report, history, correction, audit and detail surfaces passed, including full `28/08/2026` in Resolve Reversed Batch Lines and complete native reversal/physical Batch #30 detail.
- Final read-only integrity/FK verification passed with unchanged domain counts. The bounded Task20 acceptance inventory is complete; the protected layer-delineation audit is next.

## v0.5.0-alpha.9.9 (8 October 2026)

- Preserves alpha.9.8 as the candidate whose canonical BAT passed 824/824 before real Windows Item-8 acceptance found Movement History still horizontally scrolling with oversized Movement ID, Direction and Entered by columns and reduced Notes readability.
- Removes both synthetic `▲99` header-width reservations. Movement ID and Entered by use readable two-line headings in a fixed-height wrapped header row; ordinary data-row sizing is unchanged.
- Rebalances the responsive allocator around compact structural widths, protected Status/Notes minima and semantic-only larger-workspace growth across Customer, Reference, Status and Notes. Multi-sort captions, row content, tooltips, correction/reversal actions, filters, summary and export ordering remain unchanged.
- Clarifies BT-RPT-017 after real-DPI evidence invalidated its all-single-line implementation assumption: sort indicators remain visible within each grid's fixed configured one- or two-line header without sort-driven height or width changes. The requirement remains `IMPLEMENTED-STATIC` and Item 8 remains pending.
- Adds focused coverage for compact floor allocation, wrapped identifier headings, absence of multi-sort width inflation, protected Notes/Status width and semantic rather than structural large-workspace expansion. Task20 Item 8 remains pending real floor and larger-display re-acceptance.

## v0.5.0-alpha.9.8 (8 October 2026)

- Corrected the Task20 Item-8 defects observed during real Windows 11 1920×1080/150% acceptance without changing report, correction, lineage or audit semantics.
- Replaced Movement History's DPI-scaled fixed/minimum-width conflict with current-DPI header measurement and available-width allocation. Every report-contract column remains present; Movement ID and Entered by retain readable header minima, structured fields retain practical preferred widths, and larger displays distribute surplus space to Customer, Reference, Status and Notes while Status/Notes continue to wrap with tooltips.
- Physical Batch Detail now renders dates explicitly as `dd/MM/yyyy` in an all-cells-sized column and slightly rebalances adjacent fixed widths, preserving the fill Reference/notes column and vertical-only scrolling.
- Report navigation now disables native DataGridView tooltips before disposing the owning embedded report and releases the shared multi-sort dictionaries, preventing a tooltip from remaining orphaned over the next report page while preserving normal active-page cell/header tips.
- Added focused WinForms coverage for floor/large layout allocation, full Batch Detail date formatting and report-grid navigation cleanup. Task20 Item 8 remains pending renewed real 1920×1080/150% and larger-display acceptance.

## v0.5.0-alpha.9.7 (6 October 2026)

- Preserves alpha.9.6 as the candidate whose item-6 Windows testing successfully created Daily, Weekly Detail, Weekly Overview, Monthly and Outstanding CSV files but exposed incomplete human-readable audit descriptions.
- Adds the actual exported filename, row count and active date/range/month/as-of, filter, view and applicable notes/inactive/balance context to every report-specific CSV audit description, including Movement History for convention consistency.
- Keeps report-specific audit actions and structured audit values unchanged, writes only the filename rather than an absolute path, and preserves CSV contents, filename rules, displayed-grid ordering, calculations, filters, PDF behavior, authorization and review policy.
- Adds focused pure WinForms contract coverage for all report action/description variants, Weekly view distinction and displayed-row order preservation. At the source-delivery checkpoint, corrected-description and explicit sorted-grid-order Windows acceptance had not yet run.
- Subsequent bounded Task20 item-6 Windows acceptance passed corrected Daily/Weekly/Monthly activity, PositionAsOf/current/Outstanding results, numeric sorting, five initial exports/audits #592–596 and final explicit Daily sorted-grid/CSV order with complete audit #599 context and no absolute-path leak. The clean read-only revisit changed no domain/audit/lineage state and passed integrity/FKs.
- The alpha.9.7 canonical gate passed source/package audit, restore, build and 820/820 automated tests with 0 failed/skipped under .NET SDK 10.0.401. The first attempt's single lock-file cleanup timing failure passed 5/5 in isolation before the unchanged full rerun passed; it is not an accepted product defect.
- Expands the existing BT-AUD-006 tracked enhancement to state the Administrator Find/Search, filter composition/navigation/position retention and filtered/current-sort Audit Trail CSV fields, redaction and self-audit expectations without marking it implemented.

## v0.5.0-alpha.9.6 (24 September 2026)

- Records alpha.9.5 protected Batch #30 FIX6 core Windows continuation as passed, then preserves the three newly exposed Movement History defects as the reason for this corrective successor.
- Keeps a valid opposite date boundary unchanged, clamps only the edited boundary for an invalid range, suppresses recursive picker events and issues one reload from the final displayed range.
- Captures each report query before awaiting and permits only the latest request with a matching result range to update the grid/summary, preventing stale async completion from overwriting newer selections.
- Refreshes authoritative persisted Movement History immediately after a committed Restore, before FIX6 anchor reacquisition and the later correction dialog; later Cancel does not hide the restoration, and a successful later correction performs its own refresh.
- Adds a focused WinForms interaction-state test project with 9/9 passing cases and extends the real schema17 FIX6 regression to prove the restoration row is query-visible without an extra correction write.
- Operator canonical BAT passed the exact alpha.9.6 candidate with .NET SDK 10.0.401, all solution projects built, and 811/811 automated tests passed with 0 failed/skipped.
- A fresh hash-matched isolated retained-copy rehearsal passed schema16-to17 startup/migration, integrity/FKs, physical-count preservation, lineage backfill and exact-hash recovery-artifact creation.
- FIX7-A/B/C Windows acceptance passed, including deterministic invalid-range clamping, latest-range grid/summary synchronization and immediate Restoration visibility after Restore plus later correction Cancel. The follow-on dialog used current #1080/#1083, and post-smoke database evidence proved exactly one Restore movement/generation with no later correction write.
- A later isolated Windows smoke passed successful original-anchor correction and immediate refresh: Direction-only OUT correction of current #1080/#1083 produced #1084..#1087 and the consistent updated summary without filter interaction. Read-only database verification proved complete generation 2/operation #12, output Batch #31, audit #558 and no later root ledger movement.
- Task20 acceptance item 2 passed on an isolated rehearsal: both selected/whole correction orders, mixed dates/line states, repeated whole-root correction, later reversal/restoration and post-Restore reacquisition produced healthy generation 7. Final read-only verification passed at SHA-256 `2BF06AF1952C3E0A2F92F8DA54E72BFDF2265D8D503737362BFAE1B11F2DD821`, schema17 integrity/FKs and 510 movements; operations #13–#17 had five successful primary audits and the later Cancel wrote no operation.
- Broader Task20 Batch #31 output-anchor/multi-window, DPI/report/detail/review coverage, real preview/print, actual production-database recovery, packaging and deployment remain separate.

## v0.5.0-alpha.9.5 (22 September 2026)

- Preserves alpha.9.4 as the candidate that passed the canonical 800/800 gate and the controlled exact-copy retained schema16-to17 migration/backup rehearsal, then failed protected Batch #30 Windows acceptance only after its Restore committed successfully.
- Fixes post-Restore continuation by reacquiring the originally selected physical batch through the authoritative batch-preview route and requiring its typed anchor to resolve the same stable logical root and exact post-Restore generation.
- Keeps `ResolveReversedLinesAsync` root-only and Restore separately sequenced; no physical batch becomes logical identity, no stale generation is reused, and no correction is manufactured before operator confirmation.
- Adds real schema17 regression coverage for RootOriginal Restore/current-detail continuation, fresh restoration `LastEffective` state, one-generation/no-extra-mutation behavior, and root-only/wrong-root/changed-generation fail-closed controls.
- Focused mutation/disposition/anchor/CAS coverage passes 27/27 and broader Task20 integration coverage passes 170/170 with zero failed/skipped. The operator-owned canonical BAT and corrected Batch #30 Windows re-smoke remain pending.

## v0.5.0-alpha.9.4 (17 September 2026)

- Preserves alpha.9.3 as the candidate that passed the 800/800 canonical gate but failed renewed Windows acceptance because whole-root correction entered through historical original Batch #1 displayed superseded #1/#2 and the old 17/09 baseline.
- Keeps mutation authority unchanged on the fresh logical root/current generation/permanent line IDs; the defect was operator presentation, not stale ledger execution.
- Builds the correction dialog from the fresh current logical preview after validating the selected physical batch as an authoritative RootOriginal or LineageOutput anchor.
- Carries truthful nullable physical-batch membership for current effective movements into the preview and fails closed if the current active root has no single date/direction baseline representable by the existing dialog.
- Adds regression coverage proving original and output anchors present the same current effective rows after a native output generation.
- Retained database, protected Batch #30, packaging and Task20 global acceptance remain pending.

## v0.5.0-alpha.9.3 (17 September 2026)

- Corrected `Correct Entire Batch` for a selected lineage-native correction-output batch. Data now returns a typed provider-neutral physical-batch anchor (`RootOriginal` or `LineageOutput`) only after authoritative persisted resolution to exactly one logical root; WinForms validates that anchor instead of comparing the selected physical batch with immutable `RootMovementBatchId`.
- Preserved the original batch as root identity while allowing a valid output batch to preview and correct the same current root/generation. Missing, ambiguous and cross-root output associations remain fail-closed, and a second correction targets current replacement movements rather than superseded originals.
- Classified Movement History restoration and correction-neutraliser presentation from persisted `LogicalMovementLedgerLink` transformation roles. Restoration now displays distinctly from an ordinary reversal; display wording remains non-authoritative.
- Increased the Resolve Reversed Batch Lines default client size from `1050x640` to `1160x660`, retaining the `1050x550` minimum, resizable/non-maximized behavior, vertical-only grid scrolling and decision-column reachability.
- Recorded the successful alpha.9.2 disposable Windows lineage workflow and the three defects it exposed. FIX4 Windows retest, retained-database rehearsal, protected Batch #30 and Task20 global acceptance remain pending.

## v0.5.0-alpha.9.2 (17 September 2026)

- Reworked Resolve Reversed Batch Lines so its primary columns show authoritative customer code/name, container name, direction, quantity, movement date and a plain-language `Reversed by movement #...` context before the explicit decision.
- Retained logical root, permanent line, original movement, last-effective movement, reversal movement and preview-generation identities as wrapped secondary technical evidence and tooltips rather than unexplained primary columns.
- Extended the existing provider-neutral logical preview DTO in Services; display names are loaded from authoritative master data in the same service-owned read transaction as the validated lineage snapshot. WinForms performs no database lookup or lineage reconstruction.
- Preserved no-default decisions, Cancel/Esc no-write behavior, Restore/RemainReversed mapping, grouped Restore, all-Remain no-write, root CAS, idempotency, fresh re-preview and the direct whole-root Reversed-line block.
- Advanced the already built/tested alpha.9.1 smoke candidate to corrective alpha.9.2 without rewriting prior candidate history. Retained-database rehearsal, protected Batch #30 and completed P4 Windows acceptance remain pending.

## v0.5.0-alpha.9.1 (17 September 2026)

- Corrected schema16 startup preflight to accept the historically valid V13-upgraded `ReversesMovementId` shape with its unique partial index and no self-FK, while continuing to accept only the exact RESTRICT self-FK on current fresh schema16 databases.
- Kept malformed, wrong-target, wrong-delete and duplicate reversal relationships fail-closed, with all unrelated schema16 capability checks unchanged.
- Updated the governed schema16-to17 table rebuild to add the exact `ReversesMovementId -> BinMovements.Id ON DELETE RESTRICT` relationship for historical inputs; native schema17 validation still requires exactly one authoritative relationship.
- Added synthetic historical-migration, full startup coordinator, backup/source-verification, publication/native-health and adversarial regression coverage without accessing the retained database or Batch #30.
- Superseded alpha.9 as the candidate version after its canonical build passed but Windows smoke failed during startup before the P4 UI opened. P4 Windows smoke and retained-database migration/rehearsal remain pending.

## v0.5.0-alpha.9 (17 September 2026)

- Added a resizable DPI-aware Restore / Remain Reversed dialog for blocked whole-root correction, showing persisted root/generation/line and current effective/reversal evidence without reconstructing lineage in WinForms.
- Required an explicit choice for every current Reversed line and preserved Cancel/Esc as a no-write outcome.
- Added a provider-neutral disposition command that validates complete decisions, combines all Restore choices into one existing atomic Restore mutation, returns no change for all-RemainReversed and refreshes authoritative state before correction can continue.
- Preserved the direct `Correct + WholeRoot` Reversed-line block, preview-captured root CAS, authorization, idempotency/replay/conflict behavior and rollback boundaries.
- Added focused coverage for one/multiple/mixed Restore and RemainReversed decisions, no-write, stale, unauthorized, incomplete/cancel-equivalent, retry/conflict and restoration failure rollback paths.
- Advanced Version/InformationalVersion to `0.5.0-alpha.9`; AssemblyVersion/FileVersion remain `0.5.0.0`.
- Windows/operator acceptance, the canonical BAT/full suite, retained-database rehearsal, Batch #30, broader activated-system gates, packaging/deployment, protected layer audit and Security Hardening remain pending.

## BT-20-P2 schema17 activation candidate (16 September 2026)

- Routed normal WinForms startup through the single Data-owned coordinator and retained its validated database session for the complete host lifetime.
- Activated catalogue17, native Single/Batch lineage and receipts, logical correction/reversal, validated operational projection consumers and coordinated developer Load/Fresh marker handling as one architectural boundary.
- Preserved explicit schema16 compatibility fixtures, fail-closed migration/backup/recovery semantics, R1/R2/R3/EF/R7 protections and the frozen later milestone order.
- Added normal-composition activation coverage; Release build and canonical audit/restore/Debug build pass with zero warnings/errors, and 279 UnitTests plus491 IntegrationTests pass with zero failures or skips.
- Kept version `0.5.0-alpha.8.7`; no retained production database, Batch #30, full native Audit/History detail, Restore UI, package or operator acceptance is included.

## Documentation governance — movement-lineage architecture freeze (29 August 2026)

- Froze planned logical roots/lines/full generations, restoration, corrected activity/PositionAsOf, concurrency, migration/preflight/backup and corruption policies after adversarial review/read-only v16 preflight.
- Retained alpha.8 physical-batch/effective-query requirements as safe foundations; no behavior, schema, tests or version changed.
- Corrected PostgreSQL/API delivery to post-v1 while protecting pre-v1 boundaries and the post-lineage whole-codebase layer audit.

## v0.5.0-alpha.8.7

- Fixed Movement History's initially selected-row action state so Reverse and Correct Selected are recalculated consistently from the real selected movement after results are sorted and displayed.
- Made user-committed whole-batch direction edits and post-initialisation date edits recalculate their correction field against persisted state, including automatic clearing when a value is restored, while preserving manual unticking until the next value edit and rejecting checked-but-unchanged semantic no-ops before any artifacts or audit events can be created.
- Stabilised the Correct Entire Batch action row with deterministic columns and content-measured grow-only buttons so default/focus changes cannot clip `Confirm Every Line`.
- Windows acceptance passed for these corrective interactions; the canonical gate passed audit, restore, zero-warning/zero-error build and 310/310 tests with none failed or skipped.
- Clarified Audit Trail action success/action labels and added exact review-acknowledgement lineage navigation.
- Added reusable field-accurate movement-change comparison and expanded/readjusted detail/audit layouts.
- Rebalanced Movement History widths and selectively wrapped Status/Notes.
- Restricted Correct Entire Batch scrolling to long movement lists and added the `Batch Corrected` success title.
- Preserved the manually accepted alpha.8.6 review workflow and all correction transaction semantics; new Windows/DPI acceptance remains pending.

## v0.5.0-alpha.8.6

- Implemented the Administrator movement-change review workflow: explicit state/filtering, deterministic pending routing, contextual eligibility/confirmation, immediate count/state feedback and exact-event acknowledgement evidence.
- Added a persistent Administrator-only main-shell review reminder backed by presentation-independent audit service state/change contracts; future WinUI 3 maps the panel to native InfoBar presentation.
- Replaced generic correction-event batch drill-down with exact persisted correction/reversal lineage detail and retained authoritative batch detail for ordinary MovementBatch events.
- Added Esc detail → Audit Trail → underlying BinTracker hierarchy and focused unit/integration regressions.
- Preserved alpha.8.5 correction transaction and effective-report semantics. Windows/DPI acceptance remains pending.

## v0.5.0-alpha.8.5

- Added the authoritative persisted Movement ID to Movement History immediately after Date and to its PDF/CSV exports.
- Added typed numeric ID sorting while preserving existing report multi-column sort state and typed-row correction/reversal selection.
- Reworked Correct Entire Batch into a scrollable content region plus fixed Cancel/confirmation action band so required controls remain reachable at the 1920x1080/150% laptop acceptance configuration.
- Documented the laptop acceptance configuration separately from the substantially larger primary production display and retained the presentation-independent WinUI 3 migration direction.
- Added persisted-ID/filter/order integration coverage and permanent source/governance gates; correction/reversal semantics were not changed.

## v0.5.0-alpha.8.4

- Fixed Correct Entire Batch dialog construction so persisted direction selection is resolved deterministically before WinForms control population, with explicit missing/duplicate integrity failures instead of a timing-dependent `ComboBox.Items.First(...)` lookup.
- Added authoritative exact-batch line preview data and regressions for selected persisted batch identity, unrelated same-date movement exclusion, Operator/Administrator/Viewer role paths, and pre-transaction/conflict atomicity.
- Stabilised the Single Entry action wording as `Save Movement` at its production-DPI size and added a permanent source gate against click-time relabelling.
- Recorded planned persistent Administrator review infobar requirement BT-AUD-013, including presentation-independent state/count/navigation and future WinUI 3 presentation replacement constraints. The infobar is not implemented in this build.

## v0.5.0-alpha.8.3

- Fixed fresh Movement History queries for chained corrections by projecting every legitimate lineage role per movement instead of enforcing a false one-line-per-movement dictionary.
- Added two-level and deeper-chain regression coverage for immutable history, eligibility, effective Daily/Weekly/Monthly reporting, fresh contexts and PDF consumption.
- Kept correction Source compact, added blue correction Status pills while preserving amber ordinary reversal pills, and made the full Last 7 Days / Last 30 Days captions DPI-safe.

## v0.5.0-alpha.8.2

- Clarified effective operational correction reporting and immutable lineage presentation, fixed correction-dialog DPI layout, expanded reporting regressions, and recorded the deferred duplicate Container Type display-order issue.

## v0.5.0-alpha.8.1

- Fixed the alpha.8 correction-dialog constructor crash caused by enumerating ComboBox Items before WinForms data binding had populated them.
- Added exact persisted-ID selection validation and direct item population, preserving inactive historical customer/container values.
- Widened the two Movement History correction buttons so their full captions render.

## v0.5.0-alpha.8

- Added immutable single and whole-persisted-batch correction-by-replacement with schema v16 lineage, transactionality and database-enforced cross-command exclusion.
- Added wrong-date historical-period semantics, Administrator acknowledgement of Operator movement changes and MovementBatch Audit Trail drill-down.
- Recorded post-v1 high-risk/historical correction and period closing/locking requirements without inventing thresholds.
- Skipped alpha.7 because the externally produced candidate failed BT-ARCH concurrent reversal conflict handling.

## v0.5.0-alpha.6.5

- Widened Import Run History and the Customers, Movements and Direction columns to remove clipped headings.
- Added a permanent readability source gate.

## v0.5.0-alpha.6.4

- Fixed three compile errors caused by stale direct field access after the nullable-safe reconciliation-row projection.
- Strengthened the import provenance source gate accordingly.

## v0.5.0-alpha.6.3

- Reconciled BT-IMP-022 audit matching with alpha.6.2's nullable-safe opening-reconciliation projection.
- Runtime code remains unchanged from alpha.6.2.

## v0.5.0-alpha.6.2

- Eliminated seven nullable-flow warnings in ImportExecutionService using explicit validated projections.
- Enabled warnings-as-errors globally and hard-gated that policy.
- Preserved alpha.6 import provenance and migration behavior.

## v0.5.0-alpha.6.1

- Fixed three stale migration tests that expected schema version 14 after alpha.6 introduced migration v15.
- Migration tests now compare against `DatabaseSetup.LatestSchemaVersion`.
- Added permanent audit coverage against recurrence.
- No runtime source changes from alpha.6.

## v0.5.0-alpha.6

- Added ImportRun opening-reconciliation provenance snapshot and schema migration v15.
- Import History now distinguishes normal-cutover opening reconciliation from same-cutover Replace/Correct correction differences.
- Historical runs without captured reconciliation detail are labelled honestly rather than `Correction changes: not applicable`.
- Added BT-IMP-022 and integration tests; moved BT-AUD-006 from candidate/NEEDS-CONFIRMATION to explicit post-v1 Audit Trail search/filter/export scope per user decision.
- Reconciled stale breakout-report checklist/testing language with the accepted Option-B integrated Reports architecture.
- Version advances to alpha.6 as a genuine persisted-provenance feature rather than extending the alpha.5.6.4.x corrective suffix chain.

## v0.5.0-alpha.5.6.4.2

- Corrected stale current-state package-version and breakout-report assertions in TEST-CHECKLIST.md.
- Strengthened source audit against recurrence of hard-coded historical package versions in the current packaging gate.
- No runtime source changes from alpha.5.6.4.1.

## v0.5.0-alpha.5.6.4.1

- Reconciled BT-RPT-021 audit matching with the actual alpha.5.6.4 Weekly Movements reload sequence.
- Preserved the alpha.5.6.4 runtime implementation unchanged.

## v0.5.0-alpha.5.6.4

- Fixed Weekly Movements Source wrapping and Notes-option reload/tab state.
- Widened Customer Statement search input for its full keyboard cue.
- Allowed re-clicking selected Reports nav to return from integrated report pages to the Reports hub.
- Added BT-RPT-020..021 and reconciled BT-RPT-002 with the integrated Option-B architecture.

## v0.5.0-alpha.5.6.3

- Removed double outer padding from embedded legacy report forms.
- Collapsed Close-only footer rows instead of merely hiding the Close button.
- Collapsed duplicate-title rows to zero height while retaining explanatory text.
- Added BT-RPT-019 and permanent source-gate coverage for compact embedded report chrome.

## v0.5.0-alpha.5.6.2

- Removed duplicate embedded report titles and the associated vertical whitespace.
- Preserved standalone report explanatory text in the MainForm shell subtitle.
- Changed embedded header matching from exact report-name equality to `StartsWith(pageName)` so report-specific extended titles are correctly suppressed.
- Strengthened the Option-B source audit for the compact embedded-header contract.

## v0.5.0-alpha.5.6.1

- Reconciled the permanent Movement History source audit with alpha.5.6's shared integrated-report host.
- Removed stale audit dependence on `activeMovementHistoryPage.Show()` / direct Movement History `SetPage(...)`.
- Preserved the full BT-HIST responsive layout, badges/tooltips, customer filename and export-status gate coverage.
- No runtime report behavior changed from alpha.5.6.

## v0.5.0-alpha.5.6

- Integrated Outstanding Containers, Daily Movements, Weekly Movements, Customer Statement and Monthly Summary into MainForm, matching the already-integrated Movement History pattern.
- Added one shared embedded-report host and retained the accepted `Reports › <Report Name>` breadcrumb convention.
- Removed breakout-window launch behavior from the Reports hub while preserving report functionality.
- Updated ReportsArchitectureTests, BT-RPT-001/018 state and the permanent source audit gate.

## v0.5.0-alpha.5.5.3

- Moved Movement History return navigation into MainForm's page header as `Reports › Movement History`; removed the standalone `← Reports` report-content row.
- Added reusable shell breadcrumb plumbing for later v1 Option-B report integrations.
- Recorded Option B as the v1 Reports hosting direction and Option C as a post-WinForms/WinUI-3 discussion.
- Added BT-RPT-018 and BT-UI-014 and reconciled the permanent BT-HIST source gate.

## v0.5.0-alpha.5.5.2

- Removed the intermediate Movement History controls card that continued to claim excessive vertical height under WinForms layout.
- Promoted Filters, Options and Actions to direct AutoSize rows in the root layout; Summary follows immediately and Grid alone receives remaining height.
- Updated the permanent BT-HIST source gate to protect the direct six-row structure.

## v0.5.0-alpha.5.5.1

- Reconciled the permanent BT-HIST source gate with alpha.5.5's direct AutoSize controls-card implementation.
- Removed audit dependence on the obsolete calculated-height code path; the gate now requires the compact structural layout instead.
- No runtime behavior changed from alpha.5.5.

## v0.5.0-alpha.5.5

- Removed the oversized blank region between Movement History actions and the summary/grid.
- Replaced alpha.5.4's separately calculated controls-row height with direct content-height AutoSize layout.
- Preserved action-row visibility, compact filter wrapping, responsive grid allocation, reversal badges/status, and Status/Notes export semantics.

## v0.5.0-alpha.5.4

- Corrected the remaining integrated Movement History action-row clipping by making the white controls card itself the auto-sized TableLayoutPanel host.
- Removed the fixed-height/non-wrapping action-row workaround; actions now contribute their real preferred height and can wrap at narrow widths without being covered by the summary card.
- Updated the BT-HIST presentation audit to enforce the structural layout rather than a magic action-row height.
- Preserved all alpha.5.3 reporting/export/status behaviour.

## v0.5.0-alpha.5.3

- Movement History: moved the integrated-page return action out of the filter card and simplified it to `← Reports`.
- Fixed the alpha.5.2 action-row clipping structurally with a protected non-wrapping action row; filter label/control pairs now wrap as units.
- Rebalanced Date/Code/Direction minimum widths so full structured values and sort-priority indicators have usable space without trying to make arbitrary Status/Notes text fully fit.
- Movement History now displays concise reversal status (`Reversed — REV-…` / `Reversal — #…`) while retaining the full derived reversal reason in the Status tooltip.
- Added Status to Movement History PDF and CSV exports. Status is intentionally not added to Daily/Weekly/Monthly/Outstanding because those reports summarize operational activity rather than correction-ledger state.
- Added permanent BT-HIST-006 export-consistency requirement and source audit checks.

## v0.5.0-alpha.5.2

- Movement History: added explicit Back to Reports navigation for the integrated page.
- Fixed clipped action buttons found during alpha.5.1 Windows smoke testing.
- Rebalanced Movement History structured/flexible columns to reduce avoidable Date/Code/Source/Status/Notes truncation and reclaim excess Direction width.
- Preserved badges, tooltips, reversal semantics and export filename behaviour.

## v0.5.0-alpha.5.1

- Corrected the two nullable-flow warnings in Movement History badge painting found by the Windows alpha.5 release-gate build.
- Structurally guards the WinForms-supplied cell style and graphics surface before custom painting; no nullable suppression, null-forgiving operator or warning disable was introduced.
- Preserves the accepted alpha.5 integrated page, responsive columns, badges, tooltips, exports, reversal behaviour and audit semantics unchanged.

## v0.5.0-alpha.5

- Integrated Movement History into the main BinTracker workspace as a full-size page; all existing filter, sort, PDF/CSV, audit and reversal workflows are retained.
- Replaced content autosizing with responsive column allocation: structured fields remain compact, Customer/Status/Notes share surplus width, and readable minimums trigger horizontal scrolling only when the page is genuinely narrow.
- Added single-line green IN, red OUT and amber/orange reversal status badges with full Status/Notes tooltips and selection-aware rendering.
- Added consistent PDF/CSV suggested filenames containing a Windows-safe stable customer code only when an applied customer filter resolves to exactly one customer.
- Added automated filename/sanitization coverage and permanent BT-HIST-002..005 requirements/audit gates.
- Manual Windows/maximized-width/DPI acceptance for alpha.5 remains pending; no such acceptance is claimed by the automated build.

## v0.5.0-alpha.4

- Manual Windows acceptance completed: Jack reported all 8/8 alpha.4 smoke tests passed.
- Selectively merged stronger concurrency/portability foundations found by actual source comparison with the alternate alpha.3.
- Strengthened import and reversal payload identity beyond that alternate implementation and added regression coverage.
- Added schema V14, architecture documentation and expanded BT-ARCH-008..015 auditing while retaining Work's accepted reversal UX and packaging fixes.

## v0.5.0-alpha.3

- Added permanent BT-ARCH-008..015 central-service, concurrency and portability gates.
- Added request-capable user, business clock and client context abstractions while retaining local SQLite adapters.
- Made the reversal database invariant authoritative under races and removed provider SQL from the shared EF model.
- Added derived Movement History reversal status and selection-aware Reverse disabling without modifying original ledger Notes.

## v0.5.0-alpha.1.1

## v0.5.0-alpha.2

- Refined Movement Correction/Reversal authorization after operator smoke review: Administrator and Operator may reverse ordinary Manual/Batch operational movements.
- Viewer remains read-only.
- Opening Adjustment and Excel Import/ImportRun-linked records are excluded from the generic reversal path and reserved for Administrator-controlled adjustment/import correction workflows.
- Added service-layer enforcement, UI visibility/messaging, integration coverage and permanent requirement `BT-CORR-005`.


## v0.5.0-alpha.1.3

- Reissued the unaccepted alpha.1.2 layout candidate as alpha.1.3 after the source audit correctly rejected a nonconforming current Release Notes heading.
- Release Notes now use the exact audited candidate heading format while preserving the reversal-dialog layout fix.


## v0.5.0-alpha.1.2

- Fixed reversal dialog action-row clipping at supported runtime/DPI by allocating explicit reason/action row heights and a larger fixed dialog client area.
- Reconciled historical/current version wording after the alpha.1.1 documentation bump.


- Fixed Batch Entry Esc/reset edit-state resurrection at the DataGridView source: reset now suppresses SelectionChanged, clears selection and clears CurrentCell so CurrentRow cannot immediately reload Update Line.
- Added the dedicated Security, Data Integrity & Code Quality Hardening roadmap workstream immediately after Movement Correction/Reversal and before Branding/Communications.
- Added `docs/SecurityHardeningRegister.md` with permanent BT-SH-001..BT-SH-050 tracking for all external audit findings supplied on 19 August 2026.
- Added BT-SEC-008..011 governance requirements and a per-build hard gate protecting finding completeness/dispositions and roadmap ordering; v1.0 is mechanically blocked while CONFIRMED-V1/REVIEW-V1 findings remain.

## 0.5.0-alpha.1.1

- Fixed the remaining Batch Entry async edit-state race: a late customer lookup can no longer restore Update Line after Esc/Clear has cancelled edit mode.
- Clear Batch now fully resets Customer/Quantity/Reference/Notes/preview and Add to Batch state even when no draft rows remain.
- Normalised recovered-batch action button layout so Continue Batch / Save Batch / Discard Batch use a common fixed row, vertical alignment and text centring.
- Retained the current larger application-icon trial unchanged.

## 0.4.0-alpha.24.2.20

- Fixed Batch Entry Enter/update/remove/Esc editor-state regressions found during operator smoke testing.
- Synchronised programmatic Dashboard navigation with the selected left-nav item.
- Moved Batch Entry status text beneath the pending totals and clarified unfinished-batch recovery across normal close/restart/crash/power loss.
- Restored the previous larger application-icon trial.

## 0.4.0-alpha.24.2.19

- Fixed Batch Entry grid-rebind auto-selection that repopulated Customer/Quantity immediately after Add to Batch.
- Added explicit recovered-batch Continue / Save / Discard decision flow for crash/power-loss recovery, including last-saved time in the recovery summary.
- Added startup-only recovery-state tracking so same-process drafts are not presented as crash recovery.
- Updated the application icon trial to the newly supplied latest hybrid ICO.

## 0.4.0-alpha.24.2.17

- Implemented explicit Batch Entry Esc state handling: cancel edit, clear current entry, then leave to Dashboard while retaining the draft.
- Finalised post-add carry-forward behaviour and Customer focus/reset.
- Added atomic LocalApplicationData Batch Entry draft persistence/restart recovery plus unit tests.
- Replaced the application icon trial with the latest user-supplied hybrid ICO.

## 0.4.0-alpha.24.2.16

- Reserved report sort-indicator width at grid configuration time instead of widening columns when a sort becomes active.
- Prevented sort clicks from shifting neighbouring report columns horizontally.
- Strengthened BT-RPT-017 to cover stable column widths during single- and multi-column sorting.

## 0.4.0-alpha.24.2.15

- Prevented active multi-sort captions (`▲1`, `▼1`, `▲2`, etc.) from wrapping onto a second header line; narrow sorted columns are widened as needed instead, so sorting no longer changes the report-grid header layout.
- Replaced the application icon trial with the newly supplied `New BinTracker-hybrid.zip` icon asset for visual comparison. This remains a user trial, not permanent branding approval.
- Strengthened BT-RPT-017 and the audit gate to require single-line active sort indicators.

## 0.4.0-alpha.24.2.14

- Changed report multi-sort header indicators from thin arrows to filled triangles (`▲1`, `▼1`, `▲2`, etc.) for better visibility while preserving sort priority numbering and comparator behaviour.

# Changelog

## 0.4.0-alpha.24.2.12

- Made report sort direction and multi-sort priority explicitly visible in header captions (`↑1`, `↓1`, `↑2`, `↓2`, etc.) instead of relying on unreliable WinForms native sort glyph rendering.
- Added automatic width headroom for active sort indicators.
- Widened Daily Movements and Weekly Movements Direction columns to prevent indicator clipping.
- Added BT-RPT-017 and audit coverage for the visual sort-state requirement.

## 0.4.0-alpha.24.2.11

- Fixed report Position sorting so CREDIT values use their true negative business balance and OUT values use their positive balance.
- Added typed sort-value selectors to the shared report multi-sort engine.
- Outstanding Containers now sorts Position directly from `OutstandingReportRow.Balance` and Last movement from its typed date.
- Added a defensive generic CREDIT-as-negative numeric fallback and strengthened BT-RPT-016 audit coverage.

## 0.4.0-alpha.24.2.10

- Fixed shared report multi-column sorting to compare numeric quantities/positions numerically instead of lexically.
- Added chronological report-date sorting.
- Removed the obsolete Outstanding Containers-specific sorting implementation.
- Reapply active multi-column sort criteria after report refreshes.
- Strengthened BT-RPT-016 audit coverage for type-aware shared sorting.

## 0.1.0-alpha.3

- Added local login and role-based access foundation.
- Added secure password hashing.
- Added first-run administrator creation.
- Added user administration.
- Added append-only audit trail and administrator audit viewer.
- Added auditing for login, logout, failed login, user creation and user status changes.
- Added backward-compatible SQLite schema upgrade from Alpha 2.

## 0.1.0-alpha.2

- Corrected .NET 8 package compatibility and build issues.

## 0.1.0-alpha.3.2

- Fixed first-run administrator form layout for DPI scaling and smaller displays.
- Added scrolling and a persistent bottom action bar so buttons remain visible.

## 0.1.0-alpha.3.5

- Applied DPI-aware, responsive layouts across the application.
- Rebuilt the dashboard cards to prevent clipped headings, values and subtitles.
- Removed the dashboard's unnecessary horizontal scrollbar.
- Made header text and signed-in details resize safely.
- Updated Users, Add User and Audit Trail windows for high-DPI and smaller displays.
- Added minimum sizes, wrapping and scroll-safe layouts to current application forms.


## 0.1.0-alpha.3.7
- Kept SQLite as the active database for simple development/install.
- Isolated database provider and connection configuration.
- Added provider-neutral database settings.
- Prepared the data layer for a later PostgreSQL multi-user migration.
- Prevented future connection settings from being committed to Git.


## 0.2.0-alpha.1
- Added customer management.
- Added customer reminder contact preferences.
- Added customer audit events.
- Added reminder delivery persistence groundwork.
- Renamed Standard Bin to Blue Bin while preserving Id/history.

## 0.2.0-alpha.2
- Made customer code mandatory and code-first throughout Customer Management.
- Expanded customer search fields and default sort order.
- Added PDF Customer Statements using QuestPDF.
- Added statement-period selection and report audit events.
- Fixed Audit Trail grid sizing at high DPI.

## 0.2.0-alpha.3
- Aligned login action buttons and placed Log in before Cancel.
- Main application now opens maximized.


## 0.2.0-alpha.4
- Fixed clipped Customer Statement Period actions at high DPI.
- Fixed SaveFileDialog/OLE crash by keeping WinForms startup on the STA thread.


## 0.2.0-alpha.5
- Enforced customer-code uniqueness ignoring case.
- Added Account / Cash-COD customer classification.
- Added customer type to the customer workspace/list.
- Aligned Settings action buttons.


## 0.2.0-alpha.6
- Added schema-versioned SQLite upgrades.
- Fixed Alpha 5 SQLite startup syntax error.
- Added unit and integration test projects.
- Added migration regression tests.
- Updated build script to run tests.
- Added Functional Specification, Business Rules, and Testing documentation.


## 0.2.0-alpha.6.1
- Fixed missing xUnit namespaces in new test projects.
- Fixed build script false-success reporting.
- Added batch build/test launcher.
- Removed EF1002 schema-upgrade warnings.
- Removed duplicate WinForms DPI manifest configuration.

## 0.2.0-alpha.6.2
- Added self-service password changes, administrator reset, forced change, lockout/unlock, session information, audit events, and security tests.


## 0.2.0-alpha.6.2.1
- Fixed blank Settings page caused by FlowLayoutPanel/AutoSize interaction.
- Rebuilt Settings using explicit TableLayoutPanel sections.

## 0.2.0-alpha.6.2.2
- UI polish for password/user/settings screens.
- Added administrator manual Lock / Unlock.

## 0.2.0-alpha.6.2.3
- Removed unnecessary Add User vertical scrolling.
- Simplified Users grid to a single Status column and improved sizing.

## 0.2.0-alpha.6.2.4
- Fixed Users toolbar/status clipping.
- Added administrator Change Role workflow with audit logging.

## 0.2.0-alpha.7.0
- Added operational Batch Entry.
- Added transactional MovementService batch save and audit record.
- Added customer-code autocomplete and live customer balances.
- Added movement unit/integration tests.
- Added release test checklist.

## 0.2.0-alpha.7.1
- Added persistent in-memory Batch Entry drafts across navigation.
- Added Current vs With Draft live balance preview.
- Added Enter-on-Quantity/Reference and Ctrl+Enter keyboard workflow.
- Dashboard now displays live saved movement totals.
- Polished User Management colours, status wording and context-sensitive actions.
- Improved Customer recent movement grid on smaller screens.
- Added application version display and Known Issues.

## 0.2.0-alpha.7.2
- Added editable pending batch lines and further responsive UI polish.

## 0.2.0-alpha.7.2.1
- Cleaned the remaining WinForms nullable-reference warnings.

## 0.2.0-alpha.7.2.2
- Fixed the three remaining CS8602 warnings in DataGridView cell-formatting handlers.

## 0.2.0-alpha.7.2.3
- Fixed Customer screen lower-right clipping by removing fixed panel minimum heights and giving Movement History the remaining vertical space.

## 0.2.0-alpha.7.2.4
- Removed unused Customer details height and redistributed it to Current Position and Recent Movement History.

## 0.2.0-alpha.7.2.5
- Tightened Customer layout and redistributed lower-grid space.
- Disabled automatic Batch Entry grid tooltips.
- Quantity now starts blank and requires positive input.

## 0.2.0-alpha.7.2.6
- Rebuilt Customer details layout to eliminate the phantom whitespace.
- Widened movement-history Date, Direction and Entered By columns.
- Added top-right Logout and return-to-login session flow.

## 0.2.0-alpha.7.2.7
- Tightened Customer editor height and widened movement-history columns.

## 0.2.0-alpha.7.2.8
- Fixed shared page-title clipping at scaled DPI settings.
- Added built-in Windows icons to the left navigation.

## 0.2.0-alpha.7.2.9
- Replaced navigation font glyphs with embedded PNG icons.
- Added logout icon.
- Added reusable show/hide password eye controls throughout the application.

## 0.2.0-alpha.7.2.10
- Integrated password eye controls into field styling.
- Fixed Logout button clipping/alignment.
- Replaced Settings navigation artwork with a standard cog icon.

## 0.2.0-alpha.7.2.11
- Approved login/header/navigation polish.

## 0.2.0-alpha.7.2.12
- Applied approved icon artwork and fixed Logout clipping.

## 0.2.0-alpha.7.2.13
- Replaced problematic image rendering for password eye and Logout with DPI-safe custom WinForms drawing.

## 0.2.0-alpha.8.0
- Implemented the full Single Entry manual movement workflow.
- Added manual-movement service persistence and audit logging.

## 0.2.0-alpha.8.0.1
- Fixed Customer action buttons being clipped below the visible details area.

## 0.2.0-alpha.8.0.2
- Cleaned up Single Entry text alignment and removed redundant Ready status.

## 0.2.0-alpha.8.0.3
- Single Entry now fully resets after a successful save.

## 0.2.0-alpha.9.0
- Added Reports hub and two-page duplex Market Floor Sheet.
- Added date-based B/Fwd / Out / In / Total calculation.
- Added Account/Cash front and reverse grouping plus special-container summary.

## 0.2.0-alpha.9.0.1
- Corrected Market Floor Sheet to A4 portrait on both sides.
- Fixed clipped Generate & Open button.

## 0.3.0-alpha.1
- Added configurable Container Type master data and management UI.
- Added SQLite schema migration v7 without changing existing container IDs.
- Market Floor Sheet now uses explicit special-container metadata.

## v0.4.0-alpha.24.2.10

- Widened Outstanding Containers Balance selector for DPI-safe readability.
- Added trial Shift+click multi-column sorting to Outstanding Containers, retaining sorted grid order in PDF/CSV.
- Recorded Monthly Summary user acceptance.
- Added permanent requirement BT-RPT-015.

## v0.4.0-alpha.24.2.7

- Added explicit Outstanding Containers balance modes: Outstanding only, Credits only, and All non-zero.
- Added integration coverage for credits-only historical positions.
- Added permanent requirement BT-RPT-014.

## v0.4.0-alpha.24.2.6

- Removed the redundant Reports landing-page PDF/CSV/date information bar.
- Rebalanced the viewport-filling Reports layout to give Explore Reports more vertical room, addressing clipped descriptions/buttons at the affected DPI/display size.

## v0.3.0-alpha.2
- Future-proofed SQLite migration tests by deriving the expected latest schema version.
- Added Container Type master-data migration regression coverage.

## v0.3.0-alpha.3
- Added Business Information master data and report-header integration.
- Added SQLite schema migration v8 and related tests/documentation.

## v0.3.0-alpha.4
- Fixed Business Information Settings button alignment/caption fit.
- Fixed clipped Save/Close buttons in the Business Information dialog.
- Cleared MainForm CA1859 analyzer messages using concrete private UI types.

## v0.4.0-alpha.1
- Added first Excel Import Wizard stage: safe workbook analysis and candidate preview.

## v0.4.0-alpha.2
- Fixed Excel Import analysis build errors caused by ClosedXML cell coordinate API usage.
- Removed nullable SourceCell warning.

## v0.4.0-alpha.3
- Rebuilt the Excel Import Wizard layout to prevent clipped controls and match the approved workflow.

## v0.4.0-alpha.4
- Matched Import Wizard progress styling to the approved design.
- Added View all worksheets and removed duplicate Analyse action.
- Added legacy B/Fwd + IN/OUT snapshot analysis model.

## v0.4.0-alpha.5
- Fixed Import Wizard clipping at the progress indicator, worksheet controls and analysis summary.
- Added unique-customer versus occurrence counts.

## v0.4.0-alpha.6
- Centralised application/build versioning in Directory.Build.props.
- Build-BinTracker.bat now clearly prints the release version at start and completion.

## v0.4.0-alpha.7
- Added Import Wizard duplicate diagnostics dialog and concise warning panel.
- Fixed Business Information Save/Close alignment and increased Address height.
- Audited KNOWN-ISSUES.md and separated technical debt / future enhancements.

## v0.4.0-alpha.8
- Split Excel Import Wizard into Analyse and Map pages.
- Added worksheet Source/Validation/Report/Ignore classification and Source-only customer preview.
- Fixed remaining worksheet/duplicate dialog header clipping.

## v0.4.0-alpha.9
- Fixed Analyse result footer clipping, progress-step subtitle clipping and Map reason truncation.
- Fixed oversized Business Information Close button.

## v0.4.0-alpha.10
- Added Import Wizard Review page and database customer-code matching preview.
- Added Existing/New/Type mismatch/Source conflict safety checks.
- Widened Candidates and Occurrences headers.

## v0.4.0-alpha.10.1
- Fixed Review planner unit-test compilation failure (CS8752).

## v0.4.0-alpha.10.2
- Fixed Import Wizard Map classification display/state loss after Back navigation.

## v0.4.0-alpha.10.3
- Normalised legacy Buyer prefixes into customer identity + container hint and fixed Review status clipping.

## v0.4.0-alpha.11
- Added conservative customer-name/code normalization and explainable match reasons.
- Added legacy Y -> Yellow Bin and Bulk -> Bulk Bin container-hint resolution.
- Reworked Review grid to eliminate normal horizontal scrolling/clipped match fields.

## v0.4.0-alpha.12
- Added Developer Database Backup / Load / Fresh testing tools.
- Added restart-safe SQLite database switching.
- Promoted re-import/idempotency protection to a required pre-Import milestone.

## v0.4.0-alpha.13
- Added authoritative Excel-target balance reconciliation planning and Review preview.

## v0.4.0-alpha.13.1
- Fixed WinForms build failure caused by invalid DataGridViewRow tooltip usage.

## v0.4.0-alpha.13.2
- Fixed Review planner grouping so normalized customer variants consolidate before matching.

## v0.4.0-alpha.13.3
- Fixed Step 3 Review crash caused by untranslatable BalanceService EF Core/SQLite LINQ.
- Added real SQLite BalanceService regression coverage.
- Added post-v1.0 customer-list-only import mode to roadmap.

## v0.4.0-alpha.13.4
- Fixed BalanceService ReadOnlySpan/Contains EF parameter-extraction failure.

## v0.4.0-alpha.13.5
- Fixed Step 3 Review clipping for headers and values.
- Fixed Developer Database Tools vertical clipping.
- Removed xUnit2031 integration-test warnings.

## v0.4.0-alpha.13.6
- Widened Import Review and Developer Database Tools; removed normal horizontal scrolling from Review grids.

## v0.4.0-alpha.14
- Added Blue Bin as the legacy default when no container token is present.
- Unknown explicit container tokens now block reconciliation instead of being guessed.

## v0.4.0-alpha.15
- Added manual mapping of unknown legacy container tokens from Import Review.

## v0.4.0-alpha.15.1
- Fixed missing `containerTokenMappings` field in Import Wizard.

## v0.4.0-alpha.16
- Added editable new-customer confirmation with Create/Skip decisions and reconciliation blocking.

## v0.4.0-alpha.16.1
- Fixed CS0165 in new-customer decision reconciliation.

## v0.4.0-alpha.16.2
- Updated stale fresh-database reconciliation test to supply explicit Create decision.

## v0.4.0-alpha.16.3
- Fixed stale fresh-database reconciliation assertion: explicit Create decision now expects Ready.
- Consolidated per-alpha release-note files into `docs/RELEASE-NOTES.md`; detailed history remains in this changelog.

## v0.4.0-alpha.17
- Added existing-customer match confirmation and override.
- Fixed Developer Database Tools newline rendering.
- Fixed clipped new-customer bulk-action buttons.

## v0.4.0-alpha.18
- Added ImportRuns provenance schema and SHA-256 exact re-import preflight.
- Added Step 4 Import preflight screen.
- Fixed blank inactive existing-customer match display.
- Humanised existing-match decision labels.

## v0.4.0-alpha.18.1
- Fixed clipped Balance Reconciliation area.
- Fixed Step 3 readiness gate preventing advancement to Step 4 after a fully resolved review.
- Centralised Review readiness policy.

## v0.4.0-alpha.18.2
- Fixed Review readiness source ordering that caused CS0841 compilation failure.

## v0.4.0-alpha.18.3
- Fixed root cause of collapsed Step 3 Review grids by disabling AutoSize on the fill-region card.

## v0.4.0-alpha.18.4
- Enlarged Balance Reconciliation and added a full-size viewer.
- Added targeted cutover-math regression tests.
- Made Step 4 workbook-lock/access failures recoverable instead of fatal.

## v0.4.0-alpha.18.5
- Redesigned Step 3 Import Review summary into six metric cards.
- Rearranged Review actions and made the large reconciliation viewer persistently visible.
- Increased the primary reconciliation grid area and clarified formula headers.
- Updated password visibility eye / eye-slash artwork.

## v0.4.0-alpha.18.6
- Simplified reconciliation column headers.
- Fixed metric-card clipping.
- Replaced Unicode Review icons with custom-drawn mockup-matching vector icons.

## v0.4.0-alpha.18.7
- Replaced Review runtime vectors with embedded raster PNG icons matching the approved mockup style.
- Fixed clipped Review action buttons.
- Fixed reconciliation ordering so pending CLAMMS Blue/Bulk/Yellow rows retain container identity and cutover preview maths.

## v0.4.0-alpha.18.8
- Replaced recreated Review icons with artwork extracted from the approved original mockup.
- Matched bold-primary / grey-secondary metric-card typography.
- Added counts to Review actions and widened the large reconciliation action.
- Increased Review wizard width.

## v0.4.0-alpha.18.9
- Simplified Review metric cards.
- Fixed Review action-button/icon clipping.
- Shortened reconciliation action to Open reconciliation.
- Removed three xUnit2031 warnings.
- Fixed Analyse warning hanging-indent layout.

## v0.4.0-alpha.18.10
- Removed duplicate Analyse warning icon.
- Fixed container icon cropping in summary/action UI.
- Standardised secondary grey Review-card metrics.

## v0.4.0-alpha.19
- Enabled real transactional Step 4 Excel import.
- Added live database revalidation before execution.
- Added confirmed new-customer creation.
- Added opening adjustment and cutover OUT/IN persistence.
- Added completed ImportRun/audit persistence.
- Added workbook-change and exact-reimport execution guards.
- Logged remaining importer icon/rounded-tile work as deferred UI polish.

## v0.4.0-alpha.19.1
- Corrected Market Floor handling of import opening adjustments.
- Kept Cash/COD credits in Cash section; Account credits remain separate.
- Restored Market Floor to front + back with three-column reverse layout.
- Added adaptive front-page typography.
- Differentiated opening adjustments in customer statement/history.
- Removed stale Import-disabled copy and duplicate Analyse warning icon.
- Fixed First Run Administrator button alignment.

## v0.4.0-alpha.19.2
- Fixed case-sensitive customer search.
- Fixed async customer grid/detail selection race.
- Increased Market Floor front-page readability.
- Prevented Cash/COD CREDIT value wrapping.

## v0.4.0-alpha.19.3
- Widened Market Floor credit/total columns.
- Prevented CREDIT label wrapping.
- Increased front and reverse Market Floor text sizes.

## v0.4.0-alpha.19.4
- Separated Market Floor regular balances by container.
- Added Bin column to front and reverse sheets.
- Prevented Blue/Yellow/Bulk balances being presented as one physical collection quantity.

## v0.4.0-alpha.19.5
- Made Blue implicit on Market Floor front/reverse.
- Displayed Yellow/Bulk inline with buyer.
- Treated Bulk as a normal operational floor bin.
- Removed dedicated Bin columns to recover width.
- Retuned front font sizing to restore a two-page report.

## v0.4.0-alpha.19.6
- Restored Bulk to configured Special Containers.
- Replaced fixed Market Floor front sizing with row-load-driven font/padding/spacing.
- Added density response for high Yellow-bin days.

## v0.4.0-alpha.19.7
- Widened Market Floor Cash/CREDIT area.
- Increased normal-day front-page size/spacing.
- Added fully dynamic reverse-side density handling.

## v0.4.0-alpha.19.8
- Corrected reverse-side pagination using rendered-line-aware adaptive sizing.

## v0.4.0-alpha.19.8.1
- Audited and reset project documentation against the current codebase.
- Replaced stale Roadmap alpha-progress accumulation with current priority order.
- Cleaned Known Issues and Technical Debt.
- Updated Import Wizard/Re-import Safety/Functional Specification/Testing/README.
- Consolidated release documentation by deleting obsolete per-alpha release-note files; historical details remain in this changelog.

## v0.4.0-alpha.19.9
- Added deterministic test-only Import execution failure injection.
- Added SQLite regression test forcing failure after final SaveChanges and before Commit.
- Proved customer, movements, ImportRun and completion audit all roll back.
- Proved failed exact source remains eligible for retry.
- Reconciled rollback status across Roadmap, Known Issues, Technical Debt, Test Checklist and importer documentation.

## v0.4.0-alpha.19.10
- Added nullable BinMovement.ImportRunId relationship and index.
- Linked all Step 4 generated Adjustment/ExcelImport movements to their ImportRun.
- Added SQLite schema migration V10 with conservative alpha.19.x provenance backfill.
- Added provenance and migration regression tests.
- Reconciled Roadmap, Known Issues, Technical Debt, Test Checklist and importer documentation.

## v0.4.0-alpha.19.11
- Added ImportRun CutoverDate and ReplacesImportRunId metadata.
- Added same-cutover changed-workbook detection and correction comparison.
- Added atomic replacement of only prior ImportRun-linked movements.
- Preserved Manual/Batch movements and customer records.
- Added migration V11 and correction regression coverage.
- Reconciled current importer documentation.

## v0.4.0-alpha.19.11.1
- Fixed same-cutover replacement baseline absorbing post-cutover Manual activity.
- Replacement reconciliation now uses legitimate history strictly before CutoverDate.
- Preserves same-day and later Manual/Batch activity on top of corrected import.
- Strengthened replacement integration regression for same-day and next-day Manual movements.
- Reconciled current-state documentation with corrected replacement semantics.

## v0.4.0-alpha.19.11.2
- Fixed Step 4 preflight omitting CutoverDate.
- Changed-workbook same-cutover state now appears before execution.
- Added explicit Replace / Correct Step 4 action and amber previous-run warning.
- Strengthened dated-preflight replacement regression assertions.
- Reconciled current-state documentation and left manual UI acceptance open.

## v0.4.0-alpha.19.11.3
- Fixed false correction differences caused by `Blue` vs `Blue Bin` display-string keys.
- Correction comparison now keys containers by ContainerTypeId.
- Strengthened regression: one Blue OUT change produces exactly one +1 position change.
- Removed Greek delta notation from correction dialog.
- Widened Replace / Correct Step 4 button.
- Reconciled current-state documentation; manual acceptance remains open.

## v0.4.0-alpha.19.12
- Added Administrator Import Run history/details service and UI.
- Added replacement-chain, SHA-256/source metadata and linked movement detail.
- Added Administrator-only history integration tests.
- Recorded alpha.19.11.3 real-workbook correction smoke test as passed.
- Reconciled current-state documentation; new history UI manual acceptance remains open.

## v0.4.0-alpha.19.12.1
- Persisted immutable correction-difference snapshots on corrected ImportRuns.
- Added migration V12 / `CorrectionChangesJson`.
- Import History now displays previous → corrected → change per customer/container.
- Explicitly labels older replacement runs whose differences were not captured.
- Added migration, execution and history regression coverage.
- Recorded alpha.19.12 Import History UI smoke checks and reconciled current-state docs.

## v0.4.0-alpha.19.12.2
- Fixed Import History heading overlap and lower-grid starvation.
- Widened/readjusted Import History columns and detail layout.
- Added inline Accept match / Override match explanation.
- Added Container Types unsaved-change Save / Discard / Cancel protection.
- Reconciled current-state documentation; manual UI acceptance remains open.

## v0.4.0-alpha.19.12.3
- Audited Customers and confirmed unsaved-change protection was previously missing.
- Added Customer dirty-state snapshots and Save / Discard / Cancel protection across selection, filtering, New Customer, page navigation, logout and application close.
- Added shared explicit Save / Discard / Cancel dialog and applied it to Container Types.
- Prevented Import History Completed metadata from wrapping.
- Closed the customer-unsaved Known Issue and reconciled roadmap/current-state documentation.

## v0.4.0-alpha.19.12.4
- Documentation/planning-only reconciliation against original conversation requirements.
- Reclassified Batch Entry as mostly complete with three focused acceptance items.
- Restored historical/as-of-date and explicit Weekly reporting requirements.
- Restored customer sorting/lifetime totals, Statement view/print, Dashboard chart, scheduled backup, provider-direction and post-v1 requirements.
- Added PostgreSQL readiness audit without introducing a generic Repository layer.
- Added formal testing/audit/development workflow documentation.

## v0.4.0-alpha.20.0
- Began Reports phase.
- Added ledger-derived Historical / As-of-Date Outstanding service.
- Added Reports UI with date/customer/container filters, credits/inactive options and per-container totals.
- Added Outstanding CSV export.
- Added SQLite integration coverage for historical cutoff, container separation, credits and filters.
- Reconciled current-state documentation; PDF/print remains open.

## v0.4.0-alpha.20.0.1
- Restored Market Floor Sheet as the first report on the Reports page.
- Increased Outstanding export button width so `Export CSV` is not clipped at production DPI.

## v0.4.0-alpha.20.0.2
- Changed Outstanding default ordering from Container-first to Customer-first.
- Multi-container customer rows now stay adjacent in configured container order.
- Reduced Outstanding grid viewport so the full card remains visible with an internal scrollbar.
- Added ordering regression assertion and reconciled current-state docs.

## v0.4.0-alpha.20.0.3
- Converted Reports into a compact launcher architecture.
- Kept Market Floor Sheet first and inline.
- Moved Outstanding Containers into a dedicated full report window.
- Added single-instance Outstanding window activation through MainForm.
- Preserved existing historical reporting logic and CSV export.
- Reconciled current-state documentation and roadmap.

## v0.4.0-alpha.20.0.4
- Made Outstanding Containers window responsive to the active monitor working area.
- Reserved reliable filter/action height to prevent clipped controls.
- Result grid now consumes remaining space and grows on larger displays.
- Added laptop/large-monitor acceptance requirements and reconciled current-state docs.

## v0.4.0-alpha.20.0.5
- Outstanding Containers now dynamically sizes the Customer Code column to the longest visible code.
- Added sensible 110 px minimum and 260 px maximum widths so spare report space is used without allowing pathological values to dominate the grid.

## v0.4.0-alpha.20.0.6
- Fixed ineffective Customer Code dynamic sizing caused by relying on DataBindingComplete with manually added DataGridView rows.
- Code and Type columns now resize immediately after each report population.
- Code range: 130–300 px; Type range: 130–220 px.
- Reconciled reporting UI documentation and regression checklist.

## v0.4.0-alpha.20.0.7
- Completed Outstanding Containers with audited landscape PDF generation.
- Added Generate PDF and Generate & Open actions to the responsive report window.
- PDF uses the already-calculated current report result so UI filters and exported presentation cannot silently diverge.
- Reconciled roadmap, known issues, technical debt, functional spec, testing, README, versioning and release notes.
- Normalized stale documentation baseline version 20.0.6.1 to 20.0.7.

## v0.4.0-alpha.20.0.7.1
- Fixed stale `OutstandingContainersReportForm` constructor call in MainForm after PDF service dependency was added.
- Audited all Outstanding report construction sites.
- Formalised milestone-based versioning and the future `alpha.N` / `alpha.N.M` rule.
- Added compile-time dependency-wiring guidance and reconciled current-state documentation.

## v0.4.0-alpha.20.0.7.2
- Split Outstanding report controls into dedicated filter and action rows.
- Prevented Generate PDF / Generate & Open / Export CSV buttons from being hidden by DPI wrapping.
- Recorded mandatory Dashboard design-discussion gate before any Dashboard implementation.
- Reconciled current-state roadmap/spec/testing/tech-debt/release documentation.

## v0.4.0-alpha.20.0.7.3
- Fixed Outstanding Position sorting to compare signed numeric balances rather than formatted strings.
- Attached typed report models to DataGridView rows for type-correct interaction.
- Outstanding PDF generation now preserves the current displayed grid row order/sort.
- Added report interaction standard and reconciled roadmap/spec/business/testing/tech-debt/release documentation.

## v0.4.0-alpha.20.0.7.4
- Fixed Outstanding CSV export to preserve current displayed grid row order/sort.
- Reused the same displayed-result snapshot approach as PDF generation.
- Recorded CSV/PDF visible-order consistency as the standard for future reports.
- Reconciled roadmap/spec/business/testing/tech-debt/release documentation.

## v0.4.0-alpha.20.0.8
- Added Daily Movements report service and responsive report window.
- Added Today/Yesterday shortcuts and customer/container/direction/source filters.
- Excluded Opening Adjustments by default with explicit opt-in.
- Added typed Quantity sorting.
- Added PDF/CSV outputs preserving current displayed grid order.
- Added audited Daily Movements PDF generation.
- Added SQLite integration coverage and reconciled all current-state docs.

## v0.4.0-alpha.20.0.8.1
- Fixed Daily Movements Generate & Open ampersand rendering.
- Widened Direction selector for All directions at production DPI.
- Added opt-in Notes column to Daily Movements PDF.
- Tightened default Daily PDF spacing to improve page utilisation.
- Recorded Notes-in-print business rule and reconciled all current-state docs.

## v0.4.0-alpha.20.0.8.2
- Removed Opening Adjustment from the Daily Movements Source dropdown.
- Renamed the checkbox to Include opening adjustments.
- Made the adjustment inclusion toggle the single explicit adjustment-control path.
- Reconciled report UX rules and full current-state documentation.

## v0.4.0-alpha.20.0.8.3
- Fixed Daily Movements action buttons being clipped after alpha.20.0.8.2.
- Split report controls into auto-sized Filters / Options / Actions rows.
- Removed dependency on a fixed/minimum controls-card height for button visibility.
- Reconciled the full documentation/audit set and preserved the Dashboard design gate.

## v0.4.0-alpha.20.0.8.4
- Renamed Daily Movements option to Include notes in exports.
- Applied the Notes option consistently to both PDF and CSV.
- CSV now conditionally includes/omits its Notes column and values.
- Reconciled full documentation and preserved the Dashboard design gate.

## v0.4.0-alpha.21
- Added first-class Weekly Movements report.
- Added Monday-Sunday week boundaries and This Week/Last Week shortcuts.
- Added detail and customer/container OUT/IN/Net summary views.
- Added customer/container/source filters and optional opening-adjustment inclusion.
- Added CSV export with optional Notes.
- Added SQLite integration coverage.
- Added post-v1 Windows UI v2 / WinUI 3 evaluation milestone.
- Reconciled full documentation and preserved the Dashboard design gate.


## v0.4.0-alpha.21.1
- Completed Weekly Movements PDF support with Generate PDF and Generate & Open.
- Weekly PDF now follows the selected Movement Detail or Customer / Container Summary tab and preserves the current grid order.
- Added independent Include notes in PDF and Include notes in CSV options.
- Replaced ambiguous Week containing wording with Select date and an explicit resolved Monday-Sunday Week range.
- Widened the weekly Date column and added result-driven customer-code sizing in detail and summary grids.
- Added audited WEEKLY_MOVEMENTS_REPORT_GENERATED events including week, view, totals, Notes option and output filename.
- Expanded the mandatory Dashboard design gate to compare WinForms v1 with future WinUI 3 v2, explicitly including the Reports launcher and individual report screens as reference UI.
- Reconciled roadmap, functional specification, test checklist and audit coverage.

## v0.4.0-alpha.21.2
- Fixed Weekly Generate & Open literal ampersand rendering.
- Renamed Weekly tabs to Daily Detail and Weekly Overview.
- Formalised weekly Customer/Container OUT/IN/Net overview inside the existing Weekly report.
- Made CSV, like PDF, export the currently selected report tab and current sort order.
- Disabled detail Notes options while Weekly Overview is selected.
- Reconciled the complete documentation/audit set and retained future WinUI 3 Dashboard/Reports launcher/report-window evaluation requirements.

## v0.4.0-alpha.21.3
- Unified Weekly Notes export option across PDF and CSV.
- Prevented future Weekly report selection and future movement leakage.
- Added current-week activity-through-date semantics.
- Switched Weekly Container filter from Outstanding totals to authoritative Container Type master data.
- Preserved inactive Container Types for historical filtering with explicit inactive labels.
- Added future-date integration regression coverage and reconciled full documentation.

## v0.4.0-alpha.21.4
- Prevented Daily Movements date selection after today.
- Added service-level future-date clamping for Daily Movements.
- Added integration regression coverage for future Daily report dates.
- Added Business Information logo/custom-header/generated-output branding design milestone.
- Reconciled full documentation/audit state.

## v0.4.0-alpha.21.4.1
- Fixed Weekly Movements integration-test compile failure caused by referencing an internal concrete service.
- Test now independently calculates expected Monday week start and verifies the public result.
- Reconciled test/audit/version documentation.

## v0.4.0-alpha.21.5
- Completed historical roadmap reconciliation.
- Promoted Movement Correction, Branding and Email/SMS Communications into the explicit pre-v1 execution sequence.
- Restored/confirmed Batch Entry recovery/polish, customer analytics, statement workflow, remaining reports, scheduled backups, audit coverage and release-discipline requirements.
- Added RoadmapCoverageMatrix.md.
- Retained post-v1 WinUI 3, customer portal, barcode scanning and multiple depots.


## v0.4.0-alpha.21.5.1
- Audited every Markdown file against current implementation and roadmap state.
- Fixed stale current-state documentation for Weekly Movements, Notes export semantics, version references and importer status.
- Reconciled roadmap ordering/duplication and clarified existing Default Report Header vs planned logo/shared branding.
- Added stronger documentation/version consistency rules while preserving historical changelog truth.


## v0.4.0-alpha.21.5.2
- Made the full code/state + all-Markdown audit a mandatory gate for every packaged build.
- Added explicit Roadmap Coverage, version, spec, Known Issues, Tech Debt, test and release-document reconciliation requirements.
- Added a permanent per-build checklist and rolling Documentation Audit requirement.


## v0.4.0-alpha.22
- Added Movement History date-range report.
- Added customer/container/direction/source filters and optional Opening Adjustment inclusion.
- Added authoritative active/inactive Container Type filtering.
- Added future-date guards and range normalization.
- Added Last 7 Days / Last 30 Days / This Month shortcuts.
- Added audited PDF and CSV export preserving visible grid order and shared Notes option.
- Added SQLite integration coverage.
- Completed mandatory full Markdown/current-state audit and reconciled roadmap coverage.


## v0.4.0-alpha.22.1
- Removed Run Report buttons from interactive report windows.
- Added automatic refresh for date/dropdown/result-affecting checkbox filters.
- Added Customer-on-Enter refresh while avoiding per-keystroke database queries.
- Fixed Movement History This Month button sizing.
- Established live-filter behaviour as the standard for future interactive report windows.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.22.2
- Fixed Weekly Movements wrapped-row action-button clipping.
- Added visible Enter-to-search cues to interactive report Customer searches.
- Integrated supplied BinTracker product icon and restrained sidebar logo.
- Documented product-vs-business branding separation.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.22.3.1
- Replaced Weekly Movements auto-sized Panel control-card boundary with an auto-sizing TableLayoutPanel.
- Removed brittle fixed action-row height workaround.
- Fixed summary-row overlap when Weekly filters wrap at laptop width/DPI.
- Completed mandatory full documentation audit.


## v0.4.0-alpha.22.3.2
- Centralized WinForms application icon behaviour in `BinTrackerForm`.
- Applied BinTracker icon automatically to Login, reports, import/admin dialogs and other Forms.
- Fixed pre-login taskbar/title-bar icon.
- Reworked sidebar product-logo layout so image and wordmark cannot overlap.
- Completed mandatory full documentation/current-state audit.

## v0.4.0-alpha.22.3.3
- Removed the Weekly Movements dead vertical space so the report grid receives the available height.
- Converted the sidebar product mark to a circular transparent asset with a light contrast ring for the navy navigation background.
- Fine-tuned sidebar BinTracker wordmark alignment with the product mark.
- Added a real BinTracker startup splash screen while startup/database initialisation runs.
- Kept splash/login/report/admin windows on the shared `BinTrackerForm` icon path.
- Completed mandatory source/documentation/current-state audit for this patch.


## v0.4.0-alpha.22.6
- Fixed clipped BinTracker sidebar wordmark.
- Slightly widened sidebar, reduced logo column and wordmark size, and adjusted alignment.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.22.6
- Customer Statement workflow upgraded from save-only generation.
- Added **Generate PDF** and **Generate & Open** choices.
- Generate & Open creates the statement in BinTracker's temporary statement area and opens it with the Windows default PDF application for immediate viewing/printing.
- Statement date pickers now prevent future dates.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.22.6
- Added Customer Statement to the Reports launcher.
- Added dedicated searchable customer-selection window for statements.
- Extracted shared `CustomerStatementWorkflow` used by Customers and Reports.
- Preserved Generate PDF / Generate & Open behaviour while eliminating duplicated orchestration.
- Marked Customer Statement operational workflow complete in the reporting roadmap.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.22.6.4
- Fixed WinForms compile failure caused by `FindForm() ?? this` mixing `Form` and `CustomersView`.
- Normalised Customer Statement workflow owner to `IWin32Window`.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.22.6.4
- Fixed Customer Statement bottom action bar: full Customer Statement label, consistent button sizing, and bottom-right alignment.
- Mandatory documentation/current-state audit completed.


## v0.4.0-alpha.23
- Added Monthly Summary report with calendar-month OUT/IN/Net totals.
- Added This Month / Last Month shortcuts and future-month/current-month guards.
- Added customer/container/source filters and optional Opening Adjustments.
- Added typed numeric sorting, audited PDF, Generate & Open and CSV preserving visible order.
- Added SQLite integration coverage while keeping report architecture provider-neutral for PostgreSQL.
- Updated Reports launcher and marked Monthly Summary implemented in the roadmap.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.23.1
- Fixed Monthly Summary integration-test fixtures/setup found by the Windows automated test run.
- Kept production current-month activity-through-today behaviour unchanged.
- Completed mandatory documentation/current-state audit.


## v0.4.0-alpha.23.4.1
- Added audit events for CSV exports from every current CSV-capable report.
- Added shared CSV audit helper with explicit warning if audit persistence fails after file creation.
- Added report/filter/date/row-count/filename context without storing CSV contents in audit events.
- Widened Monthly Summary month/year picker.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.23.4.1
- Removed the invalid SDK 8.0.100 `global.json` pin introduced in alpha.23.3.
- Restored use of the compatible installed SDK (10.0.400 on the development PC).
- Fixed BAT exit-code handling so restore/build/test failures cannot falsely report BUILD SUCCESSFUL.
- Retained stale build-server cleanup, disabled node/server reuse and conservative parallelism.
- Completed mandatory full documentation/current-state audit.


## v0.4.0-alpha.23.5.1
- Full audit corrected stale current-state documentation left in the alpha.23.5 package.
- Reconciled README, Known Issues, Roadmap, Coverage Matrix and Audit Coverage with implemented reports.
- Added future-date UI guards to inline Market Floor and Daily Print Pack selectors.
- Added `Audit-BinTracker.ps1` and wired it into Build-BinTracker.bat before restore/build/test.
- Made exact ZIP/root/version/current-document identity an explicit release-blocking package gate.
\n\n## v0.4.0-alpha.23.5.2\n- Performed historical requirements reconciliation using current conversation context plus 166 archived BinTracker ZIPs.\n- Added permanent Requirements & Acceptance Register and Reconciliation Report.\n- Rebuilt active Test Checklist and removed contradictory historical-alpha blocks after migrating permanent behaviors.\n- Corrected stale SDK/global.json, ImportWizard and Technical Debt contradictions.\n- Repaired identifiable corrupted DocumentationAudit candidate headings.\n- Restored detailed post-v1 customer-list/import-intent/Import-Profile requirements.\n- Strengthened source audit and added mechanical ZIP package verifier.\n


## v0.4.0-alpha.24.2.1
- Redesigned Reports launcher to approved Quick Reports + Explore Reports mock-up.
- Embedded the exact approved report-card icon artwork from the mock-up.
- Added compact 3×2 Explore Reports grid and two side-by-side Quick Report cards.
- Added Reports page subtitle to the main header.
- Preserved report generation/filter/date behavior.
- Recorded Containers-in-left-nav as a pending decision rather than silently changing navigation.
- Completed mandatory source/current-state/documentation/version/package audit.


## v0.4.0-alpha.24.2.1
- Promoted Containers to the main left navigation directly below Customers.
- Added permission-aware read-only Container Types access for Operator/Viewer roles.
- Kept Container Type mutations Administrator-only.
- Removed Container Types from the Settings administration button group.
- Added navigation unsaved-change protection for embedded Container Types management.
- Added dedicated Containers navigation icon.


## v0.4.0-alpha.24.2.1
- Fixed false audit failure for BT-CT-005 caused by checking an undefined PowerShell variable.
- Audit now validates BT-CT-005 and BT-UI-013 against the parsed requirements-register IDs.
- Includes the alpha.24.2 Reports layout correction and alpha.24.1 Containers navigation change.

## v0.4.0-alpha.24.2.2
- Reconciled BT-CT-005 Containers navigation/permission requirements with current source and documentation.
- Removed stale active documentation claiming Containers remained in Settings or was still pending a navigation decision.
- Strengthened the permanent audit gate to reject those known Containers-state contradictions.
- Preserved parsed-register validation for BT-CT-005 and BT-UI-013.

## v0.4.0-alpha.24.2.3

- Corrected Outstanding Containers and Daily Movements report filters to use configured Container Types master data instead of today's Outstanding totals.
- Preserved inactive Container Types in report filters for historical reporting.
- Converted Explore Reports `Open` footer text to actual blue buttons.
- Removed the broken font-dependent Generate PDF pseudo-icon.
- Removed duplicate host scrolling from the Reports landing page to eliminate the stray horizontal scrollbar.
- Added permanent audit coverage for report container-filter master-data semantics.



## v0.4.0-alpha.24.2.5

- Replaced the Reports landing-page AutoScroll/viewport-fitting approach with a viewport-filling TableLayout that allocates remaining height between Quick Reports and Explore Reports.
- Removed the normal Reports-page scrollbar rather than compensating for scrollbar-induced client-size changes.
- Custom-painted report action icon/caption pairs as single-line content to prevent DPI wrapping and glyph clipping.
- Increased Explore Open button/footer height so the full word `Open`, including its descender, remains visible.


## v0.4.0-alpha.24.2.4

- Reworked Reports scrolling to fit content to the live client viewport and prevent the residual horizontal scrollbar at DPI-scaled sizes.
- Removed report-card minimum widths that could force horizontal overflow.
- Added vector-drawn document icons to Generate PDF buttons.
- Replaced text-arrow glyphs on Generate & Open / Open actions with vector-drawn external-link icons.
- Added permanent requirement and audit coverage for Reports viewport/action-icon behaviour.
