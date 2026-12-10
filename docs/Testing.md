# BinTracker Automated Testing

## BT-20 Communications mockup implementation

Focused Release WinForms results are 30/30 with zero failed or skipped across Communications and the adjacent Customers/Settings characterization. Tests exercise one customer row with both channel states and a Last Reminder dash, unavailable current snapshot actions, typed Prepared sorting and unavailable History columns, exact revision selection and on-demand draft reads, preserved draft line endings, actionable issue filtering and selection by exact customer ID including an inactive customer and an unavailable customer. A changed History selection suppresses a delayed draft response for the former selection.

The BT-20 correction's final focused Release WinForms pass was 6/6 with zero failed or skipped. The tests cover selecting an older same-date run, exact-revision Preview, Refresh and both approval requests, a stale preview after refresh, unavailable current snapshot actions, exact selected-issue draft identity and suppression after selection changes, exact customer identity, and the existing History and preview regressions.

Populated WinForms renders from a disposable SQLite planning fixture were compared with the supplied mockups at 1920×1080 / 150%. Jack's acceptance still covers native app interaction, confirmed cancellation of the selected run, opening the draft and customer editor, filters and the retained-data view. Run the exact-candidate canonical BAT after independent review. `TEST REQUIRED: Full`.

The subsequent alpha.29.8 Windows smoke correction passed 32/32 affected Release WinForms tests with zero failures or skips. The new regression sends native mouse messages to both items of the real two-channel menu against disposable in-memory data. It checks dismissal without a preview, deferred disposal, exact saved message IDs, repeat Email and SMS opens, read-only text, non-text initial focus, zero selection after the modal is shown, and the ability to select text. It also checks the scoped Reminder Runs labels and Show all customers callback. The updated History contract checks the displayed saved revision and separate per-channel results. The 1920×1080 / 150% visual check for this correction remains pending.

## BT-COMM-012 / BT-COMM-013 / BT-20-FIX8 alpha.29.8 Windows smoke correction

Focused Release Integration passes 47/47. Real loopback tests use a fake Google browser handoff and fake provider HTTP to check Cancel and timeout, release of the exact listener prefix, preservation of the existing credential and a successful retry with zero Gmail submissions. The sandbox denied the localhost listener. The focused selection passed outside it. Tests also cover a late cancellation after publication, explicit Gmail API-disabled diagnostics and None/None on genuinely fresh schema19 startup. The saved-choice WinForms coverage remains separate.

Focused Release WinForms passes 28/28 using isolated output. Tests exercise cancellation through the Settings button, missing-field feedback, clean departure after a successful reconnect, accurate name-only change reporting, cross-page drafts, administration headings and the existing Settings departure/restart safeguards.

The 1920×1080/144-DPI fake-service window showed all three sidebar icons, the complete Business Information menu label, both embedded headings, pinned Email Save and working Close at the default help size. The user stopped Computer Use before the final no-child-chevron view, the SMS scroll pass and the Close bottom-edge check at maximum scroll. These visual checks remain pending.

FIX7 Gmail smoke produced one Accepted test and Jack separately confirmed receiving that message. The generic browser HTTP 400 has no confirmed cause. FIX8 live provider acceptance and its exact-candidate canonical BAT remain outside this pass. `TEST REQUIRED: Full`.

## BT-COMM-013 / BT-20-FIX7 alpha.29.7 Settings review correction

The affected Release WinForms selection passed 27/27. Controlled tests verify that pending channel status renders during both General and Schedule saves, failure retains the provider draft without an extra write, and same-channel saves invalidate older reads. Fake developer services verify that declined departure skips staging and that Load and Fresh each restart after staging completes. The existing provider and service code is unchanged from the 40/40 FIX4 evidence. Windows smoke still covers the updated sidebar artwork and the customer-owned Gmail setup from scratch.

## BT-COMM-013 / BT-20-FIX6 alpha.29.6 Settings smoke correction

The affected Release WinForms selection passed 22/22. Both channels were opened with a saved supported provider and a pending status read, then exercised for draft selection, navigation, failed Save, successful Save and reopening with saved None. The footer and connection actions are in bounds in the 920×500 test viewport. The administration fixtures load the existing Business Information fields, user grid and Developer Tools buttons directly in Settings, and deny construction for an Operator. The Permissions draft regression still passes. Provider and service code is unchanged from the 40/40 FIX4 evidence. The original design images were unavailable locally. The renewed Windows smoke verifies the written visual target at 1920×1080/150%.

## BT-COMM-013 / BT-20-FIX5 alpha.29.5 Settings presentation

The affected Release WinForms selection passed 21/21 with zero failures or skips. Both channel cases exercise the user-commit event, a blocked save, restoration and an inline error after failure, and a successful page-specific retry. Loading and programmatic selection trigger no save. The connection and send controls fit inside the tested 920×500 Settings viewport at the test host DPI. The prior 40/40 provider/service result remains applicable. The Windows 1920×1080/150% smoke is still required for actual visual acceptance.

## BT-COMM-012 / BT-20-FIX4 alpha.29.4 Settings test-send

The Release provider/service selection passes 40/40 and the affected WinForms selection passes 19/19, with zero failures or skips. Cancellation and persisted Administrator revocation during pacing each leave no attempt evidence and make zero provider calls, and a fresh authorized test can proceed. Cancellation and unexpected exceptions after gateway entry record Uncertain and exact replay makes no second submission. The exception regressions verify that a fake credential is absent from the result and audit. The Settings contract exercises one combined read per channel page, and integration coverage verifies that displayed backoff and last-result backoff agree. The existing interrupted-claim, active-send acknowledgement, restart and FIX3 Permissions coverage still passes. Windows/operator and canonical BAT acceptance remain open.

## BT-COMM-013 / BT-20-FIX3 alpha.29.3 Permissions

The new WinForms regression reproduced alpha.29.2 replacing an edited checkbox on return to Permissions. Alpha.29.3 preserves both checkbox edits across menu navigation, Refresh operators, the return from Manage users, and a refresh that completes after an edit. Navigation and refresh make zero permission save calls. Returning the checkboxes to their saved values allows a refresh to show updated Operator rows. The affected Release WinForms selection passes 19/19. FIX1 provider and service code is unchanged, so its 35/35 focused results remain applicable. Independent review, Windows/operator smoke and the canonical BAT remain open.

## BT-COMM-013 / BT-20-FIX2 alpha.29.2 Settings redesign — 9 December 2026

The WinForms Settings contract constructs the Administrator workspace at the 1120×640 logical content target corresponding to the 1920×1080/150% floor. It verifies the required top-level and expanded Communications menu order, one right-hand page with no tab control, plain-language default/mode labels, provider choices and unavailable markers, evidence-based Connected/Reconnect required states, separate Last test/Outcome unknown/acknowledgement presentation, sentence-case test actions, Texto Save and verify, independent Operator checkboxes without raw booleans/revisions, both Import entry points and retained unsaved edits across page switches. Adjacent customer/settings/import characterization remains green. This is focused layout/contract evidence, not live DPI/operator acceptance.

The redesign reuses the alpha.29.1 `ICommunicationSettingsService` and `ICommunicationTestService` contracts. No provider, credential, durable submission, acknowledgement, replay, schema or authorization path is reimplemented. The integrated Release candidate passes 18/18 focused Settings/customer/import WinForms tests with zero warnings/errors and reruns the FIX1 fake-provider/disposable-database service coverage at 35/35. A final regression exposed that removing and recreating embedded page controls reset an unsaved General selection; keeping each page alive while showing exactly one page corrected that behavior, and the complete 18-test selection then passed. Mechanical audit and diff evidence are recorded at handoff. `TEST REQUIRED: Full` after independent review, Windows/provider smoke and the operator canonical BAT.

## BT-COMM-012 / BT-20-FIX1 alpha.29.1 Settings test sends — 9 December 2026

The bounded implementation uses fake HTTP provider responses, an in-memory credential vault, deterministic browser authorization seams and disposable schema19 SQLite databases; no real email or SMS was sent. Adapter coverage verifies Texto bearer `/balance` and `/send`, Google `openid email` identity with only the Gmail `gmail.send` permission, verified/matching sender binding with zero credential writes for invalid/mismatched/unverified identity, Gmail refresh-token/base64url `messages.send`, provider acceptance without delivery, error/backoff/uncertainty classification and no automatic retry. It also proves ordinary scoped restart retains credentials while a replacement/test-copy scope requires reconnection and cannot overwrite the live scope. Returned status/audit evidence contains no submitted API key or OAuth client secret.

Service coverage verifies current persisted Administrator authority, publication revalidation, provider rejection, exact confirmation and connection-identity invalidation. A cross-process Data gate plus transactional append-only claim commits Submitting before provider access. Fresh service lifetime coverage shows channel/recipient/time as outcome unknown, blocks a fresh test, and acknowledges without provider calls or evidence loss; independent service instances prove claim contention and that an active submission cannot be acknowledged away. Accepted/Failed/Uncertain, exact replay, restart, pacing and backoff remain distinct. Focused Release integration results pass 35/35. Provider/Services Release builds pass with zero warnings/errors. The running application locked normal WinForms output, so an isolated-output Release build was used and passed with zero warnings/errors; affected UI contracts pass 7/7. That isolated build does not replace the canonical BAT. Real-provider acceptance, independent review and the full canonical BAT remain pending. `TEST REQUIRED: Full`.

## BT-IMP-004 / BT-IMP-023 alpha.28 Review resolution — 4 December 2026

The focused in-memory Review fixtures reproduce KAY as one exact-code Account-source/Cash-COD-BinTracker type mismatch with exactly 177 of 178 balance rows ready and all existing Review action categories already resolved, and reproduce the earlier combined shape as one type mismatch, one Account/Cash source conflict, three dependent unresolved balance rows and one missing B/Fwd. Explicit exact-customer confirmation retains the stored type and makes the final KAY row ready. The combined repairs replan to three ready included rows; deliberate zero requires a reason. A source choice whose excluded row contains a distinct movement remains blocked.

FIX1 independent-review coverage proves: KAY's repaired target cannot be redirected to a second existing customer by an ordinary override; a live saved-type change invalidates the repair; the corrected request writes every movement only to the exact repaired ID; same-type source selection is inapplicable and cannot discard its distinct movement; the established safe cross-type selection still resolves; and completed pre-alpha.28 requests replay against their stored legacy fingerprint with both null and empty decisions while a non-empty changed payload fails closed. FIX2 adds exact one-to-one duplicate consumption: one included populated row permits one matching exclusion, while a second matching excluded row invalidates selection and all three rows remain. It also proves a KAY repair made stale when live type becomes Account blocks Review, clearing it removes the old confirmation, and the current match remains pending until explicitly reconfirmed. Verified B/Fwd zero/reason/source, FIX1 customer binding and legacy replay are unchanged. The final focused unit selection passes 41/41; the broader Excel analysis, Import execution and Import History selection passes 28/28; and the affected WinForms tests project Release build passes with zero warnings/errors. Real-workbook Windows behavior, independent review and the exact final canonical BAT remain pending.

## BT-COMM-006-P4 alpha.27.4 timestamp-row sizing correction — 3 December 2026

Jack's populated alpha.27.3 Windows smoke at 1920×1080/150% confirmed the wider Prepared/Run/Channel columns and lower email-preview line breaks, but the time line was clipped at the bottom of every fixed 48-pixel History and Needs Attention row. The launcher confirmed normal `database.json` configuration was restored. Alpha.27.4 changes only shared review-row sizing and its focused contract; column widths/order, typed values/sorting, preview formatting, Reminder Runs and all service/data semantics remain unchanged.

The shared review grid no longer assigns a fixed `RowTemplate.Height`. After rows are populated, it formats the Prepared value and sets each row to the greater of the WinForms preferred row height and Prepared cell preferred height. Those measurements use the cell's effective inherited font, DPI, padding, wrapping, column width and borders. The same sizing runs when the handle is created, the effective font changes or Prepared is manually resized, and every list reload resizes its new populated rows.

The focused contract removes the stale 48-pixel assertion. It verifies populated History and Needs Attention rows before and after a shared reload, requires the CRLF two-line formatted timestamp, and requires each actual row height to equal the calculated maximum preferred height. This catches a fixed 48-pixel row whenever its rendered content requires more or less space, while retaining compact rows. The focused class passes 7/7. Windows automation could not connect to its native pipe before any app interaction, so renewed live 1920×1080/150% verification remains pending. `TEST REQUIRED: Full` canonical BAT after independent review and smoke.

## Historical BT-COMM-006-P4 alpha.27.3 live-display correction — 3 December 2026

The exact alpha.27.2 22-path candidate at Git-canonical manifest `88f9f8ec906055a43ea126631f46adab0f8b860453e4ef5f62b12d22a47a5ef3` passed the operator canonical BAT with 1,113 tests, then live Windows smoke showed three remaining display defects: Prepared lost its second line, Manual and Channel clipped, and LF-only persisted email-body separators were not rendered by the Windows text control. Alpha.27.3 changes only the shared History/Needs Attention grid and lower-preview display paths; persisted body/fingerprint/approval/revision identity and service/data behavior are unchanged.

Both review grids now use effective Prepared/Run/Channel widths of 155/120/95 pixels and a fixed 48-pixel row for exactly two readable timestamp lines. The full `Prepared (UTC)` header and `yyyy-MM-dd` / `HH:mm:ss` display retain the underlying typed `DateTime`, automatic chronological sorting, column order and user resizing. Reason remains the fill column and its minimum contracts from 190 to 110 pixels first, preserving useful Destination space and avoiding a default horizontal scrollbar at the 1120×640 logical target.

The shared lower-preview formatter converts CRLF, LF or CR separators to `Environment.NewLine` only when assigning display text. Blank lines remain blank; a body with no separator returns verbatim. Focused contracts cover both tabs, exact LF input, intact persisted content, the separator-free case, complete Manual/Scheduled labels and typed ascending/descending timestamp sorting. The focused selection passes 7/7. Windows automation failed before app interaction with OS `Access is denied`, so populated-database 1920×1080/150% and larger-display inspection remains explicitly pending. `TEST REQUIRED: Full` canonical BAT after independent review.

## Historical BT-COMM-006-P4 alpha.27.2 Windows-smoke UI correction — 2 December 2026

The exact alpha.27.1 candidate passed the operator canonical BAT with 1,112 tests before Windows smoke. That smoke confirmed Reminder Runs opens, the cancelled revision-3 current snapshot is explicitly unavailable with actions disabled, revision-2 History preview remains accessible and Needs Attention opens. It then exposed bounded layout/reason-presentation defects; alpha.27.2 changes no service, persistence, approval, audit or delivery behavior.

The upper/lower Reminder Runs grids now encode the operator-adjusted field order and widths at the established 1120×640 logical Communications workspace used for the 1920×1080/150% floor, including a compact stored run revision and flexible Issues/Reason columns. History and Needs Attention share one grid definition with a 105-pixel Prepared UTC column, 42-pixel two-line rows, full `yyyy-MM-dd` plus `HH:mm:ss`, typed `DateTime` cell values and the existing typed sort/tie-break path. Automatic clipped-cell tooltips/manual resizing remain enabled.

One presentation formatter maps all five currently produced reason codes (`NO_POSITIVE_OUTSTANDING`, `AUTOMATIC_OPT_OUT`, `CHANNEL_OPT_OUT`, `PROVIDER_SUPPRESSED`, `DESTINATION_MISSING`) to short wording across current runs, History, Needs Attention and persisted preview. Raw codes remain in reason tooltips/preview diagnostics; eligibility and state still distinguish skipped, blocked and held.

The focused `CommunicationsWinFormsContractTests` selection passes 6/6 after one development-only SMS casing correction. It covers grid order/widths, flexible columns, stacked timestamp formatting with seconds, typed sorting, stable compound identity, plain-language/raw-diagnostic mapping and unavailable-current-revision action disabling. This is static/automated evidence only. Live automation was unavailable, so actual 1920×1080/150% and larger-display layout remains an operator check. `TEST REQUIRED: Full` canonical BAT after independent review.

The running-icon investigation used the exact Debug executable with a copied disposable schema19 database and restored the original `database.json` SHA-256 after each launch. The approved ICO has nine 32-bit frames at 16/20/24/32/40/48/64/128/256 pixels; Explorer/executable extraction and the login window expose branded icons. The first borderless splash does not publish `WM_GETICON`, but renewed direct launch and the operator's immediate rerun showed the correct running taskbar icon, so that observation did not demonstrate a current defect. Icon/startup source and approved artwork remain unchanged.

## BT-COMM-006-P4 alpha.27.1 retained cancellation-snapshot read handling — 1 December 2026

Read-only inspection of the operator-created schema19 backup found exactly one Cancelled run at current revision 3 with persisted revisions 1 and 2, no revision-3 snapshot, one applied cancellation receipt for 2 → 3 and one matching successful cancellation audit event. The revision-2 rows, counts/source fingerprint, receipt, run/audit actor/state/timestamps, released cycle, approval history and absence of attempts are mutually consistent, but independent review found that consistency is not proof of the original balance contents. Historical alpha.23 cancellation advanced the run without copying the target snapshot; current cancellation uses the snapshot-copy contract before publishing the new revision.

The fingerprint trace shows why: `BuildPlanAsync` passes scalar message fields and then `balances.Select(...)` to the `params object?[]` overload. The enumerable is converted as one object value rather than enumerated, so `ContentFingerprint` does not bind any balance ID, signed quantity or name. `SourceFingerprint` binds only the stored message fingerprints/eligibility/reason. Email prose contains positive rows only; SMS and duplicate channel rows are not independent evidence; credits are absent from the Email body. A digest recomputed solely from suspect rows would not prove their original contents. That finding prohibits reconstruction in this candidate; no write-recovery path remains.

The replacement is read-only and narrowly identifies that exact historical shape. `GetRunsAsync` and `GetRunAsync` return the stored Cancelled revision 3 with `CurrentSnapshotAvailable=false`, empty unavailable current detail and no current counts; the WinForms Reminder Runs surface labels the current snapshot unavailable and disables current preview, refresh, approval and cancellation actions. History and Needs Attention continue through their exact revision-bound reads, and historical preview content/approval evidence remains separately identified. The implementation never copies revision 2, creates revision 3 or exposes a repair command. Independent review found that the first validator compared every saved revision's message count with all message IDs ever assigned to the run, incorrectly rejecting a valid earlier revision when a later refresh added customers/messages. Each saved revision now validates only against its own aggregate counts and source fingerprint; the run-wide ID set remains limited to detecting partial target rows and attempts.

The strengthened disposable regression prepares revision 1, adds a customer/two run message IDs, refreshes revision 2, cancels at revision 3 and removes only revision 3. It reproduced the review finding 1/1 before the production correction, then passed 1/1 afterward while proving revision 1 and 2 have different valid message counts, both exact historical previews remain readable, revision 3 stays explicitly unavailable and SQLite `data_version` does not change. The complete Communications planning class passes 21/21; active/unexplained and conflicting cancellation-receipt cases remain covered. Final Release selection, audit and diff evidence follow the final candidate reconciliation. The original retained backup and active database remain untouched. TEST REQUIRED: Full canonical BAT after independent review.

## BT-COMM-006-P4 alpha.27 scheduled planning/review proof — 1 December 2026

The existing durable planning entry point is `ICommunicationService.PrepareAsync`. Scheduled/automatic callers currently supply `BusinessDate`, `ScopeKey` and `CycleKey`; `CommunicationService.BuildPlanAsync` uses `OperationalMovementProjectionScope.PositionAsOf(run.BusinessDate)`, persists the revision and leaves the run in review until an authorised approval. The saved `ScheduleDay`, `ScheduleLocalTime` and `TimeZoneId` are not used to derive an occurrence. This matches the explicit specification boundary that precise execution-time schedule, DST/missed-start and background-authentication rules remain unsettled; this pass does not invent them.

The new disposable-fixture regression asserts the schema19 defaults are Scheduled with approval, Friday, 13:00 and `Australia/Melbourne`. It records `7 OUT` on Friday and retains the fixture's `5 OUT` on Saturday, then prepares the existing scheduled path with Friday as its explicit business-date cutoff. The exact persisted Email balance is 7, proving the inclusive Friday date and exclusion of Saturday activity. The run/revision is `ReviewRequired`, has no valid approval before the explicit scheduled approval command, becomes `Approved` afterward, persists exactly one revision/decision and creates zero `CommunicationAttempt`/legacy `ReminderDelivery` rows.

The new focused test passes 1/1. The complete `CommunicationsPlanningTests` selection passes 17/17 with zero failed/skipped in Release. This is planning-path proof only: it does not prove a saved configured time triggers the run, DST/missed-start handling, unattended authorization, provider submission, delivery lifecycle or Windows acceptance. Production code/schema/contracts and permanent statuses are unchanged. TEST REQUIRED: Full canonical BAT after independent review.

## BT-RPT-010-FIX1 alpha.26.1 test-composition correction — 30 November 2026

The alpha.26 operator BAT is retained as failed historical evidence. Its exact 25-path candidate manifest `27b5b8b62cf8eb2e7471146a10f0f132af6ce87e6f695ed68e3fbc8c7226b1e9` was unchanged before and after the run, but the BAT exited 1: Unit passed 322/322, Integration passed 661/726 with 65 failures and zero skipped, and WinForms passed 58/58. Sixty-four Integration failures were fixture-construction failures caused by the shared schema17 harness eagerly resolving Daily Print Pack, which in turn resolved the now-mandatory Outstanding projection dependency even for unrelated legacy-composition tests. The separate Security Batch A failure reached its throwing Outstanding-only projection through Daily after the required password change.

The fixture-only correction makes Daily Print Pack lazy beside Outstanding in the shared harness; every test that actually exercises Outstanding or Print Pack continues to request the supported projection-backed composition. Security Batch A now binds its throwing projection only to Outstanding, so it can still prove anonymous Outstanding authorization without globally redirecting Daily. The password-change test explicitly proves Daily is denied before the required change, re-establishes the credential-change session after that deliberate fail-closed sign-out, changes the password, and proves Daily succeeds afterward through its intended legacy fixture path. Production source, report rows/cutoffs/balances/last-movement dates, schema16 migration/recovery protections, authorization semantics and the removed raw fallback are unchanged.

The required Release command was `dotnet test tests/BinTracker.IntegrationTests/BinTracker.IntegrationTests.csproj -c Release --filter "FullyQualifiedName~OutstandingReportSqliteTests|FullyQualifiedName~DailyPrintPackServiceTests|FullyQualifiedName~Task20StartupCoordinatorTests|FullyQualifiedName~OperationalMovementProjectionSchema17Tests|FullyQualifiedName~Task20SingleCharacterizationTests|FullyQualifiedName~Task20MembershipCharacterizationTests|FullyQualifiedName~Task20StartupActivationTests|FullyQualifiedName~Task20MutationActivationTests|FullyQualifiedName~SecurityBatchACharacterizationTests|FullyQualifiedName~Task20StartupCharacterizationTests|FullyQualifiedName~SecurityBatchDDatabaseIntegrityTests" --logger "console;verbosity=normal"`. The first run exposed the two scoped Security Batch A fixture consequences and completed 224/226; both were diagnosed before retry. The corrected run discovered and executed 226 tests, passed 226/226 in 1.9216 minutes with zero failed/skipped, and included all 65 cases named by the failed BAT plus both requested report classes. No retained/customer database was used. `TEST REQUIRED: Full` canonical BAT after independent review; it was not run in this correction.

## BT-RPT-010 alpha.26 Outstanding projection-only calculation — 29 November 2026

Before production removal, the new focused projection-backed regression passed 1/1 and independently asserted exact rows at three cutoffs. A native movement originally dated 4 September 2026 was corrected to 2 September with quantity 9; as of 1 September the only row was the unaffected customer/Small Bin control at `-3` with `LastMovementDate=2026-09-01`. As of both 2 and 4 September the ordered rows were the corrected customer/Blue Bin at `9` with `LastMovementDate=2026-09-02`, followed by the unchanged control at `-3` dated 1 September. This follows BT-CORR-028: authoritative `MovementDate`, not operation/recording time, controls retrospective position and last activity.

After retiring the raw branch, a focused Release selection passed 41/41 with zero failed/skipped. It covers the five ordinary Outstanding cases (cutoff/future exclusion, per-type separation, credits, inactive filters, zero suppression, metadata/order/totals and overflow), all four projection-backed Outstanding cases, Print Pack snapshot/participation behavior, the retained schema16 legacy correction/reversal case at the effective-ledger boundary, supported schema16 startup migration followed by the exact `6 OUT` projected report row, normal projection/no-raw-fallback consumers, successful staged Load revalidation, and report authorization/undefined-enum guards. Fixtures use disposable databases; no retained/customer database was modified. The complete solution Release build then succeeded with zero warnings and zero errors.

This is focused automated evidence, not the full suite, canonical BAT, package, Windows UI/DPI or release acceptance. `TEST REQUIRED: Full` after independent review of the exact candidate.

## BT-COMM-006-P4 alpha.25 inactive-SMS/status-reapproval proof — 28 November 2026

The existing provider-neutral planning path already selected `draft-sms-inactive-v1` and distinct factual inactive wording from saved `Customer.IsActive`, persisted template/body/content fingerprint with the message revision, and determined current approval validity from the persisted content fingerprint. No production behavior, schema or public contract changed.

One focused integration regression proves an eligible saved inactive customer's scheduled SMS preview equals the persisted inactive template/body/fingerprint. An unchanged refresh retains the existing Email and SMS approvals. After a saved status change selects the active SMS template and different content, unchanged Email remains approved, SMS requires a fresh decision, and the original inactive revision plus both original approval decisions remain immutable and readable. A fresh SMS approval succeeds for the new revision. Eligibility, channel choices, provider suppression and Services authorization continue through the existing planning/command paths; no `CommunicationAttempt` or legacy `ReminderDelivery` row is created.

The affected IntegrationTests Release build passes with zero warnings/errors. The new exact test passes 1/1 and the complete `CommunicationsPlanningTests` selection passes 16/16, zero failed/skipped. An initial development invocation stalled without test output after spawning attributable build nodes; those nodes were terminated without touching BinTracker, and the established single-node/shared-compilation-disabled Release build followed by no-build tests produced the passing evidence. Full suites, canonical BAT and manual Windows/DPI acceptance were not run. P4 remains unfinished and unaccepted.

Four representative alpha.23.2 versus alpha.24 PDF exports supplied by the operator matched pixel-for-pixel at 144 DPI. The supplied alpha.24 BAT log reports exit 0, successful audit/security checks, zero build warnings/errors and 1,104 passed with zero failed/skipped. The log contains no candidate manifest, so it does not independently verify exact candidate identity and does not close BT-RPT-010.

## BT-RPT-010 alpha.24 PDF cell-style consolidation — 27 November 2026

Daily Movements, both Weekly Movements views, Monthly Summary and Movement History retain their existing table definitions, content, numeric formatting and caller-specific null handling while routing the previously identical header/body cell formatting through one internal helper pair. No report query, balance calculation, audit event or public contract changed.

The affected Services Release build passes with zero warnings/errors. Existing focused checks pass 1/1 `DailyMovementsPdfOptionsTests` and 1/1 Movement History PDF-generating `Ordinary_reversal_keeps_established_operational_and_history_semantics`, zero failed/skipped. The first combined invocation stalled before producing build/test output and was terminated; single-node reruns with shared compilation disabled passed. Subsequent operator evidence records four representative alpha.23.2/alpha.24 PDF pairs matching pixel-for-pixel at 144 DPI. The supplied alpha.24 BAT log reports exit 0, audit/security success, zero build warnings/errors and 1,104 passed with zero failed/skipped, but no candidate manifest; it cannot independently establish exact-candidate identity. BT-RPT-010 remains open.

## BT-COMM-006-FIX4 alpha.23.2 customer-navigation correction — 26 November 2026

The alpha.23.1 defect was verified in source: dirty A navigation captured B, but Save/Discard reloaded and reselected A inside the resolution callback; the resumed outer handler then assigned B internally and rejected its own load because the grid still selected A. Alpha.23.2 makes authoritative reload explicit only for same-customer one-off resolution. Navigation resolves A without changing the grid destination, reads the captured destination, and commits its editor identity only if that destination remains selected.

A revision-enforcing two-customer fixture drives the actual grid/editor behavior. It proves Save A then display/save B, Discard A then display/save B, Cancel and failed Save remaining consistently on A, exact grid/editor IDs, revisions, fields and stored values, plus deterministic in-flight stale-selection rejection without sleeps. The FIX3 same-customer one-off Save/Discard tests remain in the same focused selection.

Focused Release evidence passes 11/11 `CustomerSettingsBaselineCharacterizationTests`, zero failed/skipped. The affected WinForms project and dependencies build with zero warnings/errors. Communications integration tests were intentionally not rerun because cancellation persistence and Services behavior are unchanged. Full suites, canonical BAT and manual Windows/DPI acceptance were not run; P4 remains unfinished/unaccepted.

## BT-COMM-006-FIX3 alpha.23.1 cancellation/editor corrections — 26 November 2026

Cancellation retains a monotonic concurrency revision and copies the exact current persisted run/message/balance plan snapshot into that revision. It does not regenerate content from current customer data. Focused persistence assertions prove the cancelled run, complete run list and original revision preview remain readable; exact replay, stale-revision rejection, Viewer authorization rejection and zero attempt/legacy-delivery writes remain enforced.

The Customer dirty guard reloads authoritative persisted state after Save or Discard before one-off planning. A revision-enforcing fake proves Save refreshes normalized fields and the actual incremented revision before a second edit/save, while Discard restores saved fields, performs no save and leaves no dirty prompt after review closes.

Focused Release results pass 15/15 `CommunicationsPlanningTests` and 7/7 `CustomerSettingsBaselineCharacterizationTests`, zero failed/skipped. Both test commands built their affected projects successfully with zero warnings/errors. Full suites, canonical BAT and manual Windows/DPI acceptance were not run; P4 remains unfinished/unaccepted.

## BT-COMM-006-P4 alpha.23 saved-data one-off UI slice — 25 November 2026

Alpha.23 replaces the impossible pre-preview confirmation flag with an ordered provider-neutral plan/review flow: the existing Customer dirty guard first resolves Save/Discard/Cancel, Services prepares one saved-customer `OneOff` plan, the UI reads exact persisted `(RunId, RunRevision, MessageId)` previews, and explicit confirmation calls the existing authorised approval command for the exact reviewed revision/channel. Cancel or failed Save stops before planning; review cancellation invokes exact-revision run cancellation and creates no approval. Approval-time source drift publishes a fresh revision and reports that nothing was approved. The review dialog displays the exact persisted body/metadata and persisted positive Container Type rows; credits remain part of the authoritative structured snapshot/eligibility calculation but are neither cross-netted nor displayed as outstanding positive items. No PDF or link is added.

Focused Release evidence passes all 15 `CommunicationsPlanningTests` and 9 affected `CommunicationsWinFormsContractTests`/`CustomerSettingsBaselineCharacterizationTests`, zero failed/skipped. Both affected test-project builds pass with zero warnings/errors. Coverage includes Save/Discard/Cancel and failed Save, exact preview/confirmation identity, automatic-opt-out exception with channel opt-out retained, Administrator and permitted/disabled Operator plus Viewer authorization, stale-review publication, cancellation with no approval, and zero `CommunicationAttempt`/legacy `ReminderDelivery` writes. The initial parallel build attempt caused a shared compiler-output lock; a later diagnostic attempt left attributable MSBuild nodes, which were shut down without terminating BinTracker, and the final single-node build passed cleanly.

This is static/focused evidence only. Manual Windows 11 1920x1080/150% and larger-display usability, custom icons, remaining schedule/status/reapproval behavior, retained migration/recovery acceptance, independent review and the exact-candidate canonical BAT remain pending. P4 is unfinished and unaccepted.

## BT-COMM-006-P4 alpha.22 operational history/attention slice — 24 November 2026

Alpha.22 adds Services read models for all immutable persisted message revisions and the actionable blocked/held subset. Preview lookup requires the exact run ID, run revision and message ID, validates the persisted revision aggregate and returns stored customer/channel/destination/template/content/balance evidence. A legitimately persisted Held row is included in `MessageCount` but, because schema19 has no separate held counter, is the validated residual after the exact Eligible/Blocked/Skipped counters; unknown states and every persisted counter mismatch still fail closed. History default order is prepared UTC descending, business date descending, revision descending, then customer code (ordinal-ignore-case and ordinal), customer ID and channel before stable IDs. Skipped no-balance/automatic-opt-out/channel-opt-out records remain History exclusions and are not Needs Attention failures.

Focused automated acceptance covers historical content remaining unchanged after customer/settings/balance mutation, exact preview identity, run/revision ownership mismatch rejection, actually persisted Held evidence, corrupt aggregate rejection, blocked/held attention inclusion and reason codes, skipped exclusion, and complete approval evidence reconstructed with the creation-time run/revision/channel/message/content/list fingerprint contract. Valid historical approval is preserved; cross-channel, incomplete-binding and inconsistent-list-fingerprint evidence is rejected. The governed fixture persists Administrator, Operator and Viewer accounts; History, Needs Attention and preview succeed for Administrator/Operator and reject the persisted Viewer by role. WinForms contracts cover typed timestamp/status/revision/channel columns, keyboard full-row selection, semantic sorting, stable identity selection, exact preview selection and otherwise-identical compound identities ordered by revision in both sort directions. Focused Release results are 14/14 planning integration and 4/4 WinForms tests, zero failed/skipped; both affected Release builds pass with zero warnings/errors.

This is static/focused evidence only. Automated layout checks do not establish Windows 11 1920x1080/150% or larger-display usability. One-off UI completion, remaining schedule/DST/status-reapproval/dispatch-time behavior, provider credentials/adapters/workers/pacing/delivery lifecycle, retained migration/recovery acceptance, independent review and the exact-candidate canonical BAT remain pending. No P4 acceptance/status promotion is made.

## Historical 24 November 2026 documentation reconciliation against local P4

The uploaded operative P4 checkpoint records the integration-repair candidate manifest `7223305543478daf747e07e0da24c0969243e536dac2299b051c854def728cf0` passing SDK 10.0.404, zero warnings/errors and 322 unit + 715 integration + 47 WinForms = 1084/1084 tests, zero failed/skipped. The continuation was edited after that BAT. This pass reads that record; it neither reruns the gate nor has local source to certify its clauses. The tested repair is not full P4, whole-list planning/review, Windows/DPI, retained-data or live-provider acceptance.

The later planning stabilization and alpha.22 section above supersede this section's then-next sequencing statement. Existing P4 schema19 migration/recovery, authority revision, active-cycle/idempotency and legacy delivery protections remain. The dated P2 planning-prerequisite section below is historical pre-P4 context, not a direction to redesign settled actor/schema rules.

BT-IMP-023 implements the separate import Review conflict/row-discovery correction at static/focused-automated level. Real-workbook Windows acceptance still covers JOP/KAY conflict evidence, dependent rows, missing B/Fwd/total context, Back/Next, cancel/no-write and execution revalidation. BT-IMP-014 execution diagnostics remains distinct.

This documentation merge has no new product/Windows/BAT result. Supplementary checks and unavailable PowerShell audit are recorded in DocumentationAudit; final governed closure remains subject to exact-candidate review/gates. Existing P4 evidence is preserved at its original boundary and not reused for these edits.

## BT-COMM-006-P2 controlled requirements amendment and planned first-slice acceptance — 18 November 2026

This documentation-only P2 pass independently approves and applies the protected Communications clause/permanent-ID amendments and resolves the planning eligibility/permission decisions. It changes no production code, tests, schema, dependencies, version or provider configuration and performs no database/provider operation. Existing source evidence is limited to customer Email/Mobile/reminder preferences, the Customers editor and dirty-edit protections, the single `ReminderDelivery` persistence shape, accepted corrected-position projection, `IBusinessClock`, authorization/audit and architectural seams. There is no current Communications service, provider adapter, worker, schedule/approval authority, secure credential implementation or provider verification. No implementation or acceptance status is promoted.

The first coherent implementation slice is the durable planning/review foundation with no provider submission. P2 closes the protected-clause, account/Cash-COD, active/inactive, role and one-off decision gates. Before production editing it still requires settled persisted actor identity/ownership/recovery semantics, approved schema/migration/recovery design and characterization of the accepted Customers/Import/administration behavior it must preserve. It represents and tests provider-neutral authorization and disabled/suppressed-channel outcomes without live provider calls.

Required automated evidence for that slice includes:

- new-customer defaults with existing-customer non-rewrite and optimistic-concurrency behavior;
- account and Cash/COD customers plus active and inactive customers across positive/zero corrected outstanding quantities separated by Container Type, no cross-type offset, Friday inclusion/no-ageing and configured business-local/DST boundary cases;
- provider-consistent whole-list refresh plus immediate pre-action revalidation, exact message count and deterministic changed/blocked/held/skip outcomes;
- recipient/destination/channel/sender/non-zero-balance approval fingerprinting, inactive SMS template selection, template-changing status updates, newly eligible additions, zero/ineligible removal and unchanged-message approval retention;
- durable run/message/attempt identity, FKs/uniqueness/CAS, atomic creation/approval/cancel and rollback at each persistence boundary;
- scheduled/one-off automatic-opt-out, channel-opt-out and provider-suppression combinations; Administrator prepare/view/approve/one-off authority; Operator run/history view plus independent default-on manual/scheduled capabilities; Viewer no-send/no-approval enforcement without invented reads; actor/ownership/recovery invariants; one-off saved-data/unsaved-edit resolution, preview/confirmation and direct-service authorization bypass attempts;
- exact itemised-body rendering by Container Type and read-only preview equality;
- retained-schema migration/validation plus unchanged Customers, Import Excel, administration/access and Dashboard-seam characterization;
- WinForms contract coverage followed by Windows 11 1920x1080/150% and substantially larger-display manual acceptance.

Later dispatch/execution slices additionally require live provider sign-in, unattended execution authentication, operational credential storage/rotation/backup/recovery, real Gmail API, Graph, secure SMTP and Texto capability/suppression verification, None suppression, pacing/backoff, Accepted/Delivered/Failed/Uncertain transitions, lost response/restart/timeout/reconciliation, definite-failure retry, overlap prevention, same-day resume/later-day review, cancellation, audit and real-provider/operator acceptance. Those live gates do not block the no-submission planning/review slice unless they alter its persisted provider-neutral authorization or suppression contract. UI/preview eligibility must never substitute for Services/Data enforcement.

P2 validation is documentation governance only: `Test-SpecificationIdentity.ps1`, `Test-RoadmapOrder.ps1`, the repository mechanical audit and `git diff --check` are applicable; automated product tests and provider calls are not. Because the pass changes controlled requirement/architecture/roadmap semantics, it is candidate-defining and the exact final candidate still requires independent review followed by Jack/operator's canonical BAT before any Git closure. The pre-existing BT-REL-001-P3 exact-candidate BAT gap remains separate and is not repaired by this pass.

## Historical BT-SH-004-FIX8 two-phase closure and exact-index correction — 10 November 2026

FIX8 is committed and pushed at `980b30ad`. The following describes its one-time closure, not an instruction to rerun the script. The accepted application BAT and any separate FIX8 BAT evidence are distinct; the latter is not asserted by this entry.

- `Complete-BinTrackerGovernanceCorrection.ps1 -Phase Verify` requires the independently approved Git-canonical candidate manifest, synchronized FIX8 entry baseline and empty index. It runs focused governance tests, the mechanical audit, `git diff --check` and the canonical BAT, then revalidates the unchanged candidate and writes a strict-UTF-8 evidence JSON plus complete hashed output log outside the repository. It performs no stage, commit or push.
- `-Phase Commit` requires explicit independent BAT review, the same candidate manifest and the exact evidence SHA-256. It verifies the evidence fields and log hash, reruns focused tests/audit/diff only, stages the exact approved paths, compares every actual stage-zero index blob/mode/path with the approved Git-filtered manifest, rechecks the index tree immediately before an atomic branch-ref update to an exact-tree commit, then pushes and verifies ref equality. It never reruns BAT.
- Historical bookkeeping validation remains exact: `94c43d7138ba0e52566575ffb303518fd5530c86` must be the direct parent of `1b0c2006a9207f0964ed481ef95cda016f4e92d5`, with only the two evidence files, unchanged historical continuation suffix, one audit entry and the exact disclaimer. Ordinary development validation now accepts a descendant topic branch and recorded reviewed reintegration; unapproved merges, forged approvals and non-descendant ancestry fail. The FIX8 closure guard independently retains synchronized `master` at the known entry baseline.
- Focused tests use only disposable Git repositories and stubbed external gates. Coverage includes phase-one no-write behavior; focused-test, audit, diff-check and BAT failure; missing independent BAT review; stale candidate/evidence; approved and modified staged blobs; topic branch; reviewed and unapproved reintegration; forged bookkeeping ancestry/merge approval; and all retained UTF-8, historical-boundary, scope, disclaimer and real alpha.21 failed-audit protections. Stubbed green BAT output is fixture evidence only and is not reported as BinTracker acceptance.
- No full canonical BAT is run during FIX8 implementation. TEST REQUIRED: Full canonical BAT only after independent source review; independent ChatGPT must then review the exact evidence and unchanged candidate before Git writes.

## BT-SH-004-FIX7 audit-governance correction — 9 November 2026

- Accepted application commit `94c43d7138ba0e52566575ffb303518fd5530c86` retains its independent review and exact-candidate canonical BAT evidence: SDK 10.0.403, mechanical audit/locked restore/online advisory scan/Release security-analyzer build/Debug build passed, 1024/1024 tests passed, zero failed/skipped and zero warnings/errors.
- Pushed bookkeeping commit `1b0c2006a9207f0964ed481ef95cda016f4e92d5` changed only the continuation and documentation audit, but its prerequisite audit failed with `Post-acceptance bookkeeping modified historical CONTINUATION content.` The historical suffixes of the accepted parent, bookkeeping commit and worktree are byte-identical with SHA-256 `f09acfb069fd4a99a0d272a1a92768f48f016db0e9d0f77e969a410462963cf2`. Windows PowerShell 5.1 decoded the no-BOM UTF-8 worktree through Windows-1252 `Get-Content` while Git process output was decoded as UTF-8; the first false mismatch was em dash U+2014 versus mojibake U+00E2. CRLF/LF was not the actual failure; all three governed files are LF in the index and worktree. PowerShell 7 is not installed in the operator environment, so its UTF-8-default behavior was not directly executed; the correction deliberately bypasses both hosts' defaults through strict .NET UTF-8 byte decoding.
- `Audit-BinTrackerGovernance.ps1` now reads Git blobs and worktree bytes as strict UTF-8 and normalizes only CRLF to LF before ordinal section comparison. It verifies the direct accepted-application-to-bookkeeping parent, exact two-file scope, unchanged historical suffix, one audit entry, exact disclaimer, synchronized `master`, zero divergence, descendant ancestry and absence of later merges without requiring a commit to predict its own SHA.
- `Test-AuditBinTrackerGovernance.ps1` is invoked by the mechanical audit and uses isolated temporary Git fixtures. It covers unchanged Unicode, permitted CRLF/LF representation, modified/missing historical boundaries, the real alpha.21 failure, legitimate transition, candidate-defining scope rejection, missing disclaimer, a synchronized descendant without self-reference, wrong branch and divergence.
- This audit-script correction is candidate-defining. Focused regression and targeted mechanical audit evidence are development evidence only; independent review and a fresh operator canonical BAT remain mandatory before Git write.

## BT-SH-004-FIX5 Batch H BAT test-compatibility correction — 9 November 2026

- The first alpha.21 canonical BAT passed security audit, locked restore, online advisory scan, Release security-analyzer build and Debug build, then passed 1023/1024 automated tests with zero skipped. It failed correctly on `Task20StartupCoordinatorTests.Quoted_partial_index_predicate_cannot_impersonate_required_token_sequence` because SQLitePCLRaw.lib.e_sqlite3 2.1.14 rejects the fixture's double-quoted `"RootMovementBatchId IS NOT NULL"` as a nonexistent identifier during `CREATE INDEX`.
- FIX5 changes only that adversarial fixture to the valid SQLite string literal `'RootMovementBatchId IS NOT NULL'`. It remains one quoted token rather than the required four-token predicate, so the unchanged production startup validator still returns `StructuralCapabilityMissing`. The existing assertions continue to prove no schema mutation attempt and unchanged persisted state.
- The exact failed test passes 1/1 in Release. The directly affected startup native-structure group passes 16/16 with zero failed/skipped, including filtered-unique and quoted-null-check adversarial coverage. No adjacent fixture defect was demonstrated, so no other test or production source changed.
- At the FIX5 checkpoint alpha.21 remained unaccepted and required independent review plus a complete operator rerun. Those later passed at accepted application commit `94c43d7`; the failed 1023/1024 run remains historical failure evidence only.

## BT-SH-004-FIX4 Batch H governance recovery — 7 November 2026

- No P13/P14 technical check was rerun. The preserved P14 evidence is six intended malformed/incomplete scanner-contract rejections, valid zero-vulnerability acceptance, locked restore, exact seven-project/framework coverage, online zero-finding advisory output, a Release security-analyzer build with zero warnings/errors, mechanical audit and diff check. Independent ChatGPT subsequently found no blocking source defect in the P14 correction. These are technical/source-review facts, not proof that P14 used a compliant task identity or returned handoff.
- P14 was a post-review correction incorrectly identified with `P14`; its actual assistant response omitted the mandatory returned-handoff boundaries. Its reported input/output compliance passes are rejected. The attempted FIX3 governance recovery correctly stopped with no edits when it found the existing historical Batch E FIX3 collision; that stop supplied no P14 validation.
- FIX4 is documentation-only governance recovery. Alpha.21 remains static/focused evidence and is not operator-accepted. Independent review of the exact source/governance candidate and the exact-candidate canonical BAT remain required. Broader CA2100/CA5392 review, publisher signing, final release security/reliability review and BT-REL-013 licensing/release compliance remain separate gates.

## BT-SH-004-P12 Batch G workbook classification correction — 5 November 2026

- The generated data-free `.xlsm`-path regression package contains non-XML printer-settings bytes with the real printer-settings MIME value plus a VML XML part. Before the correction it failed exactly because byte `0x00` was parsed as XML; afterward it completes normal analysis and success audit. No customer workbook or business data is embedded.
- Focused/adjacent Release `ExcelImportAnalysisTests|ImportExecutionSqliteTests` passes 21/21 with zero failed/skipped. VML remains DTD-prohibited and subject to the XML-part budget; printer settings remains subject to the binary entry/aggregate expansion budgets. Existing file, ZIP, XML, worksheet, row, cell, used-range, authorization and transaction cases remain green.
- This is static/focused-automated evidence. Operator retest of `Arjun Bin List (most recent).xlsm`, independent review and the exact-candidate canonical BAT remain required; no actual-workbook acceptance is claimed.

## BT-SH-004-P11 Security Batch G workbook resource budgets — 5 November 2026

- `ExcelImportAnalysisTests|ImportExecutionSqliteTests` passes 17/17 in Release with zero failed/skipped. The set retains ordinary analysis and transactional import/re-import behavior while adding ordinary `.xlsx`/`.xlsm`, exact 64-sheet acceptance, 65-sheet rejection before success audit, 32 MiB pre-archive enforcement through a reduced deterministic test budget, sparse used-range rejection, row/cell limits, compressed expansion and controlled corrupt input.
- The desktop checks the 32 MiB cap before whole-file allocation under a stable read handle. Services repeats that cap, validates the bounded ZIP directory before archive construction, then bounds declared and actual decompression, entries, XML parts/elements, worksheets, rows, cells, columns and rectangular used-range traversal before ClosedXML. Execution fingerprinting also rejects over-limit source bytes before database access.
- This is static/focused-automated evidence. A real production-workbook pass, independent review and Jack/operator's exact-candidate canonical BAT remain required. No customer/production database, package, deployment or manual acceptance is claimed.

## BT-SH-004-P7 implementation / P8 final validation — Security Batch F filesystem safety — 2 November 2026

- P7 pre-production characterization passed 2/2 configuration unit cases and 25/25 developer authorization plus pending-operation startup/recovery integration cases, all zero failed/skipped.
- After P7's final cleanup exception-preservation edit, P8 reran `SecurityBatchFFilesystemSafetyTests` against the final candidate: 13/13 pass in Release with zero failed/skipped. Real Windows/SQLite coverage proves delimiter/option-like, quote and Unicode path handling; exact builder round-trip; direct/hard-link/reparse alias rejection; existing/racing destination retention; one-winner concurrent no-overwrite backup; interrupted, locked and read-only settings retention; whole-file concurrent settings; failed initial marker non-interpretation; one-winner pending-operation publication; and normal staged Load ordering/content.
- P8's materially adjacent final-candidate reruns pass 2/2 `DeveloperDatabaseConfigurationTests` and 25/25 `DeveloperDatabaseToolsAuthorizationTests|Task20RuntimeActivationTests`, all with zero failed/skipped. P7's earlier combined 62/62 Batch F/runtime/developer/lineage filter and broader 138/138 Batch F/schema18/startup/runtime filter passed before the final cleanup edit and remain historical evidence for unchanged areas, not P8 final-candidate runs.
- Data builds destination connections through `SqliteConnectionStringBuilder`, compares Windows physical file identity, pins/rechecks unique temporary snapshots, and publishes with unconditional no-overwrite. Settings/staged files/markers publish flushed temporary siblings under stable cross-process leases; startup retains the marker lease through state transitions and cleanup.
- P8's final Release solution build passes with zero warnings/errors. Mechanical audit and diff-check results are recorded in the final handoff. Independent review subsequently found no blocking source defect, and Jack/operator's exact-candidate canonical BAT passed the v0.5.0-alpha.19 mechanical audit (265 permanent IDs / 27 Markdown files), restore, Debug build and all 1011/1011 automated tests with 0 failed/skipped under SDK 10.0.403, ending `BUILD SUCCESSFUL`. The accepted candidate is committed/pushed as `1b95e5b`. No real/customer database, retained backup, production Backup/Restore, package, deployment or manual filesystem-workflow acceptance is claimed.

## Historical BT-SH-004-FIX3 Security Batch E data-integrity correction — 27 October 2026

- `BatchDraftTests` passes 43/43 in Release with zero failed/skipped. Deterministic same-owner tests release simultaneous operations from a shared rendezvous without timing sleeps and accept exactly one revision; sequential stale tests prove accepted Clear fences an already loaded Save and a newer accepted Save fences an already loaded Clear. Different-owner operations both succeed. Locked-target tests prove failed publication and failed clear preserve the prior recoverable payload, schema-3 recovery is upgraded to one durable command identity before execution, and malformed schema-4 revision/state/operation/tombstone shapes fail closed.
- Real-SQLite `MovementEntryCharacterizationTests` passes 22/22 in Release with zero failed/skipped. A batch commits, owner-file tombstone publication is denied, the process state is reconstructed from disk, and repeated Save with the same recovered `ClientOperationId` returns the original batch. The test proves one original `MovementBatch`, one member and one `MOVEMENT_BATCH_RECORDED` audit, then proves accepted Clear creates a distinct operation identity whose normal fresh submission creates exactly one second batch/member/audit. A separately injected precommit failure leaves zero artifacts; restart retains the draft identity and a genuine retry commits normally. Existing exact/changed-payload idempotency, authorization, owner mismatch, transaction rollback and audit assertions remain green.
- The adjacent Release WinForms suite passes 43/43 with zero failed/skipped. Both production save entry points call the shared durable request capture; neither mints a fresh operation ID. This is automated presentation regression evidence, not Windows interaction acceptance.
- The mechanism is schema-4 active/cleared envelopes: stable owner plus logical-draft `ClientOperationId`, monotonic revision, unique durable temporary publication, one owner lease, expected-revision compare-and-swap and payload-free clear tombstone. Database uniqueness/exact-payload replay remains the execution authority; no schema/provider-specific business change was added.
- Final Release solution build passed with zero warnings/errors. Mechanical audit passed at v0.5.0-alpha.18 with 265 permanent IDs and 27 Markdown files; `git diff --check` passed. No retained/customer database was opened or changed. Independent review and the exact-candidate canonical BAT subsequently passed 998/998 with zero failed/skipped; commit `9bbb01a` is pushed. Broader BT-BATCH-010/011 manual recovery acceptance remains distinct.

## Historical BT-SH-004-P6 Security Batch E persisted-draft security — 26 October 2026

- Entry characterization ran before production editing: `BatchDraftTests|DraftLineEditingTests` passed 11/11 with zero failed/skipped.
- Post-change focused Release unit coverage passes 35/35 across the complete draft/edit classes. It proves owner crash/restart identity, A→B denial/non-disclosure and A recovery, stable ID rather than names, Administrator denial, missing/invalid/foreign/duplicate ownership, anonymous denial, legacy ownerless preservation, malformed/null/deep graphs, byte/line budgets, stale and concurrent temporary writers, no-overwrite quarantine, quarantine failure truth, failed publication/discard preservation, owner-only clear and existing preview/edit behavior.
- The complete Release `MovementEntryCharacterizationTests` class passes 20/20 with zero failed/skipped. New cases prove draft-owner mismatch is denied with zero database/audit artifacts for Operator and Administrator; exact owner succeeds only with operational authorization. The existing authenticated Viewer/anonymous denial case now carries matching owner for Viewer, proving ownership does not grant commit permission. Existing idempotency, validation, atomic rollback, audit and schema behavior remains green.
- The adjacent Release WinForms test project passes 43/43 with zero failed/skipped, protecting the existing presentation behavior around the changed recovery/save/clear call sites. This is automated presentation regression evidence, not Windows interaction acceptance.
- Release `dotnet build BinTracker.sln --no-restore -m:1 /nr:false` passes with zero warnings/errors. This is focused/static evidence, not the canonical BAT or Windows/manual acceptance.
- The recovery reader rejects rather than truncates above 16 MiB, 10,000 lines or depth 8 and validates exact nested structure before snapshot construction. Publication uses GUID create-new temps, durable flush, exclusive cross-instance publication and atomic move; quarantine uses high-resolution UTC/GUID identity with no overwrite and returns a diagnostic when evidence cannot be moved.
- No retained/customer database was opened or changed. Independent review, exact-candidate canonical `Build-BinTracker.bat` and broader BT-BATCH-010/011 manual recovery acceptance remain pending.

## BT-SH-004-P5 Security Batch D database integrity — 23 October 2026

Alpha.17 adds schema18 through the sole Data-owned startup coordinator. Focused real-SQLite coverage passes 28/28 with zero failed/skipped. It proves exact maximum acceptance and max+1 rejection for every mapped Customer/Container Type string (including nullable fields and `NameKey`), supplementary characters counted as .NET UTF-16 code units, normal ID-1 settings updates, rejection of ID changes/additional settings rows, fresh schema18 creation, schema17 upgrade, malformed over-limit/invalid/ambiguous retained-state preflight, exact constraint revalidation, all four transaction interruption checkpoints, verified backup, postcommit truth/retry and preservation of data, lineage, FKs, indexes and audit.

The combined Release Batch-D/startup/runtime adjacent filter passes 133/133 with zero failed/skipped. The Release solution build passes with zero warnings/errors. A separate non-canonical full solution test attempt passed all 288 unit and 43 WinForms tests but encountered 18/628 Integration failures: one stale future-schema expectation corrected from 18 to 19, while the other failures were Windows `File.Replace` access/timing failures under the broad parallel run. The complete affected replacement/startup/runtime boundary subsequently passed in the 133/133 isolated Release regression. The retained-content correction then passed its focused Release filter 31/31. Independent FIX2 review/input/handoff validation passed, and Jack/operator's accepted exact candidate passed the canonical Debug BAT 959/959 with zero failed/skipped and a successful build before commit/push as `462266c`.

## BT-SH-004-FIX1 Batch C arithmetic correction — 21 October 2026

Independent review found that checked `int` arithmetic can reject an aggregate whose temporary mathematical value crosses an `int` boundary even though its final established `int` result is representable. The recovered candidate already accumulated the identified Market Floor and reconciliation totals in `long` before one checked output conversion. FIX1 completed the bounded inspection by moving `ImportSnapshotCandidate.CalculatedTotal` to the same final-boundary rule; it remains an `int?` contract and a genuinely unrepresentable final total throws. No DTO, persistence type, grouping, ordering, filtering, correction or provider contract changed.

Focused regression evidence passes 28/28 unit tests across import analysis/review/reconciliation and 19/19 integration tests across Market Floor, import execution/history and workbook analysis, with zero failed/skipped. Boundary coverage includes a temporary value above `int.MaxValue`, a temporary value below `int.MinValue`, exact ordinary results, genuinely unrepresentable final values and an import failure after transactional writes have begun. That import failure leaves the earlier committed control import intact while adding no failed ImportRun, movement or completion audit. `docs/BusinessRules.md` contains exactly one `## Container Types` heading and retains every substantive rule; the reported duplicate was not present in the recovered candidate.

## Historical BT-SH-004-P4 Batch C validation, identifiers and arithmetic — 20 October 2026

The original defects were characterized before production correction: undefined public/service input enums, missing customer/container maxima, unknown report filters and Market Floor overflow reproduced red. Alpha.16 now rejects undefined mutation/report/import/planner enum values before branching or writes, quarantines an undefined persisted draft direction, enforces shared provider-neutral master-data maxima without changing accepted Unicode operational identifiers, and uses checked/long quantity arithmetic across report, balance, import, correction and projection paths.

After interruption recovery, the newly identified draft-enum case failed 0/1 before its correction and passed afterward. The final focused unit filter passes 58/58; the report/import/Batch-C integration filter passes 64/64; and the adjacent operational-projection/balance/Single-entry integration filter passes 83/83, all with zero failed/skipped. Final Release build/audit/diff evidence is recorded in the active continuation. These are automated/static evidence only; independent review and Jack/operator's exact-candidate canonical BAT remain required.

## BT-ARCH-018-P6 governance/evidence reconciliation — 18 October 2026

BT-ARCH-018-P4's exact candidate passed the operator canonical BAT under SDK 10.0.402: 265 permanent IDs across 27 Markdown files, restore/build success, 901/901 tests passed, 0 failed, 0 skipped and `BUILD SUCCESSFUL`. It was committed/pushed as `9f2e6b6cafea699a778cbdb800c2e4474aa3a59a`; `master` equals `origin/master`, while both retired `codex/movement-correction` refs remain at `02b47d01bd0c27c1046f5652bc892d807cc6b90b`, one commit behind.

P5 found three unsupported full-acceptance claims. BT-CORR-022 has automated mixed/multiple-line proof, but the recorded operator path used one Reversed line. BT-BATCH-010/011 have a historical general Continue/Save/Discard confirmation, but no explicit record covers every persistence, removal, failure and same-process clause. P6 therefore returns those permanent rows to `IMPLEMENTED-STATIC` without changing their implementation or tests and reconciles the checklist at the same evidence level.

P6 also separates candidate-defining changes from the sole `POST-ACCEPTANCE EVIDENCE BOOKKEEPING` exception. The exception can change only the operative continuation and one append-only Documentation Audit entry to record already-completed BAT/commit/push/ref facts; it cannot alter requirements, statuses, sequencing, semantics, source, tests, scripts, version, release scope, acceptance meaning or behavior, and its bookkeeping commit must say it was not BAT-tested. P6 itself changes governance, the audit script and permanent statuses, so it is candidate-defining. TEST REQUIRED: Full operator canonical BAT after independent review of the exact final P6 candidate.

## Historical BT-SH-004-P3 Batch B transactional mutation/audit consistency — 16 October 2026

The affected business/authentication workflows previously saved authoritative state through one context and appended required audit through another. A deterministic SQLite trigger that aborts `AuditEvents` inserts reproduced all six sampled half-commits: customer/container/user creates and business-information updates remained persisted; failed-login count advanced; and successful-login `LastLoginUtc` persisted even though the service call failed. The pre-fix focused result was 0/6 passing.

Alpha.15 adds a Data-owned `PersistenceTransactionRunner` and internal provider-neutral `ITransactionalAudit` composition around the existing `TransactionAuditAppender`. The final focused class passes 11/11 with zero failed/skipped: mutation/audit success, forced audit rollback, threshold lockout, successful-login state, actor attribution, stale-revision/no-false-audit and own-password rollback. Successful login publishes `UserSession` only after commit; self-reset still signs out in `finally` while its database mutation now rolls back with failed audit.

Adjacent `TransactionAuditAppenderTests`, `SecurityBatchACharacterizationTests`, `AuthenticationSessionLifecycleTests`, `UserAdministrationBoundaryTests`, `AuditContractBoundaryTests`, `MultiUserReadinessSqliteTests` and `Slice1OperationalOutputCharacterizationTests` pass 45/45 with zero failed/skipped. The exact requested Release solution build passes with zero warnings/errors. Jack/operator first ran the canonical BAT against the unchanged Batch-B production/test source under .NET SDK 10.0.401 at the pre-BT-BATCH-P1 263-ID state; the later pre-P4 alpha.15 checkpoint passed at 264 IDs/901 tests. This paragraph is historical implementation evidence, not the current P6 gate.

## BT-SH-004-FIX1 non-Administrator startup correction — 15 October 2026

Windows smoke passed Administrator login/reports and logout, then failed because successful Operator/Viewer login entered `MainForm.Shown` and unconditionally requested the Administrator review count. The service correctly threw `UnauthorizedAccessException`. MainForm now routes its combined Administrator review-bar/reminder startup work through the role-aware `AdministratorReviewStartup` seam; service authorization is unchanged.

`AdministratorReviewStartupTests` pass 3/3, proving Administrator work runs once and Operator/Viewer work is never called. The direct Services regression passes 2/2, proving both non-Administrator roles remain denied from review-state and unreviewed-change queries. The compact `SecurityBatchACharacterizationTests` + `AuthenticationSessionLifecycleTests` + exact Administrator review workflow filter passes 25/25 with zero failed/skipped. Release solution build passes with zero warnings/errors. Windows Operator/Viewer startup retest and the full canonical BAT remain pending. TEST REQUIRED: Targeted Windows retest + Full canonical BAT.

## BT-SH-004-P2 Batch A identity/session/read authorization — 15 October 2026

Alpha.14 Batch A adds `SecurityBatchACharacterizationTests` for canonical username creation/login and duplicate denial, confusable/invisible rejection, ambiguous legacy collision denial, pre-database authentication bounds, anonymous audit/report denial, persisted role/deactivation/lock/missing/password-change revalidation, infrastructure failure propagation and Administrator self-reset invalidation including audit failure. The final focused class passes 14/14 with zero failed/skipped.

A compact adjacent rerun of `AuthenticationSessionLifecycleTests`, `AuditContractBoundaryTests`, `DeveloperDatabaseToolsAuthorizationTests`, `UserAdministrationBoundaryTests` and `DailyMovementsReportSqliteTests` passes 25/25 with zero failed/skipped, covering BT-SH-003 logout regression plus normal authenticated audit/admin/report behavior. The earlier broader adjacent set remains valid unchanged-source evidence at 152/152. The Release solution build passes with zero warnings/errors, the mechanical audit passes at alpha.14 with 263 permanent IDs and 27 Markdown files, and `git diff --check` passes with expected line-ending notices only. This is source/focused automated/build/audit evidence; the operator-owned canonical BAT and manual Windows acceptance remain pending. TEST REQUIRED: Full.

## BT-SH-004-P1 remaining-finding reconciliation — 15 October 2026

This pass changed governance/status documentation only. It added no production code or tests and did not rerun the automated suite merely to duplicate existing evidence. The four newly recognized `FIXED` dispositions rely on current enforcement plus existing evidence: `AuditContractBoundaryTests` for persisted failed-login threshold/lock behavior (BT-SH-004); `UserAdministrationBoundaryTests` for the credential-free user DTO (BT-SH-011); `ImportExecutionSqliteTests` plus `SqliteMigrationTests` for database-arbitrated duplicate source hashes (BT-SH-020); and `ImportExecutionSqliteTests` plus `ExcelImportAnalysisTests` for the one-read content-document/fingerprint boundary (BT-SH-041). The Security register records the exact source path, reachability, evidence and residual gap for every BT-SH-004..050 finding.

No manual/Windows behavior, full test suite, Release build, canonical BAT, package or deployment is claimed for this documentation-only reconciliation. `Audit-BinTracker.ps1` passes with 259 permanent requirement IDs, 27 Markdown files and configured contradiction guards; final `git diff --check` passes with only expected working-copy EOL notices. TEST REQUIRED: None. The 28 `CONFIRMED-V1` and 2 `REVIEW-V1` findings remain implementation/test work in eight later batches, so this entry is not evidence that those risks are remediated.

## BT-SH-003-P1 authenticated-session logout remediation — 15 October 2026

Source tracing found one desktop authentication context: `AddBinTrackerServices` registers singleton `UserSession` as both itself and `IUserContext`, while `Program.RunApplication` holds one service scope across login/logout/login cycles. Login populated the object and Services read it for authorization. Logout only appended an audit event before the main window returned to the login dialog; none of the authenticated fields were cleared. Failed/cancelled login also left any earlier identity intact. There is no static/global second authentication truth, and future API composition is explicitly required to provide request-scoped `IUserContext` instead of the desktop session.

The focused pre-fix lifecycle run passed normal login but failed 6/7 expected security cases because `IsAuthenticated` remained true after logout, audit cancellation and failed login. `UserSession` now atomically replaces one immutable authentication snapshot. `AuthenticationService.LogoutAsync` captures and clears it before audit persistence, using the existing trusted authentication-audit seam for prior-actor attribution; `LoginAsync` clears it before any new database/password work. Repeated logout is idempotent, and successful login installs only the new identity.

Post-fix `AuthenticationSessionLifecycleTests` pass 8/8 with zero failed/skipped. They prove normal authenticated behavior, complete anonymous defaults, denial of the Administrator-only developer-database service after logout, prior-actor logout audit evidence, failed/cancelled login safety, different-user re-login, repeated logout and logout-audit cancellation. The adjacent `AuditContractBoundaryTests`, `UserAdministrationBoundaryTests`, `DeveloperDatabaseToolsAuthorizationTests`, `MovementEntryCharacterizationTests` and lifecycle class pass 37/37 with zero failed/skipped. Release solution build passes with zero warnings/errors, and the mechanical audit passes at alpha.13 with 259 permanent IDs, 27 Markdown files and configured contradiction guards. This is source/focused automated/build evidence, not the operator-owned canonical BAT or Windows acceptance.

## BT-SH-002-P1 pending database-operation marker hardening — 15 October 2026

Source characterization found one marker reader: `PendingDatabaseOperationConflictProbe.TryClaim` deserialized the JSON, canonicalized and compared `ActiveDatabasePath` with the independently configured active database, then passed every other marker field into the claim. Load execution checked its stage against the fixed `pending-database-load.db` beside the marker, but Fresh accepted any non-null `StagedDatabasePath`. `PendingDatabaseOperationClaim.Complete` canonicalized and deleted any nonblank marker path. Publication-ready re-entry reached that cleanup without the Load execution check. `AutomaticBackupPath` was and remains unused metadata; no startup, restore, replacement or cleanup reads it.

The exact three-case pre-fix security run failed 0/3 as intended. Forged Fresh and publication-ready Load markers returned ready sessions and deleted their redirected protected files; an undefined operation changed the persisted state from `ExecutionRequired` to `ExecutionInProgress` before rejection. The disposable tests contained every affected file and database; no retained/user data was involved.

`ValidatedPendingDatabaseOperation.Read` now parses and validates the full marker before a claim can reach transition, database execution or cleanup. It rejects malformed/object-shape ambiguity, undefined enums, inconsistent state/publication metadata and unauthorized active/staged locations. The fixed Load stage is derived from the configured marker location, checked before `BeginExecution`, and retained as trusted claim state for both Load and cleanup; Fresh has no stage. Publication-ready re-entry uses the same boundary. The format is unchanged and retains defaults for state fields added after the original five-field shape.

Post-fix hostile-marker coverage passes 7/7 with zero failed/skipped: absolute redirect, relative/traversal redirect, publication-ready bypass, undefined operation, different active database, missing expected Load artifact and malformed/duplicate/extended JSON. Each relevant failure proves unchanged marker bytes, active physical identity/data and protected file. The complete `Task20RuntimeActivationTests` class passes 21/21, including legacy five-field marker recovery, valid Load/Fresh, publication-ready cleanup retry, partial cleanup and interrupted-publication recovery. Adjacent `LineageMigrationInfrastructureTests` pass 24/24, `Task20StartupCoordinatorTests` pass 76/76 and `DeveloperDatabaseToolsAuthorizationTests` pass 4/4 when run separately. A combined invocation of the two adjacent startup/infrastructure classes was interrupted after an aggregate stall with no failure output; the same classes subsequently passed independently and that interrupted run is not counted as evidence. Release solution build passes with zero warnings/errors, and the mechanical audit passes at alpha.12 with 259 permanent IDs, 27 Markdown files and configured contradiction guards. This remains source/automated/build evidence rather than the operator-owned canonical BAT or manual acceptance.

## BT-SH-001-P1 CSV formula-injection remediation — 14 October 2026

Current source routes Daily, Weekly Detail/Overview, Monthly, Outstanding and Movement History CSV output through `ReportCsvExportContract.WriteRows`. The boundary serializes raw structured cells: text is formula-checked before ordinary CSV escaping, while typed numeric primitives retain invariant numeric formatting. Report ordering, columns, filenames, filters, totals, UTF-8 BOM and export audit behavior remain outside and unchanged.

Pre-change characterization passed 10/10 with zero failed/skipped. It proved each of the five duplicated form-local helpers preserved ordinary, comma, quote, CR/LF and empty behavior while emitting `=`, `+`, `-` and `@` prefixes unchanged.

Post-change focused `ReportCsvExportContractTests` pass 22/22 with zero failed/skipped. Coverage includes ordinary/empty cells; commas, embedded quotes and CR/LF; every required formula marker; dangerous markers after whitespace, tab, CR/LF and Unicode-format prefixes; formula text containing comma/quote/newline; unchanged typed negative/decimal and formatted-date output; direct writer enforcement; header/row/column order; displayed-row preservation; and absence of form-local string serializers. The finalized WinForms-focused project passes 40/40, and the existing Daily, Weekly, Monthly, Outstanding and Movement History SQLite report regression classes pass 25/25, all with zero failed/skipped. Release solution build passes with zero warnings/errors. These are automated/source evidence, not manual Excel-compatible application acceptance or the operator-owned canonical BAT.

## BT-ARCH-018-P1 layer-boundary remediation — 14 October 2026

BT-ARCH-018 Stage A identified four accepted presentation/application/infrastructure boundary findings. Alpha.10 P1 implements only those findings: a credential-free immutable user-administration DTO; authenticated-Administrator Services authority above unchanged Data-owned developer database mechanics; DTO-only public audit queries with trusted append/authentication seams internal to Services and typed report-export audit intent; and retention of Services-supplied Monthly Summary and Movement History container totals when presentation preserves displayed row order. Accepted Task20 lineage, mutation, audit, review, report and navigation semantics are unchanged, and no Security Hardening finding is claimed fixed.

Pre-change characterization passed: report CSV export contract 8/8; transaction audit plus Monthly Summary and Movement History SQLite coverage 14/14; four directly affected movement-correction audit/review/detail cases 4/4; and user-administration characterization 3/3 after correcting a test-only xUnit assertion-analyzer issue.

Post-change focused evidence passed with zero failed or skipped: user-administration, developer-database authorization and audit-contract boundary coverage 12/12; report CSV and authoritative displayed-total coverage 10/10; transaction audit plus Monthly Summary and Movement History SQLite coverage 14/14; directly affected Task20 movement-correction cases 4/4; Daily Print Pack, Excel Import analysis and transaction audit coverage 15/15; and the final Monthly Summary plus Movement History SQLite rerun 10/10. Debug builds of the Integration and WinForms test projects each passed with zero warnings and errors. The exit-validation Release solution build then passed with zero warnings and errors. Independent ChatGPT review subsequently passed with no blocking correction. Jack/operator ran the exact-candidate `Build-BinTracker.bat` for v0.5.0-alpha.10: mechanical audit, restore and build passed under SDK 10.0.401 with zero warnings/errors; all 841 automated tests passed with zero failed/skipped; final result `BUILD SUCCESSFUL`. That evidence accepts the implementation represented by commit `cd53f9ca19de1a10ea9ec375b63e294fdddfad23` and closes BT-ARCH-018. It does not cover later documentation-only reconciliation, Windows/manual behavior, retained-database work, packaging or deployment.

## Characterization-before-change

Task20C's temporary ordinary intentional-red boundary is historical and fully closed. No activation test is skipped, filtered from normal discovery or permitted to remain red. BT-20-P2 changes normal runtime authority only after pre-edit schema16 characterization passed; explicit schema16 compatibility fixtures preserve the old numbered-migration and legacy-service behavior where still required.

Full suites and `Build-BinTracker.bat` remain blocking. Red evidence is never passing coverage or operator acceptance. Task19 Print Pack semantics remain frozen; R7 changes remain limited to the four demonstrated result-affecting gaps.

Before changing accepted behaviour or placing new authority beside it, identify existing tests that precisely characterize the affected path. Where coverage is inadequate, add characterization coverage and run it before the change, then rerun it afterward. If the existing behaviour is intentionally defective, characterize it where useful and add a separate expected-behaviour regression test; do not preserve a known defect merely because it was characterized.

## BT-20-FIX7 Item-8 Windows/display acceptance closure — 11 October 2026

Alpha.9.10 passed the operator-run canonical `Build-BinTracker.bat`: source/package-state audit, build and all 827/827 automated tests passed with 0 failed and 0 skipped under .NET SDK 10.0.401. This is canonical mechanical evidence for the tested candidate, distinct from the manual display evidence below.

Real Item-8 acceptance passed in both required environments. On Windows 11 at 1920×1080/150%, MainForm was maximized and dialogs used their normal/default state. Reports hub, Movement History, Resolve Reversed Batch Lines, Correct Entire Saved Batch, Outstanding Containers, Daily Movements, both Weekly views, Monthly Summary, Audit Trail, Movement Change Detail and physical Batch Detail all passed. Resolve Reversed Batch Lines displayed the complete `28/08/2026` typed Date with explicit `dd/MM/yyyy` formatting and no horizontal-scroll regression.

A separate Windows PC at 1920×1080/100% supplied the required substantially larger effective workspace. The same surface matrix passed there. Movement History used surplus width without structural-column blowout; disposition and whole-batch correction controls remained usable; Daily/Weekly/Monthly/Outstanding and Audit Trail remained clean; native reversal root #30 / operation #20 Movement Change Detail rendered fully; and physical Batch #30 Detail showed movements #1080/#1081 with full dates and readable business fields.

The final disposable-fixture read-only verifier returned `integrity_check=ok`, zero foreign-key violations and unchanged counts: 519 movements, 20 operations, 30 roots, 40 generations, 201 generation lines, 246 ledger links, 3 physical outputs and 161 customers. Item 8 is `IMPLEMENTED-ACCEPTED`; the bounded Task20 acceptance inventory is complete. Broad BT-CORR-033, BT-HIST-008/009 and BT-AUD-006 remain unchanged, and the protected whole-codebase layer-delineation audit is the next project gate.

## BT-20-FIX7 Item-8 disposition-date correction — 9 October 2026

Alpha.9.9 passed its operator-run canonical BAT at 826/826. Renewed real Windows 11 1920×1080/150% Item-8 testing then found the Resolve Reversed Batch Lines dialog otherwise usable but its Date value displayed as `28/08/2...`. The dialog populated a fixed 105-pixel text column with an already formatted string; that width did not accommodate the structured value at the mandatory DPI.

Alpha.9.10 keeps the existing dialog size, column order, evidence/decision allocation and vertical-only grid scrolling. Date is now a typed `DateOnly` cell with explicit `dd/MM/yyyy` formatting and a 125-pixel width/minimum. Focused WinForms coverage verifies the full `28/08/2026` formatted value, explicit format, minimum width, unchanged seven-column contract and vertical-only scrolling. These are static/automated proofs only: Task20 Item 8 remains pending renewed real Windows verification and the remaining floor/larger-display matrix.

## BT-20-FIX7 Item-8 compact-header correction — 8 October 2026

Alpha.9.8 passed the operator-run canonical BAT at 824/824 after one earlier transient suite timeout, then failed real Windows 11 1920×1080/150% Item-8 Movement History acceptance. The grid still required normal horizontal scrolling; synthetic `▲99` sortable-header measurement made Movement ID, Direction and Entered by much too wide, and the allocator reduced long semantic columns first so Notes became less readable.

Alpha.9.9 removes the synthetic reservation from both Movement History and shared multi-sort attachment. Movement ID and Entered by use explicit two-line headings in a fixed-height wrapped header row, with a small bounded indicator allowance in the report allocator. Structural columns remain compact; Status and Notes retain useful protected widths at the floor; only Customer, Reference, Status and Notes receive larger-workspace surplus, with Notes weighted most heavily. Existing row content, sorting/multi-sort, cell tooltips, correction/reversal actions, filters/actions/summary and data semantics are unchanged.

Focused WinForms coverage passes 23/23 and verifies the 1450-pixel intended floor total, compact Movement ID/Direction/Entered by widths, useful Status/Notes widths, readable wrapped identifier captions, no multi-sort attachment width inflation and semantic-only large-workspace growth. Adjacent Movement History/correction integration coverage passes 46/46. These are static/automated proofs only: Task20 Item 8 remains pending the complete real 1920×1080/150% rerun and substantially larger production-display recheck, including already-passing surfaces for regression.

## BT-20-FIX7 Item-8 DPI correction — 8 October 2026

Real Windows 11 testing at 1920×1080/150% found three bounded presentation defects after Items 1–7 had passed: Movement History's DPI-scaled column minima exceeded the embedded grid width and truncated Movement ID/Entered by while forcing ordinary horizontal scrolling; physical Batch Detail's fixed Date column ellipsized `28/08/2026`; and a native DataGridView tooltip could outlive its disposed report page and remain over later pages.

Alpha.9.8 removes the Movement History design-time minimum-width conflict and calculates every existing column from current-DPI measured sortable-header minima, content-oriented preferred widths and the actual client width reserved for a vertical scrollbar. The pure allocator shrinks semantic/wrapping fields only to their measured header minima at the floor and distributes surplus space across Customer, Container, Source, Reference, Status, Notes and Entered by on larger displays. Status/Notes wrapping, cell tooltips, sorting, selection and export order are unchanged. Batch Detail uses explicit `dd/MM/yyyy` formatting plus `AllCells` date sizing. MainForm dismisses native grid tooltips before embedded-report disposal, and the shared multi-sort helper releases its static grid/column state.

Focused WinForms tests cover floor-width fit/protected Movement ID and Entered by minima, larger-display expansion without column loss, Batch Detail's explicit full-date column contract and navigation cleanup that disables tooltips/releases shared sort state. These are static/automated proofs only. Task20 Item 8 remains pending a complete real 1920×1080/150% rerun and recheck on the substantially larger production display; the already-passing report/detail surfaces must also be checked for regression.

## BT-20-FIX7 CSV audit-description correction — 6 October 2026

Alpha.9.6 item-6 Windows testing successfully created Daily, Weekly Daily Detail, Weekly Overview, Monthly Summary and Outstanding Containers CSV files and left report/domain state healthy. Their report-specific audit descriptions contained row counts and report periods but omitted the exported filename and applicable filter/view context required by BT-AUD-004 and BT-REPORT-EXPORT-AUDIT-002. This is an audit-description completeness defect, not a CSV creation/data defect.

Alpha.9.7 uses one pure WinForms export contract for Daily, both Weekly views, Monthly, Outstanding and Movement History. Each established report-specific action now receives a description containing the actual filename (not its absolute path), exported row count and active report/filter/view context. The structured `AfterValues` filename/row-count/context payload remains unchanged. Focused automated coverage proves all action/description variants, Weekly view distinction and displayed-row ordering. Item-6 Windows acceptance subsequently proved the corrected Daily description and exact current-grid-order preservation after an explicit sort; the complete bounded report/position acceptance is recorded below.

## BT-20-FIX7 Movement History state synchronization — 24 September 2026

Alpha.9.5 passed the protected Batch #30 FIX6 core Windows continuation: Restore committed, the selected physical anchor was reacquired, and the current whole-root correction dialog opened with Blue #1080 plus restoration #1083. The continued rehearsal then exposed three presentation-state defects: each date `ValueChanged` handler changed the opposite picker and recursively reloaded; concurrent async reloads could apply out of order; and cancelling the later correction left the grid stale even though Restore had already committed.

Alpha.9.6 normalizes only the boundary being edited under a date-event suppression guard, captures one immutable report query per reload, rejects mismatched result ranges and applies only the latest request. A committed/replayed Restore now triggers one authoritative report refresh before FIX6 anchor reacquisition and the later correction dialog; Cancel therefore cancels only the later correction. A successful later correction remains a second mutation with its own refresh, while pre-Restore Cancel and all-RemainReversed remain no-write/no-refresh paths.

The focused WinForms interaction-state suite passes 9/9 with zero failed/skipped. The exact extended FIX6 real-schema17 continuation regression passes 1/1 and proves restoration is query-visible while only the Restore generation exists. Adjacent Task20/filter and Release-build evidence are recorded in the current Documentation Audit/continuation.

The operator-run canonical `Build-BinTracker.bat` then passed on the exact uncommitted alpha.9.6 candidate using .NET SDK 10.0.401: source/package-state audit, restore and Debug build passed; all solution projects built, including `BinTracker.WinForms.Tests`; UnitTests, IntegrationTests and WinForms.Tests all passed; and the final result was `BUILD SUCCESSFUL` with 811/811 tests passed, 0 failed and 0 skipped. This is canonical automated/build evidence, not Windows interaction or database evidence.

A fresh controlled rehearsal copied `C:\Users\jackm\AppData\Local\BinTracker-RecoveryPreUpgrade\BinTracker-pre-lineage-v16-20260917T060258828Z-9a4d921c.db` to `C:\Users\jackm\AppData\Local\BinTracker-Retained-Rehearsal\BT-20-alpha9.6-retained-v16\BinTracker-retained-rehearsal.db`. Before startup both files had SHA-256 `8308656AE5318E6F0FC3BABC855F8A826436C1D67F8E2CF6966037EDC7C56147`; schema16 integrity/FKs passed; physical counts were 161 customers, 495 movements, 30 batches, 10 operations, 17 correction lines and 549 audits; and Batch #30 had two physical rows. Alpha.9.6 opened normally with no observed startup/migration error. Post-migration schema17 integrity/FKs passed, physical counts remained 161/495/30/10/17, and backfill produced 28 roots, 181 lines, 28 generations, 181 generation lines and 222 ledger links. Batch #30 was one logical root with two permanent lines at generation 0. The fresh migration recovery artifact `C:\Users\jackm\AppData\Local\BinTracker-RecoveryPreUpgrade\BinTracker-pre-lineage-v16-20260925T013724710Z-460697c1.db` had the same SHA-256. This is migration-rehearsal/mechanical database evidence against an isolated copy, not actual retained-production mutation or recovery execution.

FIX7-A/B/C Windows acceptance passed on that rehearsal database. With From at 28/08/2026, valid August To changes did not mutate From; deliberately selecting From=31/08 after To=30/08 clamped only From to 30/08. Rapid sequential To changes left the final controls, summary and grid synchronized to the final accepted range, and the prior stale/reordered symptom was not reproduced. Starting from fresh Batch #30 generation 0, selecting physical #1080 Blue IN 4 showed only the reversed Yellow logical line; Restore with reason `FIX7 operator smoke test` committed; the follow-on whole-root dialog opened automatically with current #1080 Blue IN 4 and restored #1083 Yellow IN 1; and later Cancel left #1083 immediately visible as Restoration without filter/date interaction. The summary moved consistently from 28 rows / 263 IN to 29 rows / 264 IN.

Post-smoke database verification found Batch #30 logical root #23 with exactly permanent lines #175 rooted at #1080 and #176 rooted at #1081, `CurrentGenerationNumber=1`, exactly generations 0 and 1, and generation 1 associated with operation #11. Movement #1083 is Manual (`Source=1`) IN (`MovementType=0`) for customer 161/container 3/quantity 1, reverses #1082, has no `CorrectedByMovementId`, and retains the smoke-test reason. Its ledger role is 4 on root #23/line #176. `BinMovements` is 496, exactly +1; Batch #30 ledger evidence ends at #1083 with no later movement, mechanically confirming later correction Cancel wrote no further Batch #30 ledger movement. `database.json` was restored to `C:\Users\jackm\AppData\Local\BinTracker\BinTracker.db`; the rehearsal database/evidence were preserved, and the real retained database was not used for mutation smoke. At that checkpoint successful later correction refresh and the remaining detailed matrix were still separate; the later successful-correction evidence follows below, while the other Task20 operator/DPI/report, real preview/print, actual production-database recovery, packaging and deployment gates remain separate.

The successful later-correction refresh smoke then used an isolated copy of that accepted generation-1 rehearsal, not the real retained database. Movement History initially showed current #1080 Blue IN 4 and #1083 Yellow IN 1. Selecting original physical anchor #1080 opened Correct Entire Batch directly with both Active lines and no reversed-line disposition dialog. The operator selected Direction only, OUT / Taken, left date and all other fields unchanged, supplied reason `FIX7 successful correction refresh smoke test`, and confirmed both lines/five containers. The application reported `The entire batch was corrected atomically. Every original line remains preserved.` After dismissal, Movement History refreshed immediately without date/filter/sort interaction and showed #1084 Blue neutraliser for #1080, #1085 Blue replacement OUT 4, #1086 Yellow neutraliser for #1083 and #1087 Yellow replacement OUT 1. The summary changed consistently from 29 rows / 158 OUT / 264 IN / Net -106 to 33 rows / 168 OUT / 264 IN / Net -96. This is bounded Windows/operator evidence for the successful original-anchor correction and refresh path.

Separate read-only verification of that rehearsal passed SHA-256 `EEE4BA539CDF67C156B8C7350389A6CB67C5F78D424A26EFA1F23D5770846534`, schema17, SQLite integrity and foreign keys, with 500 movements. Root #23 remained Active with exactly permanent lines #175/#1080 and #176/#1081 and generations exactly 0, 1 and 2. Generation 1 remained the accepted Restore operation #11 (`Restored=6`). Generation 2 was row #30, predecessor generation 1, operation #12 (`Corrected=4`) and a complete two-line snapshot: generation-line #184 for line #175 had direction-only mask 2, predecessor #182 and result #1085; generation-line #185 for line #176 had mask 2, predecessor #183 and result #1087; both had null LastEffective/TerminalReversal. Operation #12 was WholeBatch (`Kind=1`), expected generation 1/result generation 2, targeted exactly lines #175/#176, selected Direction value 1 (OUT), and retained the exact reason. Ledger roles were #1084/#1086 neutralisers (role 1) and #1085/#1087 replacements (role 2). Native lineage correctly leaves `CorrectedByMovementId` null on #1080/#1083 and the new native rows; no legacy correction-pointer requirement applies. Neutralisers #1084/#1086 are Manual, have no physical batch and reverse #1080/#1083; replacements #1085/#1087 are Batch source and are the only rows in physical output Batch #31. `LogicalMovementPhysicalOutputs` binds Batch #31 to root #23/generation row #30. Primary audit #558 is successful `MOVEMENT_BATCH_CORRECTED` for root #23/operation #12 and records result generation 2, output Batch #31 and current #1085/#1087. No later root #23 ledger movement follows #1087. Configuration was restored to the normal database path and the successful-correction rehearsal/evidence were preserved.

## BT-20-FIX6 post-Restore physical-anchor continuation — 22 September 2026

The controlled rehearsal of an exact SHA-256-verified retained schema16 database copy passed normal schema16-to17 startup, integrity/FKs, physical-count preservation, logical backfill, protected Batch #30 identity and governed non-overwriting recovery-backup evidence. Batch #30 Windows checks then passed dialog presentation, Cancel no-write, all-RemainReversed no-write and the Restore mutation itself: generation 0→1, carried-forward Blue, restored Yellow, immutable original/reversal evidence, Restoration history and native detail were correct. Alpha.9.4 failed only when continuation reused the disposition service's fresh root-only preview, whose `PhysicalBatchAnchor` is intentionally null, at the whole-root correction-detail boundary.

Before production correction, the accepted disposition plus physical-anchor characterization passed 22/22. The new real schema17 RootOriginal regression then failed 1/1 after the Restore commit with the exact operator message `The current logical root is no longer eligible for whole-batch correction. Reload and try again.` The corrected caller retains the disposition result's stable root and generation, reacquires the originally selected physical batch through `PreviewLogicalForBatchAsync`, and requires a matching typed anchor, same root, exact generation and all-Active state before building current correction detail. `ResolveReversedLinesAsync` remains root-only and no mutation, Data lookup or SQLite rule moved into WinForms.

The corrected regression proves one Restore generation only, no physical output or correction generation, carried-forward Blue, Yellow's restoration movement as fresh `LastEffective`, unchanged logical/root-original identities and successful current-detail construction. A second real-preview regression rejects root-only/missing-anchor, wrong-root and changed-generation inputs without writes; existing missing/ambiguous/cross-root anchor, original/output route, direct Reversed-line block, RemainReversed, stale CAS and replay/conflict controls remain unchanged. Focused mutation/disposition/anchor/CAS coverage passes 27/27 and the broader `Task20` integration filter passes 170/170, all with zero failed/skipped. The Release solution build passes with zero warnings/errors, and the mechanical audit passes at alpha.9.5 with259 permanent IDs and27 Markdown files. The canonical BAT and corrected Batch #30 Windows re-smoke remain operator-owned and pending.

## BT-20-FIX5 current logical-state correction presentation — 17 September 2026

The alpha.9.3 operator-run canonical BAT passed audit, 0-warning/error build and 800/800 automated tests with zero failures/skips. Renewed disposable Windows smoke proved the primary FIX4 route: selecting current replacement movement #6 in lineage-output physical Batch #2 opened whole-root correction with current movements #6/#8 dated 16/09/2026. The original physical Batch #1 control route also opened, but its dialog incorrectly displayed superseded #1/#2 dated 17/09/2026.

Source inspection proves mutation authority remained safe: confirmation submits the fresh preview's stable logical root, ExpectedGeneration and permanent LogicalMovementLine IDs to ExecuteLogicalAsync; it does not submit the stale physical movement IDs. The defect is nevertheless acceptance-blocking because operator intent was being formed from superseded physical evidence.

BT-20-FIX5 keeps physical batches as validated anchors only and builds the whole-root correction dialog from the fresh validated current preview. The preview now carries each current effective movement's truthful nullable physical-batch membership for presentation evidence. If current active lines do not share one date and direction, the existing single-baseline dialog fails closed rather than inventing a common baseline. The regression proves that entering through either the original or current output anchor presents the same current effective movement IDs and current date/direction, while superseded originals are absent.

TEST REQUIRED: targeted build/regression first, then disposable Windows retest from Batch #1 and Batch #2. If that passes, run the full canonical BAT on alpha.9.4 before any retained-database work.
Windows smoke after the current-preview correction passed both original Batch #1 and output Batch #2 anchor presentation: both showed current movements #6/#8 with 16/09/2026 IN baseline. Restoration presentation also passed (`Restoration — #3`). The Resolve Reversed Batch Lines smoke then showed that the nominal 1160x660 default remained visually too small on the actual Windows desktop and that Direction/Quantity headings were clipped by their fixed 70/65-pixel columns. The same alpha.9.4 candidate therefore widens the dialog to 1450x720, raises the resize floor to 1220x600, and widens Customer/Container/Direction/Quantity/Date/evidence/decision columns so headings remain readable. This is presentation-only; no mutation semantics or database authority changes.

## BT-20-FIX4 lineage-output batch routing and bounded presentation corrections — 17 September 2026

The alpha.9.2 operator-run canonical BAT passed audit, 0-warning/error build and 795/795 automated tests with zero failures/skips. Disposable Windows smoke then proved startup/setup; reversal and explicit disposition interception; Cancel/Esc no-write; all-Remain NoChange; Restore reason/commit/fresh preview; continuation to whole-root correction; native reversal/restoration/correction detail; corrected current customer position/history; current-replacement Correct Selected; and controlled superseded-original rejection. It exposed three defects: a current lineage-output physical batch failed `Correct Entire Batch`, restoration displayed as Reversal in Movement History, and the disposition dialog's smaller default reduced readability. This is partial operator evidence, not FIX4 acceptance.

Before the functional correction, the existing mutation/disposition filter passed17/17. The new real native-output regression then failed to compile because the preview exposed only immutable `RootMovementBatchId`, not authoritative selected physical-anchor evidence or a shared eligibility policy. Source inspection proved Data already queried original-root and `LogicalMovementPhysicalOutput` associations with fail-closed zero/multiple behavior; WinForms added the invalid `preview.RootMovementBatchId == selectedPhysicalBatchId` assumption. FIX4 returns a typed provider-neutral `RootOriginal`/`LineageOutput` anchor from Data, carries it with the validated preview and makes WinForms validate that selected anchor without changing root identity.

The focused regression proves original and output batches resolve to the same root; `RootMovementBatchId` remains the original batch; the output remains `LogicalMovementPhysicalOutput` evidence; both previews expose current generation; current replacement selection succeeds while a superseded original has no current active line; and a second whole-root correction from the output anchor neutralises the current replacements rather than original historical movements. Deleting the association yields no root, an original/output double claim is rejected as ambiguous and a cross-root output association fails health validation.

The Movement History expected regression reproduced the real defect: a native restoration row was `Reversal` before correction. Normal schema17 history now reads persisted transformation roles through the Data adapter inside the report transaction. Ordinary reversal remains Reversal, Restoration is distinct and correction neutralisers remain Correction; display strings do not participate in identity or mutation. The disposition dialog default client size is `1160x660`, with the existing `1050x550` minimum, resizable/non-maximized behavior, vertical-only grid scrolling and decision column unchanged.

Current focused Release evidence passes120/120 for affected Task20 mutation/disposition/safety, writer, history and alpha.8 correction/report controls. The FIX2 startup/runtime/schema16-to17/migration/infrastructure regression filter passes179/179, and the broader Task20 filter passes168/168. These overlapping runs have zero failures/skips. The Release solution build passes with0 warnings/errors; the mechanical audit passes at alpha.9.3 with259 permanent requirement IDs,27 Markdown files and all configured contradiction guards; and `git diff --check` passes. The operator-owned canonical BAT and renewed Windows smoke remain mandatory.

## BT-20-FIX3 reversed-line operator comprehension — 17 September 2026

The operator-run alpha.9.1 disposable Windows smoke reached Resolve Reversed Batch Lines. Startup, first-run Administrator setup, synthetic batch/reversal creation, interception, no preselected decision, Cancel/Esc no-write behavior and the tested-scale visibility all passed. Acceptance stopped because the row led with unexplained root/line/last/reversal IDs and rendered current business evidence as `IN 1 | Customer #1 | Container #3`, which required database knowledge to understand.

Before production correction, the six existing P4 disposition tests passed. The new expected service-contract test then failed to compile because `LogicalMovementMutationPreviewState` had no authoritative customer code/name or container name. Services now reads those display values in the same transaction as the validated lineage snapshot and carries them separately with direction, quantity, date and unchanged technical identities. WinForms renders the human-readable fields first and retains logical root, permanent line, original movement, last-effective movement, reversal movement and generation as wrapped secondary evidence. A second regression renames customer/container labels after the first preview and proves stable line-ID/enum decisions and all-Remain no-write semantics do not depend on display text. The focused P4 class passes8/8. The combined P4/direct-block/mutation-checkpoint plus FIX2 startup/schema/migration/backup/recovery filter passes270/270 with zero failures/skips, and the Release solution build passes with0 warnings/errors. Renewed Windows/DPI smoke and the operator-owned canonical BAT remain mandatory for alpha.9.2.

## BT-20-FIX2 historical schema16 startup compatibility — 17 September 2026

Windows P4 smoke on alpha.9 stopped before UI entry with `StructuralCapabilityMissing` in preflight. Source and Git-history comparison confirmed that V13 added `ReversesMovementId` and its unique partial index without a persisted self-FK, while current EF `EnsureCreated` schema16 contains the exact RESTRICT self-FK. No other current-model relationship required by baseline validation was absent from the numbered historical schema16 catalogue.

A disposable fixture now rewinds the current fresh movement table to the pre-V13/V14 column shape and runs the real numbered V13..V16 catalogue. It proves schema16, the three V13 correction columns, the unique reversal index, no reversal self-FK and normal `MovementBatchId` SET NULL membership. Its expected-behaviour baseline test failed red before production correction. After correction, nine focused cases pass: historical shape/baseline/coordinator migration, fresh exact-FK activation, unrelated-capability rejection and wrong-column/wrong-target/wrong-delete/duplicate FK rejection. The coordinator proof traverses preflight, verified backup, source verification, migration, schema17 publication, native structure/health, runtime reacquisition and final validation, and proves the final exact self-FK.

The final combined affected startup/composition/migration/infrastructure/entry filter passes210/210 in Release with zero failures/skips; its two earlier separated runs passed97/97 before the added wrong-column adversary and112/112 respectively. These are synthetic tests only. The retained database and Batch #30 were not accessed; retained migration/recovery rehearsal and P4 Windows smoke remain pending. The alpha.9 BAT evidence predates this production correction and is superseded for the final candidate.

## BT-20-P2 atomic normal schema17/runtime activation — 16 September 2026

Before the first activation production edit, 175 normal schema16 startup, Single/Batch, correction/reversal, report/balance/customer/import and coordinator integration cases passed with zero skips; both developer-database configuration unit cases also passed. The old behavior remains covered through explicit schema16 compatibility fixtures rather than being silently rewritten.

`Task20RuntimeActivationTests` use production `AddBinTrackerData` plus business-service composition and the real coordinator. Eight ordinary cases prove: fresh normal activation; schema16→17 migration; catalogue17 with a separate catalogue16 compatibility boundary; native initial-lineage/receipt/mutation/projection registrations; session-held runtime lease; native Single/Batch generation zero; immutable Single retry; legacy mutation rejection; logical correction and reversal using captured generations; projection-backed balance/report/customer/Dashboard results; fail-closed unrooted evidence without raw fallback; existing17 revalidation without migration replay/new backup; future-schema rejection without mutation; and coordinated developer Load/Fresh marker completion.

The first complete UnitTests run exposed one stale catalogue16 assertion and no production failure; it was retargeted to normal catalogue17, with compatibility16 separately asserted in integration. The first complete IntegrationTests run passed483 and failed eight `SqliteMigrationTests` because those explicit compatibility fixtures compared their persisted16 result with normal latest17. Their assertions now name `LatestSchema16CompatibilityVersion`; the focused class passes15/15 and the rerun passes491/491. Final Release evidence is build0 warnings/errors, UnitTests279/279 and IntegrationTests491/491, all with zero skips. Canonical `Build-BinTracker.bat` passes mechanical audit, restore and Debug build with0 warnings/errors plus the same279/279 and491/491 suites (770 automated tests total),0 failed/skipped. No retained production database, Batch #30, native detail UI, Restore UI or Windows/operator acceptance is part of this evidence.

## BT-20-P3 native Audit/History detail — 16 September 2026

The existing native no-detail characterization was changed before production and failed 1/1 as expected: healthy schema17 correction evidence returned `null`. The completed path retains the R3 persisted-association classifier and affected-root operation-audit health validator, then has Data project the authoritative operation/root/generation, permanent line state/action/mask and pointer evidence, source/physical movement evidence and transformation provenance. Before exposing historical prior/transformation evidence, the reader proves the predecessor's root/permanent-line ownership and exact preceding generation, and proves each operation ledger link's permanent-line owner equals its introducing generation line. Services maps that provider-neutral result to Audit detail and reads it before a native review mutation; WinForms only displays it. Schema16/migrated legacy operations remain on the accepted legacy detail path, while partial/mixed or cross-line native evidence fails before detail/review mutation and has no fallback.

Focused Release evidence: the two cross-line adversarial cases first reproduce 2/2 red (referentially valid cross-line predecessor and ledger-introduction pointers both returned plausible detail), then `Task20Audit` passes 12/12 with zero skips. This includes correction, reversal, repeated-generation selected-line chronology, physical/logical collision, malformed native envelope, cross-line detail/review rollback and migrated-legacy controls. The adjacent legacy correction/detail plus Task20 audit filter passes 52/52, and adjacent Task20 logical mutation filter passes 12/12, all zero failed/skipped. Windows/DPI, retained-database and canonical BAT evidence remain pending.

## BT-20-P4 Restore / RemainReversed WinForms workflow — 17 September 2026

Pre-edit characterization passed 3/3 for the existing blocked native whole-batch preview and both direct `Correct + WholeRoot` decision-bypass cases. P4 preserves that execution block. The new client-neutral disposition method validates exactly one explicit decision for every current Reversed preview line. All Restore decisions become one existing `Restore` mutation with the preview-captured root generation; RemainReversed lines are carried unchanged. All-RemainReversed returns `NoChange` without generation, operation, movement or audit artifacts. After a successful Restore mutation the method re-previews by stable root ID, and WinForms opens the unchanged batch correction dialog only if that fresh preview is all-Active and still agrees with the persisted batch.

Focused Release evidence passes 26/26 with zero skips: six P4 service/workflow facts; both direct whole-root bypass cases; the unchanged all-Active whole-root case; and all writer failure checkpoints, including rollback immediately after restoration. The P4 facts cover one Restore, all-RemainReversed exact no-write, mixed Active/Reversed state, multiple reversed lines with mixed explicit decisions, stale generation/no partial write, Viewer denial, incomplete decisions/no artifacts, exact replay and changed-payload conflict. Release solution build passes with zero warnings/errors. Later alpha.9.1 operator smoke passed dialog entry, no default, keyboard Esc/Cancel no-write and tested-scale visibility, but failed operator comprehension before a disposition was completed. BT-20-FIX3 corrects that display; the corrected dialog and end-to-end continuation at 1920x1080/150% and larger displays remain manual, and the canonical BAT/full suite remains operator-owned for the exact final candidate.

## BT-20-FIX1 native evidence correction — 16 September 2026

Independent review found that P1's first classifier treated `RequestSchemaVersion=NULL` as sufficient legacy evidence even when root, expected/result generations and the generation-to-operation association still proved native shape. Before the production correction, two new adversarial tests created real native operations, nulled that discriminator and made their audits legacy-looking: detail incorrectly returned reconstructed alpha.8 lines, and review committed an acknowledgement audit. Both failed for the suspected downgrade reason. No existing assertion was changed.

The corrected Data classifier reads RequestJson, RequestSchemaVersion, LogicalMovementBatchId, ExpectedGenerationNumber, ResultGenerationNumber and the generation association together. Any native indicator requires a complete schema1 envelope, exact successor generation, one generation association and authoritative logical-root audit identity before the existing affected-root health validator runs. A partial or contradictory shape throws the existing controlled audit-health failure before parsing or review mutation. A positive test creates a real schema16 correction, migrates it to schema17, proves its structurally associated operation has all native envelope fields null and no generation association, then proves legacy detail and Administrator review still work.

Focused Release evidence: the two adversarial cases reproduced2/2 red before production editing and passed2/2 afterward; all seven R3 activation cases passed; the complete Task20 activation filter passed40/40; and the combined audit/history/review, native mutation, migration/legacy, R1/R2, EF-membership and R7 filter passed204/204. Release build passed with0 warnings/errors, UnitTests279/279 and full IntegrationTests483/483 passed, all with0 failed/skipped. The canonical `Build-BinTracker.bat` passed mechanical audit/restore/Debug build with0 warnings/errors and the same279/279 UnitTests plus483/483 IntegrationTests,0 failed/skipped. Final post-BAT audit and diff check pass. No permanent requirement status changed. Normal schema17 activation, native detail UI, Restore UI, retained-data work and operator acceptance remain pending.

## Historical BT-20-P1 remaining pre-activation blockers — 15 September 2026

Pre-edit characterization ran the complete 37-case Task20 activation filter: 28 passed and exactly the four R3, one EF-membership and four R7 cases listed in the historical Task20F section below failed for their approved reasons. R1 and every R2 control remained green; no additional Task20 red existed. No expected-behavior assertion was weakened, skipped or removed.

P1 routed native detail/review through persisted `AuditEvent.MovementCorrectionOperationId`, the associated logical root and the existing affected-root operation/audit health validator inside the caller transaction. Its original focused filter passed15/15 and activation filter passed37/37, but independent review later exposed the mixed-shape discriminator downgrade now corrected by BT-20-FIX1 above. This historical evidence is not rewritten as proof that the gap never existed.

EF uses client no-action semantics for loaded movement-batch relationships, while Data owns the catalogue-specific persisted shapes: fresh/existing schema16 requires accepted `SET NULL` and schema17 requires `RESTRICT/NO ACTION`. A first full-suite attempt exposed the capability validator still deriving schema16's action from EF and produced 30 startup-coordinator failures; this was corrected to validate the explicit catalogue rule. The complete coordinator/startup/membership filter then passed83/83.

R7 reuses `ITransactionalOperationalMovementProjectionAuthority.ReadSnapshotAsync` and `QueryInTransactionAsync` for exactly four result boundaries: Import replacement evidence plus projection, Dashboard threshold plus projection, customer-search visible metadata plus position and customer-summary customer/container metadata plus position. The four old characterization assertions that deliberately expected hybrid defect values were converted to retain complete before/after scenario proof; the stronger activation tests remain unchanged and continue asserting the complete mid-operation result is coherent. The R7-adjacent suite passed79/79.

Adjacent R1/R2/schema16/native mutation passed162/162; audit/history/membership/migration passed89/89; UnitTests passed279/279; and the corrected full IntegrationTests passed480/480. All runs had zero skips. Final Release solution build passed with zero warnings/errors. Canonical `Build-BinTracker.bat` then passed mechanical audit/restore/Debug build with zero warnings/errors and 279/279 UnitTests plus 480/480 IntegrationTests, zero failed/skipped. Normal schema17 activation, retained-database/operator acceptance, Batch #30 mutation and Restore/RemainReversed UI are outside this pass. Counts overlap and must not be summed.

## Task20F FIX1 corrected R2 logical correction/reversal activation — 14 September 2026

Task20F implements only frozen R2 under explicit native17 composition. Before its production editing, `Task20MutationActivationTests` failed all four existing R2 cases for the intended gaps: native Reversed-line physical preview returned eligible, and legacy `correct`, `reverse` and `whole-batch` commands appended alpha.8 artifacts. The accepted alpha.8/native mutation characterization filter (`Task20LogicalMutationSafetyTests`, all `MovementCorrectionWorkflowTests`, `MovementCorrectionSqliteTests`, `MovementCorrectionConcurrencyTests` and `MovementMutationExecutionSchema17Tests`) passed 100/100 with zero skips. Independent review then found that direct `ExecuteLogicalAsync` could bypass preview eligibility by embedding valid Restore/RemainReversed decisions. Before the R1 production correction, the new two-case real-service regression failed2/2 because both commands committed; no source-string or timing assertion was used.

The focused R2 class now proves schema16 legacy compatibility/dormant preview; stable root and permanent-line resolution from movement, root-original/native-output batch and root anchors; validated current values/state; preview-captured expected generation; complete correction/reversal generations and physical roles; current-pointer advance once; exact committed-result replay; changed-payload reuse conflict; deterministic stale-preview rejection with byte-for-byte unchanged persisted state; Active-only whole-root preview and direct execution; typed rejection of explicit Restore and RemainReversed bypass attempts with unchanged current pointer, movements, generations, operations, audits, physical outputs, legacy correction lines and complete database state; and typed rejection of all three legacy write routes before artifacts. The existing planner/writer remains the authority for complete generations, Restore/RemainReversed, idempotency, physical output and CAS; the preserved mixed-decision integration fixture directly proves the lower planner still represents its frozen result before proving the activation boundary rejects execution. No duplicate calculator or persistence path was added.

The retained future filter now discovers 37 ordinary unskipped cases: 28 pass and exactly nine remain intentional red. All original four R2 cases are green, along with the five new R2 facts including both direct-decision bypass cases; no R3, EF-membership or R7 case became green unexpectedly. Remaining failures are:

- R3 audit/review: `Native_operation_association_prevents_alpha8_detail_parsing_even_when_payload_matches_legacy_shape`; `Native_review_rejects_unhealthy_operation_audit_evidence_without_writing_review` for `missing-association` and `corrupt-operation`; `Native_reversal_root_id_collision_never_returns_another_roots_physical_evidence`.
- EF membership: `Loaded_schema17_batch_delete_does_not_nullify_tracked_immutable_member_identity`.
- R7 snapshots: `Replacement_comparison_previous_run_evidence_and_projection_share_one_snapshot`; `Customer_summary_visible_container_and_position_share_one_snapshot`; `Dashboard_attention_and_position_share_one_snapshot`; `Customer_search_visible_active_row_and_position_share_one_snapshot`.

These nine failures remain ordinary discovered tests and are not waived or filtered from the project. The canonical BAT/full-release gate remains suspended until the intentional-red boundary closes. Task20F FIX1 changes only the R2 activation-policy defect and necessary tests/docs; it includes no Task20E/R1 receipt change, R3/R7/EF implementation, normal WinForms/schema17 activation, product package, retained-database rehearsal or operator acceptance. Its external evidence retains the historical filename `BT-CODEX-20260914-20F-R1`; new run identifiers never reuse that ambiguous suffix. TEST REQUIRED: Targeted independent source/diff review, followed later by the complete canonical gate after remaining intentional reds close.

Task20F FIX1 validation: affected Services build and Release solution build pass with zero warnings/errors; focused bypass2/2, complete R2 9/9, accepted correction/reversal/native mutation100/100, schema16 correction/reversal compatibility54/54 and UnitTests279/279 pass with zero skips. Full IntegrationTests runs480 ordinary tests:471 pass and only the exact9 intentional futures above fail, with zero skips. The dedicated future filter independently reports28 pass/9 expected red across37. Mechanical audit passes with259 permanent IDs/27 Markdown files. Frozen R1–R4 equality, accepted Task20E/R1 production-file non-diff, normal schema16 dormancy checks and `git diff --check` pass. Counts overlap and must not be summed. BT-20F-FIX2 re-verifies these facts without production changes and records its final evidence in the current Documentation Audit entry.

## Historical Task20E R1 Single-entry activation — 14 September 2026

Task20E implements only frozen R1 under explicit schema17 composition. Before production editing, the existing Single/Task20 characterization and safety filter passed 24/24, the existing schema17 entry suite passed 18/18, and all seven original `Task20SingleActivationTests` cases failed for the frozen missing behavior: zero transaction projection calls, ignored projection/cancellation/overflow failures, wrapped integer overflow, recomputed retry result after later activity, and silent pre-receipt legacy replay. No fixture, compile, skip or unrelated failure was classified as expected red.

The deterministic persistence proof now covers one physical movement, one complete Initial root/link, one typed response receipt and one audit using the same in-transaction checked projected position; exact native retry returns the original receipt without another projection; migrated/pre-receipt retry returns `SingleMovementReplayUnavailableException` without duplicate, lineage rewrite or synthetic receipt. Separate failure cases prove full rollback for projection failure, cancellation, overflow, receipt failure after insert and audit SaveChanges failure. A postcommit interleaving proves no independent balance query is needed to construct the response. Schema16 characterization remains green and is not native17 authority.

Focused final results before the documentation-only reconciliation: combined R1 Single/legacy/characterization, schema17 entry and migration 108/108 PASS (R1/legacy/characterization35 plus entry/migration73); mutation execution 43/43 PASS; operational projection 57/57 PASS; Task20 coordinator/characterization/safety 83/83 PASS; existing multi-user idempotency 4/4 PASS; complete UnitTests 279/279 PASS. All reported runs had zero skips. The retained future filter runs 32 ordinary tests: all eleven current R1 Single tests and all eight Task20D startup tests pass, while these thirteen unrelated cases remain red for their intended missing production behavior:

- R2 mutation/preview: `Current_whole_batch_preview_blocks_a_native_reversed_line_until_explicit_decision_UI_exists`; `Enabled_schema17_rejects_legacy_commands_without_appending_alpha8_artifacts` for `correct`, `reverse` and `whole-batch`.
- R3 audit/review: `Native_operation_association_prevents_alpha8_detail_parsing_even_when_payload_matches_legacy_shape`; `Native_review_rejects_unhealthy_operation_audit_evidence_without_writing_review` for `missing-association` and `corrupt-operation`; `Native_reversal_root_id_collision_never_returns_another_roots_physical_evidence`.
- EF membership: `Loaded_schema17_batch_delete_does_not_nullify_tracked_immutable_member_identity`.
- R7 snapshots: `Replacement_comparison_previous_run_evidence_and_projection_share_one_snapshot`; `Customer_summary_visible_container_and_position_share_one_snapshot`; `Dashboard_attention_and_position_share_one_snapshot`; `Customer_search_visible_active_row_and_position_share_one_snapshot`.

Those thirteen failures are neither waived nor filtered from the project. Final Release solution build passes with0 warnings/errors; the mechanical audit passes with259 permanent IDs and27 Markdown files; frozen R1–R4 equality and `git diff --check` pass. The canonical BAT/full-release gate remains suspended until the intentional reds are implemented and green. Task20E includes no normal WinForms/schema17 activation, retained-database rehearsal, application package or Windows/operator acceptance. TEST REQUIRED: Targeted independent source/diff review, followed later by the complete canonical gate after the retained future boundary closes.

## Historical Task20D-R1 independent-review concurrency corrections — 14 September 2026

Independent review found two gaps in the original20D evidence: a Load/Fresh operation could return readiness for a later competing replacement after releasing publication ownership, and A13 only proved an entirely new retry call. These were defects, not accepted semantics.

The corrected A13 test holds the real creator at BootstrapReserved, observes the second call at BootstrapWaiting, releases the creator and awaits BOTH original calls. It asserts creator count1, same physical identity, native17 loser classification and one verified-backup manifest. Additional tests cancel the waiting call before creation without disturbing the owner, and prove a waiting call rejects the same zero-byte physical identity after interrupted creation rather than recreating it. Waiting uses one kernel mutex acquisition probe followed by a cancellation-aware WaitAny, with no polling or sleeps. Mutex acquisition/release stays on a dedicated worker to respect Windows thread affinity; the existing physical lease/pin remains database ownership authority after creation.

A15 deterministically pauses each Load/Fresh operation at ReplacementRuntimeTransition, after both publication leases are disposed. A second real coordinator Load publishes and validates a different identity with quantity11. The original call then fails IdentityChanged, never returns readiness, reports the actual new selected identity/schema17 and leaves the competitor's complete state unchanged. Separate Load/Fresh cancellation cases at that boundary retain truthful replacement publication and schema16/17 state. The expected identity is the NEW publication, not the discarded old target.

Focused before-correction A13/A15: 8/8 PASS characterized the weaker20D boundary. Corrected focused14/14 PASS; final Release integration354/354 and relevant unit68/68 PASS; coordinator/startup75/75 is included. Future28 remains8 GREEN/20 unchanged EXPECTED RED, zero skips/wrong reasons; Release solution build0 warnings/errors, audit/diff/frozen equality PASS. Exact filters and evidence are recorded in the R1 continuation and external handoff. These tests remain ordinary unskipped behavioral tests. No R1 receipt/R2/R3/R7/EF membership change or normal runtime activation is included.

## Task20D production foundation evidence — 13 September 2026 (historical; R1 supersedes concurrency proof)

The real Data coordinator now supplies A2/A3/A8–A11/A13–A15 lifecycle evidence under explicit isolated composition. Normal startup remains schema16/dormant; the coordinator does not install writers. The eight startup future tests use typed StartupDatabaseException outcomes; the existing normal-startup defect characterization is retained. No other future assertion was weakened or made green.

Final Release evidence: integration348/348 PASS, zero failed/skipped, comprising adjacent migration/lease/backup/source-identity/entry/mutation/projection and Task20 characterization/safety279, plus coordinator61 and startup activation8. The Task20 characterization/safety subset is23/23. Relevant unit developer-configuration/lineage-contract/current-root/planner tests68/68 PASS. Full retained future filter28: startup8 GREEN, Single7 RED, mutation4 RED, audit4 RED, EF membership1 RED, R7 snapshot4 RED; zero skipped or wrong-reason failures. All28 test names/outcomes and20 error messages mechanically equal the earlier same-session classification. These counts overlap; do not add the repeated eight startup cases as distinct coverage.

Release solution build passed with0 compiler/analyzer warnings and0 errors. Final TRX files under `%TEMP%/BT-CODEX-20260913-20D-results`: `20D-release-green-final.trx`, `20D-unit-final.trx`, `20D-release-future-final.trx`; build log `20D-solution-release.log`. Before production, migration/infrastructure/startup characterization82/82 passed and the eight startup futures failed at the intended rejection gaps. Earlier focused54/54, expanded69/69 and adjacent279/279 are historical incremental evidence superseded by the final Release run.

Behavioral lifecycle coverage includes native Initial/later generations without migration prerequisites; backup before first DDL; full persisted equivalence inside the migration write transaction; strict publication rollback; committed17 after postcommit/cancellation/validation/transition failures; final identity/schema/health reacquisition; retained runtime lease/pin; barrier-controlled competing bootstrap and interrupted bootstrap; pre16 progression; active-session replacement blocking; stable provider snapshot Load; staged invalid/future rejection; old-target preservation before swap and truthful new identity after swap. The original20D bootstrap test used actual OS ownership and a deterministic barrier, but only proved a separate caller retry after the losing call threw. Task20D-R1 above supersedes that incomplete A13 claim with same-call waiting/reclassification; adjacent infrastructure separately proves process lease exclusion. CHECK/index token quoting and boundaries are challenged with adversarial declarations, and base columns/types/nullability/PK/FK/uniqueness are inspected independently of row population.

Final review corrected unsafe post-swap-only validation of loaded native17, delimiter/token canonicalization, final source-verification placement, retained stage ownership, replacement publication reporting and overly broad health-fault translation. One development capability test initially dropped only one of two valid customer-code unique indexes; the final test removes both, preserving the requirement to accept equivalent uniqueness. All new/changed test bodies and production files were reviewed. No source-string/reflection-only test, broad exception acceptance, hidden skip or test-keyed production branch was introduced.

TEST REQUIRED: Targeted for independent Task20D review. No full-suite/BAT, retained-database rehearsal, Windows/operator acceptance, application package or runtime cutover is claimed. R1/R2/R3/R7, EF membership and later preview/receipt/detail contracts remain pending. The historical Task20C evidence below records its original all-red state and unavailable seams; coordinator unavailability is superseded only by this foundation.

## Historical Task20C evidence — 12 September 2026

### Corrective review pass — BT-CODEX-20260912-20C-R1, 13 September 2026

The seven independent-review corrections are documentation/tests only. R1 authority is validated operational projection -> authoritative committed-snapshot position -> BOTH response receipt and audit; neither receipt nor audit prose/JSON is balance/projection/lineage authority, and receipt is not audit-source authority. Universal retry wording now states the narrowly approved migrated/pre-receipt Single exception; Batch/logical mutation exact-result guarantees remain. BT-ARCH-013 stays IMPLEMENTED-STATIC for implemented command identity/duplicate prevention/conflict only; pending R1 receipt/replay behavior is mapped under PLANNED-V1 BT-CORR-026 and its decision record.

The migrated Single fixture now executes the actual schema16 `SaveSingleAsync` with dormant writers and the exact retry ClientOperationId. Before migration it asserts physical identity, customer/container/date/type/quantity/reference/null notes, Manual provenance, created identity/time and the service-produced successful MOVEMENT_RECORDED audit including payload, actor/session/device. Schema remains16 with no lineage/receipt tables. A separate green fixture test verifies migration retains the original audit and creates MigrationBaseline without native operations/physical outputs. The future retry test compares all persisted table values and structural declarations as well as artifact counts: no duplicate, new audit, lineage rewrite or invented receipt may survive. Audit is never used to derive a receipt. When receipt storage exists, strengthen the green fixture test with its actual per-command absence seam.

R7 compares complete result-affecting BEFORE and AFTER states. Dashboard includes returned/taken/outstanding/attention; customer search includes every visible row's ID/code/name/type/activity/position; summary includes customer identity and the complete ordered container/name/position list. Exclusion is accepted only by equality to the proven full AFTER result, never an early return on one missing row. Import success compares previous run ID/cutover/movement count, actual previous/proposed movement counts, changed-coordinate count and every coordinate's previous/proposed/difference quantities; its legitimate AFTER outcome is the established controlled stale previous-run rejection. File/actor metadata is not made an arithmetic requirement. Daily Print Pack is untouched.

For absent production error contracts, `Task20FailureBoundary` is a TRANSITIONAL behavioral/diagnostic assertion, not a permanent API: require failure, no misleading result/evidence and unchanged persisted state, then recognize the intended domain concepts without requiring a generic exception class or exact new message. Argument/programming, I/O/provider, cancellation, authorization and aggregate faults (including inner causes) cannot pass as the intended failure. Existing typed/frozen paths retain their exact failure enums or established diagnostics. Native detail permits controlled unsupported/integrity failure as well as existing no-detail output. These provisional semantic diagnostic checks MUST be replaced with exact typed result/error/code assertions when those production contracts are introduced; new contracts must not be designed to match these temporary strings. Arbitrary exceptions are unexpected failures.

Task20C originally used transitional DatabaseSetup-facing startup reds. Task20D retargets those eight cases to typed failures at the real Data coordinator and preserves the normal-runtime defect characterization. DatabaseSetup remains unchanged and is not a second activation authority. Final Task20 acceptance requires coordinator-level A2/A3/A8–A11/A13–A15 lifecycle tests plus the relevant structural/current-health/future/partial-state rejection paths. The tests remain ordinary, discovered and unskipped; the coordinator is production Data infrastructure used through explicit isolated composition.

Corrective evidence: baseline before edits 77/77 PASS; final baseline plus adjacent projection/partial-schema coverage 135/135 PASS; characterization/safety 23/23 PASS (the former22 plus the truthful legacy fixture proof); future classes 28/28 EXPECTED RED, no unexpected final failures or skips. R7 actual tuples: Dashboard BEFORE `(0,30,30,1)`, observed `(0,30,30,0)`, AFTER `(0,60,60,1)`; customer old active `PROJ-A`/`Projection A` row has observed11 instead of before7, AFTER exclusion; summary old Blue Bin row has observed11 instead of before7, AFTER complete list excludes Blue. Import previous effect11/proposed15/difference4 becomes mixed11/26/15 with run/count evidence unchanged (run1, counts2/2/2, one changed coordinate); AFTER is stale request. Build passes with zero compiler/analyzer warnings/errors. One development-only wrong exception-type assertion in the existing missing-decision safety test was corrected to its source-established diagnostic; it is not expected-red evidence. Exact TRX names/messages/commands are retained in the external handoff. The original20C run below is historical evidence; these corrective results supersede its test-quality assessment.

Existing entry/correction baseline: 77/77 passed. Final new characterization/safety: 22/22 passed (0 failed/skipped). Adjacent existing projection fixture plus partial-schema migration rejection: 58/58 passed (0 failed/skipped). Test-project Debug compilation and transitive Core/Data/Services compilation passed without compiler/analyzer warnings or errors; Release/full solution build and BAT were not run.

The 28 future tests failed at their intended behavioral assertions, with 0 unexpected failures in the final runs. These are **EXPECTED RED — missing approved Task20 production behavior**, not passing coverage:

| Explicit future class | Cases | Observed missing behavior |
|---|---:|---|
| `Task20SingleActivationTests` | 7 | Transaction projection calls 0 rather than 1; projection/cancellation/overflow injections ignored; integer overflow commits a wrapped result; retry returns 12 instead of original 7; migrated pre-receipt retry returns success rather than controlled unavailable outcome. |
| `Task20StartupActivationTests` | 8 | Existing initialization accepts missing unique index, wrong RESTRICT FK, weakened CHECK, Invalid root, missing current generation, unrooted ordinary evidence, future schema18 and partial schema16 shape. |
| `Task20MutationActivationTests` | 4 | Enabled17 still accepts legacy Correct/Reverse/whole-batch commands with no preview generation; physical preview reports a native reversed-line root eligible. |
| `Task20AuditActivationTests` | 4 | Native root ID routes to another root's physical evidence; legacy-shaped native payload enters alpha8 parser; missing association/corrupt operation does not block review. Healthy native Operator review remains a passing control. |
| `Task20MembershipActivationTests` | 1 | Removing a loaded batch nullifies the tracked member's physical batch ID. Separate loaded/unloaded persisted schema17 rollback controls pass. |
| `Task20SnapshotActivationTests` | 4 | Dashboard attention 0 instead of 1; customer/container visible position 11 instead of 7; Import comparison proposed net 26 instead of 15 after concurrent previous-run replacement. |

Run these classes only through explicit `FullyQualifiedName~<class>` filters during Task20C. Passing classes are `Task20SingleCharacterizationTests`, `Task20SingleSafetyTests`, `Task20StartupCharacterizationTests`, `Task20MembershipCharacterizationTests`, `Task20LogicalMutationSafetyTests`, `Task20AuditCharacterizationTests` and `Task20SnapshotCharacterizationTests`. The external handoff records exact individual results; CONTINUATION maps original A–F coverage and unavailable production seams. The passing cases include current defects and existing lower-level invariants, not implemented activation requirements.

Resolved development-only failures: incorrect fixture argument order, xUnit assertion analyzer guidance and a catch-variable name collision caused compile errors and were fixed in tests. An initial Import fixture lost its only projected position and did not demonstrate numeric mixing; tracing the calculation led to a stronger fixture with surviving ordinary activity. No production change or assertion weakening was used to claim the gap. Final failures are all intended red assertions. TEST REQUIRED: Targeted; coordinator/preview/receipt-specific proof gaps and later Windows/operator/retained-data/full-canonical acceptance remain outstanding.

## Structured-input fail-closed stress testing

Parsers, deserializers, importers, migration readers, recovery-manifest readers and structured persisted-input boundaries require adversarial malformed-input coverage appropriate to their actual format. Input must be fully accepted and validated or fail with a controlled/stable outcome and no partially accepted or persisted state. Relevant cases include truncation, missing/extra fields, duplicate keys or records, wrong types, unsupported enum values, invalid IDs/FKs/dates, numeric overflow/extremes, empty/null/whitespace edges, malformed JSON or worksheet/database graphs, inconsistent manifest/checksum metadata, and cancellation/failure during an operation. NaN/Infinity and other format-specific cases apply only where the boundary actually accepts those representations.

For schema 16 -> 17, the structured input is the persisted legacy database graph. Migration coverage therefore includes malformed correction/reversal ownership, cross-domain ImportRun relationships, invalid operation kinds/schema state, partial lineage artifacts, prerequisite tampering and transaction-stage failure injection. An undefined persisted enum value in the source schema is hostile/invalid input: it must not acquire meaning merely because a later schema allocates the same number. Every case must classify deterministically or fail closed without a partially committed schema 17.

## Logical-lineage implementation and acceptance gate

The following implementation-stage account is historical. Normal runtime was subsequently activated, Task20's bounded acceptance was completed, and schema18 is the current startup level; the separate outstanding BT-CORR-022 manual scope and release gates remain in the current register/checklist.

BT-CORR-018..033 is documentation-frozen. Dormant Core contracts, migration-safety infrastructure, schema-17 migration/postflight and a validation-gated CURRENT-root resolver exist under isolated tests. Resolver coverage exercises non-forgeable success construction, current membership/pointers, required current ledger ownership/roles/introductions, exact root-batch or null-single original membership, preserved ReadOnly reason, unique non-negative ordinals, nonprojectable statuses and undefined relevant enums. An unrelated historical-only link does not determine ordinary current projectability, while migration postflight remains globally strict. Ordinary resolution selects only `CurrentGenerationNumber` under one consistent read boundary; it does not scan full history. Normal startup remains schema 16 and production lineage authority is not activated or accepted.

Corrected dormant IMP-05 automated coverage exercises authoritative fact materialization, an infrastructure-internal materializer and non-forgeable trusted snapshots/plans, complete existing/plan-local result pointer shapes, explicit whole-root decisions for every Reversed line, mixed Corrected/Restored/RemainReversed results, no-op, every later-generation action, absent/clear/value normalization, exact AppliedFieldMask selection including selected-equal and override-free Restore, generic ImportRun/ExcelImport/Adjustment exclusion, separate authoritative business-date input, master-data activity, physical-output eligibility and predicate failures. IMP-05C adversarial unit and disposable-schema integration coverage corrupts each current reversal-pair fact independently: wrong/null `ReversesMovementId`, same direction, customer/container/quantity mismatch, non-Manual source, physical-batch or ImportRun membership, and future terminal/LastEffective/Active-effective dates. Positive RemainReversed, standalone Restore, whole-root Restore and mixed Corrected+Restored cases remain. Integration tests prove the materializer uses the validated current root and exact current persisted pair under one SQLite read transaction, ignores unrelated historical-only rows and performs no writes. The original IMP-05 pre-edit execution ordering was missed; IMP-05B recovery remains recorded truthfully, while IMP-05C ran the 37-test alpha.8 characterization before correction editing. Independent review approved the IMP-05 boundary.

IMP-06 integration coverage proves the persistence-boundary audit appender requires an active caller-owned transaction, leaves one new AuditEvent Added and unsaved, persists exactly once when the caller saves/commits, rolls back together with legitimate sibling state saved in the same transaction and rejects a missing transaction without tracking. A separate regression proves existing independent `AuditService.WriteAsync` still creates and saves its own event. Dormant schema-17 coverage proves unique structured legacy association (`Legacy_audit_mapping_requires_one_unique_complete_structured_match`), required audit column/index presence (`Schema_17_contains_required_tables_indexes_and_restrict_membership_fk`) and the RESTRICT operation FK plus duplicate-primary-audit rejection (`Audit_operation_association_is_restrict_foreign_key_and_unique`). The unified mutation writer now consumes this primitive only through explicit schema-17 composition; normal runtime and operator acceptance remain pending.

IMP-07 satisfied BT-REL-011 immediately before its first production edit with 17/17 `MovementEntryCharacterizationTests` passing, 0 failed/skipped. Its reviewed schema-17 integration class passes 18/18 and proves exact native Single/Batch generation zero; first-successful request-order ordinals; identical and reordered retries without rewrite/duplication; changed-payload conflicts; zero artifacts after authorization/master-data rejection; schema-16 and malformed-schema-17 fail-closed behavior before new physical persistence; rollback after physical, mid-lineage, post-lineage, null-introduction-link and audit failures; unchanged migrated Single/Batch `MigrationBaseline` retries; current-root resolution; and AlreadyComplete acceptance of native `Initial` roots. The complete migration class passes 55/55, the provider-neutral contract/current-root unit filter passes 31/31, and the adjacent integration filter passes 59/59, all with 0 failed/skipped. A release `dotnet build BinTracker.sln --no-restore` passed with 0 warnings/errors, and the mechanical audit plus `git diff --check` passed. This is targeted/adjacent automated and release-build evidence after independent source review, not the canonical BAT, retained-production-database rehearsal, runtime activation or Windows/operator acceptance.

Unified schema-17 mutation coverage exercises Correct, Reverse and Restore persistence; whole-root mixed decisions; exact persisted generation-line identity; canonical replay/idempotency and expected-generation CAS; operation/audit uniqueness; rollback/failure injection; optional physical output; target-root native audit-health isolation; and primary audit before/after business-state completeness. Deterministic injected SQLite busy/locked failures prove exhausted contention becomes PersistenceFailure rather than stale-generation or integrity failure. The canonical `Build-BinTracker.bat` passed source audit, restore and Debug build with 0 warnings/errors; 279/279 UnitTests and 259/259 IntegrationTests passed, totaling 538/538 with 0 failed/skipped. This does not prove retained-production-database rehearsal, runtime schema activation, projection/UI behavior, packaging or Windows/operator acceptance.

The dormant corrected-projection authority has 10 focused schema-17 integration tests covering Active, Reversed, repeated correction/current generation, mixed Active/Reversed, Restore, RemainReversed, ReadOnly projection with mutation still prohibited, Adjustment/ExcelImport union, PositionAsOf boundaries and signs, corrected-dimension/date relevance, relevant Invalid/incomplete failure, unexpected unrooted ordinary failure, provably disjoint corrupt-root isolation, unknown relevance and non-registration/schema-16 rejection. The adjacent schema-17 integration set passed 126/126, provider-neutral lineage/planner unit set 63/63 and unchanged alpha.8 correction/balance/report characterization set 68/68. Canonical `Build-BinTracker.bat` then passed audit/restore/build with 0 warnings/errors and 279/279 UnitTests plus 274/274 IntegrationTests, totaling 553/553 with 0 failed/skipped. This remains static/automated evidence only: no consumer cutover, retained-database rehearsal, package, UI/manual or operator acceptance occurred.

Import comparison/execution projection coverage proves corrected pre-cutover arithmetic where raw physical history differs, correction/reversal/restoration semantics, strict replacement cutover/later exclusion, prior ImportRun exclusion exactly once, Adjustment and ExcelImport inclusion exactly once, and persisted previous-run count/net separation. Execution coverage proves one transaction-participating `PositionAsOf(CutoverDate - 1 day)` call for replacement and one `PositionAsOf(DateOnly.MaxValue)` call for ordinary new import, preserving the accepted all-representable-dates baseline. Projection corruption and cancellation propagate with no persistence/raw fallback; the caller-owned serializable transaction spans eligibility, baseline, deletion and every import write. Schema-16 no-projection compatibility and the `DateOnly.MinValue` empty-domain case remain covered. This is dormant source/automated evidence, not runtime activation or operator acceptance.

Normal composition still supplies no-op initial-lineage and mutation writers and remains schema 16. Explicit isolated schema-17 composition alone exercises the SQLite writers; tests must continue proving that default writers perform no schema probe/query/write. Core construction validation remains provider-neutral, Services remains client-neutral authority, and Data owns SQLite mechanics. No PostgreSQL/API/web/mobile/handheld execution evidence is implied.

Windows acceptance retained Batch #30 and covered RemainReversed, Restore, mixed dates, repeated whole-root correction, selected/whole correction in both orders, later reversal/restoration, navigation from original/reversal/correction/restoration evidence and descendants without physical output, immutable physical Batch Detail, Movement History, Audit Detail, Administrator Review, Daily/Weekly/Monthly corrected operational activity and current/Outstanding positions at the DPI floor and larger effective workspace. Before using approximate display IDs #1080/#1081/#1082, the persisted Batch #30 movement/reversal relationships were verified read-only; those numbers were not treated as identity authority. Alpha.9.6 closed Restore/RemainReversed and bounded Items 2–5, alpha.9.7 closed Items 6–7, and alpha.9.10 closed Item 8 with explicit human Windows/display evidence.

### Completed bounded Task20 acceptance inventory

1. **BT-CORR-033 transactional/concurrency acceptance — PASS (automated/static):** the previously mapped root-wide races, exact retry/lost-response behavior, migration quarantine and every-stage failure injection are now combined with direct import-collision proof. `Import_replacement_delete_collision_preserves_prior_cutover_and_all_evidence` uses the real schema17 import service to commit the prior ImportRun/movements/audit, persists a valid quarantined lineage FK to one import-owned movement, invokes the real `ReplacePreviousCutover` path and proves the constraint failure rolls back the whole replacement. The prior run/current-cutover pointer, all prior movements, lineage reference and completion audit remain; no replacement run/movement/success audit or partial artifact remains; `integrity_check` and `foreign_key_check` pass. Its corrected exact run passed 1/1; the smallest adjacent collision/success/preflight filter passed 3/3 with zero failed/skipped. The first exact run rejected the delete as required but failed only because the test expected SQLite extended code 787 while this provider returned constraint subtype 1811; the stable constraint-class and persisted-state assertions replace that non-contractual expectation. Broader Windows/report/detail acceptance below remains pending and does not change the permanent broad-row status.
2. **Batch #30 mutation sequence — PASS (Windows plus read-only verification):** from the accepted generation-2 checkpoint, Windows evidence proved Correct Entire Batch then Correct Selected, mixed-date whole-root rejection, Correct Selected then Correct Entire Batch, repeated whole-root correction, later mixed Active/Reversed state, later Restore and post-Restore current-state reacquisition. Final read-only verification passed at rehearsal SHA-256 `2BF06AF1952C3E0A2F92F8DA54E72BFDF2265D8D503737362BFAE1B11F2DD821`, schema17, integrity/FKs and 510 movements (+10). Root #23 was Active at generation 7 with exactly two permanent lines: generation 3 Blue Corrected/Yellow CarriedForward; generation 4 Blue CarriedForward/Yellow Corrected; generation 5 both Corrected with physical output Batch #32 (#1093/#1095); generation 6 Blue Active/Yellow Reversed through #1096; and generation 7 Blue Active/Yellow Restored through #1097. Operations #13–#17 and five successful primary audits were complete; no root #23 operation followed #17, proving the follow-on correction Cancel wrote nothing. The isolated item-2 rehearsal/evidence were preserved and normal `database.json` configuration was restored.
3. **Physical-anchor and real multi-window behavior — PASS (Windows plus read-only verification):** Windows entry through lineage-output Batch #31 resolved the same logical root and the real two-window stale/conflict path produced exactly one successful operation (#18). Stale Window B wrote no operation, audit or physical output. Final read-only verification passed at SHA-256 `0E49595BFF6D7705B46607D235F5502BFA3A6EDA14FE2B54053B272FF00FF46D`, schema17, integrity/FKs and 514 movements. Root #23 was Active at generation 8 with current movements #1099/#1101; the physical-output relationships remained Batch #31→generation 2, Batch #32→generation 5 and Batch #33→generation 8. The isolated final evidence is preserved at `C:\Users\jackm\AppData\Local\Temp\BinTracker-alpha9.6-item3-final-20260930-164044`, and normal `database.json` configuration was restored.
4. **Forensic navigation/detail — PASS (Windows plus read-only verification):** Movement History navigation from original, reversal, correction and restoration evidence passed, including no-output selected correction operation #13/generation 2→3; immutable physical Batch #30 detail passed; and Audit Detail passed for reversal #16/G5→G6, restoration #17/G6→G7 and whole-root correction #18/G7→G8/output Batch #33. The final verifier passed schema17 integrity/FKs with 514 movements through #1101, root #23 Active at generation 8, no later operation/generation/output, immutable Batch #30 originals and audit/ledger agreement. Two independent malformed copies of healthy item-3 SHA-256 `0E49595BFF6D7705B46607D235F5502BFA3A6EDA14FE2B54053B272FF00FF46D` changed only legacy audit #473's structured lineage to missing or duplicated tuples; both displayed the exact controlled no-detail warning, opened no detail and produced no observer-visible write. The malformed evidence remains preserved and normal database configuration was restored.
5. **Administrator review and authorization — PASS (Windows, service-boundary and read-only verification):** Operator `jack` created native correction audit #578/root #29/operation #19 and reversal audit #579/root #30/operation #20. Administrator reminder and `Needs review` showed exactly those two already-effective changes and deterministic oldest selection; authoritative detail passed before review. Reviewing #578 then #579 persisted reviewer/time, reduced pending 2→1→0 and removed the persistent reminder only at zero. Acknowledgements #582→#578 and #583→#579 were non-reviewable, attributed to `admin`, and routed to the same lineage/review metadata. Operator UI exposed no Administrator controls. A malformed copy with acknowledgement #582 `EntityId=999999` displayed `Authoritative movement-change lineage could not be resolved uniquely. No detail was shown.`, opened no detail and left the continuously open observer/database state unchanged. Direct current-service probes on a disposable copy denied all four Audit Trail/review/detail methods to Operator and Viewer with exact `UnauthorizedAccessException`/`Administrator access is required.`; duplicate Administrator review of #578 returned the exact established `InvalidOperationException` with no SQL/hash change. Final healthy SHA-256 `4C1EF88D7BECE6D9B1131760142255E66D61107CF97C26B073DD0F5899ED7921` passed schema17 integrity/FKs with 584 audits, 20 operations, 519 movements, 40 generations, 201 generation lines, 246 ledger links, three physical outputs and zero pending reviews. Normal `database.json` configuration was restored.
6. **Corrected operational reporting — PASS (Windows plus read-only verification):** Daily 04/10/2026 showed only the three corrected operational Blue Bin rows with 1 OUT / 3 IN; historical Daily 25/08/2026 remained Blue OUT 4 plus Yellow OUT 1 (5 OUT / 0 IN), while 28/08/2026 and 30/09/2026 had no leakage from the corrected historical root. Weekly Daily Detail for 28/09/2026–04/10/2026 showed three rows, 1 OUT / 3 IN / Net -2; Weekly Overview showed TEST / Blue Bin with the same totals; Monthly October 2026 through 06/10/2026 showed the same totals, and August multi-row data separately proved numeric monthly sorting. PositionAsOf was Blue 10 OUT, Yellow 1 CREDIT, Small 3 CREDIT on 03/10; Blue 8 OUT, Yellow 1 CREDIT, Small 3 CREDIT on both 04/10 and 06/10. Customer Current Position for TEST matched Blue 8 OUT, Yellow 1 CREDIT, Small 3 CREDIT and customer Net 4 OUT. Outstanding filters returned only Blue for Outstanding, Yellow plus Small for Credits, and all three for All non-zero; signed numeric sort ordered Blue 8 OUT, Yellow 1 CREDIT, Small 3 CREDIT. Initial Daily, Weekly Daily Detail, Weekly Overview, Monthly and Outstanding CSV exports succeeded and audits #592–596 matched those five exports/timestamps. Final alpha.9.7 proof explicitly sorted Daily by Quantity descending then Direction ascending; the visible and exported order was IN 2, IN 1, OUT 1. Audit #599 `DAILY_MOVEMENTS_CSV_EXPORTED` recorded the leaf filename, `3 row(s)`, `Date=04/10/2026`, `Customer search=test`, `Container=Blue Bin`, `Direction=All directions`, `Source=All sources`, `Opening adjustments=Excluded` and `Notes=Excluded`, with no absolute path. The clean read-only observer found no `data_version`, audit, movement, operation or lineage-count change; domain counts were unchanged and integrity/FKs passed. Normal `database.json` configuration was restored to `C:\Users\jackm\AppData\Local\BinTracker\BinTracker.db`; the disposable Item-6 database and manifest remain preserved. This is bounded `IMPLEMENTED-ACCEPTED` evidence for item 6 only; it does not promote broad BT-CORR-033 or BT-HIST-008/009.
7. **Real preview/print — PASS / `IMPLEMENTED-ACCEPTED` (bounded Windows/operator evidence):** the disposable retained fixture `C:\Users\jackm\AppData\Local\BinTracker-Retained-Rehearsal\BT-20-alpha9.7-item7-pdf-preview-print-20261008-092626\BinTracker-item7-pdf-preview-print.db`, its `pdfs` directory and `C:\Users\jackm\AppData\Local\BinTracker-Retained-Rehearsal\BT-20-alpha9.7-item7-active.json` remain preserved. The Item-6 source was hash-checked before the disposable copy was used; non-audit domain counts remained unchanged, SQLite integrity and foreign keys passed, and `database.json` was restored byte-for-byte to `Data Source=C:\Users\jackm\AppData\Local\BinTracker\BinTracker.db;Cache=Shared`.

   - **Daily Movements:** 04/10/2026, customer `test`, Blue Bin, all directions/sources, opening adjustments and notes excluded. The current-grid Quantity-descending then Direction-ascending order rendered `IN 2`, `IN 1`, `OUT 1`, totaling 1 OUT / 3 IN. The landscape PDF was readable, complete, numbered and free of clipping/overlap. Audit #602 was `DAILY_MOVEMENTS_REPORT_GENERATED`, EntityId `2026-10-04`, with `Daily Movements PDF generated for 04/10/2026: 3 row(s), 1 OUT, 3 IN.`
   - **Weekly Movements — Daily Detail:** selected 04/10/2026 resolved to 28/09/2026–04/10/2026 with customer `test`, Blue Bin, all sources, opening adjustments and notes excluded. It rendered three 04/10 rows (`IN 1`, `IN 2`, `OUT 1`) and 1 OUT / 3 IN / Net -2. Visual inspection passed. Audit #603 was `WEEKLY_MOVEMENTS_REPORT_GENERATED`, EntityId `2026-09-28:2026-10-04`, with `Weekly Movements PDF generated for 28/09/2026 - 04/10/2026: 3 row(s), 1 OUT, 3 IN, view daily detail.`
   - **Weekly Movements — Weekly Overview:** the same range/filters rendered exactly one grouped row, `TEST / test / Blue Bin / OUT 1 / IN 3 / Net -2`; its header correctly summarized three underlying movement rows / 1 OUT / 3 IN / Net -2. Visual inspection passed. Audit #604 was `WEEKLY_MOVEMENTS_REPORT_GENERATED`, EntityId `2026-09-28:2026-10-04`, with `Weekly Movements PDF generated for 28/09/2026 - 04/10/2026: 3 row(s), 1 OUT, 3 IN, view weekly overview.` The audit/header count is the underlying movement-row count; the one rendered row is the grouped summary and is not a defect.
   - **Monthly Summary:** October 2026, customer `test`, Blue Bin, all sources and opening adjustments excluded rendered exactly `TEST / test / Blue Bin / 1 OUT / 3 IN / Net -2`. Visual inspection passed. The PDF correctly showed 01/10/2026–31/10/2026 with activity through 08/10/2026, the current business/current date during acceptance; Monthly has no selectable day cutoff, so this supersedes the stale Item-7 preparation expectation of 06/10 and is not a defect. Audit #605 was `MONTHLY_SUMMARY_REPORT_GENERATED`, EntityId `2026-10`, with `Monthly Summary PDF generated for October 2026: 1 row(s), 1 OUT, 3 IN, Net -2.`
   - **Outstanding Containers:** as-of 04/10/2026, customer `test`, all containers, All non-zero, inactive customers excluded and signed Position descending rendered exactly Blue Bin 8 OUT (last movement 04/10/2026), Yellow Bin 1 CREDIT (26/08/2026), Small Bin 3 CREDIT (23/08/2026), totaling one outstanding and two credit positions. Visual inspection passed: readable, unclipped, Page 1 of 1. Audit #606 was `OUTSTANDING_REPORT_GENERATED`, EntityId `2026-10-04`, with `Outstanding Containers PDF generated as at 04/10/2026: 3 position row(s).` The existing PDF audit contract does not require the active balance-filter token; the earlier observer expectation was too strict.
   - **Daily Print Pack:** 04/10/2026 rendered Outstanding Summary first (76 positive positions: Blue Bin 74 / 497 OUT, Yellow Bin 2 / 123 OUT, total 620 OUT) and Movement Detail second (exactly three TEST Blue Bin operational rows: `IN 1`, `IN 2`, `OUT 1`, totals 1 OUT / 3 IN, opening adjustments excluded). Pages, continuation/headings/tables/totals/footers and section order were readable with no clipping or truncated rows. A real Windows PDF viewer Print dialog opened with all pages present, uncropped content, both sections printable, printer selection and Print/Cancel controls; the operator cancelled and no physical paper was required. Audit #607 was `DAILY_PRINT_PACK_GENERATED`, EntityId `2026-10-04`, with `Daily Print Pack generated for 04/10/2026: 76 outstanding row(s), 3 movement row(s), 1 OUT, 3 IN.`

   Exactly the six report-generation audits #602–#607 constitute Item-7 evidence; login #601 and logout #608 do not. The preserved PDF SHA-256/file pairs are: `A857EE15B5DC990155D8B9A926740FA1959BAD37BF02C2856D8CF0F1DCD640F1` / `BinTracker_Daily_Movements_20261004.pdf`; `265247B1D3CA2D81DE138118B038E61C4EA811AF326BCF32AAAEC8EC02CB140E` / `BinTracker_Daily_Print_Pack_20261004.pdf`; `73600842BB03DE27F7872F756E6D0130CBBF845FDA0BF4ABD07AB6D10A65938D` / `BinTracker_Monthly_Summary_202610.pdf`; `464576091E4E2CA618E8C75546CB5DBA6A1CA8EF1197DCD2005658148BC933CD` / `BinTracker_Outstanding_20261004.pdf`; `796716B2EEA2DEE8C20F28C382BA5BAC584B04C635213357FDBCBFE24E213B7F` / `BinTracker_Weekly_Movements_20260928_20261004_Detail.pdf`; `00E5420B54900225717091AC37A5742B5247CDFEE30EEACADF55009DC7ACE70E` / `BinTracker_Weekly_Movements_20260928_20261004_Overview.pdf`. This closes only bounded Task20 Item 7; it does not promote broad BT-CORR-033 or BT-HIST-008/009.
8. **Required display matrix — PASS / `IMPLEMENTED-ACCEPTED`:** Windows 11 at 1920x1080/150% with maximized MainForm/default dialogs passed every required correction/history/report/detail/review surface. A separate Windows PC at 1920x1080/100% supplied the substantially larger effective workspace and passed the same matrix. Movement History remained compact and used surplus width sensibly; the disposition Date showed full `28/08/2026`; Correct Entire Saved Batch remained usable; report and audit layouts remained clean; native reversal root #30 / operation #20 detail rendered fully; and physical Batch #30 Detail showed #1080/#1081 with full dates and readable business fields. Final read-only integrity/FK checks passed with the domain counts listed in the acceptance-closure section above.

## Multi-user readiness regression

SQLite integration tests exercise retry identity, different-payload rejection, stale-edit rejection, current-cutover ownership and schema migration. They protect provider-neutral semantics but are not evidence of PostgreSQL/API execution; that requires a real fixture.

BinTracker permanently uses three automated-test projects with distinct responsibilities.

## Unit tests

`tests/BinTracker.UnitTests`

Provider- and UI-independent Core, Services, domain and business-rule tests belong here. Coverage includes customer identity, balances, import planning/reconciliation, Market Floor rules/layout policy and other non-database logic.

## Integration tests

`tests/BinTracker.IntegrationTests`

Data, SQLite, persistence, service-integration, schema and transaction tests belong here. Database-backed coverage includes schema upgrades, movement/balance behaviour and transactional importer behaviour, including transaction-boundary failure injection, relational ImportRunId provenance, and same-cutover replacement preserving same-day/later Manual activity outside the corrected baseline.

## WinForms tests

`tests/BinTracker.WinForms.Tests`

Deterministic presentation-specific state and orchestration that legitimately belongs to the WinForms layer and can be tested without real operator interaction belongs here. This may include extracted presentation-state, event-order, selection and refresh policy when that policy properly belongs to WinForms.

This project must not become a second business, domain or data authority, and it must not duplicate service or data tests merely because a WinForms caller exists. It must not move business rules out of Core/Services merely to make them testable.

WinForms automated tests are not a substitute for real Windows operator acceptance where behaviour depends on actual controls, modal interaction, focus/navigation, DPI/layout, rendering or usability.

## Regression rule

When a real defect is found:

1. reproduce it with an automated test where practical;
2. fix the defect;
3. keep the regression test permanently.

## Current high-value gaps

- broader production-scale/custom workbook fixtures without private business data;
- Release-build acceptance;
- stress coverage for high-density Market Floor days.

## Local validation

Run:

```powershell
.\Build-BinTracker.bat
```

A local candidate is valid only when restore, build and automated tests all succeed with zero warnings.

Alpha.21 additionally pins SDK 10.0.404 and commits every project dependency lock. The governed security gate must complete locked restore, prove the exact seven expected project/framework pairs through machine-readable package inventory, obtain machine-readable NuGet advisory data for those same seven projects with zero vulnerability findings and a reported online source, and complete a Release build with the SDK recommended security-category analyzers enabled as errors. Missing, partial, duplicate, malformed or unexpected scanner identities fail closed; the supported SDK's legitimate project-only zero-vulnerability result remains valid after the companion inventory establishes framework coverage. The broader `All` diagnostic run is review evidence, not a release policy silently satisfied by suppressions. Unreachable advisory sources are a blocking unavailable result, never a scan pass. Packaging must emit and verify the external ZIP SHA-256 manifest; checksum integrity does not authenticate a publisher or substitute for a real signing decision.


## UI/business workflow acceptance

Automated integration coverage verifies that a changed workbook preflight supplied with the cutover date returns `RequiresReplacement = true`. Manual UI acceptance must additionally prove that Step 4 uses that state to show **Replace / Correct** before execution.


Correction regression coverage includes the real smoke-test shape: changing one Blue OUT quantity from 1 to 2 must produce exactly one changed customer/container position with a +1 difference.


Import Run history service integration coverage verifies replacement-chain lookup, linked movement detail and Administrator-only access. The WinForms history screen requires manual UI acceptance because this release changes UI.


Replacement integration coverage verifies `CorrectionChangesJson` is persisted by execution. Import History integration coverage verifies the stored snapshot is parsed and exposes previous/corrected/difference values.

Normal-cutover reconciliation coverage verifies `OpeningReconciliationChangesJson` persists every non-zero approved opening adjustment plus every explicitly verified missing-B/Fwd decision (including zero), and that Import History exposes previous BinTracker position, Excel B/Fwd/target, adjustment and verified source/reason tooltip. NULL means the historical build did not capture this provenance; `[]` means capture occurred and there were no non-zero adjustments or verified-opening decisions.


The current UI smoke pass includes Import History readability at the operator's DPI plus Customer and Container Types unsaved-change **Save / Discard / Cancel** behaviour. These are manual acceptance checks because they depend on WinForms focus/navigation and layout.


Customer dirty-state protection requires full manual UI acceptance because selection, search/filter events, main-page navigation, logout and FormClosing are WinForms event-order behaviours. Container Types prompt wording and Import History no-wrap metadata are included in the same UI smoke pass.

## Manual testing policy

Every candidate build must be classified explicitly:

- **UI changed → Full smoke test.**
- **Business logic changed → Targeted smoke test** covering the affected workflow/calculation.
- **UI + business logic changed → Full smoke test**, with special attention to the affected logic.
- **Pure internal/refactor → Automated tests** unless a specific operational risk warrants manual verification.
- **Reports/printing changed → Real preview/print test** of the affected report.
- **Importer changed → Real-workbook test** when the behaviour depends on the production workbook/operator flow.

The release response should state `TEST REQUIRED: None / Targeted / Full` and list the exact checks.

## Documentation/audit policy

Every meaningful implementation pass must reconcile the current implementation against:

- `docs/Roadmap.md`;
- `docs/RoadmapCoverageMatrix.md`;
- `KNOWN-ISSUES.md`;
- `TECH-DEBT.md`;
- `TEST-CHECKLIST.md`;
- `docs/FunctionalSpecification.md`;
- `docs/BusinessRules.md`;
- relevant feature docs;
- `docs/RELEASE-NOTES.md`;
- `docs/CHANGELOG.md`.

Completed work is closed/removed from active lists; superseded statements are deleted rather than allowed to contradict current state. Historical release detail belongs in the changelog.

## Conversation-to-requirements reconciliation

Periodically compare the repository plan against the original product requirements and accepted operator decisions so requirements raised during bug-fixing do not disappear merely because they were not initially added to the roadmap.

## Historical reporting coverage

`OutstandingReportSqliteTests` verifies:

- future movements do not leak into an earlier As-of-Date result;
- OUT/IN produce the correct signed position;
- configured Container Types remain separate;
- credits are hidden by default and optionally included;
- customer/container/inactive filters work.

Because alpha.20.0 adds Reports UI, manual acceptance is a **Full smoke test** under the project testing policy.


Outstanding reporting regression coverage also checks customer/container adjacency so a multi-container customer is not visually split into separate large container blocks.


## Report launcher UI acceptance

The report launcher architecture is manually verified because integrated main-workspace page ownership/navigation is WinForms UI behaviour. Outstanding report calculation remains covered independently by SQLite integration tests.


Integrated-report UI acceptance includes a laptop-sized display and a larger desktop/27-inch monitor resolution. Verify filters/actions remain visible and the dataset expands with available client space.


## Compile-time dependency wiring

When a WinForms form/service constructor gains a required dependency, audit **all construction sites** in the solution. A build failure caused by a stale constructor call is a regression in dependency wiring and should be fixed before any runtime smoke test.


## Report action layout

Detailed report pages use a two-row control layout when necessary: filters on the first row and report actions on a dedicated second row. At supported DPI/resolutions, button labels must remain fully visible; wrapping may move whole controls but must never hide part of the action row.


## Interactive report sort/print acceptance

For Outstanding Containers:

- Position numeric sort must order by signed numeric balance, not formatted display text (`9`, `8`, `72`, `7` is invalid numeric descending order).
- Sort by Type/Code/Customer/Container should continue to use ordinary text ordering.
- Generate PDF / Generate & Open must preserve the grid's current displayed row order.


CSV preserves the grid's current displayed row order in the same way as PDF. After sorting Position, Type, Customer, Code or Container, exported CSV rows must appear in that order.


## Daily Movements coverage

`DailyMovementsReportSqliteTests` verifies:

- only the selected MovementDate is returned;
- opening adjustments are excluded by default and included only explicitly;
- OUT/IN totals are correct;
- customer/container/direction/source filters work.

Manual UI acceptance verifies responsive layout, Today/Yesterday, numeric Quantity sorting, and PDF/CSV visible-order consistency.


Daily Movements UI acceptance also verifies:

- the literal `Generate & Open` label is visible (ampersand is not consumed as a mnemonic);
- `All directions` is fully readable in the Direction selector;
- Include notes in exports off omits Notes from both PDF and CSV;
- Include notes in exports on adds the Notes column to both PDF and CSV;
- the denser default PDF layout does not reduce operational readability.


Daily Movements source-control acceptance verifies that Opening Adjustment is not present in the Source selector and is controlled solely by **Include opening adjustments**.


The three-row Daily Movements control layout is manually verified at production DPI: filter wrapping and option text must not push the action row beneath the summary/results area.


## Weekly Movements coverage

`WeeklyMovementsReportSqliteTests` verifies Monday-Sunday boundaries, exclusion of opening adjustments, OUT/IN/net totals, summary aggregation and customer/container/source filters.

Manual acceptance verifies This Week/Last Week, responsive layout, Detail/Summary tabs, numeric sorting and CSV visible-order behaviour.


## Weekly Overview export acceptance

- Daily Detail lists each movement row.
- Weekly Overview aggregates Customer + Container Type across the full Monday-Sunday week.
- Example validation: 45 OUT and 45 IN for the same customer/container appears as `OUT 45 / IN 45 / Net 0`.
- PDF and CSV export whichever tab is selected and preserve the current sort of that tab.
- One **Include notes in exports** option controls both PDF and CSV for Daily Detail and is disabled on Weekly Overview.
- `Generate & Open` visibly includes the literal ampersand.


## Weekly future-date/container-filter acceptance

- Date picker cannot select later than today.
- Service queried with a future date clamps to the current week.
- Future-dated movement rows are excluded.
- If the current week has future calendar days, the UI/PDF says activity is through today rather than implying future days had zero movements.
- Container filter is populated from configured Container Types and therefore includes Yellow/Bulk/etc. even when a type has no current outstanding balance.
- Inactive historical container types remain filterable and display `(inactive)`.
- One Include notes in exports option controls both PDF and CSV.


## Daily future-date acceptance

- Daily Movements date picker cannot select later than today.
- A future date supplied directly to the service is clamped to today.
- Future-dated movement rows are not returned by Daily Movements.


## Test visibility boundary

Integration tests should verify public behaviour through registered interfaces and returned results. They should not depend on internal concrete service classes merely to reuse helper methods; duplicate a tiny expected-value calculation in the test when that better preserves the implementation boundary.


## Build audit acceptance gate

Before packaging every candidate:

- enumerate all Markdown files;
- reconcile current-state docs against actual implementation;
- compare Roadmap against Roadmap Coverage Matrix;
- reconcile version references with `Directory.Build.props`;
- confirm Known Issues contains real current limitations only;
- confirm Tech Debt contains unresolved engineering debt rather than already-fixed defects;
- confirm Functional Specification / Business Rules describe current behaviour;
- confirm Test Checklist includes the new candidate's acceptance requirement;
- preserve superseded historical behaviour only in CHANGELOG;
- record the audit in `docs/DocumentationAudit.md`.

Failure of this audit blocks packaging in the same way as a failed automated test.


## Movement History coverage

- Open Movement History from Reports and confirm it replaces the main content area at full size rather than opening a floating window. Navigate away and back; confirm one clean page instance and all filters/actions remain functional.
- At the normal maximized production width, confirm predictable columns are compact, Customer/Status/Notes use the available remainder, ordinary values are readable and no unnecessary horizontal scrollbar appears.
- Resize narrower and confirm useful minimum widths are retained before horizontal scrolling appears. Confirm rows stay single-height at supported DPI settings.
- Confirm IN uses a restrained green badge, OUT a restrained red badge, and both reversed originals and reversal rows use amber/orange Status badges. Select each row type and confirm badge and row text remain readable.
- Hover long/truncated Status and Notes values and confirm the full text tooltip. Confirm derived Status wording and persisted ledger Notes are unchanged.
- Apply a customer filter resolving to exactly one customer and confirm PDF and CSV suggested filenames use its sanitized stable code. Confirm empty/unfiltered and multi-customer results use the generic filename.

`MovementHistoryReportSqliteTests` verifies:

- inclusive date-range boundaries;
- default exclusion of Opening Adjustments;
- OUT/IN/net totals;
- customer/container/direction/source filtering;
- future-date clamping;
- reversed-range normalization.

Manual acceptance verifies responsive layout, Last 7 Days / Last 30 Days / This Month shortcuts, authoritative Container Type choices, typed Date/Quantity sorting and PDF/CSV visible-order consistency.

Movement History identity acceptance additionally verifies that the displayed/exported Movement ID is the persisted identifier used by correction/reversal, remains paired with the correct row after filtering and sorting, sorts numerically (for example 2 before 10), and participates in Shift+click multi-column sorting without changing selection semantics.

Required DPI smoke configuration: **Windows 11, 1920x1080, 150% Windows scaling**. Movement History must show the full Movement ID header and Entered by column without normal-case horizontal scrolling; Status/Notes alone may wrap with auto-height. Correct Entire Batch must keep heading/context/fields/reason/actions visible, show no form/content scrollbar for a two-line batch, and scroll only the movement list for a genuinely long batch. Also confirm the substantially larger primary production display is not degraded. This is a manual visual gate; build/unit success does not prove it.


## Interactive report refresh acceptance

For Outstanding Containers, Daily Movements, Weekly Movements and Movement History:

- Run Report button is absent.
- Changing date/dropdown/result-affecting checkbox filters refreshes results.
- Typing a Customer does not query on each character.
- Pressing Enter in Customer applies the search.
- Shortcut buttons still refresh immediately.
- Export/PDF continues to use the resulting on-screen dataset/order.


## Report wrapped-layout/customer-cue acceptance

- Weekly Movements at laptop width may wrap filters, but all shortcut/PDF/CSV buttons remain fully visible.
- Outstanding, Daily, Weekly and Movement History visibly explain that Customer search applies on Enter.
- Customer Enter continues to refresh exactly once.
- Live dropdown/date/checkbox behaviour remains unchanged.
- BinTracker executable/window icon uses the supplied product icon and the sidebar displays the supplied product logo without dominating the navigation.


## Weekly wrapped-control layout regression

Weekly Movements controls must remain fully visible when the filter row wraps at laptop width/DPI scaling. The filter/options/action area must contribute its true preferred height before the summary/grid rows are laid out. Test with the Source filter wrapped to a second line and verify all action buttons are fully visible.


## Application icon/branding acceptance

- Launch BinTracker and verify Login shows the BinTracker icon in its title bar and taskbar before authentication.
- Verify Main, integrated report surfaces, Import/Admin and other dialog Forms use the same icon.
- Verify the left navigation shows the BinTracker product logo beside the BinTracker wordmark.
- Verify no form fails to open if icon extraction unexpectedly fails.


## Sidebar wordmark clipping regression

- Verify the full `BinTracker` wordmark is visible at the standard laptop resolution/DPI.
- Verify logo and wordmark remain vertically aligned.
- Verify the wider sidebar does not cause navigation labels or main content to clip.
- Verify logo still reads cleanly against the navy background.


## Customer Statement generate/open workflow

- Select a customer and open Customer Statement.
- Confirm From/To cannot be moved beyond today.
- Confirm an invalid From/To range is rejected.
- Confirm **Generate PDF** prompts for a PDF location and saves a valid statement.
- Confirm **Generate & Open** does not prompt for a save location and opens the generated PDF in the Windows default PDF application.
- From the opened PDF viewer, confirm the statement can be printed normally.
- Confirm the generated statement still uses the selected customer and selected period.


## Customer Statement Reports launcher

- Open Reports → Customer Statement.
- Confirm typing Customer text does not search on each keystroke; Enter applies the search.
- Confirm Include inactive refreshes the customer list.
- Confirm double-click and Customer Statement button launch the same period/generation workflow used from Customers.
- Confirm Generate PDF / Generate & Open results are identical regardless of whether the workflow was entered from Customers or Reports.


## Customer Statement owner compile boundary

The shared Customer Statement workflow accepts `IWin32Window` as its owner. Callers must explicitly provide a compatible `IWin32Window`; do not use `FindForm() ?? this` where the operands have different concrete types (`Form` and `UserControl`).


## Monthly Summary coverage

`MonthlySummaryReportSqliteTests` verifies:

- inclusive calendar-month boundaries;
- default exclusion of Opening Adjustments;
- OUT / IN / Net calculations;
- customer/container/source filtering;
- future-month clamping to the current month and activity-through-today semantics.

Manual acceptance verifies This Month / Last Month shortcuts, authoritative Container Type choices, live filter behaviour, Customer-on-Enter search, numeric sorting and PDF/CSV visible-order consistency.


## CSV export audit coverage

Manually export CSV from Outstanding Containers, Daily Movements, Weekly Movements (both views), Movement History and Monthly Summary. Confirm each successful export creates its report-specific `*_CSV_EXPORTED` AuditEvent with filename, row count and relevant report/filter context.


## Build tooling resilience

Build acceptance includes running `Build-BinTracker.bat` repeatedly from a normal Windows developer shell.

Verify:
- the header reports the actually resolved compatible installed SDK (10.0.401 in the accepted alpha.15 operator evidence);
- stale build-server shutdown does not block the build;
- restore/build/test complete with MSBuild server/node reuse disabled;
- the build no longer intermittently reports MSB4242 SDK Resolver Failure / worker node shutdown under normal use;
- the project continues targeting net8.0/net8.0-windows without requiring an uninstalled restrictive SDK pin.


## Build script failure-path regression

For build-tooling changes, verify both success and failure paths:

- normal build reports the installed/resolved SDK and completes successfully;
- a deliberately invalid solution/project argument returns `BUILD FAILED`;
- restore failure stops immediately and does not continue to build/test;
- build failure stops immediately and does not continue to tests;
- test failure returns `BUILD FAILED`;
- the script must never print `BUILD SUCCESSFUL` after any failed dotnet command.


## Historical stale global.json self-heal regression

This obsolete alpha.23.3/23.4.1 deletion behaviour is superseded by the exact SDK 10.0.404 pin. Current verification must fail closed on missing or incompatible `global.json` and must not delete it. Restore/build/test failures must still report BUILD FAILED and never BUILD SUCCESSFUL.


## Daily Print Pack acceptance

Task 19 review correction retains the deterministic behavior tests and adds reflection tests against the compiled contracts: both public report interfaces expose only their normal `QueryAsync(query, CancellationToken)` returning typed results, while snapshot participants and implementations are internal with explicit private method implementations. Integration wrappers participate through test-only friend access; ordinary report fakes implement only the public query contract. These architecture checks supplement, not replace, the snapshot/interleaving/ownership behavioral tests.

Task BT-CODEX-20260910-19 satisfied characterization-before-change: the existing pack, Outstanding, Daily, complete projection/consumer and alpha.8 correction workflow filter passed 100/100 before production editing; strengthened pack-section/PDF/audit characterization passed 6/6. A separate deterministic expected-behavior regression then failed against unchanged production code with Outstanding 7 / Detail 11 after a committed correction between reads.

Dormant schema-17 tests now capture the actual delegated results supplied to PDF generation. They interleave committed correction, reversal and restoration on separate connections while the pack's read transaction stays open, verify both sections retain the before-state, then verify a fresh pack sees the after-state. Customer code/name/type/activity and container name/order updates exercise the same metadata boundary; active-only Outstanding and historical Daily inclusion remain distinct accepted filters. No sleeps or timing-dependent scheduling are used. Relevant corruption, second-projection failure, pre/mid-read cancellation, unsupported participants and transaction/connection ownership are covered. Schema-16 compatibility, accepted filters/order/totals/date clamping and PDF/audit tests remain required. These tests do not constitute real preview/print or Windows acceptance.

- Reports inline Market Floor and Daily Print Pack date pickers cannot select a future date.
- Daily Print Pack Outstanding Summary is calculated as at the selected date.
- Movement Detail contains physical movements only; Opening Adjustments are excluded.
- Generate PDF and Generate & Open produce one readable two-section PDF.
- `DAILY_PRINT_PACK_GENERATED` is written exactly once per generated pack.
- Real preview/print validation is required before the Reporting milestone closes.

## Mechanical audit regression

Run `Audit-BinTracker.ps1` and confirm it rejects a deliberately stale README/current Release Notes/Roadmap baseline, missing or incompatible pinned `global.json`, or mismatched Version/InformationalVersion, and passes after reconciliation.


## Requirements register audit regression

- Confirm every table requirement ID in `docs/RequirementsAcceptanceRegister.md` is unique.
- Confirm Scope/Status values are from the approved register enums.
- Remove or duplicate a required ID in a temporary copy and confirm `Audit-BinTracker.ps1` fails.
- Introduce a known stale phrase (old SDK pin, stale importer remaining item, separate Run Report expectation) and confirm the audit fails.


## Reports landing-page redesign acceptance

Verify the approved alpha.24 Reports mock-up implementation:

- Quick Reports shows exactly two prominent side-by-side cards: Market Floor Sheet and Daily Print Pack.
- Quick Report cards use the approved report icons, Date selector, Generate PDF and blue Generate & Open action.
- Explore Reports is 3 columns × 2 rows at normal desktop width and contains the six approved report cards.
- Every Explore Reports card uses the approved icon artwork and Open → footer action.
- Report cards open the accepted integrated main-workspace report pages; no report business/export behavior is duplicated or replaced.
- Reports header subtitle reads `Generate operational sheets and explore detailed reports.`
- Normal maximized 1080p desktop must not show a Reports landing-page scrollbar.
- Generate PDF must show its document icon; Generate & Open must stay on one line; every Explore Open button must render the full word `Open` without clipping.
- Test at 100%, 125% and 150% Windows display scaling.
- Verify Containers appears immediately below Customers in the left navigation for every signed-in role; non-admin users receive a clearly read-only view and Settings does not duplicate Container Types administration.

## Movement correction/reversal authorization regression

Integration coverage must verify Operator/Admin ordinary-reversal authorization for Manual and Batch movements, Viewer denial, generic-workflow denial for Opening Adjustment and Excel Import rows, immutable original/reversal linkage, double-reversal protection and reversal-of-reversal protection. Manual Windows acceptance verifies role-based action visibility and the sensitive-source operator messaging.

Correction coverage additionally verifies every editable field, wrong-date day/week/month semantics, persisted whole-batch date/direction replacement, all-or-nothing conflict behavior, database-enforced reverse/correct exclusion, payload-aware retries, Operator review state, audited acknowledgement, migration backfill and authoritative MovementBatch detail. UI/dialog/DPI and real multi-window interaction remain Windows/operator acceptance.
- Correction reporting regression must cover quantity, wrong-date, direction, customer and container changes across effective Daily/Weekly/Monthly totals, customer recent movements, statements and Market Floor; immutable Movement History must retain and distinguish original/neutraliser/replacement, and ordinary reversal visibility must remain unchanged.

Audit Trail review Windows/regression acceptance must prove the complete sequence: Operator correction/reversal; persisted review requirement; later Administrator login and one consolidated notification; visibly discoverable `Needs review` row through the review-state display/filter; selection enabling **Mark Selected Reviewed**; successful acknowledgement; transition to `Reviewed`; persisted reviewer/UTC time; visible acknowledgement audit event; and rejected/disabled duplicate acknowledgement.

Persistent-reminder acceptance (BT-AUD-013) must additionally prove Administrator-only visibility across main navigation, accurate initial and refreshed outstanding counts, direct routing to the pending Audit Trail set, persistence until the last review is acknowledged, automatic disappearance at zero, retention of the existing login popup and no approval/blocking effect. Contract tests should cover presentation-independent review state/count/navigation separately from WinForms rendering; future WinUI 3 uses the same contract.

Movement-change detail acceptance must verify exact original/neutraliser/replacement lineage, actor/time/reason, field-accurate before/after differences and persisted batch IDs, including exclusion of unchanged/unrelated rows and fail-closed identity. An exact single-event review acknowledgement must open the same referenced lineage with reviewer/time, remain non-reviewable, and reject missing/invalid references. Esc hierarchy remains BT-AUD-010/014.

Selection-state acceptance must verify **Mark Selected Reviewed** is disabled for no selection, Administrator corrections/reversals, login/logout, report generation, customer/container/import events, already-reviewed rows and every other non-reviewable event. Viewer and Operator must fail unauthorized Administrator review attempts at the service boundary regardless of UI visibility.

Audit detail acceptance must verify **View Batch Detail** is disabled for no selection and non-batch events and enabled for an event with authoritative persisted MovementBatch detail. Existing detail contents remain authoritative; contextual ImportRun and correction-lineage routes are future tracked behavior and are not part of the current implementation claim.
