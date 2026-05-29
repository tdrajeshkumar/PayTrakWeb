# Adjustment Ledger Semantics

`dbo.SalaryAdjustment` is treated as the operational adjustment ledger for the web adjustment platform.

## Authority

- Committed adjustments are append-oriented ledger entries.
- The adjustment workspace and adjustment import workflow are the only supported mutation paths.
- `TransactionWorkspace` editing semantics do not apply to this ledger.

## Mutation Rules

- New adjustment: insert.
- Exact duplicate for the same employee, component, month, and year: reject.
- Different amount for the same employee, component, month, and year: surface as conflict and reject commit.
- Ambiguous overwrite condition: reject.
- Historical committed rows: preserve.

## Provenance

- Manual and import origins are exposed through `dbo.AdjustmentLedgerMetadata`.
- Workspace retrieval must show source, created-by, created-on, and remarks when available.
- Missing metadata is treated as legacy manual provenance for backward compatibility.

## Workspace Rules

- Retrieval is query-backed and paged.
- Employee history is diagnostic and read-only.
- Manual adjustment creation follows `Create -> Validate -> Review -> Commit -> Audit`.
- Committed ledger rows are not edited or deleted in place.

## Deferred Semantics

The following remain intentionally out of scope until a future workflow phase defines them explicitly:

- overwrite
- destructive delete
- supersession chains
- approval workflow
- asynchronous background orchestration
