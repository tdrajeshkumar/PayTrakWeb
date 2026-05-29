window.PayTrakSalaryDetailEngine = (function ($) {
    const state = {
        mode: 0,
        initialPayGroupId: 0,
        modeConfig: {
            allowSelection: true,
            isSelectionMandatory: true,
            enableLoad: true,
            persistSelectionSeparately: true,
            allowNegative: false,
            enableValueEditing: true,
            enableBulkPaste: false,
            gridMode: 1
        },
        payGroups: [],
        payGroupId: 0,
        employees: [],
        salaryDetails: [],
        componentDefinitions: [],
        selectionMode: false,
        wagePeriodFromIso: '',
        wagePeriodToIso: '',
        salaryTable: null,
        employeeTable: null
    };

    let employeeSearchTimer = 0;

    $(document).ready(function () {
        state.mode = parseInt($('#salaryMode').val() || '0', 10);
        state.initialPayGroupId = parseInt($('#initialPayGroupId').val() || '0', 10);
        bindEvents();
        initializeView();
        loadLookupMasters();

        if (window.PayTrakShortcuts) {
            window.PayTrakShortcuts.register({
                save: '#btnSave',
                clear: '#btnClear',
                cancel: '#btnClear'
            });
        }
    });

    function bindEvents() {
        $('#payGroupId').on('change', handlePayGroupChange);
        $('input[name="entryType"]').on('change', handleEntryTypeChange);
        $('#btnRetrieve').on('click', retrieveSalaryDetails);
        $('#btnRefreshEmployees').on('click', refreshEmployees);
        $('#btnLoad').on('click', loadSelectedEmployees);
        $('#btnSave').on('click', saveSelectedEmployees);
        $('#btnClear').on('click', clearScreen);
        $('#btnClose').on('click', closeScreen);
        $('#selectAllEmployees').on('change', handleSelectAll);
        $('#employeeGridTable tbody').on('change', '.salary-fixed-employee-check', handleEmployeeSelectionChange);
        $('#employeeSearch').on('input', handleEmployeeSearch);
        $('#employeeSearch').on('keydown', handleEmployeeSearchKeyDown);
        $('#salaryTableSearch').on('input', applySalarySearch);
        $('#salaryTableSearch').on('keydown', handleSalarySearchKeyDown);
    }

    function initializeView() {
        updateEntryTypeUi();
        renderEmployeeTable();
        renderSalaryTable();
        updateCounts();
        updateActionState();
    }

    function loadLookupMasters() {
        $.get('/SalaryDetail/GetLookupMasters', { mode: state.mode })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load pay groups.', false);
                    return;
                }

                const data = response.data || {};
                applyModeConfiguration(data.configuration || {});
                state.payGroups = Array.isArray(data.payGroups) ? data.payGroups : [];
                bindPayGroupOptions();

                if (state.payGroups.length > 0) {
                    const hasRequestedInitial = state.initialPayGroupId > 0
                        && state.payGroups.some(function (item) { return item.id === state.initialPayGroupId; });
                    const initialPayGroupId = hasRequestedInitial
                        ? state.initialPayGroupId
                        : (state.payGroups[0].id || 0);
                    $('#payGroupId').val(initialPayGroupId.toString());
                    state.payGroupId = initialPayGroupId;
                    loadPayGroupContext(false);
                    return;
                }

                updateActionState();
                updateStatusText();
            })
            .fail(function () {
                PayTrakCommon.showMessage('Unable to load salary detail lookup data.', false);
            });
    }

    function bindPayGroupOptions() {
        const options = ['<option value="">Select pay group</option>'];

        state.payGroups.forEach(function (item) {
            options.push('<option value="' + item.id + '">' + PayTrakCommon.escapeHtml(item.name) + '</option>');
        });

        $('#payGroupId').html(options.join(''));
    }

    function handlePayGroupChange() {
        const payGroupId = parseInt($('#payGroupId').val() || '0', 10);
        resetScreenState(false);
        state.payGroupId = payGroupId;

        if (state.payGroupId > 0) {
            loadPayGroupContext(true);
        }
    }

    function handleEntryTypeChange() {
        state.selectionMode = $('input[name="entryType"]:checked').val() === 'selection';
        $('#employeeSearch').val('');

        if (state.employeeTable && state.employeeTable.search) {
            state.employeeTable.search('').draw();
        }

        updateEntryTypeUi();
        updateCounts();
        updateStatusText();
        updateActionState();
    }

    function updateEntryTypeUi() {
        const allowSelection = !!state.modeConfig.allowSelection;
        $('#entryTypeSelection').closest('label').toggle(allowSelection);

        if (!allowSelection) {
            $('#entryTypeAll').prop('checked', true);
            state.selectionMode = false;
        }
    }

    function updateActionState() {
        $('#btnLoad').toggle(!!state.modeConfig.enableLoad);
        $('#btnSave').toggle(!!state.modeConfig.persistSelectionSeparately);
        $('#btnRefreshEmployees').prop('disabled', !state.payGroupId);
        updateRetrieveState();
    }

    function searchPayGroup(showSuccessMessage) {
        if (!state.payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.get('/SalaryDetail/Search', { mode: state.mode, payGroupId: state.payGroupId })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load pay group details.', false);
                    return;
                }

                applyModeConfiguration(response.data && response.data.configuration ? response.data.configuration : {});
                applySearchState(response.data || {});
                renderEmployeeTable();
                renderSalaryTable();
                updateCounts();
                updateStatusText();
                updateActionState();
                if (showSuccessMessage !== false) {
                    PayTrakCommon.showMessage(response.message || 'Pay group details loaded successfully.', true);
                }
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load pay group details.'), false);
            });
    }

    function loadPayGroupContext(showSuccessMessage) {
        if (!state.payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.get('/SalaryDetail/GetLookupMasters', { mode: state.mode, payGroupId: state.payGroupId })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load pay group details.', false);
                    return;
                }

                const payload = response.data || {};
                applyModeConfiguration(payload.configuration || {});
                applyLookupState(payload);
                state.componentDefinitions = Array.isArray(payload.componentDefinitions) ? payload.componentDefinitions : [];
                state.employees = [];
                state.salaryDetails = [];
                renderEmployeeTable();
                renderSalaryTable();
                updateCounts();
                updateStatusText();
                updateActionState();
                if (showSuccessMessage !== false) {
                    PayTrakCommon.showMessage(response.message || 'Pay group details loaded successfully.', true);
                }
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load pay group details.'), false);
            });
    }

    function refreshEmployees() {
        if (!state.payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        searchPayGroup(true);
    }

    function retrieveSalaryDetails() {
        if (!validateSearchState()) {
            return;
        }

        const selectedCodes = getSelectedEmployeeCodes();
        const retrieveSelectedOnly = !!state.modeConfig.allowSelection && (selectedCodes.length > 0 || state.selectionMode);

        if (selectedCodes.length > 0) {
            state.selectionMode = true;
            $('#entryTypeSelection').prop('checked', true);
            updateEntryTypeUi();
        }

        const request = {
            payGroupId: state.payGroupId,
            mode: state.mode,
            isSelectedEmployeesOnly: retrieveSelectedOnly,
            wagePeriodFrom: state.wagePeriodFromIso,
            wagePeriodTo: state.wagePeriodToIso,
            employeeCodes: retrieveSelectedOnly ? selectedCodes : []
        };

        $.ajax({
            url: '/SalaryDetail/Retrieve',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify(request)
        })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load salary details.', false);
                    return;
                }

                const payload = response.data || {};
                state.salaryDetails = Array.isArray(payload.salaryDetails) ? payload.salaryDetails : [];

                renderSalaryTable();
                updateCounts();
                updateStatusText();
                updateActionState();
                PayTrakCommon.hideMessages();
            })
            .fail(function (xhr) {
                state.salaryDetails = [];
                renderSalaryTable();
                updateCounts();
                updateStatusText();
                updateActionState();
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load salary details.'), false);
            });
    }

    function loadSelectedEmployees() {
        if (!state.modeConfig.enableLoad) {
            PayTrakCommon.showMessage('Load is not enabled for this payroll mode.', false);
            return;
        }

        if (!state.payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        $.get('/SalaryDetail/GetSelectedEmployees', { payGroupId: state.payGroupId, mode: state.mode })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load saved employee selections.', false);
                    return;
                }

                state.employees = normalizeEmployees(response.data || []);
                state.salaryDetails = [];
                state.selectionMode = state.employees.some(function (employee) {
                    return !!employee.selected;
                });
                $(state.selectionMode ? '#entryTypeSelection' : '#entryTypeAll').prop('checked', true);
                updateEntryTypeUi();
                renderEmployeeTable();
                renderSalaryTable();
                updateCounts();
                updateStatusText();
                updateActionState();
                PayTrakCommon.showMessage(response.message || 'Saved employee selections loaded successfully.', true);
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to load saved employee selections.'), false);
            });
    }

    function saveSelectedEmployees() {
        if (!state.modeConfig.persistSelectionSeparately) {
            PayTrakCommon.showMessage('Selection persistence is not enabled for this payroll mode.', false);
            return;
        }

        if (!state.payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return;
        }

        const payload = {
            payGroupId: state.payGroupId,
            mode: state.mode,
            employeeCodes: getSelectedEmployeeCodes()
        };

        $.ajax({
            url: '/SalaryDetail/Save',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify(payload)
        })
            .done(function (response) {
                PayTrakCommon.showMessage(response.message || 'Employee selections saved successfully.', !!response.success);
            })
            .fail(function (xhr) {
                PayTrakCommon.showMessage(readErrorMessage(xhr, 'Unable to save selected employees.'), false);
            });
    }

    function clearScreen() {
        $('#payGroupId').val('');
        $('input[name="entryType"][value="all"]').prop('checked', true);
        state.selectionMode = false;
        state.payGroupId = 0;
        resetScreenState(true);
        updateEntryTypeUi();
        updateActionState();
        PayTrakCommon.hideMessages();
    }

    function closeScreen() {
        window.history.back();
    }

    function resetScreenState(clearPayGroup) {
        state.employees = [];
        state.salaryDetails = [];
        state.componentDefinitions = [];
        state.wagePeriodFromIso = '';
        state.wagePeriodToIso = '';
        $('#employeeSearch').val('');
        $('#salaryTableSearch').val('');
        $('#selectAllEmployees').prop('checked', false).prop('indeterminate', false);
        renderEmployeeTable();
        renderSalaryTable();
        updateCounts();
        updateStatusText();

        if (clearPayGroup) {
            clearPayGroupMeta();
        } else {
            $('#payGroupDescription').val('');
            $('#wagePeriodFrom').val('');
            $('#wagePeriodTo').val('');
        }
    }

    function clearPayGroupMeta() {
        $('#payGroupDescription').val('');
        $('#wagePeriodFrom').val('');
        $('#wagePeriodTo').val('');
    }

    function applyLookupState(data) {
        state.payGroupId = data.payGroupId || state.payGroupId;
        state.wagePeriodFromIso = normalizeServerDate(data.wageFrom);
        state.wagePeriodToIso = normalizeServerDate(data.wageTo);
        $('#payGroupDescription').val(data.payGroupDescription || '');
        $('#wagePeriodFrom').val(formatDisplayDate(state.wagePeriodFromIso));
        $('#wagePeriodTo').val(formatDisplayDate(state.wagePeriodToIso));
    }

    function applySearchState(data) {
        applyLookupState(data);
        state.componentDefinitions = Array.isArray(data.componentDefinitions) ? data.componentDefinitions : [];
        state.employees = normalizeEmployees(data.employees || []);
        state.salaryDetails = [];
    }

    function applyModeConfiguration(configuration) {
        state.modeConfig = {
            allowSelection: configuration.allowSelection !== false,
            isSelectionMandatory: configuration.isSelectionMandatory !== false,
            enableLoad: configuration.enableLoad !== false,
            persistSelectionSeparately: configuration.persistSelectionSeparately !== false,
            allowNegative: !!configuration.allowNegative,
            enableValueEditing: configuration.enableValueEditing !== false,
            enableBulkPaste: !!configuration.enableBulkPaste,
            gridMode: configuration.gridMode || 1
        };
    }

    function validateSearchState() {
        if (!state.payGroupId) {
            PayTrakCommon.showMessage('Please select a pay group first.', false);
            return false;
        }

        if (!state.wagePeriodFromIso || !state.wagePeriodToIso) {
            PayTrakCommon.showMessage('Please select a pay group and load employee data first.', false);
            return false;
        }

        if (state.selectionMode && state.modeConfig.isSelectionMandatory && getSelectedEmployeeCodes().length === 0) {
            PayTrakCommon.showMessage('Please select at least one employee.', false);
            return false;
        }

        return true;
    }

    function normalizeEmployees(employees) {
        return (employees || []).map(function (employee) {
            return {
                empCode: employee.empCode || '',
                name: employee.name || '',
                selected: !!employee.selected
            };
        });
    }

    function renderEmployeeTable() {
        const hasRows = state.employees.length > 0;
        const $tbody = $('#employeeGridTable tbody');

        if (!hasRows) {
            destroyTable(state.employeeTable);
            state.employeeTable = null;
            $tbody.html('<tr class="salary-fixed-empty-row"><td colspan="3">Select a pay group to load employees for selection.</td></tr>');
            updateSelectAllState();
            return;
        }

        state.employeeTable = PayTrakDataTable.initialize({
            tableId: 'employeeGridTable',
            data: state.employees,
            columns: [
                {
                    data: 'selected',
                    title: 'Select',
                    orderable: false,
                    searchable: false,
                    className: 'salary-fixed-select-col',
                    render: function (value, type, row) {
                        if (type !== 'display') {
                            return value;
                        }

                        return '<input type="checkbox" class="form-check-input salary-fixed-employee-check" data-code="'
                            + PayTrakCommon.escapeHtml(row.empCode) + '"' + (value ? ' checked' : '') + ' />';
                    }
                },
                { data: 'empCode', title: 'Emp Code' },
                { data: 'name', title: 'Name' }
            ],
            rowIdField: 'empCode',
            options: {
                paging: true,
                pageLength: 10,
                searching: true,
                info: false,
                ordering: true,
                autoWidth: false,
                scrollX: false,
                dom: 'lrtip'
            }
        });

        updateSelectAllState();
    }

    function renderSalaryTable() {
        const $tbody = $('#salaryGridTable tbody');

        if (!state.salaryDetails.length) {
            destroyTable(state.salaryTable);
            state.salaryTable = null;
            $('#salaryGridTable thead').html('<tr><th>Emp Code</th><th>Name</th></tr>');
            $tbody.html('<tr class="salary-fixed-empty-row"><td colspan="2">Retrieve loads dynamic salary rows. Selection mode loads values after employees are selected.</td></tr>');
            return;
        }

        const columns = buildSalaryColumns();
        bindSalaryHeader(columns);
        state.salaryTable = PayTrakDataTable.initialize({
            tableId: 'salaryGridTable',
            data: state.salaryDetails,
            columns: columns,
            options: {
                paging: true,
                pageLength: 10,
                searching: true,
                info: false,
                ordering: true,
                autoWidth: false,
                scrollX: true,
                paging: false,
                scrollCollapse: true,
                dom: 'lrtip'
            }
        });

        applySalarySearch();
    }

    function buildSalaryColumns() {
        const componentColumns = [];
        const seenColumns = {};

        state.componentDefinitions.forEach(function (component) {
            if (component && !seenColumns[component]) {
                seenColumns[component] = true;
                componentColumns.push(component);
            }
        });

        state.salaryDetails.forEach(function (row) {
            const components = row.components || {};
            Object.keys(components).forEach(function (key) {
                if (!seenColumns[key]) {
                    seenColumns[key] = true;
                    componentColumns.push(key);
                }
            });
        });

        const columns = [
            { data: 'empCode', title: 'Emp Code', orderable: true },
            { data: 'employeeName', title: 'Name', orderable: true }
        ];

        componentColumns.forEach(function (component) {
            columns.push({
                data: null,
                title: component,
                orderable: false,
                className: 'salary-fixed-number-cell salary-fixed-component-col',
                render: function (_, type, row) {
                    const value = row.components && Object.prototype.hasOwnProperty.call(row.components, component)
                        ? row.components[component]
                        : null;

                    if (type !== 'display') {
                        return value;
                    }

                    return formatDecimal(value);
                }
            });
        });

        return columns;
    }

    function bindSalaryHeader(columns) {
        const headerHtml = '<tr>' + columns.map(function (column) {
            const className = column.className ? ' class="' + column.className + '"' : '';
            return '<th' + className + '>' + PayTrakCommon.escapeHtml(column.title || '') + '</th>';
        }).join('') + '</tr>';

        $('#salaryGridTable thead').html(headerHtml);
    }

    function handleEmployeeSelectionChange() {
        const code = ($(this).data('code') || '').toString();
        const selected = $(this).is(':checked');
        const employee = state.employees.find(function (item) {
            return item.empCode === code;
        });

        if (employee) {
            employee.selected = selected;
        }

        syncSelectionModeWithCheckedEmployees();

        updateSelectAllState();
        updateCounts();
        updateStatusText();
        updateActionState();
    }

    function handleSelectAll() {
        const shouldSelect = $('#selectAllEmployees').is(':checked');
        const rows = state.employeeTable
            ? state.employeeTable.rows({ search: 'applied' }).data().toArray()
            : state.employees;

        rows.forEach(function (employeeRow) {
            const employee = state.employees.find(function (item) {
                return item.empCode === employeeRow.empCode;
            });

            if (employee) {
                employee.selected = shouldSelect;
            }
        });

        syncSelectionModeWithCheckedEmployees();
        renderEmployeeTable();
        updateCounts();
        updateStatusText();
        updateActionState();
    }

    function handleEmployeeSearch() {
        window.clearTimeout(employeeSearchTimer);
        employeeSearchTimer = window.setTimeout(function () {
            const term = ($('#employeeSearch').val() || '').toString().trim();

            if (term && !state.selectionMode && state.modeConfig.allowSelection) {
                state.selectionMode = true;
                $('#entryTypeSelection').prop('checked', true);
                updateEntryTypeUi();
            }

            applyEmployeeFilter(term);
            updateStatusText();
            updateActionState();
        }, 150);
    }

    function handleEmployeeSearchKeyDown(event) {
        if (event.key !== 'Escape' && event.key !== 'Esc') {
            return;
        }

        event.preventDefault();
        event.stopPropagation();
        $('#employeeSearch').val('');
        state.selectionMode = false;
        $('#entryTypeAll').prop('checked', true);
        updateEntryTypeUi();
        applyEmployeeFilter('');
        updateStatusText();
        updateActionState();
    }

    function applyEmployeeFilter(term) {
        const normalized = (term || '').toString().trim();

        if (state.employeeTable && state.employeeTable.search) {
            state.employeeTable.search(normalized).draw();
        }
        updateSelectAllState();
        updateCounts();
    }

    function applySalarySearch() {
        const term = ($('#salaryTableSearch').val() || '').toString();
        if (state.salaryTable && state.salaryTable.search) {
            state.salaryTable.search(term).draw();
        }
    }

    function handleSalarySearchKeyDown(event) {
        if (event.key !== 'Escape' && event.key !== 'Esc') {
            return;
        }

        event.preventDefault();
        event.stopPropagation();
        $('#salaryTableSearch').val('');
        applySalarySearch();
    }

    function updateSelectAllState() {
        const $selectAll = $('#selectAllEmployees');

        if (!state.employeeTable || !state.employees.length) {
            $selectAll.prop('checked', false).prop('indeterminate', false);
            return;
        }

        const visibleRows = state.employeeTable.rows({ search: 'applied' }).data().toArray();
        if (!visibleRows.length) {
            $selectAll.prop('checked', false).prop('indeterminate', false);
            return;
        }

        const selectedCount = visibleRows.filter(function (employee) {
            return !!employee.selected;
        }).length;

        $selectAll.prop('checked', selectedCount > 0 && selectedCount === visibleRows.length);
        $selectAll.prop('indeterminate', selectedCount > 0 && selectedCount < visibleRows.length);
    }

    function updateCounts() {
        $('#loadedRecords').val(state.salaryDetails.length.toString());
        $('#employeeRecords').val(state.employees.length.toString());
        $('#selectedRecords').val(getSelectedEmployeeCodes().length.toString());
    }

    function updateStatusText() {
        $('#employeeGridStatus').text(state.employees.length
            ? 'Employees loaded for selected pay group'
            : 'Select a pay group to load employees');

        if (!state.wagePeriodFromIso || !state.wagePeriodToIso) {
            $('#salaryGridStatus').text('Select a pay group before retrieval');
            return;
        }

        if (!state.salaryDetails.length && state.selectionMode) {
            $('#salaryGridStatus').text('Select employees, then Retrieve to load salary values');
            return;
        }

        if (!state.salaryDetails.length && state.componentDefinitions.length) {
            $('#salaryGridStatus').text(state.componentDefinitions.length + ' component columns ready. Run Retrieve to load salary values.');
            return;
        }

        $('#salaryGridStatus').text(state.salaryDetails.length
            ? 'Dynamic components loaded'
            : 'Run Retrieve to load salary details');
    }

    function getSelectedEmployeeCodes() {
        return state.employees
            .filter(function (employee) {
                return employee.selected;
            })
            .map(function (employee) {
                return employee.empCode;
            });
    }

    function buildForgeryHeaders() {
        const token = $('input[name="__RequestVerificationToken"]').val() || '';
        return {
            RequestVerificationToken: token
        };
    }

    function normalizeServerDate(value) {
        if (!value) {
            return '';
        }

        const date = new Date(value);
        if (Number.isNaN(date.getTime())) {
            return '';
        }

        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return year + '-' + month + '-' + day;
    }

    function formatDisplayDate(value) {
        if (!value) {
            return '';
        }

        const parts = value.split('-');
        if (parts.length !== 3) {
            return value;
        }

        return parts[2] + '/' + parts[1] + '/' + parts[0];
    }

    function formatDecimal(value) {
        if (value === null || value === undefined || value === '') {
            return '';
        }

        const number = Number(value);
        if (Number.isNaN(number)) {
            return PayTrakCommon.escapeHtml(value);
        }

        return number.toFixed(3);
    }

    function readErrorMessage(xhr, fallbackMessage) {
        if (xhr && xhr.responseJSON && xhr.responseJSON.message) {
            return xhr.responseJSON.message;
        }

        return fallbackMessage;
    }

    function destroyTable(instance) {
        if (!instance || !instance.destroy) {
            return;
        }

        instance.destroy();
    }

    function syncSelectionModeWithCheckedEmployees() {
        if (!state.modeConfig.allowSelection) {
            return;
        }

        const hasSelections = getSelectedEmployeeCodes().length > 0;

        if (hasSelections) {
            state.selectionMode = true;
            $('#entryTypeSelection').prop('checked', true);
        } else if ($('input[name="entryType"]:checked').val() !== 'selection') {
            state.selectionMode = false;
            $('#entryTypeAll').prop('checked', true);
        }

        updateEntryTypeUi();
    }

    function updateRetrieveState() {
        const canRetrieve = !!state.payGroupId
            && !!state.wagePeriodFromIso
            && !!state.wagePeriodToIso
            && (!state.selectionMode || getSelectedEmployeeCodes().length > 0);

        $('#btnRetrieve').prop('disabled', !canRetrieve);
        $('#btnRetrieve')
            .toggleClass('salary-fixed-retrieve-btn-hidden', !state.selectionMode && !$('#employeeSearch').is(':focus'))
            .text(state.selectionMode ? 'Retrieve Selected' : 'Retrieve All');
    }
})(jQuery);
