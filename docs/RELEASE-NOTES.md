# BinTracker Current Release Notes

## v0.5.0-alpha.29.8

- Adds cancellable Google browser sign-in and clear timeout recovery. An explicit Gmail API-disabled response points to the OAuth client's Cloud project.
- Restores the embedded Settings headings, aligns top-level menu chevrons and keeps normal-height Email and SMS Save buttons visible. Google setup help wraps and keeps Close inside the scrolling content.
- Lists edited Settings field names in the discard prompt and uses successfully saved sender fields as the new baseline. Uses the supplied Communications, Containers and Batch Entry sidebar artwork.
- Fixes the Reminder Runs draft menu crash. Saved drafts open at the top with the recipient, applicable subject and body, with diagnostics under Details. Customer-scoped runs identify the filter and whole-run summary. History shows the saved revision and run status.

## v0.5.0-alpha.29.7

- Preserves provider drafts across failed cross-page saves, keeps channel status current during unrelated saves, and checks Settings departure before staging a developer database restart.
- Documents customer-owned Google Workspace OAuth setup and replaces the Containers and Batch Entry sidebar glyphs.

## v0.5.0-alpha.29.6

- Embeds Business Information, Manage Users and Developer Tools in Settings. Email and SMS show the saved provider on first open, preserve unsaved choices and write only on Save. Adds interim Google Workspace setup help.

## v0.5.0-alpha.29.5

- Refines Settings navigation and the Email/SMS layout. An explicit provider choice saves through the existing channel settings path. A failed save restores the last confirmed choice and displays the error.

## v0.5.0-alpha.29.4

- Completes cancellable test-send preparation before claiming submission, records fixed diagnostics for gateway exceptions, and loads Settings connection status and the last attempt together.

## v0.5.0-alpha.29.3

- Preserves unsaved Operator permission edits and their saved revisions when switching Settings pages or requesting a refresh. A clean Permissions page can still refresh the Operator list.

## v0.5.0-alpha.29.2

- Replaces the white Settings cards and Communications tabbed dialog with a narrow in-place Settings menu and one right-hand page. Communications expands to General, Email, SMS, Schedule and Permissions; Email/SMS embed the existing alpha.29.1 controls.
- Uses plain-language defaults/modes, evidence-based Connected / Not connected / Reconnect required states, relevant provider-only setup fields, independent Operator permission checkboxes and page-specific saves. Internal navigation retains unsaved edits and leaving Settings requires explicit discard confirmation.
- Reuses the established profile, business, users, Excel wizard/history, audit and developer workflows and access checks. No schema, provider, credential, submission, acknowledgement or reminder-dispatch semantics changed.
- Static/focused evidence only: Windows 150% visual smoke, real provider tests, independent review and the canonical BAT remain required.

## v0.5.0-alpha.29.1

- Corrects Google Workspace verification to documented OpenID userinfo (`openid email`) while keeping Gmail permission at `gmail.send`; invalid, unverified or mismatched identities write no credential.
- Shows interrupted Submitting tests after restart as Outcome unknown with channel, destination and time, blocks that channel, and requires explicit Administrator acknowledgement that sends/retries nothing and cannot replace an active submission.
- Scopes Windows Credential Manager targets to the installation and active physical database environment. Ordinary restart retains connection; fresh/copy/managed replacement requires reconnection without overwriting another environment, and prior confirmations are invalidated.
- Static/focused evidence only: no real message, canonical BAT, package or acceptance is claimed.

## Historical v0.5.0-alpha.29

- Adds Administrator-only Google Workspace Gmail API and Texto connection/test pages to the established Communications Settings tabs. None remains available per channel; Microsoft 365 and Secure SMTP selections are preserved but explicitly unavailable in this build.
- Stores the Google Desktop OAuth client/refresh token and Texto API key only in Windows Credential Manager. Saving or connecting never sends; restore or credential rotation requires an explicit reconnect.
- Sends only fixed customer-data-free tests after exact sender/destination confirmation. Durable audit-owned attempts distinguish Accepted, definite Failed and Uncertain; replay/concurrency is held to one provider submission, email pacing/backoff applies and ambiguous outcomes are never automatically retried.
- Focused fake-provider and disposable-database evidence covers request/response classification, secret redaction, current Administrator authority, exact confirmation binding, duplicate/restart behavior and durable outcomes. No real send or delivery acceptance is claimed; independent review and the canonical BAT remain required.

## v0.5.0-alpha.28

- Adds **Resolve issues** to Excel Import Review with customer, worksheet/source row, conflicting values and affected balance/movement evidence.
- Supports explicit exact-existing type-mismatch confirmation while retaining BinTracker type, safe single-source conflict selection and dependent balance replanning. Unsafe selections that would discard distinct movement or use incompatible snapshots remain blocked.
- Supports a reasoned verified missing B/Fwd, including deliberate zero, with recalculated preview, execution-time revalidation/request binding and immutable ImportRun source/value/reason provenance.
- Focused KAY and earlier combined multi-issue fixtures plus verified-zero SQLite execution pass. Real-workbook Windows acceptance, independent review and the exact-candidate canonical BAT remain required.
- FIX1 prevents ordinary match decisions from redirecting repaired customers, prevents stale/inapplicable/unsafe source selections from removing rows, and preserves exact replay of completed pre-alpha.28 requests with no issue resolutions.
- FIX2 prevents one included row from authorising multiple excluded duplicates and adds an explicit Step 3 stale-repair clear/reconfirm path.

## Historical v0.5.0-alpha.27.4

- Replaces the live-clipped fixed 48-pixel History/Needs Attention row with a compact height calculated from the formatted Prepared cell and row preferred sizes at the effective font/DPI.
- Reapplies sizing to populated rows after reload and when handle/font/Prepared-width changes require a new measurement. Existing widths, typed sorting and preview line rendering are unchanged.
- Alpha.27.3 live smoke passed its wider columns and email-preview separators but failed timestamp row height. Alpha.27.4 subsequently passed the corrected timestamp smoke and 1,114-test canonical BAT and was published at `e25b68e`.

## Historical v0.5.0-alpha.27.3

- Corrects the remaining live History and Needs Attention clipping with full Prepared/Run/Channel widths and a 48-pixel two-line UTC timestamp row while retaining typed sorting and manual resizing.
- Displays persisted email preview bodies with their existing separators and blank lines in the Windows text control. Stored body bytes/text, fingerprint, approval binding and revision identity are unchanged; separator-free bodies remain verbatim.
- Alpha.27.2's exact 22-path candidate passed 1,113 tests before this correction. Independent review, a fresh exact-candidate BAT and renewed 1920×1080/150% operator acceptance remain required.

## Historical v0.5.0-alpha.27.2

- Applies Jack's alpha.27.1 Communications smoke corrections without changing planning, approval, audit, delivery or retained unavailable-snapshot semantics.
- Reminder Runs now exposes stored revision and uses the operator-adjusted upper/lower grid widths; History and Needs Attention use a narrow two-line UTC timestamp with seconds and rebalanced Customer/State/Reason/Destination space.
- Plain-language skipped/blocked/held reason wording is shared across the three review surfaces, with raw reason codes retained in tooltips and persisted preview detail.
- The alpha.27.1 exact candidate passed 1,112 tests. The running taskbar icon now reproduces correctly from the exact Debug executable; icon frames, approved artwork and startup/icon code are unchanged. Fresh alpha.27.2 review, canonical BAT and 1920×1080/150% operator acceptance remain required.

## Historical v0.5.0-alpha.27.1

- Handles the single verified retained historical cancellation shape read-only. Reminder Runs preserves `Cancelled` revision 3 and explicitly reports the current snapshot unavailable; current counts, approval, preview and actions are unavailable.
- Preserves intact revision-1/2 History and Needs Attention evidence under exact compound identities, including when a normal refresh adds later customer/message IDs. Each saved revision validates its own counts/fingerprint; revision 2 is never substituted for revision 3, and the read path writes nothing.
- Removes the proposed recovery service and Developer Database Tools entry point. Active, unexplained or conflicting missing-current-revision evidence still fails closed. The schema19 fingerprint limitation remains recorded; independent review and a fresh exact-candidate canonical BAT remain required.

## v0.5.0-alpha.27

- Adds focused proof over the existing Communications planning path without changing production behavior: the saved defaults are Scheduled with approval, Friday at 1 pm in `Australia/Melbourne`.
- Proves an explicitly supplied Friday business-date cutoff includes Friday-dated corrected activity and excludes Saturday activity, persists a review-required scheduled run/revision, requires explicit approval and creates no provider attempt or legacy delivery row.
- Does not claim that saved schedule settings trigger an occurrence. The public planning request still receives `BusinessDate` and `CycleKey` from its caller, while precise execution-time, DST/missed-start and background-authentication semantics remain intentionally unsettled for later worker design. The Communications planning class passes 17/17; independent review and a fresh exact-candidate canonical BAT remain required.

## v0.5.0-alpha.26.1

- Corrects only the two integration-fixture composition regressions exposed by the failed alpha.26 canonical BAT; production source and report behavior are unchanged from alpha.26.
- Keeps actual Outstanding and Daily Print Pack coverage on the supported projection-backed composition while allowing unrelated legacy-composition tests to reach their original assertions. The Security Batch A authorization fixture no longer lets its Outstanding-only throwing projection redirect Daily.
- The required focused selection passed 226/226 with zero failed/skipped. The Outstanding raw fallback remains removed and acceptance statuses remain unchanged. Independent review and the exact-candidate canonical BAT later passed with 1,106 tests; the published checkpoint is `a397f5c`.

## v0.5.0-alpha.26

- Retires only the raw-movement fallback in Outstanding Containers. `OutstandingReportService` now requires the operational projection used by supported startup and retains its existing snapshot, filters, ordering, signed totals and fail-closed behavior.
- Adds independent exact-row proof for a correction moved from 4 September to 2 September 2026: the position is absent on 1 September, appears as `9 OUT` with last movement 2 September at both later cutoffs, while an unaffected Small Bin `3 CREDIT` control remains dated 1 September.
- Moves ordinary Outstanding and normal Print Pack characterization onto supported startup/data composition. A schema16 startup regression seeds `6 OUT`, upgrades through current readiness and returns the same exact projection-backed customer/container row and movement date.
- Preserves schema16 backup loading, upgrades, recovery, retained physical/correction history, legacy correction/reversal assertions and every other report's compatibility behavior. The focused affected selection passes 41/41 with zero failed/skipped. Independent review and the exact-candidate canonical BAT remain required; BT-RPT-010 and Communications P4 remain open.

## v0.5.0-alpha.25

- Adds focused persisted-path proof that an eligible inactive customer's scheduled SMS preview uses `draft-sms-inactive-v1` and the stored inactive wording/content fingerprint.
- Proves unchanged content retains its existing approval. After a saved active/inactive status change selects different SMS template/content, the affected SMS requires a fresh approval while unchanged email approval and the original revision/approval evidence remain intact.
- The Communications planning selection passes 16/16 with zero failed/skipped, and the affected Release build passes with zero warnings/errors. No provider attempt or legacy delivery row is created. P4 remains unfinished pending its other schedule, retained migration/recovery, custom-icon and Windows/DPI acceptance boundaries.
- Records that four representative alpha.23.2 versus alpha.24 PDF exports matched pixel-for-pixel at 144 DPI. The supplied alpha.24 BAT log reports exit 0, successful audit/security checks, zero build warnings/errors and 1,104 passed with zero failed/skipped, but contains no candidate manifest; it does not independently verify the exact candidate or close BT-RPT-010.

## v0.5.0-alpha.24

- Consolidates the identical PDF table header/body cell styling used by Daily Movements, Weekly Movements, Monthly Summary and Movement History into one internal helper pair.
- Preserves each renderer's data, columns, layout, numeric formatting and existing null handling; no balance calculation or report framework changed.
- The affected Services Release build and relevant existing PDF tests pass with zero failed/skipped. Representative rendered visual comparison, independent review and the fresh exact-candidate canonical BAT remain pending. BT-RPT-010 and Communications P4 remain open.

## v0.5.0-alpha.23.2

- Corrects dirty Customer navigation after alpha.23.1: choosing Save or Discard for source A now allows the captured destination B to remain selected and load its authoritative ID, revision and fields.
- Cancel or failed Save restores/remains on A. A stale in-flight load cannot overwrite a newer grid selection, while same-customer one-off Save/Discard still reloads authoritative state.
- Focused Release evidence passes 11/11 `CustomerSettingsBaselineCharacterizationTests`, zero failed/skipped; the affected WinForms build and dependencies complete with zero warnings/errors. Independent review, exact-candidate canonical BAT and manual Windows/DPI acceptance remain pending. P4 is unfinished and unaccepted.

## v0.5.0-alpha.23.1

- Keeps a cancelled communication run readable by persisting a new run/plan revision copied exactly from its prior stored plan; the original historical preview remains available and no current customer data is used to recreate content.
- Reloads the Customer editor from authoritative persistence after a Save or Discard decision before one-off planning. This refreshes the real optimistic-concurrency revision and normalized fields, and removes discarded edits without saving them or leaving a dirty prompt.
- Focused Release evidence passes 15 Communications planning integration tests and 7 customer/one-off WinForms tests, zero failed/skipped, with successful affected-project builds and zero warnings/errors. Independent review, the exact-candidate canonical BAT and manual Windows/DPI acceptance remain pending. P4 is unfinished and unaccepted.

## Historical documentation reconciliation — 24 November 2026

At that checkpoint, Roadmap separated implemented/accepted foundations, unresolved defects/acceptance, the single approved six-feature sequence and recurring final-release checks. It recorded the reported Import Review Cash/Account conflict dead end separately from BT-IMP-014 execution diagnostics, corrected stale dormant-import runtime wording and reconciled BT-SEC-008/011 to source-backed static status. The correction was merged against the uploaded local P4 Markdown, retaining its schema19/authorization amendments and exact 1084-test repair checkpoint; whole-list planning/review completion was then next. Product version and application/test/schema/provider behavior were unchanged by that documentation merge; it was not an import fix or new accepted build. See `docs/ReconciliationReport.md`.

## v0.5.0-alpha.23

- Adds the Customer More one-off planning/review flow using saved authoritative customer data. Unsaved edits first use the existing Save/Discard/Cancel prompt; Cancel or failed Save stops before a plan is created, while Discard does not save the editor.
- Prepares a durable one-customer review plan, reads exact persisted run/revision/message previews and displays persisted content plus positive Container Type balances. It does not regenerate content, cross-net credits, add a PDF or add links.
- Confirmation binds the exact selected persisted preview to the existing authorised approval command. Concurrent saved-data change publishes a new revision and records no approval; review cancellation invokes the exact-revision planning cancellation and never approves a channel.
- Automatic-reminder opt-out alone remains non-blocking for an authorised one-off; saved channel opt-outs and provider suppression remain enforced by Services. Administrators and permitted Operators may act; disabled Operators and Viewers fail closed below WinForms.
- Sending remains unavailable. Focused Release evidence passes 15 Communications planning integration cases and 9 affected WinForms tests, zero failed/skipped; both affected builds pass with zero warnings/errors. Independent review, exact-candidate canonical BAT and manual Windows/DPI acceptance remain pending. P4 is unfinished and unaccepted.

## v0.5.0-alpha.22

- Adds operational Communications History as a navigable list of immutable persisted message revisions. Each row identifies customer, channel, run/revision, prepared UTC time, actual planning/approval state, persisted destination and reason.
- Adds Needs Attention as the actionable subset: blocked and held records only. Intentional skipped exclusions such as no positive balance, automatic opt-out and channel opt-out remain visible in History without being labelled delivery failures.
- Selecting either list loads the exact persisted `(run, revision, message)` preview and snapshot. Historical destination, subject/body, template, balance and fingerprint evidence is not regenerated from current customer/settings/balance state.
- Uses typed timestamp, revision, channel, run and status values for operator sorting. Default order is newest prepared revision first, then business/revision context, customer code/ID and channel before stable IDs; custom fallback sorting also distinguishes otherwise-identical message identities by run revision in both directions. Refresh preserves stable selection when the record still exists and clears stale detail otherwise.
- Read authorization remains in Services for Administrators and Operators; Viewers are denied. Run/revision/message ownership and exact aggregate counters fail closed while legitimately persisted Held evidence remains readable. Approval display requires the complete creation-time channel/message/content/list fingerprint binding, rejecting cross-channel, incomplete or inconsistent evidence while preserving valid historical approvals. This review-only slice creates no `CommunicationAttempt`, legacy delivery row or provider/delivery outcome.
- Focused Release evidence passes 14 Communications planning integration cases and 4 WinForms contract tests with zero failed/skipped; both affected builds pass with zero warnings/errors. Independent review, exact-candidate canonical BAT and manual Windows 1920x1080/150% plus larger-display acceptance remain pending. P4 is unfinished and unaccepted.

## v0.5.0-alpha.21

- Implements final Security Hardening Batch H at static/focused evidence level: BT-SH-047/048/049/050 are `FIXED`; totals are 37 FIXED, 0 CONFIRMED-V1, 0 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE.
- Pins supported SDK 10.0.404, commits seven project dependency locks and requires locked restore in governed build/package paths.
- Adds fail-closed direct/transitive NuGet vulnerability scanning. The first online run blocked SQLitePCLRaw native 2.1.6 under GHSA-2m69-gcr7-jv3q; the candidate pins compatible 2.1.14. Configured advisory sources must be reachable; unavailable data is an explicit failure, not a successful scan.
- Requires exact machine-readable coverage of all seven project/framework pairs and the same seven projects in the online advisory result; incomplete, duplicate, malformed or unexpected scanner output is rejected without rejecting legitimate zero-vulnerability projects.
- Enables the SDK recommended security-category analyzers as errors in the governed Release security build. The broader all-rules review remains evidence and is not silenced; static analysis does not guarantee complete code security.
- Packaging emits and re-verifies `BinTracker-v0.5.0-alpha.21.zip.sha256`. The checksum proves integrity only; this candidate is unsigned and publisher signing remains a release decision requiring a real certificate or external signing step.
- No application feature, UI, database or retained-data behavior changes. Independent review and the exact-candidate 1024/1024 canonical BAT passed at accepted application commit `94c43d7`. The later documentation-only bookkeeping commit exposed audit/governance defects; FIX8 corrected those tools and is committed/pushed at `980b30ad` without changing the alpha.21 application/package identity. Its separate BAT evidence is distinct from the application BAT.

## v0.5.0-alpha.20

- Implements Security Hardening Batch G at static/focused-automated evidence level: BT-SH-005 is `FIXED`, and totals are 33 FIXED, 4 CONFIRMED-V1, 0 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE. The 4 remaining v1 blockers are Batch H.
- Rejects workbook files above 32 MiB before desktop whole-file allocation and again at the Services/fingerprinting contracts. Before ClosedXML, bounded ZIP/XML streaming enforces package-entry, declared/actual expansion, per-entry/XML, XML-count/element, sheet, row, cell, used-column and rectangular used-range budgets. P12 precisely classifies `.xml`, `.rels`, `.vml` and genuine XML media types while draining binary printer-settings parts through the bounded binary path.
- Preserves `.xlsx`/`.xlsm` analysis, ordering, read-only Analyse behavior, mapping/review semantics and transactional execution. Focused and adjacent Release import tests pass 21/21 with zero failed/skipped, including binary printer settings/VML, exact sheet boundary, excessive sheet, sparse range, row/cell, XML/binary size, DTD, compressed expansion and corrupt input.
- Independent review, the exact-candidate canonical BAT and operator retest of the previously accepted workbook remain required. No customer/production database, package, deployment, Git write or Batch-H work is claimed.

## v0.5.0-alpha.19

- Completes Security Hardening Batch F at static/focused-automated evidence level: BT-SH-027/033/034/035 are `FIXED`, and totals are 32 FIXED, 4 CONFIRMED-V1, 1 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE, with 5 v1 blockers remaining across Batches G–H.
- Builds every SQLite backup target connection with `SqliteConnectionStringBuilder`; resolves existing directory links and proves Windows physical file identity for the active source plus existing, temporary and published targets. Direct, hard-link and reparse aliases cannot select the active database as a backup destination.
- Makes no-overwrite the authoritative Data policy. Existing or concurrently created destinations remain unchanged; each backup uses a unique identity-pinned same-directory temporary snapshot and publishes only by non-overwriting move. This developer-tool hardening does not claim the distinct production Backup/Restore roadmap milestone.
- Publishes database settings, staged database files and pending-operation markers from flushed unique temporary siblings under stable cross-process leases. Settings writers publish whole files with last-completed-writer semantics; only one pending database operation is admitted, and startup holds the same marker lease through atomic state transitions and cleanup.
- New real Windows/SQLite tests plus adjacent startup/identity/developer regressions pass. Independent review found no blocking source defect; Jack/operator's exact-final-candidate canonical BAT passed audit/restore/build and all 1011/1011 automated tests with 0 failed/skipped under SDK 10.0.403, and commit `1b95e5b` is pushed. No retained/customer-data change, production Backup/Restore, package/deployment or manual filesystem-workflow acceptance is claimed.

## v0.5.0-alpha.18

- Completes Security Hardening Batch E: BT-SH-012/013/014/036/037 are `FIXED`, BT-BATCH-012 retains its governed status, and totals at that milestone were 28 FIXED, 8 CONFIRMED-V1, 1 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE, with 9 v1 blockers remaining. Independent review and the exact-candidate 998/998 canonical BAT passed; commit `9bbb01a` is pushed.
- Persists every unfinished draft in an owner-specific schema-4 envelope carrying stable `UserAccount.Id`, a monotonic recovery revision and one durable Batch Entry `ClientOperationId`; schema-3 owned drafts upgrade before execution. Services detach the prior graph on identity change and gate Continue, Save and Discard by exact ID; batch execution rechecks draft owner after current-account/role authorization. Username/display equality and Administrator role never grant takeover.
- Preserves legacy schema-1/2 ownerless evidence without assigning it. Missing, foreign, duplicate or invalid ownership and malformed/null nested graphs fail closed before recovery UI or business execution, with a controlled diagnostic when quarantine cannot move the source.
- Bounds recovery to 16 MiB, 10,000 lines and JSON depth 8; validates exact required fields, types, identities, enums, authoritative customer/container text maxima and checked totals; rejects rather than silently truncates.
- Uses create-new GUID temporary siblings, write-through/disk flush, one same-owner publication lease, expected-revision comparison and atomic replacement for both Save and Clear. Clear publishes a payload-free higher-revision tombstone: stale Save cannot resurrect cleared work and stale Clear cannot remove newer work. Corrupt quarantine remains high-resolution UTC/GUID and `overwrite: false`.
- Both WinForms Save routes submit the persisted draft operation ID. If a database commit succeeds but tombstone publication fails, restart/recovery repeats that ID and the existing database-unique exact-replay path returns the original batch without duplicate movements or audit. Accepted Clear creates a new identity for a genuine fresh draft.
- Corrective focused Release results pass 43/43 draft unit tests, 22/22 complete movement-entry SQLite tests and 43/43 adjacent WinForms tests. They include deterministic Save/Clear races, stale operations, independent owners, failed publication/clear, schema-3 upgrade, schema-4 adversarial rejection, post-commit cleanup failure/restart/exact replay, uncommitted retry and a fresh post-clear batch. Independent review and the exact-candidate 998/998 canonical BAT passed; broader BT-BATCH-010/011 manual recovery acceptance remains distinct. No real/customer database, package or deployment is claimed.

## v0.5.0-alpha.17

- Completes Security Hardening Batch D at static/focused-automated evidence level: BT-SH-038/043 are `FIXED`; totals are 23 FIXED, 13 CONFIRMED-V1, 1 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE, with 14 v1 blockers remaining.
- Adds governed schema18 SQLite constraints for every mapped bounded string and the `ApplicationSettings.Id = 1` singleton. Customer/container maxima still originate in provider-neutral Core/EF metadata, and exact .NET UTF-16 code-unit behavior preserves accepted Unicode without truncation, normalization or retained-data rewrite.
- Extends the sole Data-owned startup funnel with schema17 read-only preflight, verified non-overwriting provider backup plus SHA-256/row-count manifest, exact-source recheck, atomic constraint/version publication, exact native postflight and controlled rollback/postcommit retry behavior.
- Preserves existing schema17 lineage, projection, mutation, foreign keys, indexes, audit and business identities. Fresh/pre16/schema16/Load/Fresh paths converge on schema18, while explicit schema16 compatibility remains bounded to its existing fixtures.
- Adds real SQLite coverage for all customer/container mapped fields (including nullable values and `ContainerType.NameKey`), exact/oversize and supplementary Unicode boundaries, settings ID/ambiguity rejection, malformed retained state, fresh and schema17 upgrade, weakened-schema rejection, interruption rollback, verified backup, postcommit recovery and existing-data/lineage preservation.
- Independent FIX2 review/input/handoff validation passed, and Jack/operator's accepted exact candidate passed the canonical Debug BAT 959/959 with zero failed/skipped and a successful build before commit/push as `462266c1adbfc741dcc957fe7d267406cf915fd3`; no retained/customer database, package or deployment is claimed.

## v0.5.0-alpha.16

- Completes Security Hardening Batch C at static/focused-automated evidence level: BT-SH-015/016/039/040/044 are `FIXED`; totals are 21 FIXED, 15 CONFIRMED-V1, 1 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE.
- Rejects undefined mutation, report, import/planner and persisted-draft enum inputs before misleading branching or writes. Daily, Weekly, Monthly, Movement History, Outstanding and Audit filters fail closed rather than returning false no-data.
- Centralizes customer/container field maxima in provider-neutral Core and applies them in Services and EF metadata. Customer/container operational identifiers retain accepted Unicode plus established trim/invariant-uppercase behavior; no compatibility normalization, transliteration or retained-data rewrite is introduced.
- Replaces unchecked quantity, balance, net, running-total and report arithmetic with long aggregation and checked operations/conversions. Overflow now fails closed, including the prior Market Floor wraparound.
- Applies checked conversion only at established final `int` boundaries, so offsetting terms may cross the int range temporarily without rejecting a representable Market Floor or import/reconciliation result; genuinely unrepresentable final or persisted values still fail atomically.
- Focused automated tests and the Release solution build pass with zero warnings/errors. Independent review and Jack/operator's exact-candidate canonical BAT remain required; no Windows/manual behavior is claimed.

## v0.5.0-alpha.15

- Reconciles the accepted alpha.15 repository truth without changing product behavior or version: BT-ARCH-018-P4's exact candidate passed under SDK 10.0.402 with 265 permanent IDs across 27 Markdown files and 901/901 tests, 0 failed/skipped, then was committed/pushed as `9f2e6b6`; `master` equals `origin/master` and the retired development refs remain at `02b47d0`, one commit behind.
- Reconciles permanent requirement statuses, keeping BT-AUD-010/CORR-022/CORR-026/CORR-031 and BT-BATCH-010/011 static at their proven levels, routes BT-SH-012 and the complete BT-BATCH-012 contract through Security Batch E, and records BT-AUD-006 as an unresolved release decision.
- Adds planned pre-v1 release/productisation gate BT-REL-013 for third-party/dependency inventory, eligibility/notices/provenance, QuestPDF and SQLite/native decisions, SBOM-equivalent inventory, package validation and final reviewed signoff. No licence conclusion is claimed. BT-PV1-009 remains post-v1 while commercial-v1 activation remains an explicit unresolved choice.
- Fixed BT-SH-006/030 for the affected customer, container, business-information, user-administration and authentication workflows: authoritative state plus required audit now commits in one Data-owned transaction or neither persists.
- Failed-login increments/threshold lock state and successful-login `LastLoginUtc`/counter reset now share their transaction with required authentication audit. Infrastructure/audit failure propagates without masquerading as invalid credentials, and successful desktop session state is published only after commit.
- Reused the established caller-transaction `TransactionAuditAppender`, added a narrow Data transaction runner, and kept internal Services orchestration provider-neutral. No public service contract exposes EF/transactions, no SQLite API moved into Services and no generic repository was introduced.
- Deterministic pre-fix audit-insert failure coverage reproduced six half-commits (0/6 passing). Post-fix Batch-B coverage passes 11/11; adjacent transaction-audit/authentication/session/user/concurrency/slice coverage passes 45/45. The pre-P4 alpha.15 operator BAT passed under SDK 10.0.401 at 264 permanent IDs and 901/901 tests; P4's later exact-candidate closure evidence is recorded above.

## v0.5.0-alpha.14

- Corrects the manual-smoke Operator/Viewer post-login crash: MainForm no longer invokes Administrator review startup queries for non-Administrator roles. Administrator review reminders remain functional, and direct non-Administrator service access remains denied. Targeted Windows retest is pending.
- Completes Security Hardening Batch A at the static/focused-automated evidence level. BT-SH-008/017/018/019/022/028/032 are fixed through canonical bounded authentication identity, one shared Services authorization policy, persisted current-account revalidation, anonymous read/audit denial and Administrator self-reset session invalidation.
- New usernames use one provider-neutral NFKC/lower-invariant ASCII identity with bounded login/password/display-name inputs. Existing ambiguous canonical username matches fail authentication closed without rewriting stable IDs or credential material.
- Every protected Services workflow revalidates the stable current account for the desktop host. Missing, inactive, locked, password-change-required or invalid-role state signs out and denies; role/name changes refresh before authorization, and infrastructure/cancellation failures do not continue the protected operation. Future hosts still provide request-scoped `IUserContext` semantics.
- BT-SH-040's authentication-username scope is closed. Customer/container operational identifiers remain a distinct Batch C decision with BT-SH-039 and are not silently normalized or migrated by this release.
- Focused Batch-A coverage passes 14/14, and a compact adjacent session/audit/admin/report rerun passes 25/25 with zero failed/skipped. The unchanged-source adjacent regression evidence remains 152/152. The Release build passes with zero warnings/errors; the operator-owned canonical `Build-BinTracker.bat` remains required.

## v0.5.0-alpha.13

- Fixes BT-SH-003 at the desktop authentication lifecycle boundary. `UserSession` now holds one atomically replaced authentication snapshot, and logout clears it before awaiting the logout audit so audit failure/cancellation cannot preserve the prior identity or role.
- Every new login attempt begins from anonymous state. Failed or cancelled login cannot retain an earlier user; a later successful login establishes only the new user ID, name, role, password-change state and login time. Repeated logout is idempotent.
- Logout audit evidence retains the signed-out actor through the existing internal authentication-audit seam. Services authorization remains authoritative, WinForms continues to request logout through `IAuthenticationService`, and a future API still supplies request-scoped `IUserContext` rather than the desktop singleton.
- Pre-fix focused coverage passed 1/7 and failed the six stale-session cases as expected. Post-fix lifecycle coverage passes 8/8 and adjacent authentication/audit, user-administration, developer-database authorization and movement-entry authorization coverage passes 37/37.
- BT-SH-004-P1 subsequently reconciled BT-SH-004..050 against the same alpha.13 source without production changes: current ledger totals are 7 FIXED, 28 CONFIRMED-V1, 2 REVIEW-V1, 11 POST-V1 and 2 NOT-APPLICABLE. The 30 v1 blockers are consolidated into eight implementation batches in the Security register; Batch A identity/session/read authorization is next. Security Hardening remains incomplete.

## v0.5.0-alpha.12

- Fixes BT-SH-002 at the single Data-owned pending developer database-operation marker reader. The configured active database and configured marker location now independently authorize the operation; marker text cannot select an arbitrary database or cleanup target.
- Strictly rejects malformed/non-object, duplicate-field, unknown-field and missing-base-field JSON; undefined operation/state values; inconsistent publication state; active-path mismatch; Fresh with any staged path; Load with a non-absolute, redirected or missing execution-required stage.
- Derives the sole Load artifact as `pending-database-load.db` beside the trusted marker and uses only that derived path for execution and cleanup. Publication-ready re-entry cannot bypass validation, while legitimate partial cleanup and interrupted-operation recovery semantics remain intact.
- Preserves the existing marker field shape and backward-compatible defaults, database replacement/migration/backup sequencing, retained evidence, Services authorization and Task20/BT-ARCH-018 behavior. BT-SH-003..050 remain unchanged; Security Hardening is not complete.

## v0.5.0-alpha.11

- Fixes BT-SH-001 across every current CSV export: Daily, Weekly Detail/Overview, Monthly, Outstanding and Movement History now submit structured raw cells to one shared serializer instead of duplicating local escaping helpers.
- Text whose first content character after leading whitespace/control/Unicode-format characters is `=`, `+`, `-` or `@` is apostrophe-neutralized before normal comma/quote/CR/LF escaping. Typed numeric cells remain invariant and unchanged, including legitimate negative values.
- Preserves report filters, displayed row/column order, totals, filenames, UTF-8 BOM output and export-audit behavior. PDF and on-screen reports are unchanged.
- Pre-fix characterization passed 10/10 and proved the duplicated helpers emitted formula prefixes unchanged. Post-fix focused security/regression coverage passes 22/22; the finalized WinForms-focused project passes 40/40 and the five affected SQLite report regression classes pass 25/25. At that checkpoint BT-SH-002..050 were unchanged, and Security Hardening as a whole was not complete.

## v0.5.0-alpha.10

- Completes BT-ARCH-018 Stage A remediation for the four independently accepted findings without reopening accepted Task20 behavior.
- User administration now receives an immutable Services DTO containing only stable ID, username/display name, role, active/locked/password-reset state and last login; credential hashes, salts, counters and persistence-only fields no longer cross to WinForms.
- Developer database backup/load/fresh operations remain Data-owned but are reachable from WinForms only through an authenticated-Administrator Services facade. Operator, Viewer and anonymous denials occur before Data or restart side effects.
- Public audit operations no longer expose raw `AuditEvent` entities or generic append/actor-override authority. Trusted append seams are Services-internal, authentication/bootstrap actor attribution is narrowly scoped, and WinForms CSV exports submit typed report intents whose action/entity semantics are fixed in Services while preserving established descriptions and structured payloads.
- Monthly Summary and Movement History retain current displayed row ordering for PDF/CSV but use the authoritative container totals supplied by Services rather than recomputing them in presentation.
- Focused characterization/regression evidence and the Release build passed. Independent ChatGPT review found no blocking correction, and the operator-owned exact-candidate canonical `Build-BinTracker.bat` passed audit/build with zero warnings/errors and 841/841 automated tests with none failed/skipped under SDK 10.0.401 (`BUILD SUCCESSFUL`). Commit `cd53f9ca19de1a10ea9ec375b63e294fdddfad23` is the accepted implementation and closes BT-ARCH-018. No Windows reacceptance, package, retained-database mutation or Security Hardening remediation is claimed; later documentation-only reconciliation is not covered by that BAT.

## v0.5.0-alpha.9.10

- Corrects the remaining Resolve Reversed Batch Lines layout defect found after alpha.9.9 passed its 826/826 canonical BAT: at Windows 11 1920×1080/150%, `28/08/2026` was visibly truncated to `28/08/2...`.
- Preserves the overall dialog layout, readable customer/container/direction/quantity/evidence/decision fields, reason/actions and vertical-only scrolling. Date is now a typed value with explicit `dd/MM/yyyy` formatting and a 125-pixel width/minimum instead of a preformatted string in a 105-pixel column.
- Adds focused WinForms coverage for the complete formatted value and sizing/scroll contract. No workflow or mutation semantics changed.
- Passed the canonical source/package-state audit, build and 827/827 automated tests with 0 failed/skipped under .NET SDK 10.0.401.
- Passed the complete Task20 Item-8 surface matrix on Windows 11 at 1920×1080/150% and on a separate Windows PC at 1920×1080/100%. The disposition Date displayed full `28/08/2026`; Movement History used both compact and larger workspaces sensibly; correction, report, audit and detail surfaces remained usable and readable.
- Final read-only disposable-fixture verification returned integrity OK, zero foreign-key violations and unchanged domain counts. The bounded Task20 acceptance inventory is complete; broad permanent lineage/report/audit rows remain unchanged and the protected layer-delineation audit is next.

## v0.5.0-alpha.9.9

- Corrects the remaining Movement History layout failure found only after alpha.9.8 passed its 824/824 canonical BAT and entered real Windows 11 1920×1080/150% Item-8 acceptance.
- Removes synthetic `▲99` sortable-header sizing. Movement ID and Entered by now use compact, readable two-line headings in a slightly taller fixed header row; normal data rows retain their established sizing and Status/Notes wrapping.
- Keeps Date/Code/Type/Container/Direction/Qty/Source compact, protects useful Status/Notes widths, and distributes larger-workspace surplus only to Customer, Reference, Status and Notes. Movement ID, Direction and Entered by no longer grow merely because more space is available.
- Preserves all report rows, multi-sort behavior, Status/Notes tooltips, correction/reversal workflows, filters/actions/summary and report/export semantics. Focused/static evidence does not accept Item 8; the complete floor and larger-production-display rerun remains required.

## v0.5.0-alpha.9.8

- Corrects the three presentation defects found during real Task20 Item-8 Windows 11 1920×1080/150% acceptance: Movement History column overflow/truncated headers, physical Batch Detail date clipping and a native grid tooltip remaining visible after report navigation.
- Movement History now allocates all existing contract columns against the actual grid width using current-DPI measured sortable-header minima. It protects the full Movement ID and Entered by headers, retains readable structured columns, keeps Status/Notes wrapping and tooltips, and uses additional space on larger displays.
- Physical Batch Detail explicitly displays `dd/MM/yyyy` and lets the date column size to its header/content while preserving Movement ID, customer, container, direction, quantity, Reference/notes and Close access.
- Embedded report teardown now dismisses native DataGridView tooltips before the owner is disposed and releases shared sort state; active-page cell and header tooltips remain unchanged.
- Focused automated coverage protects layout allocation, date formatting and tooltip lifecycle. Item 8 is not accepted by these tests and still requires the complete real floor and larger-production-display rerun.

## v0.5.0-alpha.9.7

- Corrects the CSV audit-description defect exposed during alpha.9.6 item-6 Windows testing. Daily, Weekly Detail/Overview, Monthly, Outstanding and Movement History successful-export descriptions now include the actual filename, row count and applicable active report/filter/view context.
- Retains the established report-specific action names and structured audit payloads, and records only the filename rather than a volatile absolute path.
- Preserves CSV data and filename rules, displayed-grid ordering, report calculations/filtering, PDF behavior, authorization and audit-review policy.
- Adds focused contract coverage for every exporter, Weekly view distinction and current-display-order preservation. Task20 item 6 subsequently passed bounded Windows/operator acceptance: corrected Daily/Weekly/Monthly activity, PositionAsOf/current/Outstanding results, numeric sorting, five initial exports/audits #592–596, and final explicit Daily sorted-grid/CSV order with complete audit #599 context and no absolute-path leak.
- The alpha.9.7 canonical gate passed source/package audit, restore, build and 820/820 automated tests with 0 failed/skipped under .NET SDK 10.0.401. One first-attempt lock-file cleanup timing failure passed 5/5 in isolation before the unchanged full rerun passed; it is not an accepted product defect.
- Bounded Task20 Item 7 real PDF preview/print is accepted for Daily, both Weekly views, Monthly, Outstanding and Daily Print Pack. The Windows 11 1920x1080/150% plus larger-display matrix remains pending as Item 8.

Historical alpha.9.6 Movement History synchronization and acceptance evidence retained in this candidate:

## v0.5.0-alpha.9.6

- Records alpha.9.5 protected Batch #30 FIX6 core continuation as passed. The selected physical anchor was reacquired and the current whole-root correction dialog opened with the restored state.
- Corrects Movement History date-picker coupling: changing a valid From or To preserves the other boundary, while invalid ranges clamp only the edited boundary without recursive reloads.
- Keeps displayed filters and applied report state synchronized by capturing one immutable query and allowing only the latest matching result to update the grid/summary.
- Refreshes authoritative persisted history immediately after a separately committed Restore, before the later correction dialog. Cancelling that later correction no longer leaves restoration hidden; successful correction still refreshes after its own commit.
- Preserves FIX6 anchor reacquisition, stable-root/current-generation validation, physical/logical identity separation, CAS/idempotency/fail-closed behavior and all service/data authority below WinForms.
- Focused WinForms interaction-state coverage passes 9/9 and the extended exact FIX6 restoration/history regression passes 1/1.
- The operator-run canonical BAT passes on the exact uncommitted alpha.9.6 candidate with .NET SDK 10.0.401: audit, restore and Debug build pass; all projects including WinForms.Tests build; UnitTests, IntegrationTests and WinForms.Tests pass; and 811/811 automated tests pass with 0 failed/skipped before `BUILD SUCCESSFUL`.
- A fresh SHA-256-matched isolated copy of the retained schema16 source opened normally and migrated to schema17 with integrity/FKs and physical counts preserved, 28 roots/181 lines/28 generations/181 generation lines/222 links, Batch #30 as one two-line generation-0 root, and a new exact-hash recovery artifact. The real retained database was not used for mutation smoke.
- FIX7-A/B/C Windows acceptance passes: valid date edits preserve the opposite boundary, invalid From clamps to To, rapid To changes settle the controls/summary/grid on the final range, and Restore followed by later correction Cancel shows restored #1083 immediately. The follow-on dialog used current #1080/#1083, confirming FIX6 anchor reacquisition. Mechanical database verification found exactly the one Restore generation/movement and no later correction movement after Cancel.
- A later isolated Windows smoke passes the successful original-anchor whole-root correction/refresh path: Direction-only OUT correction of current #1080/#1083 committed atomically, #1084..#1087 and the corrected summary appeared immediately, and read-only verification proved complete generation 2/operation #12, physical output Batch #31, primary audit #558 and no later root ledger movement.
- Task20 acceptance item 2 also passes on an isolated rehearsal: both selected/whole correction orders, mixed dates/line states, repeated whole-root correction, later reversal/restoration and post-Restore reacquisition reached healthy generation 7. Read-only verification passed at SHA-256 `2BF06AF1952C3E0A2F92F8DA54E72BFDF2265D8D503737362BFAE1B11F2DD821`, schema17 integrity/FKs, 510 movements, operations #13–#17 and five primary audits, with no operation after the final Cancel.
- Remaining Task20 Batch #31 output-anchor/multi-window, DPI/report/detail/review and real preview/print scenarios, actual production-database recovery, packaging and deployment are not implied.

Historical alpha.9.4 current-state presentation correction retained in this candidate:

- Corrects the remaining whole-root correction presentation defect exposed by alpha.9.3 Windows smoke: an older original physical batch remains only a valid anchor and no longer supplies superseded rows/date to the correction dialog.
- The dialog is projected from the validated current logical generation, so original and lineage-output anchors show the same current effective movements and baseline.
- Mutation authority remains the stable logical root, preview-captured generation and permanent line IDs. No root identity, generation, CAS, idempotency, correction, reversal or restoration semantics change.
- If the current active root cannot be represented by the existing single date/direction dialog baseline, the UI fails closed instead of displaying invented/stale common values.
- Alpha.9.3 remains historical evidence: its canonical gate passed 800/800 with 0 failed/skipped and 0 build warnings/errors; renewed smoke then exposed this acceptance blocker.

## v0.5.0-alpha.9.3

- Fixes `Correct Entire Batch` when the selected current movement belongs to a lineage-native physical correction-output batch. The output batch resolves through authoritative `LogicalMovementPhysicalOutput` evidence to the same stable logical root; `RootMovementBatchId` remains the original batch.
- Adds a typed provider-neutral physical-batch anchor to the logical preview. Zero, multiple, malformed or cross-root associations fail closed; WinForms performs no SQLite lookup and does not reconstruct identity from movement values.
- Keeps whole-root execution on the fresh current generation and current effective replacement movements, preserving root CAS, idempotency, Reversed-line blocking and the existing Correct Selected controls.
- Labels persisted Restoration evidence distinctly from ordinary Reversal evidence in Movement History and continues to classify correction neutralisers from persisted transformation roles rather than display text.
- Opens Resolve Reversed Batch Lines at `1160x660` client size while retaining the existing `1050x550` minimum, resizable/non-maximized behavior and vertical-only grid scrolling.
- Records the alpha.9.2 disposable Windows smoke as partial acceptance evidence: startup/setup, Restore/RemainReversed sequencing, native detail, subsequent whole-root correction, corrected current projection and Correct Selected controls passed; output-batch whole-root routing and the two presentation items failed.
- Uses disposable automated fixtures only for FIX4. The retained database, protected Batch #30 and preserved smoke database were not accessed or mutated. Canonical BAT and renewed Windows smoke remain mandatory.
- Passes120/120 affected controls,179/179 FIX2 startup/migration controls and168/168 broader Task20 controls with zero failed/skipped. The Release solution build passes with0 warnings/errors, and the alpha.9.3 mechanical audit and diff check pass. These overlapping automated runs do not replace the operator-owned canonical BAT or corrected Windows acceptance.

Historical alpha.9.2 operator-comprehension correction retained in this candidate:

- Makes Resolve Reversed Batch Lines operator-readable: Customer, Container, Direction, Quantity, Date, plain-language reversal context and Explicit Decision are now the primary columns.
- Loads customer code/name and container name through the existing client-neutral Services preview contract in the same read transaction as the validated logical-lineage snapshot; WinForms does not query SQLite or infer identity.
- Keeps logical root, permanent line, original movement, last-effective movement, reversal movement and preview generation available as compact wrapped technical evidence and a tooltip.
- Preserves no default decision, Cancel/Esc no-write behavior, grouped Restore, all-Remain no-write, root CAS, idempotency, direct whole-root blocking and fresh re-preview semantics.
- Records the alpha.9.1 disposable Windows smoke evidence truthfully: startup, admin setup, synthetic batch/reversal, interception, no default choice, Cancel/Esc and tested-scale visibility passed before the operator-comprehension defect stopped P4 acceptance.
- Uses synthetic automated fixtures only. The retained database has not been migrated or rehearsed and Batch #30 was not accessed.

Historical alpha.9.1 startup correction retained in this candidate:

- Fixes startup of historically upgraded schema16 databases whose V13 `ReversesMovementId` column and unique partial index legitimately have no persisted self-FK.
- Accepts only that historical form or the exact current fresh-schema16 RESTRICT self-FK; malformed target/delete/duplicate forms and other missing capabilities still fail before backup or schema mutation.
- Makes the governed 16-to17 rebuild add the exact self-FK for historical inputs, then applies unchanged native schema17 structural and health validation.
- The retained database remains unrehearsed; the earlier alpha.9 and alpha.9.1 canonical results are historical evidence for their exact candidates only.

- Adds the Restore / Remain Reversed WinForms workflow for a whole-root correction attempt containing current Reversed logical lines.
- Requires one explicit decision for every affected persisted logical line; Cancel/Esc makes no service call and no decision is silently defaulted.
- Sends every Restore choice together through one separately sequenced existing logical Restore mutation using the preview-captured root generation. Remain Reversed lines are unchanged; all-RemainReversed creates no generation, operation, movement or audit.
- Re-previews authoritative state after disposition and opens the established whole-batch correction dialog only when the fresh root is all-Active and still matches the persisted batch.
- Keeps direct `Correct + WholeRoot` with any Reversed line blocked, including commands embedding Restore/RemainReversed decisions.
- Preserves authorization, root CAS, idempotent replay/conflict handling, atomic rollback, schema17 lineage authority and explicit schema16 compatibility.
- Includes native Audit/History detail from BT-20-P3. Broader activated-system gates, retained-database rehearsal, Batch #30, Windows/operator acceptance, packaging and deployment remain pending.
- Focused P4 display/disposition coverage passes8/8. The combined P4/direct-block/mutation-checkpoint and FIX2 startup/schema/migration/backup/recovery filter passes270/270 with zero failures/skips, and the Release solution build passes with zero warnings/errors. The mechanical audit and final diff check are recorded separately; the operator-owned canonical BAT/full suite remain pending.
- TEST REQUIRED: Full Windows smoke at 1920x1080/150% and larger displays, including multiple reversed lines, every disposition combination, Cancel/Esc, stale refresh, continuation to correction and controlled all-RemainReversed outcome.

## v0.5.0-alpha.8.7

Windows-acceptance corrective/readability build following the manually accepted alpha.8.6 review workflow.

- Renames Audit Trail Success to Action succeeded, adds an explanatory tooltip, and displays human-facing Action labels without mutating stored action values.
- Makes exact single-event review acknowledgements navigable to the referenced movement change, including reviewer/time, with invalid references failing closed and acknowledgements remaining non-reviewable.
- Enlarges Movement Change Detail from the current monitor working area, widens structured columns, preserves full line-role wording, and wraps only long reference/notes prose.
- Moves exact before/after comparison into reusable service code and reports only fields that changed, including quantity/customer/container/reference/notes plus batch date/direction.
- Rebalances Movement History compact widths so Movement ID/Entered by fit normally and selectively wraps Status/Notes with auto-height.
- Changes Correct Entire Batch so only the movement list scrolls; heading/context/fields/reason and the fixed action band remain visible. Successful completion is titled `Batch Corrected`.
- Correction/reversal transaction semantics are unchanged.
- TEST REQUIRED: full Windows 11 1920x1080/150% and larger-display smoke acceptance; automated tests do not prove DPI rendering.

## v0.5.0-alpha.8.6

Administrator review-workflow corrective build.

- Audit Trail now shows explicit Needs review / Reviewed / blank state, reviewer/time, and All / Needs review / Reviewed filters.
- Login notification and the persistent Administrator-only main-shell reminder open the pending set and focus the oldest pending event; the reminder tracks the live count and disappears at zero.
- Review acknowledgement is selection-aware, confirmed with event context, updates immediately, advances to the next pending item, and records exact audit-event evidence.
- Contextual detail and double-click routing open an exact Movement Change Detail for corrections/reversals or authoritative persisted batch detail for ordinary batch events. Missing or ambiguous lineage fails closed.
- Movement Change Detail explains actor/time/reason, before-vs-after date/direction, original, neutraliser and replacement IDs/batches using persisted correction lineage.
- Esc closes detail back to Audit Trail and closes Audit Trail back to BinTracker.
- Correction transaction, authorization, immediate-effectiveness, immutable-history and reporting semantics are unchanged.
- TEST REQUIRED: full Windows 11 1920x1080/150% and larger-production-display smoke acceptance; automated tests do not establish visual/DPI acceptance.

## v0.5.0-alpha.8.5

Corrective usability build for Movement History and whole-batch correction acceptance.

- Adds the real persisted Movement ID after Date in Movement History; it remains attached to the typed movement row, sorts numerically within the existing Shift+click multi-column sorting, and is the same ID used by correction/reversal/audit references.
- Includes Movement ID in Movement History PDF and CSV exports so exported evidence can be correlated with correction and audit records.
- Replaces Correct Entire Batch's single overflowing top-down panel with a scrollable content region and a separate fixed Cancel/Confirm Every Line action band. Correction semantics, authorization, atomicity and audit behavior are unchanged.
- Establishes Windows 11 at 1920x1080 with 150% scaling as the required frequently-used laptop acceptance configuration while retaining the substantially larger primary production display as the normal environment.
- TEST REQUIRED: Full Windows smoke test; automated validation cannot prove the 150%-DPI rendering.

## v0.5.0-alpha.8.4

Corrective build for the alpha.8.3 acceptance candidate.

- Fixes the Correct Entire Batch construction crash for valid persisted Batch Entry movements.
- Shows the exact persisted batch lines in the correction preview and preserves the existing atomic correction service semantics.
- Keeps the Single Entry button labelled `Save Movement` throughout save confirmation at production DPI.
- Adds automated regression coverage for deterministic persisted-value resolution, batch authority/scope, roles and atomic failure paths.
- Documents planned BT-AUD-013 persistent Administrator review infobar behavior and its WinForms/WinUI 3 architecture boundary; the infobar remains unimplemented and requires later Windows acceptance.

## v0.5.0-alpha.8.3

- Fixes the alpha.8.2 release blocker where a correction-of-correction caused fresh Movement History loads to throw a duplicate movement-ID dictionary exception.
- Represents every correction-lineage relationship on a history row, including the intermediate movement's simultaneous earlier-replacement and later-corrected roles, without a chain-depth limit.
- Keeps only the latest replacement effective and eligible; all immutable correction rows remain visible in Movement History and Audit evidence.
- Uses compact `Correction` Source text and a distinct blue correction Status pill while preserving ordinary reversal amber/orange styling.
- Ensures the full `Last 7 Days` and `Last 30 Days` button captions have DPI-safe widths.
- PDF required no orchestration workaround; successful report results remain directly consumable by the existing PDF path.
- Windows/manual acceptance remains open.

## v0.5.0-alpha.8.2

- Keeps correction bookkeeping in immutable Movement History/Audit evidence while operational Daily, Weekly, Monthly, customer recent, statement and Market Floor datasets show only the corrected replacement.
- Movement History now identifies persisted correction originals, neutralisers and replacements separately from ordinary reversals.
- Correct Saved Movement uses a DPI-aware two-column layout with single-line corrected-field labels and a fully readable direction selector.
- Adds regression coverage for quantity, wrong-date, direction, customer/container attribution, totals, ordinary reversal preservation and correction-lineage terminology.
- Records duplicate configurable Container Type display order as a dedicated follow-up without hard-coding priorities or changing reorder behaviour.
- Windows/manual acceptance remains open.

## v0.5.0-alpha.8.1

- Fixes the release-blocking alpha.8 Correct Selected crash. The dialog now resolves the exact persisted customer/container IDs against the complete active/inactive service lists and populates ComboBox items directly instead of enumerating an uninitialised data-bound Items collection during construction.
- Missing or duplicate persistent-ID matches now produce an explicit data-integrity error; no other customer or container is silently substituted.
- Restores the full Movement History captions `Correct Selected` and `Correct Entire Batch` with DPI-safe widths.
- Adds regression coverage for exact non-contiguous persisted identifiers, inactive historical values and missing/duplicate match rejection.
- Windows/manual acceptance remains open.

## v0.5.0-alpha.8

- Implements append-only saved-movement correction from Movement History for date, customer, container type, direction, quantity, reference and notes.
- Adds whole-persisted-Batch Entry date/direction correction with explicit every-line confirmation and transactional all-or-nothing behavior.
- Preserves historical reporting by dating neutralisers in the original period and replacements in the corrected period.
- Extends database-enforced reversal concurrency and idempotency with correction-operation/line lineage and schema migration v16.
- Adds persistent Administrator acknowledgement for Operator movement changes, consolidated login notification and audited review.
- Adds authoritative MovementBatch Audit Trail drill-down and automated correction/reporting/authorization/review coverage.
- This is alpha.8 because externally delivered alpha.7 failed the permanent BT-ARCH source gate and is not reissued.

## v0.5.0-alpha.6.5

- Widens Import Run History to improve readability at the tested Windows DPI.
- Top run grid now gives `Customers` and `Movements` enough width to display their full headings.
- Lower movement grid widens `Direction` so its heading is no longer clipped.
- Preserves the accepted reconciliation/correction behavior and all alpha.6 provenance logic.
- Adds a permanent source-audit readability gate for these widths.

## v0.5.0-alpha.6.4

- Corrects the alpha.6.3 compile failure in `ImportExecutionService`.
- The nullable-safe `proposedRows` projection stores the original reconciliation row under `Row`; the replacement-comparison movement-count calculation now consistently reads `x.Row.OpeningAdjustment`, `x.Row.ExcelOut` and `x.Row.ExcelIn`.
- Strengthens BT-IMP-022 to gate those downstream projection accesses.
- No import/reconciliation business semantics changed from alpha.6.3.

## v0.5.0-alpha.6.3

- Corrects the BT-IMP-022 source audit after alpha.6.2 structurally fixed nullable-flow warnings.
- The alpha.6.2 implementation moved opening-reconciliation values through a validated non-null projection before snapshot creation; the prior audit still required the pre-fix `item.CurrentBinTrackerBalance` source shape.
- BT-IMP-022 now verifies the validation guard, each projected non-null reconciliation value, and snapshot consumption through `item.Row.CurrentBinTrackerBalance` plus the projected Excel/adjustment values.
- No runtime import, migration, reconciliation, history or report behavior changed from alpha.6.2.

## v0.5.0-alpha.6.2

- Corrects seven `CS8629` nullable-flow warnings in `ImportExecutionService` reported by the alpha.6.1 Windows build.
- Replaces LINQ-only `HasValue` assumptions with validated projections that structurally prove required reconciliation values before later lambdas consume them; no warning suppression or null-forgiving operator is used for these paths.
- Permanently enables `TreatWarningsAsErrors` in `Directory.Build.props`, so BinTracker can no longer print a successful build while compiler warnings remain.
- Adds a source-audit gate protecting the zero-warning build policy.
- Runtime import/reconciliation semantics from alpha.6 are preserved.

## v0.5.0-alpha.6.1

- Corrects the alpha.6 Windows integration-test gate after schema migration v15.
- Three older `SqliteMigrationTests` still hard-coded schema version `14`; they now assert `DatabaseSetup.LatestSchemaVersion`, preserving the intent of those migration tests while allowing later migrations.
- Adds a permanent source-audit regression check so the stale hard-coded latest-schema assertion cannot recur.
- No application/runtime import, database migration, Import History or reconciliation behavior changed from alpha.6.

## v0.5.0-alpha.6

- Adds immutable opening-reconciliation provenance for future successful Excel ImportRuns. Every non-zero opening adjustment now captures customer/container, previous BinTracker position, Excel B/Fwd/target and the generated adjustment in `OpeningReconciliationChangesJson`.
- Keeps same-cutover Replace/Correct lineage and `CorrectionChangesJson` separate: `Replaces` continues to mean correction of the same cutover, not ordinary chronological succession.
- Import History now shows `Opening reconciliation changes` for normal new cutovers, `Correction changes` for Replace/Correct runs, and honest `not captured by the build that created this run` wording for older runs whose detailed reconciliation was never persisted.
- Adds SQLite schema migration v15 plus integration coverage for migration, normal-cutover persistence/history parsing, and legacy not-captured state.
- Widens the Import History `Replaces` column and collapses the reconciliation grid when there are no captured rows.
- Adds permanent BT-IMP-022. BT-AUD-006 is explicitly resolved to lower-priority post-v1 Audit Trail search/filter/export work.
- Reconciles stale current checklist/testing wording that still described detailed Reports as breakout windows.
- No historical ImportRun data is fabricated or backfilled: pre-v15 runs retain truthful historical limitations.

## v0.5.0-alpha.5.6.4.2

- Documentation-only release-gate correction after alpha.5.6.4.1 passed Windows build and focused Reports smoke checks.
- Replaces the stale TEST-CHECKLIST packaging requirement pinned to `0.5.0-alpha.5.5.3` with a version-relative requirement tied to `Directory.Build.props`.
- Reconciles obsolete `breakout reports`/alpha.1.1 icon-trial wording in the current checklist with the accepted integrated Reports architecture and ongoing Windows icon smoke policy.
- Strengthens `Audit-BinTracker.ps1` so the packaging checklist must remain version-relative and these stale checklist forms cannot recur.
- Historical release/version references in changelog, release notes, documentation audit, versioning history and explicitly historical known-issue records remain intentionally preserved.
- No application/runtime source code changed from alpha.5.6.4.1; its successful Windows runtime smoke evidence remains applicable.

## v0.5.0-alpha.5.6.4.1

- Corrects the BT-RPT-021 permanent source audit after alpha.5.6.4.
- The Weekly Movements implementation was structurally correct; the prior audit regex incorrectly required `UpdateViewOptions()` to appear immediately after `finally {` and therefore rejected the valid UI-state restoration sequence.
- BT-RPT-021 now explicitly requires both refresh paths: tab selection changes call `UpdateViewOptions()`, and `LoadReportAsync` calls it in `finally` after restoring `Enabled` and `UseWaitCursor`.
- Source grouping, row-aware Notes enablement, Customer Statement polish and Reports-hub navigation behavior remain unchanged from alpha.5.6.4.

## v0.5.0-alpha.5.6.4

- Applies the accepted integrated-Reports smoke-test corrections without changing report business logic.
- Weekly Movements keeps the Source label/dropdown as one non-breaking filter group.
- Weekly `Include notes in exports` now recalculates after every report load and tab change: enabled only for Daily Detail with detail rows; disabled for empty Daily Detail and always disabled/cleared for Weekly Overview.
- Customer Statement widens the customer search field so the full `Type customer code/name, then press Enter` cue is readable at the accepted maximised layout.
- Clicking the already-highlighted Reports item in the left navigation while an integrated detailed report is open now returns to the Reports overview/hub.
- Reconciles stale BT-RPT-002 breakout-window wording and adds permanent BT-RPT-020..021 source gates.
- Windows build/test/audit and focused smoke acceptance remain required.

## v0.5.0-alpha.5.6.3

- Removes the remaining top and bottom dead bands from legacy reports embedded in the main Reports workspace.
- Root cause: standalone report forms retained their own 18px outer padding on top of MainForm's workspace padding, and Close-only footer rows remained allocated after the Close button was hidden.
- Embedded legacy report root padding/margin is now removed; Close-only footers collapse completely.
- Duplicate standalone report titles are hidden and their title row is explicitly collapsed to zero height, while the accepted explanatory sentence remains visible in a compact header.
- Applies to Outstanding Containers, Daily Movements, Weekly Movements, Customer Statement and Monthly Summary without changing report services, filters, sorting, exports or business logic.
- Adds permanent BT-RPT-019 and strengthens the Option-B source audit to protect the compact embedded-report contract.

## v0.5.0-alpha.5.6.2

- Removes duplicate standalone report title/header blocks from embedded Option-B report pages, eliminating the wasted white band visible in Outstanding Containers.
- Preserves each report's explanatory sentence by rendering it as the MainForm shell subtitle directly beneath the single page title.
- Embedded header detection now accepts legacy headings that extend the page name, including `Outstanding Containers — As of Date`, rather than requiring an exact title match.
- Applies consistently to Outstanding Containers, Daily Movements, Weekly Movements, Customer Statement and Monthly Summary; Movement History keeps its already-native integrated layout.
- Permanent BT-RPT-001/018 source gate now requires compact legacy-header suppression and rejects regression to breakout windows.

## v0.5.0-alpha.5.6.1

- Corrects the BT-HIST-002..006 permanent source audit after alpha.5.6 moved Movement History onto the shared Option-B `OpenEmbeddedReport(...)` host.
- The Movement History gate now verifies the shared embedded-host invariants (`TopLevel = false`, borderless Fill docking, host insertion/show and Reports breadcrumb) instead of requiring the removed pre-alpha.5.6 `activeMovementHistoryPage.Show()` / direct `SetPage(...)` implementation.
- All Movement History-specific responsive-column, badge, tooltip, customer-aware filename and Status export checks remain enforced.
- No report runtime/business behavior is changed from alpha.5.6.

## v0.5.0-alpha.5.6

- Implements the accepted v1 Option-B Reports architecture across all detailed reports.
- Outstanding Containers, Daily Movements, Weekly Movements, Movement History, Customer Statement and Monthly Summary now open inside the main BinTracker workspace.
- Every integrated report uses the shared clickable `Reports › <Report Name>` shell breadcrumb; breakout report windows are removed from the Reports launch path.
- Existing report services, filters, sorting, PDF/CSV generation, auditing and business logic are preserved. Legacy internal report headings are hidden when embedded to avoid duplicate titles, and standalone Close buttons are hidden because the breadcrumb is the return navigation.
- BT-RPT-001 and BT-RPT-018 are reconciled to the integrated architecture; the permanent audit now rejects regression to breakout report windows.
- Windows visual/interaction smoke acceptance remains required for each migrated report.

## v0.5.0-alpha.5.5.3

- Replaces Movement History's standalone `← Reports` content-row button with a shell-level `Reports › Movement History` breadcrumb in the main page header; Reports is clickable and returns to the Reports landing hub.
- Movement History content now starts directly with Filters / Options / Actions / Summary / Grid, preserving the compact alpha.5.5.2 layout.
- Records the v1 Option-B report-hosting decision: Reports remains the hub and detailed reports migrate into the main workspace using the same breadcrumb convention.
- Tables the persistent fully integrated Reports workspace (Option C) for discussion if/when BinTracker moves away from WinForms, including the planned WinUI 3 evaluation.
- Adds permanent BT-RPT-018 and BT-UI-014 requirements and updates the BT-HIST source gate to protect the shell breadcrumb instead of the removed content-level Back button.

## v0.5.0-alpha.5.5.2

- Removes the Movement History controls-card container entirely after alpha.5.5.1 still showed a large blank vertical band at runtime.
- Filters, Options and Actions are now direct AutoSize rows in the root page layout, followed immediately by Summary and the expanding Grid row.
- The BT-HIST source gate now requires this six-row direct layout and rejects reintroduction of the `controlsCard` structure.
- Preserves all accepted Movement History filters, buttons, grid sizing, badges/tooltips, reversal behavior, Status/Notes export semantics and customer-aware filenames.

## v0.5.0-alpha.5.5.1

- Corrects the BT-HIST-002..006 source audit after alpha.5.5 replaced the old calculated controls-row height with direct AutoSize content-height layout.
- The audit now protects the new structural AutoSize/GrowAndShrink layout rather than requiring the removed `controlsRowStyle` / `ResizeControlsCard` implementation that caused the alpha.5.4 blank band.
- No Movement History business/export behavior is changed from alpha.5.5.

## v0.5.0-alpha.5.5

- Removes the large empty vertical band introduced by alpha.5.4 beneath the Movement History action row.
- The integrated controls card now uses direct content-height AutoSize layout inside an AutoSize parent row; no separately calculated controls height is reserved.
- Preserves fully visible action buttons, `← Reports`, current grid widths/badges/tooltips, reversal semantics, customer-aware filenames, and Status/optional Notes in Movement History exports.
- Alpha.5.4 manual smoke confirmed the action buttons were visible and the notes-enabled PDF correctly contained both Status and Notes; only the excessive blank band remained a UI acceptance blocker.

## v0.5.0-alpha.5.4

- Fixes the remaining Movement History action-button clipping found during alpha.5.3 Windows smoke testing.
- Replaces the nested auto-sized Panel/docked-table measurement path with a direct auto-sized TableLayoutPanel card so Filter, Options and Actions rows contribute structurally to the card height.
- The Actions row now derives its required height from its 40-pixel buttons plus padding and may wrap as a whole row at genuinely narrow widths; the summary/grid cannot overlap it.
- Preserves the integrated page, `← Reports`, column allocation, badges/tooltips, reversal semantics, customer-aware export names and Status in Movement History PDF/CSV.
- Alpha.5.3 passed the Windows source audit, built with zero warnings/errors and passed 242/242 automated tests; manual UI acceptance remained blocked only by the clipped action row.

## v0.5.0-alpha.5.3

- Corrects the remaining alpha.5.2 Movement History manual-layout defects: protected action row, grouped filter wrapping, usable Date/Code/Direction widths and cleaner `← Reports` integrated-page navigation.
- Uses concise reversal Status text in the grid while retaining the complete derived reversal reason in the tooltip.
- Adds semantic Status to Movement History PDF and CSV so saved/exported history preserves reversal linkage. Other operational summary reports are unchanged because Status is specific to Movement History correction-ledger semantics.
- Requires fresh Windows build and Movement History smoke acceptance.

## v0.5.0-alpha.5.3

- Keeps Movement History integrated in the main workspace and adds an explicit `← Back to Reports` navigation action.
- Corrects the alpha.5.1 manual layout failure by structurally reserving the action row so report buttons are not clipped.
- Rebalances the grid from Windows smoke evidence: Date/Code/Source receive readable structured widths, Direction/Qty are compact, and Status/Notes receive greater responsive priority while narrow layouts still scroll at minimum widths.
- Preserves direction/reversal badges, tooltips, reversal policy and customer-code PDF/CSV filenames.
- Alpha.5.1 passed Windows source audit, zero-warning/zero-error build and 242/242 automated tests before this UI correction; alpha.5.2 requires fresh Windows build and UI/DPI acceptance.

## v0.5.0-alpha.5.1

- Fixes the two `CS8602` compiler warnings reported by the Windows alpha.5 release-gate build in Movement History custom badge painting.
- Explicitly verifies that WinForms supplied a non-null cell style and graphics surface before badge rendering; when either is unavailable, the grid retains its normal painting path.
- No Movement History functionality or presentation decision was removed or redesigned.

## v0.5.0-alpha.5

- Movement History now uses the full main-application workspace rather than a floating report window, preserving its filters, date shortcuts, sorting, PDF/CSV actions, Include Notes, reversal linkage/actions, permissions, sensitive-source restrictions and audit behaviour.
- Its grid now keeps predictable fields compact and dynamically distributes remaining width across Customer, Status and Notes. Readable minimums are retained when the app is narrow, at which point horizontal scrolling is allowed.
- IN and OUT use restrained green/red cell badges; reversed originals and reversal rows use amber/orange Status badges. Ledger Notes and derived status text remain unchanged, single-line rows are retained, and full Status/Notes text remains available through tooltips.
- When an applied customer filter resolves the displayed report to exactly one customer, both PDF and CSV suggested filenames include that customer's Windows-sanitized stable code. Generic filenames remain for unfiltered or multi-customer results.
- v0.5.0-alpha.4 was manually accepted at 8/8 smoke tests before this follow-up work. Alpha.5 still requires fresh Windows maximized-width and DPI smoke acceptance.

## v0.5.0-alpha.4

- Compared the actual alternate alpha.3 source against tested Work alpha.3 and selectively merged only stronger concurrency/portability foundations.
- Added payload-aware idempotency for Single Entry, Batch Entry, reversal and import: identical retries return the existing result; a different payload under the same operation ID is rejected.
- Added normalized Container Type `NameKey`, unique current-cutover ownership, optimistic revisions, concurrency-safe account mutations and split desktop/business host composition.
- Replaced server-readable path semantics with content transport plus provenance-only `SourceClientPath`; report services return PDF bytes.
- Added migration V14 and hardened BT-ARCH-008..015 audit/test coverage. SQLite remains current; PostgreSQL/API execution is not claimed.

## v0.5.0-alpha.3

### Portability and multi-user concurrency hard gate

- Establishes BT-ARCH-008..015 as permanent release gates for authenticated remote clients, central PostgreSQL, request identity, business time, client provenance, concurrent integrity, idempotency, provider isolation and transport-safe file workflows.
- Business movement/correction services now depend on user, clock and client abstractions. The current SQLite desktop deployment supplies local adapters without changing accepted functionality.
- The reversal unique constraint remains authoritative and a losing concurrent reversal is converted to the stable “already reversed” business result.
- Movement History now shows immutable derived reversal status (`Reversed — see REV-…` / `Reversal of #… — reason`) and disables Reverse for already-reversed originals and reversal rows.
- Removes provider-specific filtered-index and check-constraint SQL fragments from the shared EF model; SQLite schema migrations remain isolated in the Data provider layer.
- Automated build/test/audit/package verification is required for this candidate; PostgreSQL execution is not claimed until a central host/provider fixture exists.

## v0.5.0-alpha.1.1

- Fixed the final Batch Entry edit-mode persistence defect found in operator smoke testing: asynchronous row/customer resolution is generation-guarded, so Esc or Clear cannot be followed by a stale continuation that puts the UI back into Update Line mode.
- Clear Batch is now also a complete editor reset when the draft is already empty or the user is mid-edit.
- Recovery-dialog buttons are laid out in one fixed-height row with consistent centred text while preserving Continue Batch / Save Batch / Discard Batch order.
- Current larger icon trial is unchanged pending final branding approval.

## v0.4.0-alpha.24.2.20

- Fixed Batch Entry edit-state regressions found in operator smoke testing: Esc while editing now clears the editor, Enter in Edit mode updates rather than duplicates, Update/Remove clear the editor and return to Add to Batch mode, and removing the final row cannot leave a ghost Update state.
- Esc-to-Dashboard now synchronises the left-navigation highlight, so Batch Entry can be clicked immediately to return to the retained draft.
- Moved Batch Entry status feedback beneath the pending line/container summary.
- Unfinished-batch recovery is explicitly documented for accidental normal close as well as restart/crash/power loss; recovery actions are ordered Continue Batch / Save Batch / Discard Batch.
- Reverted the application icon to the previous larger visual trial after the newest Win32 trial appeared smaller on the taskbar.
- Operator smoke acceptance remains required for the editor-state fixes.

## v0.4.0-alpha.24.2.19

- Fixed the Batch Entry post-add reset regression: rebinding the pending grid no longer auto-selects the first draft row and reloads its Customer/Quantity into the editor. Customer, Quantity, Reference, Notes and customer preview now remain cleared after Add to Batch while Date / Batch Type / Container Type carry forward.
- Crash/power-loss recovery now requires an explicit operator decision instead of silently restoring into the UI: Continue Batch, Save Batch, or Discard Batch. The prompt shows movement date, direction, pending line count, total quantity and the draft's last-saved time. Discard requires confirmation; failed recovered-batch save leaves the draft intact and opens Batch Entry.
- Added recovery-state tracking so only a draft loaded from disk at process startup triggers the recovery prompt; normal same-process navigation/logout drafts are not mislabeled as crash recovery.
- Installed the newly supplied latest hybrid application icon as the next visual trial; branding approval remains pending.
- Batch Entry recovery/reset behaviour remains pending operator smoke acceptance on Windows.

## v0.4.0-alpha.24.2.17

- Implemented the remaining Batch Entry cleanup in code, pending operator smoke acceptance: explicit Esc edit/clear/exit semantics, post-add field reset/focus, and crash/power-loss draft recovery.
- Add to Batch now clears Customer, Quantity, Reference, Notes and customer preview, returns focus to Customer, and deliberately carries Movement Date / Batch Type / Container Type forward.
- Batch drafts are atomically persisted to `%LOCALAPPDATA%\BinTracker\batch-entry-draft.json` whenever pending lines change and restored in a new application process; Save Batch and Clear Batch remove the recovery file.
- Added unit coverage for persisted draft restoration and recovery-file removal.
- Installed the newly supplied `latest BinTracker-hybrid.zip` icon as the next visual trial; branding approval remains pending user comparison.

## v0.4.0-alpha.24.2.16

- Fixed the remaining report sort-layout shift: sort-indicator space is now reserved when each report grid is configured, so sorting no longer widens the active column or pushes neighbouring columns sideways.
- Preserved the accepted filled-triangle + priority indicators (`▲1`, `▼1`, `▲2`, etc.) and the existing typed comparator behaviour.
- Strengthened BT-RPT-017 acceptance/audit wording to require stable column widths as well as stable header height.
- The newly supplied application icon remains a visual trial; no icon asset change was made in this revision.

## v0.4.0-alpha.24.2.15

- Fixed the remaining report sort-header layout issue: active triangle/priority indicators now stay on one line (`Direction ▲1`, `Type ▲2`, etc.) rather than wrapping and visually changing the grid header height. The accepted comparator/sort semantics are unchanged.
- Installed the newly supplied hybrid application icon as another visual trial. It is not yet a permanent branding decision and can be reverted after user comparison.
- Strengthened BT-RPT-017/audit coverage for single-line, DPI-visible sort indicators.

## v0.4.0-alpha.24.2.14
- Replaced the application/executable/window icon asset with the user-supplied `BinTracker-hybrid.ico`; the existing common `BinTrackerForm` branding path continues to propagate the executable icon to login, report breakout, and other application windows.

- Replaced thin report sort arrows with filled triangle indicators (`▲1`, `▼1`, `▲2`, etc.) so direction is easier to see at normal Windows scaling. Sort priority numbering and sorting behaviour are unchanged.

## v0.5.0-alpha.2

### Operational reversal authorization

- Administrator and Operator can reverse ordinary Single Entry (`Manual`) and Batch Entry (`Batch`) movements, including movements entered by another operator.
- Viewer remains unable to reverse movements.
- Generic reversal rejects Opening Adjustments because they establish brought-forward position and require an Administrator-controlled adjustment workflow.
- Generic reversal rejects Excel Import and ImportRun-linked movements and directs the user to Administrator Replace / Correct so import provenance/reconciliation remains intact.
- Existing append-only linkage, mandatory reason, audit event, double-reversal protection and reversal-of-reversal protection are preserved.
- TEST REQUIRED: Targeted — full automated build/test gate; Operator ordinary Manual/Batch reversal; Viewer visibility/denial; Opening Adjustment and Excel Import generic-reversal denial.



## v0.5.0-alpha.1.3

### Reversal dialog full-layout correction + release-gate repair

- Carries forward the alpha.1.2 reversal-dialog full-layout correction: guaranteed Reason editor and action-row space at supported runtime/DPI.
- Corrects the Release Notes candidate heading to the exact standalone format required by `Audit-BinTracker.ps1`.
- No reversal ledger, permission or audit semantics changed.
- TEST REQUIRED: Targeted — full build/test gate, then verify Reason editor and Cancel/Create Reversal buttons are simultaneously visible and usable.


## v0.5.0-alpha.1.2

- Fixes the second reversal-dialog acceptance blocker: after the Reason field became visible, the action row could still be pushed below the client area at runtime/DPI.
- Uses an explicit vertical contract: 620x540 client area, 130px Reason row, 54px action row, non-autosizing button panel, and a minimum multiline Reason editor height.
- Preserves the existing reversal business logic and authorization/audit behavior.
- Corrects accidental historical-version wording introduced by the previous blanket documentation version replacement.
- TEST REQUIRED: Targeted — build/test gate, then verify Reason editor and Cancel/Create Reversal buttons are simultaneously visible and usable.


## v0.5.0-alpha.1.1 — Reversal acceptance blocker fix

- Fixes the required Reason editor collapsing to effectively zero height in the Reverse Saved Movement dialog.
- Gives the reason region explicit DPI-safe vertical space and a minimum multiline editor height.
- Records the dedicated correction/reversal operational-surface decision as deferred until the reversal engine passes acceptance; Movement History remains the current contextual entry point.
- No reversal ledger/business-rule semantics changed from alpha.1.



## v0.5.0-alpha.1 — Movement Correction/Reversal milestone

- Starts the documented clean milestone/versioning scheme.
- Adds the first append-only saved-movement reversal workflow from Movement History.
- Original ledger rows are preserved; reversal rows are equal/opposite and linked to the original.
- Reversal requires an Administrator, a reason, and records `MOVEMENT_REVERSED` audit data in the same transaction.
- Adds SQLite schema migration V13 for movement reversal linkage/reason provenance.
- Fixes V13 to use a dedicated strict allow-listed `BinMovements` schema helper rather than the Customers-only migration helper.
- Adds integration coverage for reversal authorization/linkage/audit and V13 schema/index migration.
- TEST REQUIRED: Full automated build/test gate, then targeted real-app reversal acceptance.


## v0.4.0-alpha.24.2.12

- Fixed report sort-state visibility without changing the accepted comparator logic. Active sort columns now show explicit `↑1` / `↓1`, `↑2` / `↓2`, etc. indicators in the header caption, so direction and multi-sort priority remain visible even where WinForms suppresses its native glyph.
- Added header-width protection for explicit sort indicators and widened Direction in Daily Movements and Weekly Movements so the indicator is not clipped at supported DPI.
- Added permanent requirement BT-RPT-017 to gate visible sort direction/priority across applicable report grids.

## v0.4.0-alpha.24.2.11

- Corrected Outstanding Containers Position sorting to use the underlying signed `Balance` value from each report row rather than the formatted `OUT`/`CREDIT` caption. Credits therefore sort as negative positions and outstanding balances as positive positions.
- Added a shared typed-sort-value hook so report grids can sort formatted display columns by their actual business value instead of reverse-engineering screen text.
- The generic numeric fallback now also treats formatted `CREDIT` values as negative, protecting other report grids that display signed container positions as text.
- Outstanding Containers Last movement sorting now also uses the underlying typed report date.
- Strengthened BT-RPT-016 to require signed credit/outstanding semantics for position sorting.

## v0.4.0-alpha.24.2.7

- Outstanding Containers now has a Balance filter: Outstanding only (default), Credits only, or All non-zero. Credits-only results flow through the screen, PDF and CSV exports.

## v0.4.0-alpha.24.2.6

### Reports landing-page vertical-fit correction

- Removed the informational PDF/CSV/date notice bar from the bottom of the Reports landing page.
- Reallocated the reclaimed vertical space to the report-card regions, with a larger share reserved for Explore Reports so descriptions and action buttons remain fully visible at the display scaling that exposed alpha.24.2.5 clipping.
- The existing report export/date rules remain enforced by the report workflows; only the redundant landing-page notice was removed.

### Acceptance requirement

Run `Build-BinTracker.bat`, then verify the Reports landing page at the same Windows scaling: there is no bottom information bar, both lines of every Explore description are visible, all Open captions are complete, and the page remains free of horizontal scrolling.

## v0.4.0-alpha.24.2.5

### Reports landing-page layout/button correction

- Removed the Reports landing-page scroll host entirely at normal application size and changed the page to a viewport-filling TableLayout layout. Fixed header/footer rows remain fixed while Quick Reports and Explore Reports share the available height, eliminating the scrollbar instead of trying to compensate for it after WinForms AutoScroll calculations.
- Reworked Generate PDF, Generate & Open and Explore Open button rendering so icon + caption are painted as one centred single-line unit. This avoids WinForms ImageBeforeText wrapping/clipping at DPI-scaled sizes and preserves descenders such as the `p` in Open.
- Increased Explore action-button height and footer allowance so the complete caption remains visible.

### Acceptance requirement

Run `Build-BinTracker.bat`, then verify the Reports page at the same display scale that exposed alpha.24.2.4: no page scrollbar, both Generate & Open captions remain on one line, every Explore Open caption is fully visible, and Generate PDF retains the small document icon.


### Reports landing-page viewport and action-icon correction

- Reworked Reports scrolling so a dedicated vertical scroll host owns scrolling while the report content is explicitly fitted to the current viewport width after DPI/layout changes. This prevents the small horizontal scrollbar caused when the vertical scrollbar reduces the WinForms client width.
- Removed fixed minimum card widths that could force the Reports grid wider than the available viewport.
- Restored a proper small document icon beside **Generate PDF** using vector-drawn GDI artwork rather than a font/symbol glyph.
- Replaced the font-dependent diagonal-arrow text on **Generate & Open** and Explore **Open** buttons with a consistent vector-drawn external-link icon.
- Added permanent requirement/audit coverage for the viewport and action-icon behaviour.

### Acceptance requirement

Run `Build-BinTracker.bat`, then verify the Reports landing page at the normal display scale plus 125% and 150% where available: no horizontal scrollbar, Generate PDF shows the document icon, and every Open/Generate & Open button shows a clean external-link icon with no stray symbol text.

## v0.4.0-alpha.24.2.3

### Report container-filter master-data correction

- Fixed Outstanding Containers and Daily Movements container selectors so they are populated from configured Container Types rather than from today's non-zero Outstanding balances.
- Active and inactive configured container types remain selectable for historical reporting. A type with a zero balance today no longer disappears from report filtering.
- Weekly Movements, Movement History and Monthly Summary already used configured Container Types and retain that behaviour.
- Added a permanent common-report requirement and source audit markers to prevent this regression.

### Reports landing-page interaction correction

- Replaced the clipped `Open →` footer text with actual blue `Open` buttons on all Explore Report cards.
- Removed the font-dependent pseudo-PDF glyph that rendered as a broken square on some Windows systems.
- Removed the duplicate host scrolling layer on the Reports page so the Reports view owns scrolling and the stray horizontal scrollbar is not introduced by the host panel.

### Acceptance requirement

Run `Build-BinTracker.bat`, then smoke-test the Reports landing page and confirm every configured Container Type appears in the report container selectors, including inactive types labelled `(inactive)`.

## v0.4.0-alpha.24.2.2

### Audit/documentation reconciliation

- Reconciled `BT-CT-005` with the implemented Containers navigation/permission compromise.
- Removed stale current-state documentation saying Containers remained in Settings or was still pending a navigation decision.
- Strengthened `Audit-BinTracker.ps1` so those regressions fail the release gate.
- Retained the corrected requirements-register ID validation using parsed `$reqRows`.

### Reports landing page redesign

Implemented the approved Reports landing-page mock-up without changing the report workflows themselves.

- **Quick Reports** now presents Market Floor Sheet and Daily Print Pack side-by-side as prominent operational cards.
- **Explore Reports** is a compact 3×2 grid: Outstanding Containers, Daily Movements, Weekly Movements, Movement History, Monthly Summary and Customer Statement.
- The exact approved report-icon artwork from the mock-up is embedded as application assets.
- Cards use the approved rounded white-card treatment, blue action language, compact descriptions and Open → footer actions.
- Reports header now carries the approved subtitle: “Generate operational sheets and explore detailed reports.”
- Existing report date guards and report generation actions are preserved.

### Test requirement

Windows UI acceptance at 100%, 125% and 150% scaling, including normal 1080p display and laptop display.


## Containers navigation compromise

- Promoted **Containers** to a first-class left-navigation destination directly below Customers.
- All signed-in roles can view configured Container Types.
- Administrator permissions remain required to add, rename, reorder, deactivate or reactivate Container Types.
- Removed the duplicate Container Types administration button from Settings.
- Preserved unsaved-change protection when navigating away from Containers.


## Reports DPI/layout correction
- Corrected the Reports landing page so Explore Report descriptions and Open rows are not clipped.
- Corrected Quick Report card sizing so controls remain fully visible.
- Increased the main page header height so the Reports subtitle is fully visible.
- Replaced fragile AutoSize/fixed-Height combinations with explicit TableLayout row sizing for the approved Reports mock-up.


## alpha.24.2.1 audit-gate correction

Corrected the source/package audit gate. `BT-CT-005` was present in the Requirements & Acceptance Register, but the previous audit script checked an undefined `$requirementsText` variable and therefore falsely reported the requirement as missing. The gate now checks the already-parsed `$reqRows` requirement IDs directly.

This build includes the alpha.24.2 Reports DPI/layout correction and the alpha.24.1 Containers navigation/permissions change.
