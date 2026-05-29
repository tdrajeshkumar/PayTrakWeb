window.PayTrakUtilitiesViewSalaryData = (function ($) {
    const selectors = {
        page: '.utilities-salary-page',
        form: '.utilities-salary-form',
        requestToken: 'input[name="__RequestVerificationToken"]',
        payGroup: '#payGroupId',
        payGroupDescription: '#payGroupDescription',
        wageFrom: '#wageDateFromDisplay',
        wageTo: '#wageDateToDisplay',
        componentType: '#componentType',
        calculationType: '#calculationType',
        selectedEmployeeCode: '#selectedEmployeeCode',
        employeeSearch: '#employeeTableSearch',
        employeeTableBody: '#salaryEmployeeTableBody',
        employeeCheckbox: '.utilities-salary-employee-check',
        drawer: '#salaryEmployeeDrawer',
        backdrop: '#salaryEmployeeDrawerBackdrop',
        drawerEntryMode: 'input[name="drawerEntryMode"]',
        totalCount: '#salaryEmployeeTotalCount',
        selectedCount: '#salaryEmployeeSelectedCount',
        buttons: {
            toggleDrawer: '#btnToggleEmployeeDrawer',
            hideDrawerPrimary: '#btnHideEmployeeDrawer',
            hideDrawerSecondary: '#btnHideEmployeeDrawerSecondary',
            loadEmployees: '#btnLoadEmployees',
            selectAll: '#btnSelectAll',
            saveSelection: '#btnSaveSelection',
            loadSelection: '#btnLoadSelection',
            clearSelection: '#btnClearSelection',
            openSurface: '#btnOpenResolvedSurface'
        }
    };

    const state = {
        employees: []
    };

    $(document).ready(function () {
        hydrateEmployeesFromDom();
        bindEvents();
        syncEmployeeSearchState();
        updateCounts();

        const lastCommand = (($(selectors.page).data('last-command') || '') + '').toLowerCase();
        if (lastCommand === 'load-employees') {
            openDrawer();
        }
    });

    function bindEvents() {
        $(selectors.buttons.toggleDrawer).on('click', toggleDrawer);
        $(selectors.buttons.hideDrawerPrimary).on('click', closeDrawer);
        $(selectors.buttons.hideDrawerSecondary).on('click', closeDrawer);
        $(selectors.backdrop).on('click', closeDrawer);
        $(selectors.buttons.loadEmployees).on('click', loadEmployees);
        $(selectors.buttons.selectAll).on('click', toggleSelectAll);
        $(selectors.buttons.saveSelection).on('click', saveSelection);
        $(selectors.buttons.loadSelection).on('click', loadSelection);
        $(selectors.buttons.clearSelection).on('click', clearSelection);
        $(selectors.buttons.openSurface).on('click', openResolvedSurface);
        $(selectors.payGroup).on('change', resetDrawerState);
        $(selectors.componentType + ', ' + selectors.calculationType).on('change', syncHiddenSelection);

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

            if (event.key === 'Escape' && isDrawerOpen()) {
                closeDrawer();
            }
        });

        $(selectors.employeeTableBody).on('change', selectors.employeeCheckbox, function () {
            const employeeCode = (($(this).data('employee-code') || '') + '').trim();
            const employee = state.employees.find(function (item) {
                return item.employeeCode === employeeCode;
            });

            if (!employee) {
                return;
            }

            employee.isSelected = $(this).is(':checked');
            syncHiddenSelection();
            updateCounts();
        });
    }

    function loadEmployees() {
        const payGroupId = getPayGroupId();
        if (!payGroupId) {
            showMessage('Please select a pay group first.', false);
            return;
        }

        $.get('/SalaryDetail/Search', {
            mode: 1,
            payGroupId: payGroupId
        })
            .done(function (response) {
                if (!response.success || !response.data) {
                    showMessage(response.message || 'Unable to load employees.', false);
                    return;
                }

                $(selectors.payGroupDescription).val(response.data.payGroupDescription || '');
                $(selectors.wageFrom).val(response.data.wageFrom ? formatDisplayDate(response.data.wageFrom) : '-');
                $(selectors.wageTo).val(response.data.wageTo ? formatDisplayDate(response.data.wageTo) : '-');

                state.employees = normalizeSalaryEmployees(response.data.employees || []);
                renderEmployees();
                updateCounts();
                syncEmployeeSearchState();
                syncHiddenSelection();
                openDrawer();
                hideMessages();
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to load employees.'), false);
            });
    }

    function saveSelection() {
        const resolution = resolveSurface();
        const selectedCodes = getSelectedEmployeeCodes();

        if (!resolution.success) {
            showMessage(resolution.message, false);
            return;
        }

        if (resolution.kind === 'formula') {
            showMessage('Formula view uses direct employee pick. Save selection is not used for this surface.', false);
            return;
        }

        if (!selectedCodes.length) {
            showMessage('Please select at least one employee.', false);
            return;
        }

        persistSelection(resolution, selectedCodes)
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to save selected employees.', false);
                    return;
                }

                hideMessages();
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to save selected employees.'), false);
            });
    }

    function loadSelection() {
        const resolution = resolveSurface();

        if (!resolution.success) {
            showMessage(resolution.message, false);
            return;
        }

        if (resolution.kind === 'formula') {
            showMessage('Formula view uses direct employee pick. Load selection is not used for this surface.', false);
            return;
        }

        loadPersistedSelection(resolution)
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to load saved employee selections.', false);
                    return;
                }

                state.employees = normalizeLoadedEmployees(response.data || []);
                renderEmployees();
                updateCounts();
                syncEmployeeSearchState();
                syncHiddenSelection();
                openDrawer();
                hideMessages();
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to load saved employee selections.'), false);
            });
    }

    function clearSelection() {
        const resolution = resolveSurface();

        state.employees.forEach(function (employee) {
            employee.isSelected = false;
        });
        renderEmployees();
        updateCounts();
        syncHiddenSelection();

        if (!resolution.success || resolution.kind === 'formula') {
            hideMessages();
            return;
        }

        clearPersistedSelection(resolution)
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to clear selected employees.', false);
                    return;
                }

                hideMessages();
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to clear selected employees.'), false);
            });
    }

    function openResolvedSurface() {
        const resolution = resolveSurface();
        const selectedCodes = getSelectedEmployeeCodes();
        const entryMode = getEntryMode();

        if (!resolution.success) {
            showMessage(resolution.message, false);
            return;
        }

        if (resolution.kind === 'formula') {
            if (selectedCodes.length !== 1) {
                showMessage('Please select exactly one employee for Formula salary data.', false);
                return;
            }

            $(selectors.selectedEmployeeCode).val(selectedCodes[0]);
            submitCommand('get-records');
            return;
        }

        const persistenceRequest = entryMode === 'selection'
            ? persistSelection(resolution, selectedCodes)
            : clearPersistedSelection(resolution);

        if (entryMode === 'selection' && selectedCodes.length === 0) {
            showMessage('Please select at least one employee for Selection mode.', false);
            return;
        }

        $(selectors.selectedEmployeeCode).val(selectedCodes[0] || '');
        persistenceRequest
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to prepare employee selection.', false);
                    return;
                }

                submitCommand('get-records');
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to prepare employee selection.'), false);
            });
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
        syncHiddenSelection();
    }

    function renderEmployees() {
        const filterText = (($(selectors.employeeSearch).val() || '') + '').trim().toLowerCase();
        const visibleEmployees = state.employees.filter(function (employee) {
            if (!filterText) {
                return true;
            }

            return employee.employeeCode.toLowerCase().indexOf(filterText) >= 0
                || employee.employeeName.toLowerCase().indexOf(filterText) >= 0;
        });

        if (!state.employees.length) {
            $(selectors.employeeTableBody).html('<tr><td colspan="3" class="text-muted">Use Load Employees to load employees for the selected pay group.</td></tr>');
            return;
        }

        if (!visibleEmployees.length) {
            $(selectors.employeeTableBody).html('<tr><td colspan="3" class="text-muted">No employees match the current search text.</td></tr>');
            return;
        }

        const rows = visibleEmployees.map(function (employee) {
            return '<tr data-employee-code="' + escapeHtml(employee.employeeCode) + '">'
                + '<td class="utilities-salary-select-col"><input type="checkbox" class="form-check-input utilities-salary-employee-check" data-employee-code="'
                + escapeHtml(employee.employeeCode) + '"' + (employee.isSelected ? ' checked' : '') + ' /></td>'
                + '<td>' + escapeHtml(employee.employeeCode) + '</td>'
                + '<td>' + escapeHtml(employee.employeeName) + '</td>'
                + '</tr>';
        });

        $(selectors.employeeTableBody).html(rows.join(''));
    }

    function hydrateEmployeesFromDom() {
        state.employees = [];
        $(selectors.employeeTableBody).find('tr[data-employee-code]').each(function () {
            const row = $(this);
            const employeeCode = ((row.data('employee-code') || '') + '').trim();
            if (!employeeCode) {
                return;
            }

            const checkbox = row.find(selectors.employeeCheckbox).first();
            const cells = row.find('td');

            state.employees.push({
                employeeCode: employeeCode,
                employeeName: (cells.eq(2).text() || '').trim(),
                isSelected: checkbox.is(':checked')
            });
        });

        syncHiddenSelection();
    }

    function resolveSurface() {
        const componentType = (($(selectors.componentType).val() || '') + '').trim().toLowerCase();
        const calculationType = (($(selectors.calculationType).val() || '') + '').trim().toLowerCase();

        if (!componentType || componentType === 'all' || !calculationType || calculationType === 'all') {
            return {
                success: false,
                message: 'Select both component type and calculation type first.'
            };
        }

        if (calculationType === 'fixed') {
            return {
                success: true,
                kind: 'fixed',
                mode: componentType === 'earning' ? 1 : componentType === 'deduction' ? 2 : 3
            };
        }

        if (calculationType === 'variable') {
            return {
                success: true,
                kind: 'variable',
                moduleType: componentType === 'earning' ? 1 : componentType === 'deduction' ? 2 : 3
            };
        }

        if (calculationType === 'formula') {
            return {
                success: true,
                kind: 'formula'
            };
        }

        return {
            success: false,
            message: 'No salary data surface rule matches the selected filters.'
        };
    }

    function persistSelection(resolution, employeeCodes) {
        if (resolution.kind === 'fixed') {
            return $.ajax({
                url: '/SalaryDetail/Save',
                type: 'POST',
                contentType: 'application/json',
                headers: buildForgeryHeaders(),
                data: JSON.stringify({
                    payGroupId: getPayGroupId(),
                    mode: resolution.mode,
                    employeeCodes: employeeCodes
                })
            });
        }

        return $.ajax({
            url: '/TransactionWorkspace/SaveSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: resolution.moduleType,
                payGroupId: getPayGroupId(),
                employeeCodes: employeeCodes
            })
        });
    }

    function loadPersistedSelection(resolution) {
        if (resolution.kind === 'fixed') {
            return $.get('/SalaryDetail/GetSelectedEmployees', {
                payGroupId: getPayGroupId(),
                mode: resolution.mode
            });
        }

        return $.ajax({
            url: '/TransactionWorkspace/LoadSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: resolution.moduleType,
                payGroupId: getPayGroupId()
            })
        });
    }

    function clearPersistedSelection(resolution) {
        if (resolution.kind === 'fixed') {
            return $.ajax({
                url: '/SalaryDetail/ClearSelection',
                type: 'POST',
                contentType: 'application/json',
                headers: buildForgeryHeaders(),
                data: JSON.stringify({
                    payGroupId: getPayGroupId(),
                    mode: resolution.mode
                })
            });
        }

        return $.ajax({
            url: '/TransactionWorkspace/ClearSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                moduleType: resolution.moduleType,
                payGroupId: getPayGroupId()
            })
        });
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

    function getEntryMode() {
        return (($(selectors.drawerEntryMode + ':checked').val() || '') + '').trim().toLowerCase() || 'all';
    }

    function getPayGroupId() {
        return parseInt($(selectors.payGroup).val() || '0', 10);
    }

    function submitCommand(commandValue) {
        const form = $(selectors.form);
        form.find('input[name="command"][data-drawer-submit="true"]').remove();
        $('<input>')
            .attr({
                type: 'hidden',
                name: 'command',
                value: commandValue
            })
            .attr('data-drawer-submit', 'true')
            .appendTo(form);
        form.trigger('submit');
    }

    function resetDrawerState() {
        closeDrawer();
        state.employees = [];
        $(selectors.employeeSearch).val('');
        renderEmployees();
        syncEmployeeSearchState();
        syncHiddenSelection();
        updateCounts();
    }

    function syncHiddenSelection() {
        const selectedCodes = getSelectedEmployeeCodes();
        $(selectors.selectedEmployeeCode).val(selectedCodes[0] || '');
    }

    function updateCounts() {
        $(selectors.totalCount).text(state.employees.length.toString());
        $(selectors.selectedCount).text(getSelectedEmployeeCodes().length.toString());
    }

    function syncEmployeeSearchState() {
        const hasEmployees = state.employees.length > 0;
        $(selectors.employeeSearch).prop('disabled', !hasEmployees);
        if (!hasEmployees) {
            $(selectors.employeeSearch).val('');
        }
    }

    function toggleDrawer() {
        if (isDrawerOpen()) {
            closeDrawer();
            return;
        }

        openDrawer();
    }

    function openDrawer() {
        $(selectors.drawer).addClass('is-open').attr('aria-hidden', 'false');
        $(selectors.backdrop).prop('hidden', false);
        $(selectors.buttons.toggleDrawer).attr('aria-expanded', 'true');
    }

    function closeDrawer() {
        $(selectors.drawer).removeClass('is-open').attr('aria-hidden', 'true');
        $(selectors.backdrop).prop('hidden', true);
        $(selectors.buttons.toggleDrawer).attr('aria-expanded', 'false');
    }

    function isDrawerOpen() {
        return $(selectors.drawer).hasClass('is-open');
    }

    function normalizeSalaryEmployees(employees) {
        return (employees || []).map(function (employee) {
            return {
                employeeCode: (employee.empCode || employee.employeeCode || '').toString(),
                employeeName: (employee.name || employee.employeeName || '').toString(),
                isSelected: !!employee.selected
            };
        });
    }

    function normalizeLoadedEmployees(employees) {
        return (employees || []).map(function (employee) {
            return {
                employeeCode: (employee.empCode || employee.employeeCode || '').toString(),
                employeeName: (employee.name || employee.employeeName || '').toString(),
                isSelected: employee.selected !== undefined ? !!employee.selected : !!employee.isSelected
            };
        });
    }

    function formatDisplayDate(value) {
        const date = new Date(value);
        if (Number.isNaN(date.getTime())) {
            return value;
        }

        const day = String(date.getDate()).padStart(2, '0');
        const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
        const month = months[date.getMonth()];
        const year = date.getFullYear();
        return day + '-' + month + '-' + year;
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

    function showMessage(message, isSuccess) {
        if (window.PayTrakCommon && window.PayTrakCommon.showMessage) {
            window.PayTrakCommon.showMessage(message, isSuccess);
        }
    }

    function hideMessages() {
        if (window.PayTrakCommon && window.PayTrakCommon.hideMessages) {
            window.PayTrakCommon.hideMessages();
        }
    }

    function escapeHtml(value) {
        if (window.PayTrakCommon && window.PayTrakCommon.escapeHtml) {
            return window.PayTrakCommon.escapeHtml(value);
        }

        return $('<div/>').text(value || '').html();
    }
})(jQuery);
