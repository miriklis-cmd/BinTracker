# Excel Import Wizard

## Goal

Import legacy/customer workbook data without silently damaging current BinTracker data.

## Current workflow

### 1. Analyse

Administrators select `.xlsx` or `.xlsm`.

BinTracker reads the workbook without requiring Excel, discovers worksheets/used ranges, identifies candidate customer/snapshot rows and reports structural/duplicate warnings.

Analysis rejects inputs above the governed 32 MiB file, 2,048 package-entry, 256 MiB expanded-package, 64 MiB entry, 32 MiB XML-part, 1,024 XML-part, 2,000,000 XML-element, 64-sheet, 100,000-row-per-sheet/200,000-total-row, 250,000-cell-per-sheet/500,000-total-cell, 256-used-column and 500,000-per-sheet/1,000,000-total rectangular used-range budgets. File bytes and ZIP-directory declarations are checked before decompression; actual expansion and streaming XML/worksheet structure are bounded before ClosedXML allocation/traversal.

No database writes occur during Analyse.

### 2. Map

Every worksheet is classified as:

- **Source** — authoritative rows eligible for Import;
- **Validation** — reconciliation/checking information only;
- **Report** — workbook output/report layout, never imported;
- **Ignore** — unrelated/unsupported sheet.

The current legacy workbook defaults its operational Update Account / Update Cash sheets to Source.

### 3. Review

Review compares Source customers with the live BinTracker database. **Resolve issues** opens an issues-only repair view with customer, worksheet/source row, conflicting values and affected balances/movements:

- existing matches;
- existing match override;
- new customer Create / Skip;
- normalized spacing/punctuation variants;
- explicit exact-existing type-mismatch confirmation while retaining BinTracker type;
- safe cross-sheet source selection that refuses distinct excluded movement/incompatible snapshot data;
- legacy container aliases;
- unknown container-token mapping;
- authoritative balance reconciliation, dependent-row replanning and reasoned verified missing B/Fwd including deliberate zero.

Decisions remain wizard-session state while navigating Back/Next.

#### Review resolution correction — BT-IMP-004 / BT-IMP-023

The operator reported Review blocked by one type mismatch, one Source-sheet conflict, three unresolved-customer balance rows and one missing B/Fwd, while all three former action counts were zero. The new issues-only entry repairs supported parent issues and rechecks their dependent balance rows while leaving independent problems visible.

| Warning | Actual current meaning | Current action/limitation |
|---|---|---|
| Source-sheet conflict | The normalized customer identity occurs with more than one detected customer type among Source entries. JOP on both Update Cash and Update Account is this case. | The operator may explicitly select one source. The selection is validated before filtering and each excluded populated/movement-bearing row must consume its own exact included duplicate. One included row cannot justify dropping two exclusions. Absent/stale/same-type/unsafe selections exclude nothing and an unresolved conflict stays blocked. |
| Customer type mismatch | Exactly one detected source type disagrees with the matched BinTracker customer's type. | Confirm the exact existing customer ID and retain its saved BinTracker type. A conflicting Confirm/Override decision fails closed. If the live ID/type changes, Step 3 shows a blocking stale repair; **Clear stale repair** removes it and its prior confirmation, then the current live match must be explicitly reconfirmed. Master-type changes remain in the authorised Customer editor followed by re-review. |
| Unresolved customer matching | A balance row has no matching review customer, or its customer is `TypeMismatch`/`SourceConflict`. | Parent-linked rows are replanned after repair; independent problems stay visible. |
| B/Fwd missing | A snapshot has no parsed brought-forward value. | Enter an explicitly verified signed value (zero allowed) and reason. Preview recalculates; successful execution records durable source/value/reason provenance. |
| Excel total mismatch | B/Fwd + OUT - IN disagrees with the workbook target. | Needs affected-row investigation; it must not be silently imported. |

Customer matches shows Review status and Source worksheet. Balance reconciliation and its larger view show customer, worksheet and source row. Review and Cancel remain write-free; decisions survive Back/Next for the same analysed source, enter the execution request fingerprint and are rebuilt against live database state inside the import transaction. Legacy completed requests with no issue decisions retain their pre-alpha.28 fingerprint and exact replay behavior; non-empty decisions are fingerprinted.

BT-IMP-023 records the new verified-opening and conflict-selection rule. It does not permit summing sheets, silently discarding distinct movements, merging identities, combining incompatible snapshots or silently changing customer type. Any case outside the safe selection rule remains blocked pending an approved rule/source correction. BT-IMP-014 execution diagnostics remain separate.

### 4. Import

Step 4 is implemented.

Immediately before writing, BinTracker:

- re-fingerprints the workbook;
- rejects a workbook changed after preflight;
- re-checks exact completed-file import protection;
- rebuilds/validates customer matching and reconciliation against the live database.

Then one SQLite transaction:

- creates confirmed new customers;
- uses confirmed existing-customer targets;
- writes opening adjustments;
- writes cutover-day OUT/IN movements;
- links every generated movement to the ImportRun through `BinMovement.ImportRunId`;
- records a completed ImportRun and audit event.

A failure rolls the whole transaction back. This is now covered by an integration test that injects a failure after the final database SaveChanges and before CommitAsync, then proves that all import writes disappear.

## Legacy snapshot rule

For a workbook containing:

- B/Fwd;
- today's OUT;
- today's IN;
- Total;

the model is:

`Opening adjustment = Excel B/Fwd - current BinTracker balance`

then:

`Projected = current + opening adjustment + OUT - IN`

Excel Total is validation data and is not imported as another balance.

Opening adjustments are bookkeeping/cutover position. They must not appear in reports as physical Taken/Returned movements.

## Customer matching

Current matching progressively uses:

1. exact customer code;
2. case-insensitive customer code;
3. code ignoring spacing/punctuation;
4. name ignoring spacing/punctuation only when exactly one existing customer matches.

No fuzzy/edit-distance auto-merge is used.

Examples such as `S & J` / `S&J` are normalized to the same identity.

## Legacy Buyer/container rules

For the current legacy profile:

- no explicit token → **Blue Bin**;
- `(Y)` → **Yellow Bin**;
- `(Bulk)` → **Bulk Bin**.

An unknown explicit token such as `(Tub)` is never guessed as Blue. It blocks until mapped to a Container Type.

These rules belong to this legacy import profile and must not become assumptions for unrelated future spreadsheets.

## New customers

Unmatched customers require explicit:

- **Create** with editable proposed name; or
- **Skip**.

Unconfirmed customers block readiness. Skipped customer balance rows are excluded.

## Existing customers

Automatic matches require operator confirmation or override before Import readiness.

## Re-import

Exact successful workbook fingerprints are blocked.

A different workbook for the same cutover date enters the implemented controlled Replace/Correct workflow described in `ReimportSafety.md`; it is compared before execution and requires explicit operator confirmation.

## Core importer status

Analyse, Map, eligible customer decisions, transactional execution, exact-reimport blocking, changed-workbook Replace/Correct, ImportRun provenance/history and correction-difference persistence are implemented. Review detects the conflicts above but cannot yet resolve them; the earlier broad claim that it resolves customer type conflicts was incorrect.

## Remaining importer work before v1.0

- resolve the reported Review conflict/row-discovery dead end after agreeing the required data decisions;
- improved execution failure report with useful row/customer/container context (BT-IMP-014, distinct from Review);
- deferred Review icon/rounded-card polish.

Import Run history/details UI is implemented and is no longer a remaining item.

## Post-v1.0 import ideas

- Explicit import intent: **Customers only**, **Customers + opening balances**, or **Full migration (customers + balances + movements)**.
- Customer-only import may accept names-only lists, code + name, CSV/XLSX customer masters or custom workbooks; it reuses matching/normalisation/merge preview but does not require container mapping, B/Fwd, OUT/IN or balance reconciliation.
- Reusable Import Profiles: legacy/custom profiles, a standard BinTracker import template and configurable mappings for other businesses.
- Persist legacy token aliases inside future Import Profiles rather than only the current wizard session.
- Optional fuzzy-match suggestions requiring explicit operator approval; never automatic fuzzy merge.

## Changed-workbook correction

A changed fingerprint for an already-completed cutover date enters correction mode. Step 4 reviews the net differences and requires explicit Replace/Correct confirmation. The previous import is removed from the reconciliation baseline. The correction baseline uses legitimate history strictly before the cutover date, so same-day/later Manual/Batch activity remains on top rather than being absorbed into the corrected Excel opening position.

The accepted runtime uses the schema17 lineage layer under schema18 hardening; the local P4 candidate extends startup to schema19 Communications integration while retaining that lineage authority. Comparison obtains the replacement pre-cutover baseline from the single corrected operational projection authority, excludes the selected previous ImportRun exactly once, and execution participates in the caller-owned serializable transaction. Ordinary new imports use the same authority through `DateOnly.MaxValue`, preserving their established whole-ledger temporal scope rather than adopting the replacement cutoff. Projection failure/cancellation is fail-closed with no raw fallback or surviving import write. Previous ImportRun movement count/net remain persisted forensic evidence. Explicit schema16 compatibility fixtures retain their legacy calculation; they are not normal production composition.


## Correction UI

Step 4 preflight includes the active cutover date. When a changed workbook corresponds to a previously completed cutover, the normal Import action becomes **Replace / Correct** and an amber warning identifies the previous run. Clicking it opens the correction comparison before any database write.


Correction differences are grouped by stable configured container identity (`ContainerTypeId`), not by legacy/display wording. The review shows the configured container name to the operator.


## Import history

Settings → Import History provides the post-import provenance view. It is read-only and shows every Import Run, replacement relationships, source fingerprint and generated movement records.


## Correction provenance snapshot

Successful Replace/Correct execution persists the approved resolved customer/container differences on the corrected ImportRun before deleting the previous run's generated movement rows. This is displayed later in Import History.
