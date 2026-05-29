window.PayTrakTransactionWorkspace = (function ($) {
    const selectors = {
        moduleType: '#transactionModuleType',
        supportsDirectPersistence: '#transactionSupportsDirectPersistence',
        supportsImportWorkflow: '#transactionSupportsImportWorkflow',
        supportsInlineEditing: '#transactionSupportsInlineEditing',
        workflowMode: '#transactionWorkflowMode',
        periodManagedByPayGroup: '#transactionPeriodManagedByPayGroup',
        importMode: '#transactionImportMode',
        importSessionId: '#transactionImportSessionId',
        importWorkbookVersionId: '#transactionImportWorkbookVersionId',
        payGroup: '#payGroupId',
        payGroupDescription: '#payGroupDescription',
        wageFrom: '#wageDateFrom',
        wageTo: '#wageDateTo',
        importWorkbookFile: '#importWorkbookFile',
        employeeSearch: '#employeeSearch',
        employeeDrawer: '#employeeSelectionDrawer',
        employeeDrawerBackdrop: '#employeeSelectionDrawerBackdrop',
        employeeTableBody: '#employeeSelectionTableBody',
        employeeCheckbox: '.transaction-workspace-employee-check',
        entryMode: 'input[name="entryMode"]:checked',
        defaultEntryMode: 'input[name="entryMode"][value="1"]',
        totalCount: '#employeeTotalCount',
        selectedCount: '#employeeSelectedCount',
        gridContainer: '#transactionGridContainer',
        gridInput: '.transaction-grid-input',
        gridRow: 'tr[data-row-id]',
        gridCell: '.transaction-workspace-grid-cell[data-cell-id]',
        totalRowsCount: '#transactionGridTotalRows',
        totalColumnsCount: '#transactionGridTotalColumns',
        dirtyRowCount: '#transactionGridDirtyRowCount',
        dirtySnapshot: '#transactionGridDirtySnapshot',
        placeholderText: '#detailPlaceholderText',
        requestToken: 'input[name="__RequestVerificationToken"]',
        buttons: {
            loadEmployeesSecondary: '#btnLoadEmployeesSecondary',
            retrieveGrid: '#btnRetrieveGrid',
            saveTransactions: '#btnSaveTransactions',
            uploadImportWorkbook: '#btnUploadImportWorkbook',
            selectAll: '#btnSelectAll',
            saveSelection: '#btnSaveSelection',
            loadSelection: '#btnLoadSelection',
            clearSelection: '#btnClearSelection',
            resetWorkspace: '#btnResetWorkspace',
            hideEmployeeDrawer: '#btnHideEmployeeDrawer',
            toggleEmployeeDrawer: '#btnToggleEmployeeDrawer'
        }
    };

    const state = {
        moduleType: 0,
        supportsDirectPersistence: false,
        supportsImportWorkflow: false,
        supportsInlineEditing: false,
        workflowMode: '',
        isImportMode: false,
        periodManagedByPayGroup: true,
        initialPeriodValues: {
            from: '',
            to: ''
        },
        employees: [],
        initialGridMarkup: '',
        gridSnapshot: {
            rows: [],
            cells: [],
            dirtyRowCount: 0,
            hasDirtyRows: false
        },
        gridIndex: createGridIndex(),
        modifiedRowIds: new Set(),
        modifiedCellIds: new Set(),
        dirtySummaryFrame: 0
    };

    $(document).ready(function () {
        state.moduleType = parseInt($(selectors.moduleType).val() || '0', 10);
        state.supportsDirectPersistence = readBooleanValue(selectors.supportsDirectPersistence);
        state.supportsImportWorkflow = readBooleanValue(selectors.supportsImportWorkflow);
        state.supportsInlineEditing = readBooleanValue(selectors.supportsInlineEditing);
        state.workflowMode = ($(selectors.workflowMode).val() || '').toString();
        state.isImportMode = readBooleanValue(selectors.importMode);
        state.periodManagedByPayGroup = readBooleanValue(selectors.periodManagedByPayGroup, true);
        state.initialPeriodValues = {
            from: (($(selectors.wageFrom).val() || '') + '').trim(),
            to: (($(selectors.wageTo).val() || '') + '').trim()
        };
        state.initialGridMarkup = $(selectors.gridContainer).html() || '';
        bindEvents();
        initializeGridInteractions();
        updateCounts();
        syncCapabilityDrivenUi();
        syncEmployeeDrawerUi();

        if (getPayGroupId()) {
            loadPayGroupDetails();
        }

        if (window.PayTrakShortcuts) {
            window.PayTrakShortcuts.register({
                save: $(selectors.buttons.saveTransactions).length ? selectors.buttons.saveTransactions : selectors.buttons.saveSelection,
                clear: selectors.buttons.resetWorkspace,
                cancel: selectors.buttons.hideEmployeeDrawer
            });
        }
    });

    function bindEvents() {
        $(selectors.payGroup).on('change', loadPayGroupDetails);
        $(selectors.buttons.loadEmployeesSecondary).on('click', loadEmployees);
        $(selectors.buttons.retrieveGrid).on('click', retrieveGrid);
        $(selectors.buttons.saveTransactions).on('click', saveTransactions);
        $(selectors.buttons.uploadImportWorkbook).on('click', uploadImportWorkbook);
        $(selectors.buttons.selectAll).on('click', toggleSelectAll);
        $(selectors.buttons.saveSelection).on('click', saveSelection);
        $(selectors.buttons.loadSelection).on('click', loadSelection);
        $(selectors.buttons.clearSelection).on('click', clearSavedSelection);
        $(selectors.buttons.resetWorkspace).on('click', resetWorkspace);
        $('input[name="entryMode"]').on('change', updatePlaceholder);
        $(selectors.buttons.hideEmployeeDrawer).on('click', closeEmployeeDrawer);
        $(selectors.buttons.toggleEmployeeDrawer).on('click', toggleEmployeeDrawer);
        $(selectors.employeeDrawerBackdrop).on('click', closeEmployeeDrawer);
        $(selectors.employeeSearch).on('input', renderEmployees);
        $(selectors.employeeSearch).on('keydown', function (event) {
            if (event.key === 'Escape') {
                $(this).val('');
                renderEmployees();
                event.preventDefault();
                event.stopPropagation();
            }
        });
        $(document).on('keydown', function (event) {
            if ($(event.target).is(selectors.employeeSearch)) {
                return;
            }

            if (event.key === 'Escape' && isEmployeeDrawerOpen()) {
                closeEmployeeDrawer();
            }
        });
        $(selectors.employeeTableBody).on('change', selectors.employeeCheckbox, handleSelectionChange);
        $(selectors.gridContainer).on('input', selectors.gridInput, handleGridInput);
        $(selectors.gridContainer).on('focusout', selectors.gridInput, handleGridBlur);
    }

    function loadPayGroupDetails() {
        const payGroupId = getPayGroupId();
        closeEmployeeDrawer();
        clearPayGroupDetails();
        state.employees = [];
        renderEmployees();
        updateCounts();
        resetGridContainer();
        updatePlaceholder();

        if (!payGroupId) {
            return;
        }

        $.get('/TransactionWorkspace/GetPayGroup', { payGroupId: payGroupId })
            .done(function (response) {
                if (!response.success || !response.data) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load pay group details.', false);
                    return;
                }

                $(selectors.payGroupDescription).val(response.data.name || response.data.shortName || '');
                if (state.periodManagedByPayGroup) {
                    $(selectors.wageFrom).val(response.data.wageDateFrom || '');
                    $(selectors.wageTo).val(response.data.wageDateTo || '');
                }
                resetGridContainer();
                updatePlaceholder();
                PayTrakCommon.hideMessages();
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load pay group details.'), false);
            });
    }

    function loadEmployees() {
        const payGroupId = getPayGroupId();
        if (!payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.get('/TransactionWorkspace/GetEmployees', {
            moduleType: state.moduleType,
            payGroupId: payGroupId,
            searchText: '',
            entryMode: getEntryMode(),
            wageFrom: toIsoDateTime(($(selectors.wageFrom).val() || '').toString().trim()),
            wageTo: toIsoDateTime(($(selectors.wageTo).val() || '').toString().trim())
        })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load employees.', false);
                    return;
                }

                state.employees = normalizeEmployees(response.data || []);
                renderEmployees();
                updateCounts();
                updatePlaceholder();
                openEmployeeDrawer();
                PayTrakCommon.hideMessages();
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load employees.'), false);
            });
    }

    function saveSelection() {
        const payGroupId = getPayGroupId();
        if (!payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.ajax({
            url: '/TransactionWorkspace/SaveSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: state.moduleType,
                payGroupId: payGroupId,
                employeeCodes: getSelectedEmployeeCodes()
            })
        })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to save selected employees.', false);
                    return;
                }

                PayTrakCommon.hideMessages();
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to save selected employees.'), false);
            });
    }

    function loadSelection() {
        const payGroupId = getPayGroupId();
        if (!payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.ajax({
            url: '/TransactionWorkspace/LoadSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: state.moduleType,
                payGroupId: payGroupId
            })
        })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load saved employee selections.', false);
                    return;
                }

                state.employees = normalizeEmployees(response.data || []);
                renderEmployees();
                updateCounts();
                updatePlaceholder();
                openEmployeeDrawer();
                PayTrakCommon.hideMessages();
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load saved employee selections.'), false);
            });
    }

    function clearSavedSelection() {
        const payGroupId = getPayGroupId();
        if (!payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.ajax({
            url: '/TransactionWorkspace/ClearSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: state.moduleType,
                payGroupId: payGroupId
            })
        })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to clear saved employee selections.', false);
                    return;
                }

                state.employees.forEach(function (employee) {
                    employee.isSelected = false;
                });
                renderEmployees();
                updateCounts();
                updatePlaceholder();
                PayTrakCommon.hideMessages();
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to clear saved employee selections.'), false);
            });
    }

    function resetWorkspace() {
        closeEmployeeDrawer();
        $(selectors.payGroup).val('');
        $(selectors.employeeSearch).val('');
        $(selectors.defaultEntryMode).prop('checked', true);
        clearPayGroupDetails();
        state.employees = [];
        renderEmployees();
        resetGridContainer();
        updateCounts();
        updatePlaceholder();
        syncCapabilityDrivenUi();
        PayTrakCommon.hideMessages();
    }

    function toggleSelectAll() {
        if (!state.employees.length) {
            return;
        }

        const shouldSelect = state.employees.some(function (employee) {
            return !employee.isSelected;
        });

        state.employees.forEach(function (employee) {
            employee.isSelected = shouldSelect;
        });

        renderEmployees();
        updateCounts();
    }

    function handleSelectionChange() {
        const employeeCode = ($(this).data('employee-code') || '').toString();
        const employee = state.employees.find(function (item) {
            return item.employeeCode === employeeCode;
        });

        if (!employee) {
            return;
        }

        employee.isSelected = $(this).is(':checked');
        updateCounts();
        updatePlaceholder();
    }

    function renderEmployees() {
        const $tbody = $(selectors.employeeTableBody);
        const filterText = (($(selectors.employeeSearch).val() || '').toString().trim()).toLowerCase();
        const visibleEmployees = state.employees.filter(function (employee) {
            if (!filterText) {
                return true;
            }

            return employee.employeeCode.toLowerCase().indexOf(filterText) >= 0
                || employee.employeeName.toLowerCase().indexOf(filterText) >= 0;
        });

        syncEmployeeSearchState();

        if (!state.employees.length) {
            $tbody.html('<tr class="transaction-workspace-empty-row"><td colspan="3">Use Load Employees to load employees for the selected pay group.</td></tr>');
            return;
        }

        if (!visibleEmployees.length) {
            $tbody.html('<tr class="transaction-workspace-empty-row"><td colspan="3">No employees match the current search text.</td></tr>');
            return;
        }

        // TODO Phase 4+: add paging or virtualization once transaction datasets become large enough to exceed practical DOM rendering.
        const rows = visibleEmployees.map(function (employee) {
            return '<tr>'
                + '<td class="transaction-workspace-check-col"><input type="checkbox" class="form-check-input transaction-workspace-employee-check" data-employee-code="'
                + PayTrakCommon.escapeHtml(employee.employeeCode)
                + '"' + (employee.isSelected ? ' checked' : '') + ' /></td>'
                + '<td>' + PayTrakCommon.escapeHtml(employee.employeeCode) + '</td>'
                + '<td>' + PayTrakCommon.escapeHtml(employee.employeeName) + '</td>'
                + '</tr>';
        });

        $tbody.html(rows.join(''));
    }

    function updateCounts() {
        $(selectors.totalCount).text(state.employees.length.toString());
        $(selectors.selectedCount).text(getSelectedEmployeeCodes().length.toString());
    }

    function retrieveGrid() {
        const payGroupId = getPayGroupId();
        const wageFrom = toIsoDateTime(($(selectors.wageFrom).val() || '').toString().trim());
        const wageTo = toIsoDateTime(($(selectors.wageTo).val() || '').toString().trim());
        const entryMode = getEntryMode();
        const employeeCodes = getSelectedEmployeeCodes();

        if (!payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        if (!wageFrom || !wageTo) {
            PayTrakCommon.showMessage('Wage period is required before retrieval.', false);
            return;
        }

        if (entryMode === 2 && employeeCodes.length === 0) {
            PayTrakCommon.showMessage('Please select at least one employee for Selection mode.', false);
            return;
        }

        setGridLoading(true);

        $.ajax({
            url: '/TransactionWorkspace/Retrieve',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: state.moduleType,
                payGroupId: payGroupId,
                entryMode: entryMode,
                wageFrom: wageFrom,
                wageTo: wageTo,
                employeeCodes: employeeCodes
            })
        })
            .done(function (html) {
                $(selectors.gridContainer).html(html);
                initializeGridInteractions();
                const totalRows = readGridRowCount();
                if (getEntryMode() === 2 && employeeCodes.length > 0) {
                    closeEmployeeDrawer();
                }
                PayTrakCommon.showMessage('Transaction details retrieved successfully' + (totalRows >= 0 ? ' (' + totalRows + ' row(s)).' : '.'), true);
            })
            .fail(function (xhr) {
                resetGridContainer();
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load transaction details.'), false);
            })
            .always(function () {
                setGridLoading(false);
            });
    }

    function saveTransactions() {
        if (!state.supportsDirectPersistence) {
            PayTrakCommon.showMessage(buildDirectSaveDisabledMessage(), false);
            return;
        }

        const saveContext = buildSaveContext();
        if (!window.TransactionGridState) {
            PayTrakCommon.showMessage('Grid state is not available for save.', false);
            return;
        }

        if (!saveContext.payGroupId || !saveContext.wageDateFrom || !saveContext.wageDateTo) {
            PayTrakCommon.showMessage('Pay group and wage period are required before save.', false);
            return;
        }

        const payload = window.TransactionGridState.buildSavePayload(saveContext);
        if (!payload.rows.length) {
            PayTrakCommon.showMessage('No dirty rows were found to save.', false);
            return;
        }

        $.ajax({
            url: '/TransactionWorkspace/Save',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify(payload)
        })
            .done(function (result) {
                if (!result.success) {
                    handleSaveValidationResult(result);
                    return;
                }

                const successfulRowIds = (result.rowResults || [])
                    .filter(function (rowResult) {
                        return !!rowResult && rowResult.success;
                    })
                    .map(function (rowResult) {
                        return rowResult.rowId;
                    });

                state.gridSnapshot = window.TransactionGridState.commitSuccessfulSave(successfulRowIds);
                refreshGridVisualState(successfulRowIds, buildCellIdsForRows(successfulRowIds));
                scheduleDirtySummarySync();
                PayTrakCommon.showMessage(result.message || 'Transaction rows saved successfully.', true);
            })
            .fail(function (xhr) {
                const response = xhr && xhr.responseJSON ? xhr.responseJSON : null;
                if (response && response.validationErrors) {
                    handleSaveValidationResult(response);
                    return;
                }

                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to save transaction details.'), false);
            });
    }

    function uploadImportWorkbook() {
        const payGroupId = getPayGroupId();
        const wageFromText = ($(selectors.wageFrom).val() || '').toString().trim();
        const wageToText = ($(selectors.wageTo).val() || '').toString().trim();
        const wageFrom = toIsoDateTime(wageFromText);
        const wageTo = toIsoDateTime(wageToText);
        const fileInput = $(selectors.importWorkbookFile).get(0);
        const file = fileInput && fileInput.files ? fileInput.files[0] : null;

        if (!payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        if (!wageFrom || !wageTo) {
            PayTrakCommon.showMessage('Wage period is required before import.', false);
            return;
        }

        if (!file) {
            PayTrakCommon.showMessage('Choose a workbook before uploading.', false);
            return;
        }

        const formData = new FormData();
        formData.append('moduleType', state.moduleType);
        formData.append('payGroupId', payGroupId);
        formData.append('wageFrom', wageFromText);
        formData.append('wageTo', wageToText);
        formData.append('importSessionId', (($(selectors.importSessionId).val() || '') + '').trim());
        formData.append('file', file);

        setGridLoading(true);

        $.ajax({
            url: '/TransactionWorkspace/ImportWorkbook',
            type: 'POST',
            processData: false,
            contentType: false,
            headers: buildForgeryHeaders(),
            data: formData
        })
            .done(function (html, textStatus, xhr) {
                const sessionId = xhr && xhr.getResponseHeader
                    ? xhr.getResponseHeader('X-PayTrak-Import-SessionId')
                    : '';
                const workbookVersionId = xhr && xhr.getResponseHeader
                    ? xhr.getResponseHeader('X-PayTrak-Import-WorkbookVersionId')
                    : '';
                if (sessionId) {
                    $(selectors.importSessionId).val(sessionId);
                }
                if (workbookVersionId) {
                    $(selectors.importWorkbookVersionId).val(workbookVersionId);
                }

                $(selectors.gridContainer).html(html);
                initializeGridInteractions();
                const importMessage = xhr && xhr.getResponseHeader
                    ? xhr.getResponseHeader('X-PayTrak-Import-Message')
                    : '';
                const successMessage = importMessage
                    ? 'Import preview loaded. ' + importMessage
                    : 'Import preview loaded successfully. Review the dirty rows and use Save Grid to commit them.';
                PayTrakCommon.showMessage(successMessage, true);
            })
            .fail(function (xhr) {
                resetGridContainer();
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to prepare the import preview.'), false);
            })
            .always(function () {
                setGridLoading(false);
            });
    }

    function updatePlaceholder() {
        if (!$(selectors.placeholderText).length) {
            return;
        }

        const payGroupId = getPayGroupId();
        const selectedCount = getSelectedEmployeeCodes().length;

        if (!payGroupId) {
            $(selectors.placeholderText).text(buildDefaultPlaceholderMessage());
            return;
        }

        if (!state.employees.length) {
            $(selectors.placeholderText).text(buildEmployeeLoadPlaceholderMessage());
            return;
        }

        // TODO Phase 4+: connect this status area to editable cells, transaction save orchestration, validation, totals, import overlays, and keyboard navigation feedback.
        $(selectors.placeholderText).text(selectedCount
            ? selectedCount + ' employee(s) selected. ' + buildRetrievePlaceholderSuffix(true)
            : buildRetrievePlaceholderSuffix(false));
    }

    function getSelectedEmployeeCodes() {
        return state.employees
            .filter(function (employee) {
                return employee.isSelected;
            })
            .map(function (employee) {
                return employee.employeeCode;
            });
    }

    function normalizeEmployees(employees) {
        return (employees || []).map(function (employee) {
            return {
                id: employee.id || 0,
                employeeCode: employee.employeeCode || '',
                employeeName: employee.employeeName || '',
                isSelected: !!employee.isSelected
            };
        });
    }

    function getPayGroupId() {
        return parseInt($(selectors.payGroup).val() || '0', 10);
    }

    function getEntryMode() {
        return parseInt($(selectors.entryMode).val() || '1', 10);
    }

    function clearPayGroupDetails() {
        $(selectors.payGroupDescription).val('');
        if (state.periodManagedByPayGroup) {
            $(selectors.wageFrom).val('');
            $(selectors.wageTo).val('');
            return;
        }

        $(selectors.wageFrom).val(state.initialPeriodValues.from);
        $(selectors.wageTo).val(state.initialPeriodValues.to);
    }

    function toggleEmployeeDrawer() {
        if (isEmployeeDrawerOpen()) {
            closeEmployeeDrawer();
            return;
        }

        openEmployeeDrawer();
    }

    function openEmployeeDrawer() {
        $(selectors.employeeDrawer).addClass('is-open').attr('aria-hidden', 'false');
        $(selectors.employeeDrawerBackdrop).prop('hidden', false);
        $(selectors.buttons.toggleEmployeeDrawer)
            .attr('aria-expanded', 'true')
            .attr('aria-label', 'Hide employee selection');
    }

    function closeEmployeeDrawer() {
        $(selectors.employeeDrawer).removeClass('is-open').attr('aria-hidden', 'true');
        $(selectors.employeeDrawerBackdrop).prop('hidden', true);
        $(selectors.buttons.toggleEmployeeDrawer)
            .attr('aria-expanded', 'false')
            .attr('aria-label', 'Open employee selection');
    }

    function isEmployeeDrawerOpen() {
        return $(selectors.employeeDrawer).hasClass('is-open');
    }

    function syncEmployeeDrawerUi() {
        closeEmployeeDrawer();
    }

    function syncEmployeeSearchState() {
        const hasEmployees = state.employees.length > 0;
        $(selectors.employeeSearch).prop('disabled', !hasEmployees);
        if (!hasEmployees) {
            $(selectors.employeeSearch).val('');
        }
    }

    function resetGridContainer() {
        $(selectors.gridContainer).html(state.initialGridMarkup);
        initializeGridInteractions();
    }

    function setGridLoading(isLoading) {
        if (!$(selectors.gridContainer).length) {
            return;
        }

        if (isLoading) {
            $(selectors.gridContainer).addClass('transaction-workspace-grid-loading');
            $(selectors.gridContainer).html('<div class="transaction-workspace-grid-loading-panel">Loading transaction details...</div>');
            return;
        }

        $(selectors.gridContainer).removeClass('transaction-workspace-grid-loading');
    }

    function readGridRowCount() {
        const totalRows = parseInt($(selectors.gridContainer).find('[data-total-rows]').first().data('total-rows') || '0', 10);
        return Number.isNaN(totalRows) ? -1 : totalRows;
    }

    function readGridColumnCount() {
        const totalColumns = parseInt($(selectors.gridContainer).find('[data-total-columns]').first().data('total-columns') || '0', 10);
        return Number.isNaN(totalColumns) ? 0 : totalColumns;
    }

    function initializeGridInteractions() {
        if (!window.TransactionGridState) {
            return;
        }

        state.gridSnapshot = window.TransactionGridState.initialize($(selectors.gridContainer).get(0));
        state.gridIndex = buildGridIndex();
        state.modifiedRowIds = new Set();
        state.modifiedCellIds = new Set();
        syncGridHeaderCounts();
        scheduleDirtySummarySync();
        syncCapabilityDrivenUi();
    }

    function syncGridHeaderCounts() {
        $(selectors.totalRowsCount).text(Math.max(readGridRowCount(), 0).toString());
        $(selectors.totalColumnsCount).text(readGridColumnCount().toString());
    }

    function buildGridIndex() {
        const index = createGridIndex();
        const container = $(selectors.gridContainer).get(0);
        if (!container) {
            return index;
        }

        container.querySelectorAll(selectors.gridRow).forEach(function (rowElement) {
            const rowId = (rowElement.dataset.rowId || '').toString();
            if (rowId) {
                index.rowsById[rowId] = rowElement;
            }
        });

        container.querySelectorAll(selectors.gridCell).forEach(function (cellElement) {
            const cellId = (cellElement.dataset.cellId || '').toString();
            if (!cellId) {
                return;
            }

            index.cellsById[cellId] = cellElement;
            const input = cellElement.querySelector(selectors.gridInput);
            if (input) {
                index.inputsByCellId[cellId] = input;
            }
        });

        return index;
    }

    function handleGridInput() {
        const result = updateGridStateFromInput(this, false);
        if (result) {
            markGridCellModified(this, result.displayValue);
            applyGridVisualState(this, result);
        }
    }

    function handleGridBlur() {
        const result = updateGridStateFromInput(this, true);
        if (result) {
            applyGridVisualState(this, result);
        }
    }

    function updateGridStateFromInput(input, shouldFormatDisplay) {
        if (!window.TransactionGridValidation || !window.TransactionGridState) {
            return null;
        }

        const validationResult = window.TransactionGridValidation.validateInput(input);
        const displayValue = shouldFormatDisplay && validationResult.isValid
            ? window.TransactionGridValidation.formatForBlur(validationResult.rawValue, validationResult.metadata)
            : validationResult.displayValue;

        const stateUpdate = window.TransactionGridState.updateCell({
            cellId: (input.dataset.cellId || '').toString(),
            rawValue: validationResult.rawValue,
            displayValue: displayValue,
            normalizedValue: validationResult.normalizedValue,
            validationErrors: validationResult.validationErrors
        });

        if (!stateUpdate) {
            return null;
        }

        state.gridSnapshot = window.TransactionGridState.getSnapshot();
        return {
            validationResult: validationResult,
            stateUpdate: stateUpdate,
            displayValue: displayValue
        };
    }

    function applyGridVisualState(input, result) {
        const $input = $(input);
        const $cell = $input.closest('.transaction-workspace-grid-cell');
        const $row = $input.closest('tr[data-row-id]');
        const stateUpdate = result.stateUpdate;
        const validationResult = result.validationResult;
        const displayValue = result.displayValue;

        if (validationResult.isValid && (document.activeElement !== input || displayValue !== input.value)) {
            input.value = displayValue;
        }

        $input.toggleClass('input-validation-error', validationResult.validationErrors.length > 0);
        $cell.toggleClass('dirty-cell', stateUpdate.cell.isDirty);
        $row.toggleClass('dirty-row', !!stateUpdate.row && stateUpdate.row.isDirty);
        $cell.find('.transaction-workspace-grid-error-message')
            .text(validationResult.validationErrors.length ? validationResult.validationErrors[0] : '');

        scheduleDirtySummarySync();
    }

    function markGridCellModified(input, displayValue) {
        const $input = $(input);
        const $cell = $input.closest('.transaction-workspace-grid-cell');
        const $row = $input.closest('tr[data-row-id]');
        const cellId = ($cell.data('cell-id') || '').toString();
        const rowId = ($row.data('row-id') || '').toString();
        const originalValue = ($input.attr('data-original-value') || '').toString();
        const currentValue = (displayValue || $input.val() || '').toString();
        const tooltipText = 'Old: ' + (originalValue || '(blank)') + '\nNew: ' + (currentValue || '(blank)');

        if (rowId) {
            state.modifiedRowIds.add(rowId);
            $row.addClass('changed-row');
        }

        if (cellId) {
            state.modifiedCellIds.add(cellId);
            $cell
                .addClass('changed-cell')
                .attr('title', tooltipText)
                .attr('data-original-display-value', originalValue || '(blank)');
        }
    }

    function scheduleDirtySummarySync() {
        if (state.dirtySummaryFrame) {
            return;
        }

        state.dirtySummaryFrame = window.requestAnimationFrame(function () {
            state.dirtySummaryFrame = 0;
            syncDirtySummaryNow();
        });
    }

    function syncDirtySummaryNow() {
        const dirtyRowCount = state.gridSnapshot && typeof state.gridSnapshot.dirtyRowCount === 'number'
            ? state.gridSnapshot.dirtyRowCount
            : 0;

        $(selectors.dirtyRowCount).text(dirtyRowCount.toString());
        $(selectors.dirtySnapshot).val(JSON.stringify(window.TransactionGridState
            ? window.TransactionGridState.buildSavePayload(buildSaveContext())
            : { rows: [] }));
    }

    function handleSaveValidationResult(result) {
        if (!window.TransactionGridState) {
            PayTrakCommon.showMessage(result.message || 'Save validation failed.', false);
            return;
        }

        const validationErrors = result.validationErrors || [];
        state.gridSnapshot = window.TransactionGridState.applyValidationErrors(validationErrors);
        refreshGridVisualState(extractRowIds(validationErrors), extractCellIds(validationErrors));
        scheduleDirtySummarySync();
        PayTrakCommon.showMessage(result.message || 'Save validation failed.', false);
    }

    function refreshGridVisualState(rowIds, cellIds) {
        const targetRowIds = rowIds && rowIds.length
            ? rowIds
            : Object.keys(state.gridIndex.rowsById);
        const targetCellIds = cellIds && cellIds.length
            ? cellIds
            : Object.keys(state.gridIndex.cellsById);

        targetRowIds.forEach(function (rowId) {
            const rowElement = state.gridIndex.rowsById[rowId];
            const rowState = findRowSnapshot(rowId);
            if (rowElement) {
                $(rowElement).toggleClass('dirty-row', !!rowState && rowState.isDirty);
            }
        });

        targetCellIds.forEach(function (cellId) {
            const cellElement = state.gridIndex.cellsById[cellId];
            const inputElement = state.gridIndex.inputsByCellId[cellId];
            const cellState = findCellSnapshot(cellId);
            if (!cellElement) {
                return;
            }

            const $cell = $(cellElement);
            const errorText = cellState && cellState.validationErrors.length ? cellState.validationErrors[0] : '';
            $cell.toggleClass('dirty-cell', !!cellState && cellState.isDirty);
            $cell.find('.transaction-workspace-grid-error-message').text(errorText);

            if (!inputElement) {
                return;
            }

            const $input = $(inputElement);
            $input.toggleClass('input-validation-error', !!errorText);

            if (cellState) {
                $input.attr('data-original-value', cellState.originalValue);
                $input.attr('data-raw-value', cellState.currentValue);
                if (!errorText && document.activeElement !== inputElement) {
                    inputElement.value = cellState.currentDisplayValue || cellState.currentValue || '';
                }
            }
        });
    }

    function findRowSnapshot(rowId) {
        return (state.gridSnapshot.rows || []).find(function (row) {
            return row.rowId === rowId;
        }) || null;
    }

    function findCellSnapshot(cellId) {
        return (state.gridSnapshot.cells || []).find(function (cell) {
            return cell.cellId === cellId;
        }) || null;
    }

    function buildCellIdsForRows(rowIds) {
        if (!rowIds || !rowIds.length) {
            return [];
        }

        const cellIds = [];
        rowIds.forEach(function (rowId) {
            const rowState = findRowSnapshot(rowId);
            if (rowState && rowState.cellIds) {
                Array.prototype.push.apply(cellIds, rowState.cellIds);
            }
        });
        return cellIds;
    }

    function extractRowIds(validationErrors) {
        const seen = {};
        return (validationErrors || [])
            .map(function (item) {
                return (item.rowId || '').toString();
            })
            .filter(function (rowId) {
                if (!rowId || seen[rowId]) {
                    return false;
                }

                seen[rowId] = true;
                return true;
            });
    }

    function extractCellIds(validationErrors) {
        const cellIds = [];
        (validationErrors || []).forEach(function (item) {
            const rowId = (item.rowId || '').toString();
            const columnKey = (item.columnKey || '').toString();
            const rowState = findRowSnapshot(rowId);
            if (!rowState || !rowState.cellIds || !columnKey) {
                return;
            }

            rowState.cellIds.forEach(function (cellId) {
                const cellState = findCellSnapshot(cellId);
                if (cellState && cellState.columnKey === columnKey) {
                    cellIds.push(cellId);
                }
            });
        });
        return cellIds;
    }

    function buildSaveContext() {
        return {
            moduleType: state.moduleType,
            payGroupId: getPayGroupId(),
            wageDateFrom: toIsoDateTime(($(selectors.wageFrom).val() || '').toString().trim()),
            wageDateTo: toIsoDateTime(($(selectors.wageTo).val() || '').toString().trim()),
            importSessionId: (($(selectors.importSessionId).val() || '') + '').trim() || null,
            importWorkbookVersionId: (($(selectors.importWorkbookVersionId).val() || '') + '').trim() || null
        };
    }

    function syncCapabilityDrivenUi() {
        const $saveButton = $(selectors.buttons.saveTransactions);
        if ($saveButton.length) {
            $saveButton.prop('disabled', !state.supportsDirectPersistence);
        }
    }

    function buildDefaultPlaceholderMessage() {
        if (state.isImportMode) {
            return 'Choose a pay group, confirm the wage period, and upload the workbook to project imported values into the grid.';
        }

        if (!state.supportsDirectPersistence) {
            return 'Choose a pay group, load employees if needed, and use Retrieve to review the metadata-driven adjustment grid in shared workflow mode.';
        }

        return 'Choose a pay group, load employees if needed, and use Retrieve to build the metadata-driven payroll grid.';
    }

    function buildEmployeeLoadPlaceholderMessage() {
        if (state.isImportMode) {
            return 'The workspace is configured. Upload the workbook to preview imported values in the variable salary grid.';
        }

        if (!state.supportsDirectPersistence) {
            return 'The workspace is configured for the selected pay group. Load employees to review adjustment rows before using the import workflow for persistence.';
        }

        return 'The workspace is configured for the selected pay group. Load employees to support selection persistence before retrieving transaction details.';
    }

    function buildRetrievePlaceholderSuffix(hasSelection) {
        if (!state.supportsDirectPersistence) {
            return hasSelection
                ? 'Use Retrieve to review adjustment rows for the selected employees. Direct save remains disabled in this workflow mode.'
                : 'Employees are loaded. Retrieve can review all employees, or you can choose Selection mode and save or load employee subsets before using the import workflow.';
        }

        return hasSelection
            ? 'Use Retrieve to load the shared payroll grid for Selection mode.'
            : 'Employees are loaded. Retrieve can load all employees, or you can choose Selection mode and save or load employee subsets.';
    }

    function buildDirectSaveDisabledMessage() {
        if (state.supportsImportWorkflow) {
            return 'Direct save is disabled for ' + (state.workflowMode || 'this workflow') + '. Use the import workflow for persistence.';
        }

        return 'Direct save is disabled for this module.';
    }

    function readBooleanValue(selector, defaultValue) {
        const value = ($(selector).val() || '').toString().trim().toLowerCase();
        if (!value) {
            return defaultValue === undefined ? false : defaultValue;
        }

        return value === 'true';
    }

    function toIsoDateTime(value) {
        const text = (value || '').toString().trim();
        if (!text) {
            return '';
        }

        const localizedMatch = /^(\d{2})-(\d{2})-(\d{4})(?:\s+(\d{2}):(\d{2})(?::(\d{2}))?)?$/.exec(text);
        if (localizedMatch) {
            const day = localizedMatch[1];
            const month = localizedMatch[2];
            const year = localizedMatch[3];
            const hour = localizedMatch[4] || '00';
            const minute = localizedMatch[5] || '00';
            const second = localizedMatch[6] || '00';
            return year + '-' + month + '-' + day + 'T' + hour + ':' + minute + ':' + second;
        }

        const parsed = new Date(text);
        if (!Number.isNaN(parsed.getTime())) {
            const year = parsed.getFullYear();
            const month = String(parsed.getMonth() + 1).padStart(2, '0');
            const day = String(parsed.getDate()).padStart(2, '0');
            const hour = String(parsed.getHours()).padStart(2, '0');
            const minute = String(parsed.getMinutes()).padStart(2, '0');
            const second = String(parsed.getSeconds()).padStart(2, '0');
            return year + '-' + month + '-' + day + 'T' + hour + ':' + minute + ':' + second;
        }

        return text;
    }

    function buildForgeryHeaders() {
        const token = $(selectors.requestToken).val() || '';
        return {
            RequestVerificationToken: token
        };
    }

    function readErrorMessage(xhr, fallbackMessage) {
        if (xhr && xhr.responseJSON && xhr.responseJSON.message) {
            return xhr.responseJSON.message;
        }

        return fallbackMessage;
    }

    function createGridIndex() {
        return {
            rowsById: {},
            cellsById: {},
            inputsByCellId: {}
        };
    }
})(jQuery);
