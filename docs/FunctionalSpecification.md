# BinTracker Functional Specification

## Requirement identity

The permanent Requirements & Acceptance Register is the canonical ID namespace. The direct `BT-...:` labels in this specification are historical specification-local labels, not automatic claims to the identically spelled register ID. All clauses below retain their full meaning and acceptance remains governed by evidence, not by this namespace distinction. The captured direct-definition baseline in `docs/SpecificationRequirementBaseline.json` detects changes; updating it requires semantic reconciliation and independent review. Capturing the baseline does not approve unresolved mappings.

Known same-contract mappings: specification `BT-BATCH-012` → register `BT-BATCH-012`; specification `BT-REL-013` → register `BT-REL-013`. Proposed, not approved, mappings: specification `BT-CUST-003` → register `BT-CUST-002`; specification `BT-CUST-008` and `BT-CUSTOMER-009` → register `BT-CUST-003`; specification `BT-CUST-010..011` → register `BT-CUST-004..005`; specification `BT-BATCH-001..002` → register `BT-BATCH-009` and `BT-BATCH-008`. Specification `BT-BATCH-003`, `BT-OPS-001..002`, and every other unmapped or partially covered clause remain unresolved pending clause-level review. Neither a matching label nor absence of a register row proves equivalent coverage or a missing requirement. Security finding IDs belong to the separate security ledger.

## Customer Management

- BT-CUST-001: Every customer must have a customer code.
- BT-CUST-002: Customer code is the primary visible customer identifier.
- BT-CUST-003: Customer codes must be unique without regard to case.
- BT-CUST-004: Customer codes are normalised to uppercase.
- Customer operational identifiers preserve accepted Unicode text and receive no compatibility normalization or transliteration. Customer code/name/contact/phone/mobile/email/address/notes maxima are 50/200/150/50/50/200/500/2000 UTF-16 code units.
- BT-CUST-005: Customers are classified as Account or Cash / COD.
- BT-CUST-006: Customers can be deactivated/reactivated without destroying history.
- BT-CUST-007: Customer balances are maintained separately per Container Type.
- BT-CUST-008: Unsaved customer edits must not be silently discarded; navigation away from dirty data requires Save / Discard / Cancel.

## Containers

- BT-CONT-001: Blue Bin is the default normal bin type.
- BT-CONT-002: Container types are data-driven and administrator-manageable.
- BT-CONT-003: Balances are maintained independently per container type.
- BT-CONT-004: Container types can be marked as Special Floor Report Containers.
- Container operational identifiers preserve accepted Unicode letters/digits under the established trim/uppercase behavior. Name/short code/system code/description/notes/dashboard-colour maxima are 100/30/50/500/2000/50 UTF-16 code units.

## Movements

Normal schema17 runtime uses the frozen R2 client-neutral preview bridge. It resolves selected persisted movement/batch anchors or a stable logical root to permanent logical line IDs, validated current business/state data and the captured expected generation. For a physical batch, the preview separately reports authoritative `RootOriginal` or `LineageOutput` anchor evidence; `RootMovementBatchId` remains the sole original-batch identity. Logical execution uses the captured generation unchanged for root-wide CAS; it does not refresh to latest. The three legacy alpha.8 mutation commands fail closed before artifacts, while explicit schema16 compatibility composition retains accepted legacy behavior. Whole-root correction is eligible only when all current lines are Active. The execution boundary rejects a Reversed line from the already-materialized trusted snapshot even if the caller supplies valid Restore/RemainReversed decisions. BT-20-P4 collects those decisions separately and restores selected lines through one existing Restore command. After that commit, BT-20-FIX6 reacquires the originally selected physical batch through its authoritative route and re-enters correction only when the anchor still resolves to the same stable root and exact post-Restore generation in fresh all-Active state.

Normal activated runtime inherits the BT-20-P1/FIX1 blockers closure. Audit detail/review classifies the complete persisted operation request/generation/root shape: partial or contradictory native evidence fails closed, genuine migrated alpha.8 evidence has no native envelope/generation association and remains on the legacy path, and healthy native evidence uses affected-root validation. Native detail presents the validated logical root, operation/generation identity, permanent line state/action/mask, original/prior/result/terminal physical evidence and transformation provenance without parsing alpha.8 payloads or treating a logical root as a physical movement. EF preserves tracked immutable movement-batch membership and Data validates schema16 `SET NULL` versus schema17 `RESTRICT` as distinct catalogue shapes. Import replacement comparison, Dashboard, customer search and customer summary obtain every result-affecting metadata/evidence read and operational projection from one provider-consistent snapshot.

Task20 activation follows the verbatim approved R1–R4 in `docs/Architecture.md`: Single first success publishes physical evidence, Initial lineage, validated PositionAsOf(captured business today), typed response receipt and audit in one transaction, then commits/returns. Retry replays the original receipt; identical pre-receipt legacy retry has the explicit controlled unavailable-result exception. Validated operational projection supplies the authoritative committed-snapshot position to BOTH receipt and audit; neither receipt nor audit prose/JSON is balance/projection/lineage authority, and receipt is not audit-source authority. BT-20-P2 makes this the normal post-readiness schema17 path, BT-20-P3 supplies full native Audit/History detail and BT-20-P4 supplies the separately sequenced Restore/RemainReversed UI. Current position always uses validated operational projection. Correction/reversal/restoration requires stable logical root/line intent and preview-captured expected generation; activated legacy writes fail closed.

- BT-MOVE-001: IN means Returned.
- BT-MOVE-002: OUT means Taken.
- BT-MOVE-003: A customer may have a credit balance.
- BT-MOVE-004: Batch Entry supports separate IN and OUT workflows.
- BT-MOVE-005: A batch contains one movement direction.
- BT-MOVE-006: Batch Entry can contain multiple customers and container types.
- BT-MOVE-007: Saving a batch is transactional.
- BT-MOVE-008: Saved batches are audited.
- BT-BATCH-012: Every persisted unsaved Batch Entry draft carries its owner's stable persisted user ID. Only the owning authenticated user may Continue, Save or Discard it. Logout does not transfer ownership; a different user must not be shown or allowed to operate another user's unfinished draft, and Administrator status does not bypass ownership. Missing, invalid or ambiguous owner identity fails closed below WinForms. Owner crash/restart recovery remains available, while role authorization to commit a batch remains an independent requirement. Any future Administrator takeover/recovery workflow must be separately designed, explicit and audited.
- BT-BATCH-010/011 and BT-ARCH-013 require one durable command identity and monotonic recovery revision for each logical draft. Same-owner Save/Clear uses expected-revision compare-and-swap under one publication lease; successful clear publishes a payload-free tombstone. A stale save cannot resurrect cleared work, a stale clear cannot remove newer work, and a committed batch whose draft cleanup fails is recovered/retried with the same `ClientOperationId`, so exact database replay cannot duplicate movements or audit. Accepted clear starts a new draft identity; an uncommitted draft retains its identity and remains retryable.
- BT-MOVE-009: Corrections/reversals must preserve the original movement and audit trail.
- BT-MOVE-010: Administrator and Operator may reverse ordinary Manual/Batch operational movements; Viewer cannot.
- BT-MOVE-011: Generic reversal must reject Opening Adjustments and Excel Import/ImportRun-linked movements; those use Administrator-controlled adjustment or Replace / Correct workflows respectively.
- BT-MOVE-012: Movement History shows derived reversal Status on original and reversal rows and disables Reverse when the selected row is already reversed or is itself a reversal.
- BT-MOVE-013: Eligible ordinary movements can be corrected by an atomic append-only neutraliser plus corrected replacement covering date/customer/container/direction/quantity/reference/notes.
- BT-MOVE-014: Explicit schema16 whole persisted Batch Entry correction changes common date/direction for every physical line and never partially succeeds. Normal schema17 runtime supersedes physical-batch-only eligibility with complete logical-root planning while preserving that compatibility guard.
- BT-MOVE-015: A correction neutraliser uses the original movement date; the replacement uses the corrected date so day/week/month history is moved rather than merely offset today.
- BT-MOVE-016: Operator corrections/reversals take effect immediately and await persistent Administrator acknowledgement; acknowledgement is review, not approval.
- BT-MOVE-017: Operational Daily/Weekly/Monthly, customer-recent, statement and Market Floor datasets represent a correction once through its replacement after persisted-lineage suppression of the consumed original and correction neutraliser. Movement History/Audit retain all three roles; ordinary reversal reporting is unchanged.
- BT-MOVE-018: Correction replacements may themselves be corrected without a maximum chain depth. Movement History retains every lineage relationship, including simultaneous replacement and later-corrected roles, while only the latest replacement remains operationally effective and eligible.
- BT-MOVE-019: Audit Trail review presentation explicitly distinguishes Needs review, Reviewed and not-applicable/blank and provides All/Needs review/Reviewed filtering.
- BT-MOVE-020: Mark Selected Reviewed is available only for an unreviewed, review-required Operator correction/reversal selected by an Administrator. Review evidence includes reviewer and UTC timestamp, acknowledgement is audited, and duplicate acknowledgement is rejected; authorization remains enforced by the service boundary.
- BT-MOVE-021: Audit Trail detail actions are context-sensitive. View Batch Detail is available only for events backed by authoritative persisted MovementBatch detail; future supported entity types route to their authoritative detail surface and events without meaningful detail expose no enabled action.
- BT-MOVE-023 / BT-AUD-013: Administrator sessions require a persistent, non-blocking review infobar across main navigation whenever Operator correction/reversal reviews are outstanding. It shows the current count, explains that Operator movement changes require review, opens the pending Audit Trail set, refreshes after review-state changes and disappears at zero. It is Administrator-only, does not block operations, and supplements rather than replaces the login popup. State/count/navigation contracts are presentation-independent for WinForms and future WinUI 3.
- BT-MOVE-024: Movement History synchronizes its initial logical selection after loading/sorting results, and Reverse/Correct Selected eligibility is recalculated consistently from that selected movement.
- BT-MOVE-025: Whole-batch date/direction controls automatically select a correction field when its proposed value differs from persisted state and clear it when the proposed value returns to persisted state. Manual unticking remains effective until that proposed value changes again. Checkbox selection alone is insufficient: at least one selected value must differ semantically, otherwise no correction artifacts or audit event may be written.
- BT-AUD-010/014: Correction/reversal detail and an exact single-event review acknowledgement resolve the referenced audit event's persisted lineage and explain only actual before/after field differences plus original/neutraliser/replacement IDs. Invalid identity fails closed. Esc returns detail to Audit Trail and Audit Trail to BinTracker.
- BT-CORR-018..033: Native lineage correction resolves a stable logical root/line, previews the complete expected generation, supports Restore/RemainReversed/AlreadyMatches, applies only explicit field changes, rejects complete no-op and commits one full root generation atomically. Restore/RemainReversed, retained-data rehearsal and the bounded operator acceptance matrix passed; the individual permanent rows retain their reconciled accepted/static statuses.
- The reviewed mutation planner preserves absent/explicit-clear/value intent and gives each planned line the exact AppliedFieldMask required by its action. A whole-root correction supplies an explicit Restore or RemainReversed decision for every already-Reversed line, with per-line restoration overrides; active lines retain correction semantics. Selected-but-equal correction fields remain present on AlreadyMatches; override-free Restore remains substantive with mask None. The trusted snapshot cross-proves each current terminal reversal against the exact persisted LastEffective relationship and equal/opposite ordinary-reversal business facts, excluding non-Manual/import/batch-member terminals. The authoritative business date is separate trusted planner input, not client intent, and rejects future current effective or terminal rows. The complete plan carries existing or typed plan-local result pointer semantics for persistence. Normal native mutation consumes this pure, write-free planner; the current WinForms milestone uses its existing separate Restore operation and never bypasses the Correct+WholeRoot block.
- The operator sees current/result values and understandable Changed / Already correct / Previously reversed—remain / Restore states. Reversed-line disposition leads with authoritative customer, container, direction, quantity, date and plain-language reversal context; logical root/line/original/last/reversal/generation IDs remain available as secondary technical evidence. The client sends stable IDs, expected generation, explicit intent and reason; services supply display values from authoritative data and recompute authoritative output.
- A physical replacement batch is shown/navigable only when every logical line receives one truthful uniform newly created result. Mixed/partial output remains one auditable logical operation without a fabricated batch.

BT-BATCH-012 deliberately establishes provider-neutral draft ownership in v1 before later multi-user/API/central-SQL implementation. Alpha.18 Security Batch E fixes BT-SH-012/013/014/036/037 and implements this complete acceptance contract; BT-BATCH-012 is not a separate post-Communications milestone. This avoids retrofitting ownership after simultaneous authenticated users exist and does not move the future API, PostgreSQL or another central-provider implementation into v1.

Alpha.18 automated acceptance covers User A persist/logout, User B owner-operation denial and non-disclosure, User A recovery of the same draft, stable-ID rather than username/display ownership, no Administrator bypass, fail-closed missing/invalid/duplicate/foreign ownership, independent Save Batch role authorization and preserved owner crash/restart recovery. The local recovery adapter additionally rejects malformed/null nested graphs, undefined enums, invalid identities, excessive depth, files over 16 MiB and drafts over 10,000 lines before recovery UI/business execution; unique durable temporary publication and collision-resistant no-overwrite quarantine preserve prior/evidentiary state under collisions and controlled failures. Corrective focused evidence also covers same-owner Save/Clear arbitration, stale save/clear rejection, independent owners, failed publication/clear preservation, durable schema-3 upgrade, post-commit cleanup failure plus restart/exact replay, uncommitted retry and fresh post-clear submission.

## Dashboard

- BT-DASH-001: Dashboard shows today’s Returned and Taken quantities.
- BT-DASH-002: Dashboard shows current outstanding positions.
- BT-DASH-003: Dashboard identifies customers/positions requiring attention.
- BT-DASH-004: Attention items should be actionable/drillable rather than only a headline count.
- BT-DASH-005: Dashboard rules must be based on explicit business thresholds/ageing rules.

## Security and Audit

- BT-SEC-001: Login events are audited.
- BT-SEC-002: User administration is audited.
- BT-SEC-003: Customer creation/change/status events are audited.
- BT-SEC-004: Report generation is audited.
- BT-SEC-005: Saved movement history is not silently deleted or overwritten.
- BT-SEC-006: Administrative actions are role-restricted.
- BT-SEC-007: Credentials/secrets for external providers must not be stored in plain text.
- BT-SH-003: Logout immediately clears the current desktop authentication context below presentation. Failed or cancelled later login attempts remain unauthenticated, successful re-login establishes only the new identity, and Services authorization cannot continue using the prior user or role.

## Reporting

- BT-PRINT-001: Daily Print Pack contains Outstanding Summary and Movement Detail.
- BT-PRINT-002: Customer statements show opening position, movements, running position and closing position.
- BT-PRINT-003: Outstanding Containers report shows current position by customer/container.
- BT-PRINT-004: Daily Movements report shows selected-day movement detail.
- BT-PRINT-005: Movement History supports date-range/customer/container/source filters.
- BT-PRINT-006: Monthly Summary provides monthly OUT, IN and net movement reporting.
- BT-PRINT-007: Market Floor Sheet is a two-page front/reverse operational report.
- BT-PRINT-008: Market Floor Blue is implicit; non-standard regular containers are explicit.
- BT-PRINT-009: Special Floor Report Containers use the dedicated special section.
- BT-PRINT-010: Import opening adjustments contribute to opening/B/Fwd reporting and are not physical daily OUT/IN.
- BT-HIST-008/009: Movement History/Audit are immutable evidence; Daily/Weekly/Monthly, balances, Outstanding and statements use current retrospectively corrected activity. PositionAsOf(D) includes authoritative MovementDate activity through D.
- Numeric reads validate relevant complete current generations and aggregate inside one consistent provider read snapshot. Invalid/unrooted operational lineage fails the affected result rather than returning partial/raw-fallback totals.
- Outstanding Containers requires the operational projection after supported startup readiness. Its as-of rows, signed per-customer/per-Container-Type balances and last movement dates use corrected-authoritative activity through the cutoff; there is no direct report route over an unmigrated schema16 database. This report-only retirement does not remove schema upgrades, backup/recovery, historical records or another report's explicit compatibility behavior.

## Reminders / Communications

Settings presentation is governed by BT-COMM-013: a narrow left menu selects one right-hand page, Communications expands in place to General / Email / SMS / Schedule / Permissions, and the alpha.29.1 provider/test controls are embedded rather than duplicated in a tabbed dialog. My Profile, Business Information, Manage Users, Imports, Audit Trail and Developer Tools reuse their established workflows and access checks; Imports exposes both the modal Excel wizard and Import History. Plain-language labels do not change persisted enums/defaults. Business Information, Manage Users and Developer Tools show their established controls in the Settings pane. The saved provider determines the initial selection and setup fields. Dropdown changes are drafts. The footer Save writes the active channel only and retains a draft on failure. Connect separately verifies and stores the sender and credentials in protected storage. The supported commercial Gmail setup uses a customer-owned Google Cloud project. A Workspace administrator or installer creates a Desktop OAuth client, with Internal audience for mailboxes in that Workspace organisation. Connect signs into the primary sending mailbox. Settings shows the wait for Google in the browser and offers Cancel. A cancelled or expired callback releases the listener and allows retry. Failed or cancelled authorization preserves the existing connection. An explicit Gmail API-disabled response directs the operator to enable Gmail API in the OAuth client's Cloud project. Provider selection neither connects nor sends. Page-specific saves do not send or save unrelated fields, internal navigation retains unsaved edits, and leaving Settings requires explicit discard confirmation that lists the edited pages and field names. Successful Connect or Reconnect establishes the saved sender baseline. Developer database Load and Fresh resolve Settings departure before staging.

- BT-COMM-001: Customers can independently allow Email reminders and SMS reminders.
- BT-COMM-002: Customer opt-out overrides automatic reminder sending.
- BT-COMM-003: Reminder delivery attempts record channel, destination, status, provider response and relevant outstanding snapshot.
- BT-COMM-004: Failed sends can be retried safely without accidental duplicate sends.
- BT-COMM-005: Reminder sends/runs are auditable.
- BT-COMM-006: Provider credentials are administrator-configured and securely stored.

### Approved v1 Communications contract

The approved v1 design is a local-Windows Communications workflow backed by the current local SQLite product and reusable client/provider-neutral service boundaries. It does not implement the post-v1 authenticated API or central SQL provider. The following contract is approved for implementation but is not yet an implementation or acceptance claim:

- Communications is a top-level destination immediately below Customers. Reminder Runs, History and Needs Attention are distinct views. The run list uses a prominent icon-and-count strip, compact controls, separate Email and SMS status columns, outstanding bins by Container Type and Last Reminder. Labelled green indicates ready/accepted, red indicates an issue and amber indicates a hold.
- Review & Approve refreshes the whole eligible list and shows changes, blocked channels and the exact message total. Preview is read-only and shows the selected destination plus rendered content. Run options provide View selected customer, View run details, authorised schedule-settings access and confirmed cancellation only when the run state permits it; cancellation never erases already accepted outcomes.
- The existing Customers editor, Email/SMS reminder controls, Save Customer, Customer Statement, dirty-edit Save/Discard/Cancel guard and deactivate/reactivate behavior remain. More adds one-off reminder and communication-history actions while retaining deactivate/reactivate. A one-off uses saved authoritative customer data, resolves unsaved edits first, requires preview and explicit confirmation, may override only the automatic-reminder opt-out, and still obeys channel opt-outs and provider suppression.
- Settings uses a shallow expandable tree with Communications pages General, Email, SMS, Schedule and Permissions. Existing Import Excel and administration functions/access checks remain. Dashboard integration is a seam for its later milestone, not part of Communications v1.
- Email and SMS are independently optional. Both means two independent eligible submissions, never automatic channel substitution. A business-wide Email/SMS/Both/No reminders default applies only to newly created customers and never rewrites existing preferences. An intentionally disabled channel is distinct from a configured channel that needs attention.
- Business-owned email adapters target Google Workspace through Gmail API, Microsoft 365 through Graph, secure SMTP and None. SMS targets Texto and None; other adapters are later. Email pacing starts at three seconds with at most one active submission per mailbox, subject to provider backoff. These are approved targets, not current provider-capability verification.
- Administrators may prepare, view and approve runs and manage providers, credentials and business settings. Operators may view runs and history; their manual-run preparation and scheduled-run approval permissions are independent and default on. Viewers have no send or approval authority; no additional Viewer read permission is inferred.
- Modes are Manual only, Scheduled with approval and Fully automatic. The default is Friday at 1 pm in the configured business timezone with approval required. Friday movements are included and there is no ageing threshold. Account and Cash/COD customers are eligible on the same basis; inactive status alone does not disqualify a customer. Eligibility requires a positive corrected outstanding balance in any Container Type and never offsets that balance against a credit in another type. There is no arbitrary per-run customer exclusion.
- The whole eligible list is refreshed before approval or automatic dispatch, and eligibility/content is revalidated immediately before each submission. A missed scheduled start goes to review even in automatic mode. After approval, recipient, destination, channel, sender or non-zero balance changes hold the affected message for fresh approval; a customer-status change that changes rendered SMS wording/template selection holds the affected SMS for fresh approval. Newly eligible additions also require approval. Zero/ineligible messages are skipped with a recorded reason, while unchanged eligible messages may retain approval.
- Durable run, message and attempt history distinguishes Accepted, Delivered, Failed and Uncertain. Only definite temporary failures may be retried safely. Uncertain submissions remain held for outcome reconciliation. The safe remainder of an already-started run may resume on the same business day while still authorised; a later-day remainder requires review. Duplicate submissions and overlapping unresolved cycles are prohibited.
- The Email and SMS Settings pages provide Administrator-only connection configuration and an explicit fixed test-send workflow for verified providers. Saving or connecting never sends. Google Workspace authorization requests OpenID identity (`openid email`) plus only the Gmail `gmail.send` permission; a verified Google account email must equal the configured sender before credentials can be saved. The Administrator enters an operator-controlled destination and confirms the exact channel, sender and destination; the message contains no customer data. Test-attempt evidence is durably and separately owned from customer reminder runs. A committed Submitting claim precedes provider access and serializes across participating processes. If no terminal result survives, Settings shows channel, destination and time as Outcome unknown, blocks a fresh test and offers a current-Administrator acknowledgement that sends/retries nothing, preserves the attempt/audit and cannot overtake a genuinely active submission. Exact replay/concurrency submits at most once, Accepted does not claim delivery, definite Failed remains distinct from Uncertain, and ambiguity is not automatically retried. None, incomplete or unverified configuration cannot submit. Secrets stay in Windows Credential Manager under an installation-plus-physical-environment scope and never enter source, plaintext configuration, SQLite, backups, logs or audit. Ordinary restart retains the connection; fresh databases, copies and supported restore/replacement require explicit reconnection, and every disconnect/reconnect/replacement invalidates prior confirmations.
- The one diagnosed retained Cancelled run at stored revision 3 may load read-only when and only when saved revisions 1 and 2 and matching successful 2→3 cancellation receipt/audit evidence establish that exact historical shape. Reminder Runs shows `Cancelled` and `Current snapshot unavailable`, retains revision 3, and exposes no current counts, approval, preview or actions. History and Needs Attention continue to expose separately identified intact historical revisions, previews and approvals; revision 2 is never presented as revision 3. Active runs and unexplained or conflicting missing-revision evidence fail closed. Schema19's historical message fingerprint did not bind the balance enumerable, so no repair or reconstruction from suspect rows is authorised.
- Weekly email puts an itemised outstanding balance by Container Type in the body. v1 sends no PDF and no links; links may be reconsidered for v2. Final wording remains deferred and examples are illustrative.
- Inactive customers use distinct factual SMS wording in scheduled and authorised one-off workflows. Exact SMS copy remains deferred. No separate inactive-customer email template is inferred.
- Durable runs are business-shared rather than creator-owned. Stable persisted account IDs and immutable actor snapshots attribute initiation, preparation, approval and cancellation. Every command revalidates current account status plus the applicable role/capability below WinForms and captures one actor for its transaction. Per-Operator manual/one-off and scheduled-approval permissions are independent, initially true and fail closed when persisted evidence is absent or malformed. Role/status/lock/capability changes advance a monotonic authorization revision.
- Historical approval decisions are never deleted. An unsent binding is executable only while the approving actor's relevant authorization revision remains valid; otherwise the message is held for fresh approval. A different authorised user may freshly approve unchanged content with the same fingerprint, preserving both decisions. Exact retry idempotency is keyed by durable command identity rather than a cross-decision message/content uniqueness rule.
- Same-cycle duplication and active-cycle overlap are independent guards. Data permits only one unresolved scheduled/automatic cycle for a business/schedule scope even across different business dates, releases that ownership only in an atomic valid terminal transition and does not coalesce distinct manual/one-off runs.

Administrators may initiate one-off reminders. Operators may initiate them only while their manual-run permission is enabled. Saved authoritative customer data, preview and explicit confirmation are mandatory. Automatic-reminder opt-out alone does not block an authorised one-off; channel opt-out and provider suppression still block that channel. Scheduled/background authentication, secrets storage and recovery, provider capability verification, precise execution-time schedule boundaries and final template copy remain explicit implementation decisions and must not be inferred from this approved design.

### Specification-local Communications clause mapping

The permanent register remains the canonical namespace. This table maps actual meaning without relabelling either namespace. P2 independently approved the exact protected replacements and corresponding `docs/SpecificationRequirementBaseline.json` update; the captured definitions now match the amended controlled clauses without changing either namespace.

| Specification-local clause | Actual clause meaning | Permanent register mapping by meaning | Disposition / collision |
|---|---|---|---|
| `BT-COMM-001` | Independent customer Email/SMS permission | `BT-COMM-001` groundwork plus `BT-COMM-008` execution enforcement | Partial mapping; the permanent `001` row is narrower groundwork. |
| `BT-COMM-002` | Automatic-send opt-out precedence | `BT-COMM-008` | Same label collision: permanent `002` is delivery persistence, not opt-out. |
| `BT-COMM-003` | Attempt evidence: channel, destination, status, provider response and outstanding snapshot | `BT-COMM-002` persistence groundwork plus `BT-COMM-009` history/lifecycle | Same label collision: permanent `003` is email-provider direction. |
| `BT-COMM-004` | Safe retry without duplicate send | `BT-COMM-010` | Same label collision: permanent `004` is SMS-provider direction. |
| `BT-COMM-005` | Run/send audit | `BT-COMM-010` | Same label collision: permanent `005` is scheduling/eligibility direction. |
| `BT-COMM-006` | Administrator secure provider credential setup | `BT-COMM-007` | Explicit collision: permanent `BT-COMM-006` is manual/bulk/automatic sending. |
| `BT-COMM-007` | Gmail API, Graph, secure SMTP or None email direction | `BT-COMM-003` | Protected clause amended under P2 approval; identity mapping is unchanged. |
| `BT-COMM-008` | Texto or None SMS direction without channel substitution | `BT-COMM-004` | Protected clause amended under P2 approval; identity mapping is unchanged. |
| `BT-COMM-009` | Friday 1 pm business-local automatic scheduling and corrected per-type eligibility | `BT-COMM-005` | Protected clause amended under P2 approval; identity mapping is unchanged. |

Permanent `BT-COMM-006` (send modes/UI/one-off workflow) and `BT-COMM-011` (weekly message content) have no specification-local clause with equivalent meaning. P2 independently approved the exact protected-row amendments and corresponding baseline update; permanent `BT-COMM-009` now uses the approved run/message/attempt model rather than the old Pending/Sent/Failed/Skipped placeholder.

## Migration

- BT-IMPORT-001: Excel brought-forward positions establish authoritative cutover opening position.
- BT-IMPORT-002: `(Y)` maps to Yellow Bin for the legacy profile.
- BT-IMPORT-003: `(Bulk)` maps to Bulk Bin for the legacy profile.
- BT-IMPORT-004: `(Chep)` maps to CHEP Pallet where configured/resolved.
- BT-IMPORT-005: Unprefixed legacy customer rows map to Blue Bin.
- BT-IMPORT-006: Unknown explicit container tokens must be resolved, not guessed.
- BT-IMPORT-007: Import execution is transactional.
- BT-IMPORT-008: Exact completed-workbook re-import is blocked.
- BT-IMPORT-009: Changed-workbook/same-cutover correction must be explicit and must not duplicate prior imported movements.
- BT-IMPORT-010: Import-generated movements must link relationally to the Import Run that created them; non-import movements remain unlinked.
- BT-IMPORT-011: Same-cutover correction must calculate the corrected import from pre-cutover legitimate history and preserve same-day/later non-import activity on top.
- BT-IMPORT-012: Step 4 must surface changed-workbook/same-cutover correction before execution with an explicit Replace / Correct action; execution-time rejection alone is not an acceptable workflow.
- BT-IMPORT-013: Correction comparisons must use resolved configured container identity, not legacy/display container strings.
- BT-IMPORT-014: Administrators must be able to inspect Import Run provenance, replacement relationships and generated movement records through a read-only history UI.
- BT-IMPORT-015: A corrected ImportRun must persist the exact resolved customer/container difference snapshot before the prior generated rows are removed, so replacement intent remains auditable later.
Permanent requirement BT-IMP-023 governs Step 3 repair: Review identifies each blocking customer, worksheet and source row; binds an explicitly confirmed type mismatch to the exact persisted customer ID and saved BinTracker type; accepts one explicitly selected source only after proving the selection applies to an actual cross-type conflict and each excluded populated/movement-bearing snapshot consumes a distinct exact included duplicate; and accepts a reasoned verified missing B/Fwd including deliberate zero. One included row never authorises multiple exclusions. Absent, stale, inapplicable and unsafe selections exclude nothing. A stale saved type repair is visible and blocking in Step 3 until explicitly cleared; clearing also removes its old ordinary confirmation so the current live match requires explicit reconfirmation. These decisions remain preview-only until execution, are revalidated with the live database/workbook and persist verified-opening provenance in the atomic ImportRun transaction. Conflicting ordinary match decisions fail closed. Requests with no issue resolutions retain the pre-alpha.28 fingerprint contract for exact replay; non-empty resolution payloads remain fingerprint-bound and changed reuse fails closed.
- Normal schema17 composition reconciles Import execution from the corrected operational projection inside the caller-owned serializable transaction. Replacement uses corrected activity strictly before cutover and excludes the selected previous ImportRun exactly once; ordinary new import uses all representable movement dates, matching its accepted whole-ledger baseline. Projection failure/cancellation leaves no import write and never falls back to raw arithmetic. Explicit schema16 compatibility execution retains its legacy authority.

## Backup / Recovery

- BT-OPS-001: Production data can be backed up safely.
- BT-OPS-002: Restore requires explicit confirmation and database validation.
- BT-OPS-003: Upgrades protect existing data and include recovery guidance.
- BT-OPS-011/012: Lineage migration requires read-only per-database preflight plus a unique verified provider-consistent backup, hash/manifest/integrity/FK/schema/count equivalence and a tested stopped-client recovery route before any schema mutation.
- Security Batch F hardens the current Administrator developer tools without claiming production BT-OPS-001 delivery: Data builds SQLite backup connections safely, rejects source aliases by Windows physical identity, never overwrites an existing destination, and publishes settings/pending-operation files only as flushed complete atomic siblings under one cross-process writer lease. Existing/concurrently created files and prior valid control evidence survive failure.

## Central service and concurrency

- BT-ARCH-009..018: v1 business code preserves request-capable identity, client metadata, configured business time, database invariants, idempotent commands, provider neutrality and presentation-independent services.
- v1 remains local SQLite/WinForms. Authenticated API hosting and PostgreSQL central deployment are post-v1 BT-ARCH-005/006/008 work and must not require rewriting these semantics.
- After lineage integration is accepted, the protected whole-codebase layer audit must complete before later major pre-v1 work.


- BT-UI-006: Editable Container Type master data must warn before navigation/close discards unsaved changes and offer Save / Discard / Cancel.
- BT-IMPORT-016: Import History must keep provenance, correction changes and linked movement data readable at supported desktop sizes/DPI.


- BT-CUSTOMER-009: Customer editor changes must never be silently discarded. Selection, filtering, New Customer, page navigation, logout and application close must offer explicit Save / Discard / Cancel.
- BT-UI-007: Unsaved-change prompts use explicit action labels rather than Yes / No where the actions are Save / Discard / Cancel.

## Historical Querying

- BT-HIST-001: BinTracker can calculate outstanding position by customer/container **as of a selected historical date** from the movement ledger.
- BT-HIST-002: Daily, Weekly and Monthly operational query/reporting are explicit product requirements.
- BT-HIST-003: Quick operational periods include today/yesterday, selected week and current/previous month.

## Customer Analytics

- BT-CUST-010: Customer lists support useful sorting by code/name, outstanding, credit and last movement.
- BT-CUST-011: Customer detail/reporting can expose lifetime OUT/Taken and IN/Returned totals where operationally useful.

## Batch Entry Acceptance

- BT-BATCH-001: Successful Add to Batch clears Customer/Quantity/Reference/Notes and customer preview, returns focus to Customer, and carries Movement Date / Batch Type / Container Type forward.
- BT-BATCH-002: Esc behaviour is explicit and ordered: cancel and clear current draft-line edit; otherwise clear current unsaved entry fields; otherwise exit Batch Entry to Dashboard, always retaining pending draft lines and synchronising navigation state.
- BT-BATCH-003: Draft survival covers navigation/logout and normal close/process restart/crash/power loss through an owner-specific LocalApplicationData recovery file. A startup-recovered owned draft requires explicit Continue / Save / Discard choices in that visual order rather than silent resume; successful Save, Clear or confirmed Discard removes only that owner's recovery state. Enter while editing updates rather than duplicates, and Update/Remove return the editor to clean Add mode.

## Statement Workflow

- BT-PRINT-011: Customer Statement supports an operator flow to generate, view/open and print the PDF.

## Dashboard Visualisation

- BT-DASH-006: Dashboard includes useful visual trend/container reporting where it improves operational understanding; configured Dashboard Colour is presentation metadata only.

## Backup Scheduling

- BT-OPS-004: Production deployments support scheduled automatic backup with retention and recovery verification.

## Central Database Readiness

- BT-OPS-005: Before multi-user central deployment, perform a PostgreSQL readiness audit covering provider-specific SQL/migrations, connection handling, backup tooling and integration tests.

## Communications Provider Direction

- BT-COMM-007: Business-owned email delivery supports Google Workspace through Gmail API, Microsoft 365 through Graph, secure SMTP and None.
- BT-COMM-008: SMS delivery supports Texto and None; a blocked or disabled channel is never automatically replaced by another channel.
- BT-COMM-009: Automatic reminder scheduling defaults to Friday at 1 pm in the configured business timezone with approval required, includes Friday movements and has no ageing threshold. Account and Cash/COD customers, whether active or inactive, are eligible when any Container Type has a positive corrected outstanding balance; positive balances are never netted against credits in another type.

## Outstanding / Historical Reporting

- BT-PRINT-012: Outstanding reporting supports an As-of Date and calculates end-of-date position from movements dated on or before that date.
- BT-PRINT-013: Historical outstanding positions remain separate by configured Container Type.
- BT-PRINT-014: Outstanding reporting supports customer and container filtering and may optionally include credit positions.
- BT-PRINT-015: Future-dated movements never affect an earlier As-of-Date result.


## Report UI Architecture

- BT-REPORT-UI-001: The Reports page is a compact launcher as the report catalogue grows.
- BT-REPORT-UI-002: Market Floor Sheet remains directly accessible inline because it is the primary daily operational report.
- BT-REPORT-UI-003: Filter-heavy/data-grid reports open as integrated main-workspace pages under the Reports hub; Movement History uses the same host and also provides operational reversal actions.
- BT-REPORT-UI-004: Only one hosted instance of a given integrated report page exists per MainForm session; reopening navigates to or refreshes that page rather than creating a floating window.


- BT-REPORT-UI-005: Integrated detailed report pages size themselves from the available main-workspace area within sensible minimum/maximum bounds.
- BT-REPORT-UI-006: Report filter/action controls must remain fully visible; the result dataset consumes remaining window space and resizes with the window/monitor.

- BT-REPORT-UI-007: Report customer-code columns dynamically size to the longest visible customer code, with sensible minimum and maximum widths so codes remain readable without crowding other report data.

- BT-REPORT-UI-008: Outstanding report Code and Type columns resize from the currently visible result set after each report run, using sensible minimum/maximum widths.


## Dashboard Design Gate

- BT-DASH-DESIGN-001: Dashboard implementation must not begin until the operator and developer review alternative layouts, charts, drill-through behaviour, exception/attention concepts and forecasting hooks together.
- BT-DASH-DESIGN-002: Dashboard design must consider both laptop and large-monitor operation.
- BT-DASH-DESIGN-003: Forecasting/ML hooks are future-facing derived analytics and must never modify authoritative movement/balance records.
- BT-DASH-DESIGN-004: The Dashboard design discussion must explicitly compare what is appropriate for WinForms v1 versus what a future WinUI 3 v2 could materially improve.
- BT-DASH-DESIGN-005: The WinUI 3 discussion must use both the current Reports launcher and representative individual report pages as reference screens, including report discovery/navigation, responsive layout, filters, grids, exports and visual hierarchy.


- BT-REPORT-UI-009: Numeric report columns sort numerically even when their display text includes labels such as OUT/CREDIT.
- BT-PRINT-016: Outstanding Containers PDF preserves the currently displayed grid row order so operator-selected sorting is reflected in the printable report.


- BT-EXPORT-001: Outstanding Containers CSV export preserves the currently displayed grid row order/sort.
- BT-EXPORT-002: Printable/exported report outputs use the same visible dataset ordering so CSV and PDF do not silently disagree with the operator's on-screen view.
- BT-SH-001: Every current report CSV export uses one shared structured cell serializer. Text whose first content character after any leading whitespace, control or Unicode-format characters is `=`, `+`, `-` or `@` is prefixed with an apostrophe before ordinary CSV quote/delimiter/newline escaping. Numeric cells remain typed and use invariant formatting, so legitimate negative numeric output is not changed.


## Daily Movements Report

- BT-REPORT-DAILY-001: Query movement rows for one selected MovementDate.
- BT-REPORT-DAILY-002: Provide Today and Yesterday shortcuts.
- BT-REPORT-DAILY-003: Filter by customer, container, IN/OUT direction and movement source.
- BT-REPORT-DAILY-004: Opening Adjustment rows are excluded by default and can be explicitly included.
- BT-REPORT-DAILY-005: Show customer/type/container/direction/quantity/source/reference/notes/entered-by detail and per-container OUT/IN totals.
- BT-REPORT-DAILY-006: Quantity sorts numerically.
- BT-REPORT-DAILY-007: PDF and CSV preserve the current displayed grid ordering.
- BT-REPORT-DAILY-008: PDF generation is audited.


- BT-REPORT-DAILY-009: Daily Movements provides an optional **Include notes in exports** setting; Notes are omitted from both PDF and CSV by default.
- BT-REPORT-DAILY-010: Daily report action labels and filter values must remain fully readable at supported DPI, including literal `Generate & Open` and `All directions`.


- BT-REPORT-DAILY-011: The Daily Movements Source selector contains normal entry origins only; Opening Adjustment is not offered as a Source choice.
- BT-REPORT-DAILY-012: Opening Adjustment visibility is controlled solely by the explicit **Include opening adjustments** option.


- BT-REPORT-DAILY-013: Daily Movements lays out core filters, report options and report actions in separate auto-sized rows so DPI/wrapping cannot hide action buttons.

- BT-REPORT-DAILY-014: The Include notes in exports setting applies consistently to PDF and CSV.


## Weekly Movements Report

- BT-REPORT-WEEKLY-001: A selected week is Monday through Sunday.
- BT-REPORT-WEEKLY-002: Provide This Week and Last Week shortcuts.
- BT-REPORT-WEEKLY-003: Show **Daily Detail** and **Weekly Overview** views.
- BT-REPORT-WEEKLY-004: Summary shows OUT, IN and net movement (OUT minus IN).
- BT-REPORT-WEEKLY-005: Filter by customer, container and normal entry source.
- BT-REPORT-WEEKLY-006: Opening adjustments are excluded by default and included only explicitly.
- BT-REPORT-WEEKLY-007: CSV exports the selected view, preserves its current grid order, and optionally includes Notes for Daily Detail.
- BT-REPORT-WEEKLY-008: The date selector resolves explicitly to and displays its Monday-Sunday week; the UI labels the input Select date rather than the ambiguous Week containing.
- BT-REPORT-WEEKLY-009: Weekly Movements supports Generate PDF and Generate & Open.
- BT-REPORT-WEEKLY-010: Weekly PDF uses the currently selected Daily Detail or Weekly Overview tab and preserves that grid's current sort order.
- BT-REPORT-WEEKLY-011: Weekly PDF respects all active report filters and opening-adjustment inclusion; the shared **Include notes in exports** option controls Notes for Daily Detail PDF/CSV.
- BT-REPORT-WEEKLY-012: Weekly report Date and customer-code columns are wide enough for visible values, with customer-code width adapting to the result set.


- BT-REPORT-WEEKLY-013: Weekly Movements exposes **Daily Detail** and **Weekly Overview** as views within the same report.
- BT-REPORT-WEEKLY-014: Weekly Overview aggregates by Customer + Container Type and displays total OUT, total IN and Net for the week.
- BT-REPORT-WEEKLY-015: Weekly PDF and CSV export the currently selected view and preserve its current grid ordering.
- BT-REPORT-WEEKLY-016: The shared Notes export option applies to Daily Detail only; Weekly Overview has no single movement-note field.
- BT-REPORT-WEEKLY-017: Weekly Generate & Open must render a literal ampersand in WinForms.


- BT-REPORT-WEEKLY-018: Weekly Movements uses one **Include notes in exports** option for both PDF and CSV.
- BT-REPORT-WEEKLY-019: The selected date cannot be later than today; service logic defensively clamps future dates.
- BT-REPORT-WEEKLY-020: Current-week results include movement data only through today even though the calendar week ends on Sunday.
- BT-REPORT-WEEKLY-021: Container filter options come from configured Container Types rather than outstanding-balance results.
- BT-REPORT-WEEKLY-022: Inactive Container Types remain selectable for historical reporting and are visibly labelled inactive.


- BT-REPORT-DAILY-015: Daily Movements date selection cannot go later than today.
- BT-REPORT-DAILY-016: Daily Movements service defensively clamps future requested dates to today.


## Business Branding

- BT-BRAND-001: Existing Business Information provides Business Name, Trading Name and Default Report Header as the current textual report identity.
- BT-BRAND-002: Pre-v1 branding expansion adds a configurable business logo and one authoritative branding configuration for reports, statements, email and other generated output.
- BT-BRAND-003: Logo storage/file rules, dimensions, fallbacks, placement and per-output enablement are agreed before implementation.
- BT-BRAND-004: Branding must not create separate contradictory identity/header systems for PDF and email output.


## Movement History Report

- Uses the full main BinTracker content area rather than a floating window.
- Reallocates columns on resize: structured fields stay compact while Customer, Status and Notes share surplus width; below useful minimums the grid scrolls horizontally instead of crushing fields.
- Keeps single-height rows, full Status/Notes tooltips, green IN/red OUT badges and amber/orange reversal badges without persisting presentation state.
- PDF and CSV suggested filenames include a sanitized stable customer code only when an applied customer filter resolves to one customer.

- BT-REPORT-HISTORY-001: Query actual movement rows for an inclusive selected date range.
- BT-REPORT-HISTORY-002: Start/end dates cannot go later than today; service logic defensively clamps future requests.
- BT-REPORT-HISTORY-003: Reversed ranges are normalized to chronological order.
- BT-REPORT-HISTORY-004: Filter by customer, configured Container Type, IN/OUT direction and normal entry source.
- BT-REPORT-HISTORY-005: Opening Adjustment is excluded by default and included only by explicit option.
- BT-REPORT-HISTORY-006: Container choices come from authoritative configured Container Types, including inactive types for historical filtering.
- BT-REPORT-HISTORY-007: Provide Last 7 Days, Last 30 Days and This Month shortcuts.
- BT-REPORT-HISTORY-008: Date and Quantity sort by typed values, not formatted strings.
- BT-REPORT-HISTORY-009: PDF and CSV preserve current visible grid order.
- BT-REPORT-HISTORY-010: One Include notes in exports option controls Notes in both PDF and CSV.
- BT-REPORT-HISTORY-011: PDF generation is audited as `MOVEMENT_HISTORY_REPORT_GENERATED`.
- BT-REPORT-HISTORY-012: The on-screen grid and PDF/CSV exports show the authoritative persisted Movement ID used by correction, reversal and audit references. It sorts numerically and remains associated with its typed movement row through filtering and multi-column sorting.
- BT-REPORT-HISTORY-013: Correct Entire Batch keeps heading/context, correction fields and Cancel/final action visible; only a genuinely long persisted movement list scrolls vertically. Ordinary small batches have no form/content horizontal or vertical scrollbar at Windows 11 1920x1080/150%.


## BinTracker Product Branding

- BT-BRAND-PRODUCT-001: The supplied BinTracker fish/bin artwork is the **product** logo and Windows application icon.
- BT-BRAND-PRODUCT-002: Product branding is separate from future customer/business branding configured in Business Information.
- BT-BRAND-PRODUCT-003: Product branding should be restrained in WinForms v1 and may be reconsidered during the post-v1 WinUI 3 redesign.


## BinTracker application branding

- BT-BRAND-APP-001: The BinTracker executable icon is the authoritative window/taskbar icon for Login, main shell, integrated report surfaces, import/admin dialogs and other WinForms windows.
- BT-BRAND-APP-002: Windows Forms inherit application icon behaviour from a common BinTracker form base rather than setting icons ad hoc.
- BT-BRAND-APP-003: The main left navigation shows the BinTracker product logo separately from future customer/business branding.
- BT-BRAND-APP-004: BinTracker product branding and configurable Business Information branding are separate concepts.


## Customer Statement entry points

- BT-REPORT-STATEMENT-010: Customer Statement workflow is available from both the Customers screen and the Reports launcher.
- BT-REPORT-STATEMENT-011: Both entry points use one shared generation workflow; do not duplicate save/open logic.
- BT-REPORT-STATEMENT-012: Reports entry point supports Customer search on Enter, optional inactive-customer inclusion, customer selection and statement generation.
- BT-REPORT-STATEMENT-013: Double-clicking a customer in the Reports statement window opens the shared statement workflow.


## Monthly Summary Report

- BT-REPORT-MONTHLY-001: Select a calendar month and summarize physical OUT, IN and Net movement.
- BT-REPORT-MONTHLY-002: Future months are not selectable; service logic defensively clamps future requests to the current month.
- BT-REPORT-MONTHLY-003: Current-month activity runs only through today.
- BT-REPORT-MONTHLY-004: Provide This Month and Last Month shortcuts.
- BT-REPORT-MONTHLY-005: Filter by customer, authoritative configured Container Type and normal movement Source.
- BT-REPORT-MONTHLY-006: Opening Adjustments are excluded by default and included only explicitly.
- BT-REPORT-MONTHLY-007: Customer free-text filter applies on Enter; month/dropdown/checkbox filters refresh live.
- BT-REPORT-MONTHLY-008: Summary rows are grouped by customer + Container Type and show OUT, IN and Net.
- BT-REPORT-MONTHLY-009: OUT/IN/Net columns sort by numeric values, not formatted strings.
- BT-REPORT-MONTHLY-010: PDF and CSV preserve the current visible grid order.
- BT-REPORT-MONTHLY-011: PDF generation is audited as `MONTHLY_SUMMARY_REPORT_GENERATED`.


## Report export auditing

- BT-REPORT-EXPORT-AUDIT-001: Every successful report CSV export writes an audit event.
- BT-REPORT-EXPORT-AUDIT-002: CSV audit context records report identity, relevant date/date range, row count, exported filename and applicable filters/view options.
- BT-REPORT-EXPORT-AUDIT-003: CSV contents are not copied into the audit trail.
- BT-REPORT-EXPORT-AUDIT-004: If the CSV file is created but audit persistence fails, warn the operator explicitly rather than silently pretending the export was audited.


## Commercial release compliance

- BT-REL-013: Before commercial v1 release, complete the governed inventory and review of redistributed direct/material transitive dependencies, commercial-use/licence eligibility, required copyright/licence/notice attribution, distributable notice material, asset/icon/font provenance, QuestPDF eligibility, SQLite/native redistribution obligations and an SBOM-equivalent inventory; validate required material in the package and record final reviewed signoff. This is a planned release/productisation gate, distinct from BT-PV1-009 activation and Security Batch H scanning. No legal conclusion or eligibility decision is pre-recorded.
- BT-PV1-009 remains post-v1 unless the unresolved commercial decision explicitly reschedules activation into v1; alternatively commercial v1 may deliberately ship without technical activation. No choice has been made.
