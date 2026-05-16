window.TransactionGridState = (function () {
    let gridState = createEmptyState();

    function initialize(container) {
        gridState = createEmptyState();

        if (!container) {
            return getSnapshot();
        }

        const rowElements = container.querySelectorAll('tr[data-row-id]');
        rowElements.forEach(function (rowElement) {
            const rowId = (rowElement.dataset.rowId || '').toString();
            if (!rowId || gridState.rows[rowId]) {
                return;
            }

            gridState.rows[rowId] = {
                rowId: rowId,
                employeeCode: (rowElement.dataset.employeeCode || '').toString(),
                rowVersion: (rowElement.dataset.rowVersion || '').toString(),
                lastModifiedOn: (rowElement.dataset.lastModifiedOn || '').toString(),
                isDirty: rowElement.classList.contains('dirty-row'),
                cellIds: []
            };
        });

        const inputElements = container.querySelectorAll('.transaction-grid-input[data-cell-id]');
        inputElements.forEach(function (inputElement) {
            const metadata = window.TransactionGridValidation.readMetadata(inputElement);
            const cellId = (inputElement.dataset.cellId || '').toString();
            const rowId = (inputElement.dataset.rowId || '').toString();
            const columnKey = (inputElement.dataset.columnKey || '').toString();
            const originalValue = (inputElement.dataset.originalValue || '').toString();
            const rawValue = (inputElement.dataset.rawValue || inputElement.value || '').toString();
            const originalNormalizedValue = window.TransactionGridValidation.normalizeValue(originalValue, metadata);
            const currentNormalizedValue = window.TransactionGridValidation.normalizeValue(rawValue, metadata);

            gridState.cells[cellId] = {
                cellId: cellId,
                rowId: rowId,
                columnKey: columnKey,
                originalValue: originalValue,
                originalNormalizedValue: originalNormalizedValue,
                currentValue: rawValue,
                currentDisplayValue: inputElement.value || '',
                currentNormalizedValue: currentNormalizedValue,
                isDirty: false,
                validationErrors: [],
                metadata: metadata
            };

            if (gridState.rows[rowId]) {
                gridState.rows[rowId].cellIds.push(cellId);
            }
        });

        return getSnapshot();
    }

    function reset() {
        gridState = createEmptyState();
        return getSnapshot();
    }

    function updateCell(change) {
        const cell = gridState.cells[change.cellId];
        if (!cell) {
            return null;
        }

        // TODO Phase 3+: extend this state mutation pipeline for undo support and server-side validation reconciliation.
        cell.currentValue = change.rawValue;
        cell.currentDisplayValue = change.displayValue;
        cell.currentNormalizedValue = change.normalizedValue;
        cell.validationErrors = (change.validationErrors || []).slice();
        cell.isDirty = cell.validationErrors.length === 0
            && normalizeComparableValue(cell.currentNormalizedValue) !== normalizeComparableValue(cell.originalNormalizedValue);

        const row = gridState.rows[cell.rowId];
        if (row) {
            row.isDirty = row.cellIds.some(function (cellId) {
                const rowCell = gridState.cells[cellId];
                return !!rowCell && rowCell.isDirty;
            });
        }

        return {
            cell: cloneCell(cell),
            row: row ? cloneRow(row) : null,
            dirtyRowCount: getDirtyRowCount(),
            hasDirtyRows: hasDirtyRows()
        };
    }

    function getSnapshot() {
        return {
            rows: Object.values(gridState.rows).map(cloneRow),
            cells: Object.values(gridState.cells).map(cloneCell),
            dirtyRowCount: getDirtyRowCount(),
            hasDirtyRows: hasDirtyRows()
        };
    }

    function getDirtyChanges() {
        return Object.values(gridState.cells)
            .filter(function (cell) {
                return cell.isDirty;
            })
            .map(function (cell) {
                return {
                    rowId: cell.rowId,
                    cellId: cell.cellId,
                    columnKey: cell.columnKey,
                    originalValue: cell.originalValue,
                    newValue: cell.currentValue
                };
            });
    }

    function buildSavePayload(context) {
        const rows = Object.values(gridState.rows)
            .filter(function (row) {
                return row.isDirty;
            })
            .map(function (row) {
                return {
                    rowId: row.rowId,
                    employeeCode: row.employeeCode,
                    payGroupId: context.payGroupId,
                    wageDateFrom: context.wageDateFrom,
                    wageDateTo: context.wageDateTo,
                    rowVersion: row.rowVersion || null,
                    lastModifiedOn: row.lastModifiedOn || null,
                    cells: row.cellIds
                        .map(function (cellId) {
                            return gridState.cells[cellId];
                        })
                        .filter(function (cell) {
                            return !!cell;
                        })
                        .map(function (cell) {
                            return {
                                columnKey: cell.columnKey,
                                originalValue: cell.originalValue,
                                currentValue: cell.currentValue
                            };
                        })
                };
            });

        return {
            moduleType: context.moduleType,
            payGroupId: context.payGroupId,
            wageDateFrom: context.wageDateFrom,
            wageDateTo: context.wageDateTo,
            rows: rows
        };
    }

    function commitSavedRows(rowIds) {
        (rowIds || []).forEach(function (rowId) {
            const row = gridState.rows[rowId];
            if (!row) {
                return;
            }

            row.isDirty = false;

            row.cellIds.forEach(function (cellId) {
                const cell = gridState.cells[cellId];
                if (!cell) {
                    return;
                }

                cell.originalValue = cell.currentValue;
                cell.originalNormalizedValue = cell.currentNormalizedValue;
                cell.isDirty = false;
                cell.validationErrors = [];
            });
        });

        return getSnapshot();
    }

    function applyValidationErrors(errors) {
        const errorList = errors || [];
        Object.values(gridState.cells).forEach(function (cell) {
            cell.validationErrors = [];
        });

        errorList.forEach(function (error) {
            const cell = findCell(error.rowId, error.columnKey);
            if (cell) {
                cell.validationErrors = [error.errorMessage];
            }
        });

        return getSnapshot();
    }

    function hasDirtyRows() {
        return getDirtyRowCount() > 0;
    }

    function getDirtyRowCount() {
        return Object.values(gridState.rows).filter(function (row) {
            return row.isDirty;
        }).length;
    }

    function createEmptyState() {
        return {
            rows: {},
            cells: {}
        };
    }

    function cloneRow(row) {
        return {
            rowId: row.rowId,
            employeeCode: row.employeeCode,
            rowVersion: row.rowVersion,
            lastModifiedOn: row.lastModifiedOn,
            isDirty: row.isDirty,
            cellIds: row.cellIds.slice()
        };
    }

    function cloneCell(cell) {
        return {
            cellId: cell.cellId,
            rowId: cell.rowId,
            columnKey: cell.columnKey,
            originalValue: cell.originalValue,
            currentValue: cell.currentValue,
            currentDisplayValue: cell.currentDisplayValue,
            currentNormalizedValue: cell.currentNormalizedValue,
            isDirty: cell.isDirty,
            validationErrors: cell.validationErrors.slice(),
            metadata: Object.assign({}, cell.metadata)
        };
    }

    function normalizeComparableValue(value) {
        return value === null || value === undefined ? '' : value.toString();
    }

    function findCell(rowId, columnKey) {
        const row = gridState.rows[rowId];
        if (!row) {
            return null;
        }

        for (let index = 0; index < row.cellIds.length; index += 1) {
            const cell = gridState.cells[row.cellIds[index]];
            if (cell && cell.columnKey === columnKey) {
                return cell;
            }
        }

        return null;
    }

    return {
        initialize: initialize,
        reset: reset,
        updateCell: updateCell,
        getSnapshot: getSnapshot,
        getDirtyChanges: getDirtyChanges,
        buildSavePayload: buildSavePayload,
        commitSavedRows: commitSavedRows,
        applyValidationErrors: applyValidationErrors,
        hasDirtyRows: hasDirtyRows,
        getDirtyRowCount: getDirtyRowCount
    };
})();
