# Payroll Engine Future TODO

Purpose: keep forward-looking architecture and verification work separate from active implementation files.

## Runtime Verification

- Verify `Fixed Earnings`, `Fixed Deductions`, and `Fixed Others` still behave identically after the shared-engine refactor.
- Verify Search, Retrieve, Save, Load, Clear, and selection persistence flows for each currently enabled mode.
- Verify mode configuration does not leak across screens or persist stale JS state between navigations.
- Verify employee selection state remains consistent through filtering, retrieval, load, clear, and re-search operations.
- Verify selected-record counters remain correct and no duplicate employee state is introduced.
- Verify dynamic salary columns rebind correctly across modes, with no duplicated headers and clean DataTable destroy/recreate behavior.
- Verify horizontal scrolling and header behavior remain stable after dynamic grid rebuilds.
- Verify invalid or missing mode configuration fails loudly and predictably before repository execution.
- Verify JS capability enforcement matches configuration flags exactly.

## UI Capability Checks

- Validate `allowSelection = false` hides or disables selection-specific UI and prevents selection-mode behavior.
- Validate `enableLoad = false` hides the Load action and blocks saved-selection loading.
- Validate `persistSelectionSeparately = false` hides or disables selection persistence actions and prevents save/load persistence calls.
- Validate `enableValueEditing = false` renders the salary grid read-only.
- Validate `enableBulkPaste = false` blocks future bulk-paste affordances when introduced.

## Architecture Follow-Ups

- Consider introducing `PayrollModeCapabilities` as a `[Flags]` enum if configuration booleans continue to grow.
- Evaluate introducing `IPayrollPersistenceStrategy` once persistence targets diverge beyond `EmpToProcess`.
- Keep future payroll modules configuration-driven: registration only, no new controller/service/repository/JS engine branches.

## Next Expansion Proof

- Implement one future module such as `Variable Earnings` or `Adjustment Entry` using configuration only.
- Treat that implementation as the proof that the payroll engine abstraction is holding.
