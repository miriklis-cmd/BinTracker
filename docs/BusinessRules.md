# BinTracker Business Rules

## Concurrent command identity

Task20 R1–R4 are frozen verbatim in `docs/Architecture.md` (12 September 2026). For activated-schema17 Single Entry, the immutable typed command-response receipt records movement/command identity, captured authoritative business date and the signed resulting position from the validated post-lineage caller transaction. BOTH the receipt and audit record that same authoritative projection position; the audit does not obtain it from the receipt. Any failure rolls back the complete attempt. The receipt is command-response evidence only, never current-balance, projection, lineage-state, report or audit-source authority. Audit prose/JSON is never balance or result authority. Exact retry returns this receipt despite later activity. An identical migrated/pre-receipt command creates no duplicate or lineage rewrite but returns a specific controlled legacy replay result unavailable outcome when the original response cannot truthfully be recovered; this is the approved compatibility exception, not permission to invent a receipt or parse audit prose.

Activated correction/reversal uses logical mutation authority and preview-captured generation only. All-Active whole-root date/direction correction remains available; any Reversed line blocks direct correction. Supplying decisions inside the blocked Correct+WholeRoot command does not make it executable. The UI separately requires Restore or Remain Reversed for every current reversed line, sends all Restore choices through one existing atomic Restore mutation, leaves retained lines unchanged, re-previews authoritative state and continues correction only when the fresh root is all-Active. Cancellation and all-RemainReversed create no artifact. Review validates affected native operation/audit health through authoritative entity/operation identity.

Normal activated schema17 composition uses the Task20F R2 boundary. A preview resolves the stable root and permanent logical lines from persisted identity, exposes the validated current state and captures `ExpectedGeneration`; execution uses that value unchanged. The execution boundary applies the Active-only whole-root policy to the already-materialized trusted snapshot before planning, without another query or state calculator. The three alpha.8 correction/reversal write routes fail with a typed controlled outcome before writing. Explicit schema16 compatibility composition keeps the accepted alpha.8 behavior. This adds no second planner, current-state calculation or lineage authority.

A physical batch selected for whole-root correction is an anchor, not logical identity. The original `RootMovementBatchId` and a lineage-native `LogicalMovementPhysicalOutput` may each resolve to the same stable root only through authoritative persisted relationships. Zero, multiple, malformed or cross-root associations fail closed; the selected output batch never becomes the root identity and execution still uses the fresh current generation and current effective lines.

The BT-20-P1/FIX1 safety boundaries are inherited by normal activated runtime. Native correction/reversal detail and review use the complete persisted audit-to-operation request/generation/root shape and validate affected-root audit health; any partial or contradictory native shape fails closed instead of downgrading to alpha.8, while a migrated legacy operation with no native envelope remains eligible for the legacy path. Native detail projects that validated operation's root, generations, permanent lines, state/action/masks, source and transformation ledger evidence; native identifiers never enter alpha.8 physical-ID or payload reconstruction. A loaded immutable movement/batch membership is not nulled by EF before the schema17 database rejects deletion. Import comparison, Dashboard, customer search and customer summary combine result-affecting evidence/metadata and operational position through the existing provider-consistent snapshot authority. Schema16 compatibility behavior remains available only to explicit fixtures/tools that deliberately omit activated authorities.

Single Entry, Batch Entry, reversal and import treat `ClientOperationId` as command identity. Exact canonical replay returns the original persisted result where truthful persisted result evidence exists; reusing the ID with a different payload is rejected. The sole approved Task20 R1 exception is a migrated/pre-receipt Single: recognize identical command identity, create no duplicate, rewrite no lineage and return controlled legacy-replay-result-unavailable instead of fabricating missing historical response numbers. Batch and logical mutation exact-result replay guarantees are unchanged. Normal schema17 Single uses the Task20E typed receipt; explicit schema16 compatibility Single retains the legacy calculation. Database uniqueness remains authoritative under races. Container Type names use normalized `NameKey`, and only one current ImportRun owns a cutover date.

This document records application behaviour independently of implementation details.

## Customers

- Customer codes are unique case-insensitively.
- Customer codes retain the established trim plus invariant-uppercase behavior and may contain accepted Unicode operational text; they are not authentication identities and are not compatibility-normalized or transliterated. Customer code/name/contact/phone/mobile/email/address/notes maxima are respectively 50/200/150/50/50/200/500/2000 UTF-16 code units and are rejected before persistence when exceeded.
- Positive balances mean the customer owes containers.
- Negative balances mean CREDIT.
- Historical records remain valid when customers are deactivated.

## Container Types

- Container names and short codes retain the established trim behavior; short/system codes retain invariant-uppercase behavior and accepted Unicode letters/digits. No compatibility normalization, transliteration or retained-data rewrite is applied.
- Container name/short code/system code/description/notes/dashboard-colour maxima are respectively 100/30/50/500/2000/50 UTF-16 code units and are rejected before persistence when exceeded.

- Container Types are master data.
- Display Order controls operational selection ordering.
- System Code is a stable internal identifier and does not change after creation.
- A type referenced by movement history is preserved; deactivate it rather than deleting its history.
- Dashboard Colour is presentation metadata and does not describe the physical colour of the container.
- Special Floor Report Container determines whether the type appears in the separate special-container section.

## Movements

- OUT increases the customer position.
- IN decreases the customer position.
- Single Entry saves one manual movement.
- Batch Entry saves its movements atomically.
- Movement History derives reversal status from relational linkage without editing the original movement Notes. Already-reversed originals and reversal rows cannot offer the Reverse action; service/database enforcement remains authoritative.

## Market Floor Sheet

- Blue Bin is the standard/default floor bin and is implicit on the printed floor sheet.
- Non-standard regular bins (for example Yellow) are shown explicitly and are never aggregated into Blue.
- `IsSpecialFloorReportContainer` determines which configured container types appear in Special Containers.
- Cash/COD credits remain in the Cash/COD area.
- Account credits appear in the separate CREDIT area.
- Import `Adjustment` movements contribute to B/Fwd/opening position, not physical daily OUT/IN.
- Front and reverse pages adapt typography/spacing to the actual rendered row load and target exactly two physical A4 pages.
- The report is operationally read from around 4am, so use the largest type that safely fits.

## Business Information

- Business Information is administrator-maintained master data.
- Project documentation remains business-neutral.
- Default Report Header overrides Trading Name for report headings.
- Trading Name overrides Business Name for display/report identity when no explicit report header exists.
- Business Information changes are audited.

## Audit

Important security, master-data and movement changes create audit events.

## Legacy import cutover

- Legacy spreadsheets may contain only B/Fwd plus one day's IN/OUT.
- B/Fwd represents opening position, not a physical movement that occurred on the cutover day.
- Cutover-day IN/OUT are retained as real movements.
- The workbook's Total is validation data and must not be imported as a second balance.
- Total must reconcile as `B/Fwd + OUT - IN`; mismatches require review.


## Import Correction

- Same-cutover correction reconstructs the workbook position from legitimate movement history strictly before the cutover date.
- Movements linked to the previous ImportRun are excluded/replaced.
- Manual/Batch activity on the cutover date or later is subsequent real activity and remains on top of the corrected imported position.


- Correction must be visible before execution: when same-cutover replacement is required, Step 4 presents Replace / Correct and the comparison before any write attempt.


- Import correction comparison identity is Customer + configured Container Type. Legacy tokens/display labels do not define separate balances.


- Import Run history is read-only. Import history is provenance/audit evidence, not an editable operational ledger.


- Correction differences are immutable provenance. Store the resolved Customer + Container Type change snapshot on the corrected ImportRun before removing the previous run's generated rows.
- Under normal activated schema17 composition, execution calculates that baseline in its caller-owned serializable transaction. Replacement uses corrected truth strictly before cutover and excludes the selected previous ImportRun once; ordinary new import retains its all-representable-dates whole-ledger baseline. Projection failure or cancellation cannot fall back to raw history or leave an Import write. Explicit schema16 compatibility composition retains its legacy calculation.


- Unsaved Container Type edits must never be silently discarded when the operator selects another type, starts a new type, or closes the editor.
- Existing-customer Import decisions: **Accept match** confirms the automatically proposed BinTracker customer; **Override match** records an explicit choice of a different existing customer.


- Unsaved Customer edits must never be silently discarded. The operator must explicitly Save, Discard or Cancel before leaving the edited customer/workflow.
- Unsaved-change dialog buttons must describe the actual action: **Save / Discard / Cancel**.

## Historical balances

- Historical outstanding position is derived from the immutable movement ledger as of the requested date; a separate daily snapshot table is not required merely to answer historical balances.
- Daily/Weekly/Monthly reporting must preserve Container Type separation.

## Batch Entry

- Successful Add to Batch clears Customer, Quantity, Reference, Notes and the customer-position preview, then returns focus to Customer entry. Movement Date, Batch Type and Container Type intentionally carry forward for rapid entry.
- Esc is state-based: cancel draft-line edit and clear its editor; otherwise clear only the current unsaved entry; otherwise leave Batch Entry for Dashboard. Existing draft lines are retained in all three cases, and Dashboard navigation state must stay synchronised.
- Draft lines/date/direction persist to an atomic owner-specific LocalApplicationData recovery envelope carrying the authenticated stable user ID, one durable Batch Entry `ClientOperationId` and a monotonic storage revision. Only that exact owner may see, Continue, Save or Discard it; username/display-name equality, role and Administrator status never transfer ownership. Logout detaches rather than transfers the draft. Missing, invalid, ambiguous or legacy-ownerless ownership fails closed and preserves evidence without assigning it.
- After normal close, process restart, crash or power loss, BinTracker explicitly offers the owner Continue Batch / Save Batch / Discard Batch (in that visual order) rather than silently resuming. Discard is destructive and confirmed. Successful Save Batch, Clear Batch and confirmed Discard atomically replace recoverable content with a payload-free revisioned cleared tombstone for that owner; the tombstone is a concurrency fence, not unsaved work. Draft ownership never replaces the independent operational-role check for committing a batch.
- Recovery rejects rather than truncates malformed or over-budget state before UI/business use. The v1 local adapter bounds an envelope to 16 MiB, 10,000 lines and JSON depth 8, validates exact required fields/identities/revision/state/enums/checked totals, publishes through a unique durable temporary sibling under exclusive same-owner publication ownership, rejects stale expected revisions and quarantines corrupt/legacy evidence with collision-resistant no-overwrite identity. Save and clear are one compare-and-swap sequence: accepted clear cannot be followed by a stale save, and a stale clear cannot remove a newer accepted save.
- A logical draft retains its persisted `ClientOperationId` across edits, restart, ambiguous execution and cleanup failure. Both normal and recovered Save submit that identity. Database exact replay returns the original committed batch without duplicate movements or audit; changed-payload reuse is rejected. Only accepted clear/discard starts a genuine new draft with a new identity.
- In Edit mode, Enter from Quantity/Reference/Notes updates the selected draft row rather than adding another row. Successful Update or Remove clears the editor and returns to Add to Batch mode; deleting the final row must not leave stale edit state.

## Communications

- Email and SMS are independently optional. Both means two separately eligible submissions and never automatic substitution from a blocked/failed channel to another channel. A business-wide Email/SMS/Both/No reminders default applies only when a new customer is created; saved customer preferences are never rewritten by a later default change. Intentionally disabled and configured-but-needs-attention are distinct states.
- Automatic eligibility includes account and Cash/COD customers on the same basis. Inactive status alone does not disqualify a customer. A positive corrected authoritative outstanding balance in any Container Type qualifies; credits in other types never offset it. The default schedule is Friday at 1 pm in the configured business timezone, includes Friday movements, has no ageing threshold and requires approval. Supported modes are Manual only, Scheduled with approval and Fully automatic; a missed scheduled start always goes to review.
- The complete eligible set is refreshed before approval or automatic dispatch, then each message's eligibility, destination and rendered content is revalidated immediately before provider submission. There is no arbitrary per-run customer exclusion. An affected approved message is held for fresh approval when recipient, destination, channel, sender or non-zero balance changes; a customer-status change that changes rendered SMS wording/template selection holds the affected SMS for fresh approval. New eligible messages also require approval. Zero/ineligible messages are skipped with the reason, and unchanged eligible messages may proceed under existing approval.
- Customer automatic opt-out prevents automatic reminders. An authorised one-off may override that automatic opt-out only after resolving unsaved customer edits, loading saved authoritative data, previewing and explicitly confirming; channel opt-outs and provider suppression still apply.
- Business-owned email accounts may use Gmail API, Microsoft Graph, secure SMTP or None. SMS may use Texto or None. Email starts with a three-second pacing baseline and one active submission per mailbox, subject to provider backoff. Provider capability, credential and recovery details remain implementation prerequisites rather than inferred behavior.
- Durable evidence distinguishes provider Accepted, downstream Delivered, definite Failed and outcome-unknown Uncertain. Only definite temporary failures are retryable. Uncertain attempts remain held for reconciliation. An interrupted run may resume its safe remainder on the same business day while still authorised; a later-day remainder requires review. Unresolved cycles cannot overlap and provider submission identity must prevent duplicates.
- Cancellation is state-dependent and confirmed. It stops only the safe unsent remainder and preserves accepted/delivered/failed/uncertain evidence already obtained.
- The diagnosed historical Cancelled revision-3 run may be opened read-only only when saved revisions 1 and 2 plus the exact successful 2→3 cancellation receipt/audit shape are present and mutually consistent. Its stored revision remains 3 and the current snapshot, counts, approval state, preview and actions are explicitly unavailable; revision 2 must never substitute for revision 3. Separately identified intact historical revisions, previews and approvals remain readable. Active runs and missing-current-revision shapes with absent, additional or conflicting evidence fail closed. Schema19's historical content fingerprint did not bind its balance enumerable, including credits or snapshot names, so no write-recovery service or reconstructed target revision is authorised.
- Weekly email contains the itemised outstanding balance by Container Type in the body, with no PDF or link in v1. Final wording is deferred; example text is not an accepted template.
- An Administrator may send a fixed, clearly marked, customer-data-free Settings test to one explicitly entered operator-controlled destination only after confirming the exact channel, sender and destination. Saving or connecting never sends. Google authorization uses OpenID `openid email` identity plus only the Gmail `gmail.send` permission and requires the verified account email to equal the configured primary sender before credential publication. Test attempts have their own durable command identity and append-only audit ownership rather than fabricated customer/run/revision evidence. Cancellable pacing and final Administrator revalidation occur before the persisted Submitting transition, which remains the atomic ownership claim before provider access. Unexpected gateway exceptions use fixed diagnostics and preserve unknown acceptance. After interruption it is shown as outcome unknown and blocks that channel until a current Administrator explicitly acknowledges it; acknowledgement preserves evidence, cannot displace an active owner, sends nothing and never implies delivery. Concurrent or replayed commands submit at most once. Provider Accepted is not Delivered; definite Failed and outcome-unknown Uncertain remain distinct, and uncertainty is never automatically retried. None, incomplete or unverified configuration cannot submit and channels never fall back to one another. Provider secrets remain outside SQLite/audit/logs in Windows Credential Manager, scoped to the installation and active physical database environment. Fresh/copy/restored/replaced database identities require reconnection, and a new connection identity invalidates prior confirmations even when the sender is unchanged.
- Inactive customers use distinct factual SMS wording for scheduled and authorised one-off messages. Exact SMS copy is pending; no separate inactive-customer email template is inferred.
- Administrators may prepare, view and approve runs and initiate one-offs. Operators may view runs and history; their permissions to prepare manual runs and approve scheduled runs are independent, default on and the manual-run permission also controls one-off initiation. Viewers have no send or approval authority, and this contract infers no additional Viewer read permission. Every one-off uses saved authoritative customer data and requires preview and explicit confirmation. Automatic-reminder opt-out alone does not block an authorised one-off; channel opt-out and provider suppression still block that channel.
- Runs and history are shared business records. Initiator/creator identity is attribution only and neither grants exclusive authority nor prevents another currently authorised user continuing. Each command uses one freshly revalidated persisted account/capability snapshot; missing or malformed Operator permission evidence fails closed. Role/status/lock or Communications-permission changes advance the account authorization revision. Earlier approvals are preserved, but an unsent message needs a fresh decision when its approving authority revision is no longer valid.
- A fresh authorised approval may bind exactly the same message/content fingerprint as an earlier now-non-executable decision. Both immutable decisions remain visible; exact command retry must replay by durable operation identity without duplicating the newer decision. Approval content uniqueness must never suppress that fresh approval.
- One unresolved scheduled/automatic cycle owns its business/schedule scope across dates. Same-cycle duplication is rejected separately, different-date overlap is still rejected, and only a valid terminal transition atomically releases the active scope. Manual and one-off runs retain distinct identities outside that guard.

## Central database

- The permanent boundary is multiple desktop/web/phone/other clients through authenticated BinTracker application/API contracts to a provider-specific Data implementation. SQLite is current; PostgreSQL is a likely future central provider, but another suitable SQL provider must be possible without rewriting business semantics. Remote clients never connect directly to the database or receive its credentials.
- Production business operations assume concurrent authenticated users. Request user/client identity is scoped to the operation; it is never shared process-wide on a server.
- Business dates use the configured business timezone and audit timestamps use an injected UTC clock, never implicit server-local time.
- Database constraints are authoritative for concurrent invariants. A losing request receives a stable business result, and retryable remote commands require idempotency identity before the API is enabled.
- Core owns provider-neutral domain semantics, lineage rules, immutable contracts and business invariants. Services owns provider-neutral/client-neutral application workflows and may internally use the shared provider-neutral EF model, EF/LINQ and `IDbContextFactory<BinTrackerDbContext>` under the existing BT-ARCH-004 Services/Data boundary.
- Application-facing/public service contracts expose only intent, stable IDs, DTOs/results and appropriate cancellation/context abstractions; they must not expose EF Core, `BinTrackerDbContext`, database connections/transactions, provider selection, credentials, local-file assumptions or presentation-specific behavior.
- Data owns provider configuration, schema/migrations, backup/recovery, provider-specific SQL and database-specific transaction/locking/storage mechanics. SQLite-specific PRAGMAs, locking assumptions, raw SQL and provider quirks remain in Data and must never define business semantics. Do not create a generic repository merely to hide EF.
- WinForms owns presentation only. Future web/phone/other clients consume the same application semantics without knowing or caring which database provider is underneath.
- Task-19 internal Services snapshot-participant interfaces may continue using `BinTrackerDbContext` as non-client-facing internal composition under BT-ARCH-004. This boundary clarification does not reopen the shared-snapshot implementation without a concrete defect.
- Remote import/export contracts carry content/streams and metadata, not a client path such as `C:\\...`. The current SQLite desktop adapter may continue using local paths until central deployment exists.

## As-of-date reporting

- “As of” means the position at the end of the selected movement date: include movements dated on or before that date and exclude later movements.
- Positive positions are outstanding; negative positions are credit.
- Container types are never combined when calculating historical positions.
- Inactive customers remain part of historical truth and may be included in historical reporting.
- Outstanding Containers derives both signed position and last movement date from the validated corrected-authoritative projection at the selected cutoff. A correction moved to an earlier `MovementDate` enters the position on that earlier date, and that authoritative activity date supplies `LastMovementDate`; correction bookkeeping dates do not replace it. The report has no direct raw-ledger fallback.


## Outstanding report presentation

- Outstanding report default ordering is Customer → configured Container Type display order so multiple container positions for one customer remain together.


## Report catalogue navigation

- Market Floor Sheet remains the first/inline operational report.
- Detailed reports use integrated main-workspace pages so filters, tables and export/print actions have full working space. Movement History uses the same host and also provides operational correction/reversal actions.
- “Today” is a shortcut inside the relevant report page, not a separate report.


## Interactive report sorting and printing

- Undefined report-filter enum values are invalid input and fail closed; they must never be represented as a truthful empty report. Quantity, balance, net and running-total arithmetic uses checked operations at existing `int` contracts and fails closed on overflow rather than wrapping.
- Interactive report columns must sort according to their underlying data type. Numeric positions/quantities sort numerically, never lexicographically by formatted text.
- Outstanding Containers PDF generation is a printable snapshot of the current on-screen dataset and therefore follows the operator's current grid row order/sort.
- Changing grid sort order is presentation only; it does not modify movement history, balances or stored report data.


## Interactive report export ordering

- Outstanding Containers CSV export follows the operator's current displayed grid order/sort, the same as PDF generation.
- PDF and CSV therefore represent the current on-screen dataset ordering; neither export changes authoritative movement/balance data.


## Daily movement reporting

- Daily Movements reports authoritative operational activity by `MovementDate`. Normal schema17 runtime uses validated current-generation projection so correction/restoration bookkeeping cannot inflate totals; explicit schema16 compatibility retains alpha.8 effective-movement suppression.
- Opening Adjustment rows are not physical daily movements and are excluded by default; the operator can explicitly include them for investigation.
- Today and Yesterday are shortcuts that set the report date and rerun the same report logic.
- Numeric Quantity sorting uses the underlying integer quantity.
- PDF and CSV preserve the current displayed grid order/sort.


## Daily Movements export notes

- Daily export notes are opt-in because free-text notes can materially increase PDF width/page count and add unnecessary CSV detail.
- When Include notes in exports is off, Notes remain visible on-screen but are omitted from both PDF and CSV.
- When enabled, PDF and CSV both add a Notes column; PDF uses a slightly denser layout to retain readability.


## Daily Movements source/adjustment controls

- The Source filter intentionally excludes Opening Adjustment. It represents normal entry origin: Single Entry, Batch Entry or Excel Import.
- Opening adjustments are controlled only by the separate **Include opening adjustments** checkbox.
- With the checkbox off, adjustment rows are excluded regardless of other filters.
- With the checkbox on and Source = All sources, adjustment rows may appear alongside physical movement rows and are clearly identified by Source.


## Daily Movements UI layout

- Daily Movements layout has no business-data effect: moving filters/options/actions between visual rows does not change query, balance, PDF or CSV semantics.


## Weekly movement reporting

- Operational weeks run Monday through Sunday.
- Weekly net movement is OUT minus IN; it is movement for the week, not the customer's outstanding balance.
- Opening adjustments are excluded by default because they are position-establishing adjustments rather than ordinary corrected operational activity.
- Weekly summary remains separated by Customer and Container Type.


## Weekly detail versus overview

- Weekly Movements contains two views rather than separate reports.
- **Daily Detail** shows individual movement rows across the selected Monday-Sunday week.
- **Weekly Overview** aggregates the selected week's activity by Customer + Container Type.
- Weekly Overview shows total OUT, total IN and Net (OUT minus IN). Example: if CLAMMS takes 45 Yellow Bins and returns 45 Yellow Bins in the week, the overview shows `45 OUT`, `45 IN`, `Net 0`.
- PDF and CSV export the currently selected view and preserve that view's current grid order.
- **Include notes in exports** applies to Daily Detail PDF/CSV only because Weekly Overview contains aggregated rows rather than individual movement notes.


## Weekly report date limits

- Weekly Movements is an actual-history report, not a forecasting report.
- The selected date cannot be later than today.
- The report service also defensively clamps a future selected date to today.
- For the current Monday-Sunday week, the displayed week remains the calendar week but movement data stops at today; future days are never interpreted as zero activity.
- Future/predictive reporting belongs to later forecasting/analytics work, not Weekly Movements.

## Report container filters

- Container selectors are populated from configured BinTracker Container Types master data, not from whichever types happen to have a non-zero current outstanding balance.
- Active and inactive configured container types are available so historical reports can still filter a type that has since been deactivated.
- Inactive types are explicitly labelled `(inactive)`.


## Daily report date limits

- Daily Movements is actual-history reporting, not forecasting.
- The selected date cannot be later than today.
- The service defensively clamps a future requested date to today so future-dated movement rows cannot leak into Daily Movements.


## Business branding

- Current generated-report identity is textual: Default Report Header, otherwise Trading Name, otherwise Business Name, otherwise `BinTracker`.
- Logo support is not implemented yet.
- Future logo/email/report branding must use one authoritative Business Information branding configuration rather than format-specific identity settings.


## Movement History reporting

- Movement History is actual historical movement reporting, not forecasting.
- Movement History is an integrated full-size main-application page rather than a floating report window.
- Movement ID is the persisted `BinMovement` identifier used by correction/reversal/audit references. It is displayed after Date, sorts as a number, remains attached to the typed row during filtering/multi-column sorting, and is included in PDF/CSV history exports; no synthetic row number is substituted.
- Predictable structured columns remain compact. Customer, Status and Notes share remaining width responsively; readable minimums are preserved and horizontal scrolling is allowed only when the host becomes too narrow.
- Rows remain single-height. Direction is presented with restrained green IN/red OUT badges; reversal status uses amber/orange. Badge/status presentation never changes ledger Notes or authoritative correction state.
- Truncated Status and Notes cells expose their complete displayed text through tooltips.
- PDF and CSV use the same suggested filename rule: an applied customer filter that resolves the displayed report to exactly one CustomerId adds its Windows-sanitized stable customer code; otherwise naming remains generic.
- Correct Entire Batch keeps its action band outside the scrollable content area so long batch previews or DPI scaling cannot make Cancel or final confirmation inaccessible.
- Date ranges are inclusive and cannot extend past today.
- Opening adjustments are excluded by default because they are not physical activity.
- Historical Container Type filtering includes inactive configured types because old movement rows remain legitimate history.
- OUT/IN/net are movement totals for the selected range, not outstanding balances.
- PDF/CSV use the current displayed row order and one shared Notes export option.


## Interactive report refresh behaviour

- Interactive report pages do not require a separate Run Report button.
- Date pickers, dropdown filters and result-affecting checkboxes refresh the report when changed.
- Free-text Customer search does **not** query on every keystroke; pressing Enter applies the customer filter.
- Shortcut buttons such as Today, Yesterday, This Week, Last Week, Last 7 Days, Last 30 Days and This Month apply their date selection and refresh immediately.
- This interaction standard applies to Outstanding Containers, Daily Movements, Weekly Movements, Movement History and future interactive report pages unless a report has a specific reason to behave differently.


## Report customer-search cue

- Interactive report customer fields visibly tell the operator to **press Enter** to apply a free-text customer search.
- This cue exists because dropdown/date/checkbox filters are live but customer text deliberately does not query per keystroke.


## BinTracker product branding

- BinTracker's product icon/logo identifies the application itself.
- Login, the main shell and every standalone dialog window should use the BinTracker executable icon in title bars/taskbar; integrated report pages inherit the main shell icon.
- The main sidebar shows the BinTracker product logo.
- Future Business Information logo/header configuration belongs to the user's business and must not replace/confuse the BinTracker application identity.


## Customer Statement entry points

- Customers → selected customer → Customer Statement is the contextual shortcut.
- Reports → Customer Statement is the report-discovery path for users who start from Reports.
- Both paths use the same shared statement generation workflow and therefore the same date validation, Generate PDF and Generate & Open behaviour.
- Inactive customers remain available from the Reports statement selector when explicitly included because historical statements remain legitimate.


## Monthly Summary reporting

- Monthly Summary reports calendar-month movement, not outstanding balances.
- OUT and IN are physical movement quantities unless Opening Adjustments are explicitly included.
- Net is `OUT - IN`; positive Net means more containers went OUT than came IN during the selected month.
- Current-month data stops at today and future months are not permitted.
- Customer/container rows remain separated by configured Container Type.
- Historical inactive Container Types remain selectable because their historical movements remain valid.
- PDF/CSV follow the currently displayed row order.


## Report export audit trail

- PDF generation and CSV export are auditable report-output actions.
- CSV audit events identify the report, user/time through the audit system, date/range, row count, filename and filters/context.
- Do not store full exported report contents in AuditEvent data.
- A CSV successfully written to disk with a failed audit write must produce an operator warning.


## Movement correction / reversal authorization

- Administrator and Operator are trusted operational roles and may reverse ordinary physical movements entered through Single Entry (`Manual`) or Batch Entry (`Batch`), including movements originally entered by another operator.
- Viewer remains read-only and cannot reverse movements.
- Reversal remains append-only: the original movement is never edited/deleted; an equal and opposite linked movement is created with mandatory reason, actor/time and audit provenance.
- Opening Adjustments are sensitive brought-forward-position records and cannot use the generic Movement History reversal action. They require an Administrator-controlled adjustment workflow.
- Excel Import movements, including movements linked to an ImportRun, cannot be reversed individually through the generic reversal action. They must use the Administrator Replace / Correct import workflow so import provenance and reconciliation remain internally consistent.
- A missing Excel B/Fwd is never implicitly treated as zero. Import Review may use an explicitly verified signed opening value, including deliberate zero, only with an operator-entered reason tied to the exact worksheet/source row. The preview must recalculate from that value and successful execution must preserve the value, reason and source in immutable ImportRun opening-reconciliation provenance.
- A customer type mismatch may be repaired only by explicitly confirming the exact persisted customer ID while retaining and execution-revalidating its saved BinTracker type. A conflicting ordinary match/override decision fails closed and cannot redirect reconciliation or movements. If that saved repair becomes stale, Step 3 blocks and shows it; clearing it also clears the old ordinary confirmation so the current live match must be explicitly reconfirmed. Changing master type remains an authorised Customer-editor operation followed by re-review. A Cash/Account cross-sheet conflict may select one source only after the selection is proven applicable and every excluded populated/movement-bearing snapshot has its own distinct exact duplicate among included rows; one included row cannot justify dropping multiple excluded rows. Absent, stale, same-type/inapplicable and unsafe selections filter nothing. Otherwise the conflict remains blocked pending an approved business rule/source correction.
- Reversal movements cannot themselves be reversed, and an original movement cannot be reversed twice.
- If formal period locking/close is introduced later, historical-period reversal authorization must be explicitly defined before enabling it.
- Administrator and Operator may correct eligible ordinary Manual/Batch movements; Viewer may not. Routine correction is effective immediately and has no approval queue.
- Correction preserves the original, creates an opposite neutraliser dated on the original date, and creates the corrected replacement dated on the corrected operational date. This removes the wrong-period report effect and applies it in the right period.
- Explicit schema16 operational views suppress correction-consumed originals/neutralisers and show the corrected replacement. Normal schema17 runtime preserves that accepted result through validated current-generation projection. Movement History/Audit always retain complete evidence.
- Alpha.8 compatibility correction remains safely limited to one persisted `MovementBatchId`. Normal schema17 runtime supersedes that limitation through accepted BT-CORR-018..033 logical-root authority; the legacy guard must not be removed independently.
- Movement History action availability is computed from the actual selected typed movement after every load/sort and selection change. Reverse and Correct Selected share the ordinary-movement eligibility basis; displayed selection and logical action state must agree.
- In whole-batch correction, changing the proposed date or direction away from the persisted value automatically selects that correction field, and returning it to the persisted value automatically clears the field. Operators may untick a changed field; its selection is recalculated only when that proposed value changes again. A checked field with its persisted value is not a change; the UI and service reject a request with no semantic date/direction change before any neutraliser, replacement, correction record or audit event is created.
- One database-unique neutraliser per original arbitrates reverse/correct races. Client operation identity makes an identical retry idempotent and rejects different payload reuse.
- Operator movement changes require later Administrator acknowledgement. Existing pre-migration events are not backfilled as pending.
- Administrator acknowledgement records review only and never controls the operational effectiveness of an Operator correction/reversal. The review record retains reviewer and UTC time, produces an acknowledgement audit event, and cannot be acknowledged twice.
- Audit Trail must display review state directly and make outstanding review-required events practically filterable. Mark Selected Reviewed is unavailable unless the current selection is an unreviewed, review-required Operator correction/reversal; role enforcement remains authoritative at the service boundary.
- While any such reviews remain outstanding, Administrator sessions must retain a non-blocking navigation-wide reminder with the live outstanding count and direct pending-review action. It disappears at zero, is invisible to other roles, supplements the login popup and never changes the immediate operational effectiveness of Operator changes.
- View Batch Detail is unavailable unless the selected audit event has authoritative persisted MovementBatch detail. Audit event types without an authoritative supported detail surface must not offer a knowingly invalid detail action.

## Frozen logical correction rules (implemented and accepted)

- Every eligible ordinary original has one stable logical root and permanent logical line. Physical batches are immutable persistence evidence, not continuing lineage identity; roots/lines never merge or split.
- Each substantive correction/reversal/restoration advances the root generation and writes one full state decision for every permanent line. Active means one effective movement; Reversed means last effective plus terminal reversal.
- A current Reversed line is trusted for mutation only when its TerminalReversal persistently reverses that exact LastEffective movement, has the opposite direction and identical customer/container/quantity, uses Manual provenance with no ImportRun or physical-batch membership, and neither current movement date is after the injected authoritative business date. An Active current effective movement must likewise not be future-dated. Current-pointer and OrdinaryReversal role proof remains mandatory but cannot override contradictory immutable movement facts.
- Corrected authoritative operational activity is projected from the complete validated current generation. PositionAsOf(D) signs that activity through MovementDate D. GenerationNumber, MovementDate and CreatedUtc remain semantic, business and forensic time respectively.
- Correction retrospectively restates an erroneous historical movement. Valid dates through today are allowed; future dates are prohibited. Formal period locking/high-risk approval remains post-v1.
- Restoration declares an ordinary reversal erroneous. It restores the last legitimate pre-reversal values, then applies only explicitly selected fields. A later legitimate movement is new activity, not restoration.
- Whole-root correction requires the authoritative request to name every permanent line and carry an explicit Restore or RemainReversed decision for every and only already-Reversed line. Active lines use the root correction selection; each restored line uses its own restoration override selection. RemainReversed retains both current pointers, zero contribution and no fake movement. AlreadyMatches and CarriedForward write state evidence but no ledger row.
- Complete semantic no-op writes nothing. Restoration is substantive even without field overrides. Request intent distinguishes absent, clear and value fields.
- AppliedFieldMask records the exact line-level explicit override selection that governed the requested result, including selected-but-equal fields. Corrected/AlreadyMatches require the complete nonempty correction selection; Restored records the exact override selection and may be None; Initial/MigrationBaseline/CarriedForward/Reversed/RemainReversed are None. Mask alone never proves change, no-op, movement creation, contribution or physical output.
- A physical correction-output batch is optional and only represents a complete uniform newly created result for every logical line. Mixed dates, partial no-op and remain-reversed results have no fabricated batch.
- Root generation is optimistic concurrency authority. Exact operation retry returns its committed result; changed operation-ID reuse fails. WinForms state is never authorization, eligibility or planning authority.
- ImportRun/ExcelImport movements remain in the Administrator Replace/Correct import domain and cannot enter generic lineage. Import replacement must fail if ordinary lineage/evidence references would be deleted.
- Operationally corrupt/incomplete lineage fails every potentially affected numeric result without omission/raw fallback. Audit-only corruption does not falsify proven mathematics, but blocks mutation/review/evidence-completeness output and raises critical health.
