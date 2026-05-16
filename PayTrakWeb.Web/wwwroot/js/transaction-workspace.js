window.PayTrakTransactionWorkspace = (function ($) {
    const selectors = {
        moduleType: '#transactionModuleType',
        payGroup: '#payGroupId',
        payGroupDescription: '#payGroupDescription',
        wageFrom: '#wageDateFrom',
        wageTo: '#wageDateTo',
        employeeSearch: '#employeeSearch',
        employeeTableBody: '#employeeSelectionTableBody',
        employeeCheckbox: '.transaction-workspace-employee-check',
        entryMode: 'input[name="entryMode"]:checked',
        defaultEntryMode: 'input[name="entryMode"][value="1"]',
        totalCount: '#employeeTotalCount',
        selectedCount: '#employeeSelectedCount',
        gridContainer: '#transactionGridContainer',
        gridInput: '.transaction-grid-input',
        dirtyRowCount: '#transactionGridDirtyRowCount',
        dirtySnapshot: '#transactionGridDirtySnapshot',
        placeholderText: '#detailPlaceholderText',
        requestToken: 'input[name="__RequestVerificationToken"]',
        buttons: {
            loadEmployees: '#btnLoadEmployees',
            retrieveGrid: '#btnRetrieveGrid',
            saveTransactions: '#btnSaveTransactions',
            employeeSearch: '#btnEmployeeSearch',
            selectAll: '#btnSelectAll',
            saveSelection: '#btnSaveSelection',
            loadSelection: '#btnLoadSelection',
            clearSelection: '#btnClearSelection',
            resetWorkspace: '#btnResetWorkspace',
            closeWorkspace: '#btnCloseWorkspace'
        }
    };

    const state = {
        moduleType: 0,
        employees: [],
        initialGridMarkup: '',
        gridSnapshot: {
            rows: [],
            cells: [],
            dirtyRowCount: 0,
            hasDirtyRows: false
        }
    };

    $(document).ready(function () {
        state.moduleType = parseInt($(selectors.moduleType).val() || '0', 10);
        state.initialGridMarkup = $(selectors.gridContainer).html() || '';
        bindEvents();
        initializeGridInteractions();
        updateCounts();

        if (window.PayTrakShortcuts) {
            window.PayTrakShortcuts.register({
                save: $(selectors.buttons.saveTransactions).length ? selectors.buttons.saveTransactions : selectors.buttons.saveSelection,
                clear: selectors.buttons.resetWorkspace,
                cancel: selectors.buttons.closeWorkspace
            });
        }
    });

    function bindEvents() {
        $(selectors.payGroup).on('change', loadPayGroupDetails);
        $(selectors.buttons.loadEmployees).on('click', loadEmployees);
        $(selectors.buttons.retrieveGrid).on('click', retrieveGrid);
        $(selectors.buttons.saveTransactions).on('click', saveTransactions);
        $(selectors.buttons.employeeSearch).on('click', loadEmployees);
        $(selectors.buttons.selectAll).on('click', toggleSelectAll);
        $(selectors.buttons.saveSelection).on('click', saveSelection);
        $(selectors.buttons.loadSelection).on('click', loadSelection);
        $(selectors.buttons.clearSelection).on('click', clearSavedSelection);
        $(selectors.buttons.resetWorkspace).on('click', resetWorkspace);
        $('input[name="entryMode"]').on('change', updatePlaceholder);
        $(selectors.buttons.closeWorkspace).on('click', function () {
            window.history.back();
        });
        $(selectors.employeeTableBody).on('change', selectors.employeeCheckbox, handleSelectionChange);
        $(selectors.gridContainer).on('input', selectors.gridInput, handleGridInput);
        $(selectors.gridContainer).on('focusout', selectors.gridInput, handleGridBlur);
    }

    function loadPayGroupDetails() {
        const payGroupId = getPayGroupId();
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
                $(selectors.wageFrom).val(response.data.wageDateFrom || '');
                $(selectors.wageTo).val(response.data.wageDateTo || '');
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
            searchText: ($(selectors.employeeSearch).val() || '').toString().trim(),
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
                PayTrakCommon.showMessage(response.message || 'Employees loaded successfully.', true);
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
                PayTrakCommon.showMessage(response.message || 'Employee selections saved successfully.', !!response.success);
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
                PayTrakCommon.showMessage(response.message || 'Saved employee selections loaded successfully.', true);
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
                PayTrakCommon.showMessage(response.message || 'Saved employee selections cleared successfully.', true);
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to clear saved employee selections.'), false);
            });
    }

    function resetWorkspace() {
        $(selectors.payGroup).val('');
        $(selectors.employeeSearch).val('');
        $(selectors.defaultEntryMode).prop('checked', true);
        clearPayGroupDetails();
        state.employees = [];
        renderEmployees();
        resetGridContainer();
        updateCounts();
        updatePlaceholder();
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

        if (!state.employees.length) {
            $tbody.html('<tr class="transaction-workspace-empty-row"><td colspan="3">Use Search to load employees for the selected pay group.</td></tr>');
            return;
        }

        // TODO Phase 2+: add paging or virtualization once transaction datasets become large enough to exceed practical DOM rendering.
        const rows = state.employees.map(function (employee) {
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
        const saveContext = buildSaveContext();
        const payGroupId = saveContext.payGroupId;
        const wageFrom = saveContext.wageDateFrom;
        const wageTo = saveContext.wageDateTo;

        if (!window.TransactionGridState) {
            PayTrakCommon.showMessage('Grid state is not available for save.', false);
            return;
        }

        if (!payGroupId || !wageFrom || !wageTo) {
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

                state.gridSnapshot = window.TransactionGridState.commitSavedRows(
                    payload.rows.map(function (row) {
                        return row.rowId;
                    })
                );
                refreshGridVisualState();
                syncDirtySummary();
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

    function updatePlaceholder() {
        if (!$(selectors.placeholderText).length) {
            return;
        }

        const payGroupId = getPayGroupId();
        const selectedCount = getSelectedEmployeeCodes().length;

        if (!payGroupId) {
            $(selectors.placeholderText).text('Choose a pay group, load employees if needed, and use Retrieve to build the metadata-driven payroll grid.');
            return;
        }

        if (!state.employees.length) {
            $(selectors.placeholderText).text('The workspace is configured for the selected pay group. Load employees to support selection persistence before retrieving transaction details.');
            return;
        }

        // TODO Phase 3+: connect this status area to editable cells, transaction save orchestration, validation, totals, import overlays, and keyboard navigation feedback.
        $(selectors.placeholderText).text(selectedCount
            ? selectedCount + ' employee(s) selected. Use Retrieve to load the shared payroll grid for Selection mode.'
            : 'Employees are loaded. Retrieve can load all employees, or you can choose Selection mode and save or load employee subsets.');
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
        $(selectors.wageFrom).val('');
        $(selectors.wageTo).val('');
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

    function initializeGridInteractions() {
        if (!window.TransactionGridState) {
            return;
        }

        state.gridSnapshot = window.TransactionGridState.initialize($(selectors.gridContainer).get(0));
        syncDirtySummary();
    }

    function handleGridInput() {
        const input = this;
        const result = updateGridStateFromInput(input, false);
        if (!result) {
            return;
        }

        applyGridVisualState(input, result);
    }

    function handleGridBlur() {
        const input = this;
        const result = updateGridStateFromInput(input, true);
        if (!result) {
            return;
        }

        applyGridVisualState(input, result);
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

        if (validationResult.isValid) {
            if (document.activeElement !== input || displayValue !== input.value) {
                input.value = displayValue;
            }
        }

        $input.toggleClass('input-validation-error', validationResult.validationErrors.length > 0);
        $cell.toggleClass('dirty-cell', stateUpdate.cell.isDirty);
        $row.toggleClass('dirty-row', !!stateUpdate.row && stateUpdate.row.isDirty);
        $cell.find('.transaction-workspace-grid-error-message')
            .text(validationResult.validationErrors.length ? validationResult.validationErrors[0] : '');

        syncDirtySummary();
    }

    function syncDirtySummary() {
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

        state.gridSnapshot = window.TransactionGridState.applyValidationErrors(result.validationErrors || []);
        refreshGridVisualState();
        syncDirtySummary();
        PayTrakCommon.showMessage(result.message || 'Save validation failed.', false);
    }

    function refreshGridVisualState() {
        $(selectors.gridContainer).find('tr[data-row-id]').each(function () {
            const rowId = ($(this).data('row-id') || '').toString();
            const rowState = findRowSnapshot(rowId);
            $(this).toggleClass('dirty-row', !!rowState && rowState.isDirty);
        });

        $(selectors.gridContainer).find('.transaction-workspace-grid-cell[data-cell-id]').each(function () {
            const cellId = ($(this).data('cell-id') || '').toString();
            const cellState = findCellSnapshot(cellId);
            const $cell = $(this);
            const $input = $cell.find(selectors.gridInput);
            const errorText = cellState && cellState.validationErrors.length ? cellState.validationErrors[0] : '';

            $cell.toggleClass('dirty-cell', !!cellState && cellState.isDirty);
            $cell.find('.transaction-workspace-grid-error-message').text(errorText);
            $input.toggleClass('input-validation-error', !!errorText);

            if (cellState && !cellState.isDirty && !errorText && $input.length) {
                $input.attr('data-original-value', cellState.originalValue);
                $input.attr('data-raw-value', cellState.currentValue);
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

    function buildSaveContext() {
        return {
            moduleType: state.moduleType,
            payGroupId: getPayGroupId(),
            wageDateFrom: toIsoDateTime(($(selectors.wageFrom).val() || '').toString().trim()),
            wageDateTo: toIsoDateTime(($(selectors.wageTo).val() || '').toString().trim())
        };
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
})(jQuery);
