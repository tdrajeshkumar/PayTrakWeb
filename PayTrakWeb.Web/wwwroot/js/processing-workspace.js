window.PayTrakProcessingWorkspace = (function ($) {
    const selectors = {
        requestToken: 'input[name="__RequestVerificationToken"]',
        messageHost: '#processingMessageHost',
        activePayGroup: '.processing-active-pay-group',
        launchPayGroup: '.processing-launch-pay-group',
        payGroupRows: '#processingPayGroupTableBody tr',
        activePayGroupLabel: '#activePayGroupLabel',
        wageFrom: '#processingWageFrom',
        wageTo: '#processingWageTo',
        employeeSearch: '#processingEmployeeSearch',
        employeeCount: '#processingEmployeeCount',
        selectedCount: '#processingSelectedCount',
        employeeTableBody: '#processingEmployeeTableBody',
        activeEmployeeCount: '#processingActiveEmployeeCount',
        savedSelectionCount: '#processingSavedSelectionCount',
        tempPayrollCount: '#processingTempPayrollCount',
        tempTaxCount: '#processingTempTaxCount',
        runningWarning: '#processingRunningWarning',
        latestStatus: '#processingLatestStatus',
        latestStatusMeta: '#processingLatestStatusMeta',
        jobSummary: '#processingJobSummary',
        jobMetrics: '#processingJobMetrics',
        jobItemsBody: '#processingJobItemsBody',
        buttons: {
            loadEmployees: '#btnLoadEmployees',
            loadSavedSelection: '#btnLoadSavedSelection',
            saveSelection: '#btnSaveSelection',
            clearSelection: '#btnClearSelection',
            refreshReadiness: '#btnRefreshReadiness',
            startProcessing: '#btnStartPayrollProcessing'
        }
    };

    const state = {
        activePayGroupId: 0,
        employees: [],
        readiness: null,
        currentJobId: null,
        pollingHandle: null
    };

    $(document).ready(function () {
        bindEvents();
    });

    function bindEvents() {
        $(document).on('change', selectors.activePayGroup, handleActivePayGroupChange);
        $(selectors.buttons.loadEmployees).on('click', loadEmployees);
        $(selectors.buttons.loadSavedSelection).on('click', loadSavedSelection);
        $(selectors.buttons.saveSelection).on('click', saveSelection);
        $(selectors.buttons.clearSelection).on('click', clearSelection);
        $(selectors.buttons.refreshReadiness).on('click', refreshReadiness);
        $(selectors.buttons.startProcessing).on('click', startProcessing);
        $(selectors.employeeSearch).on('input', renderEmployees);
        $(selectors.employeeTableBody).on('change', '.processing-employee-check', handleEmployeeSelectionChange);
    }

    function handleActivePayGroupChange() {
        state.activePayGroupId = parseInt($(this).val() || '0', 10);
        state.employees = [];
        renderEmployees();

        const $row = $(this).closest('tr');
        $(selectors.activePayGroupLabel).text(($row.data('pay-group-name') || 'Select a pay group').toString());

        if (!state.activePayGroupId) {
            clearPayGroupDetails();
            renderReadiness(null);
            return;
        }

        loadPayGroupDetails(state.activePayGroupId);
        refreshReadiness();
    }

    function loadPayGroupDetails(payGroupId) {
        $.get('/Processing/GetPayGroup', { payGroupId: payGroupId })
            .done(function (response) {
                if (!response.success || !response.data) {
                    showMessage(response.message || 'Unable to load pay group details.', false);
                    return;
                }

                $(selectors.wageFrom).val(formatDate(response.data.wageDateFrom));
                $(selectors.wageTo).val(formatDate(response.data.wageDateTo));
                showMessage('', true);
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to load pay group details.'), false);
            });
    }

    function refreshReadiness() {
        if (!state.activePayGroupId) {
            showMessage('Select an active pay group first.', false);
            return;
        }

        $.get('/Processing/GetOperationalState', { payGroupId: state.activePayGroupId })
            .done(function (response) {
                if (!response.success || !response.data) {
                    showMessage(response.message || 'Unable to load readiness.', false);
                    return;
                }

                state.readiness = response.data;
                renderReadiness(response.data);
                showMessage('', true);
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to load readiness.'), false);
            });
    }

    function loadEmployees() {
        if (!state.activePayGroupId) {
            showMessage('Select an active pay group first.', false);
            return;
        }

        $.get('/Processing/GetEmployees', {
            payGroupId: state.activePayGroupId,
            searchText: ''
        })
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to load employees.', false);
                    return;
                }

                state.employees = normalizeEmployees(response.data || []);
                renderEmployees();
                showMessage('', true);
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to load employees.'), false);
            });
    }

    function loadSavedSelection() {
        if (!state.activePayGroupId) {
            showMessage('Select an active pay group first.', false);
            return;
        }

        $.ajax({
            url: '/Processing/LoadSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                payGroupId: state.activePayGroupId,
                employeeCodes: []
            })
        })
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to load saved employee selections.', false);
                    return;
                }

                state.employees = normalizeEmployees(response.data || []);
                renderEmployees();
                showMessage('', true);
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to load saved employee selections.'), false);
            });
    }

    function saveSelection() {
        if (!state.activePayGroupId) {
            showMessage('Select an active pay group first.', false);
            return;
        }

        $.ajax({
            url: '/Processing/SaveSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                payGroupId: state.activePayGroupId,
                employeeCodes: getSelectedEmployeeCodes()
            })
        })
            .done(function (response) {
                showMessage(response.message || 'Employee selections saved successfully.', !!response.success);
                if (response.success) {
                    refreshReadiness();
                }
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to save employee selections.'), false);
            });
    }

    function clearSelection() {
        if (!state.activePayGroupId) {
            showMessage('Select an active pay group first.', false);
            return;
        }

        $.ajax({
            url: '/Processing/ClearSelection',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({
                payGroupId: state.activePayGroupId,
                employeeCodes: []
            })
        })
            .done(function (response) {
                if (!response.success) {
                    showMessage(response.message || 'Unable to clear employee selections.', false);
                    return;
                }

                state.employees.forEach(function (employee) {
                    employee.isSelected = false;
                });
                renderEmployees();
                refreshReadiness();
                showMessage(response.message || 'Selected employees cleared successfully.', true);
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to clear employee selections.'), false);
            });
    }

    function startProcessing() {
        const targets = $(selectors.launchPayGroup + ':checked').map(function () {
            const $row = $(this).closest('tr');
            return {
                payGroupId: parseInt($(this).val() || '0', 10),
                payGroupName: ($row.data('pay-group-name') || '').toString()
            };
        }).get();

        if (!targets.length) {
            showMessage('Select at least one pay group to process.', false);
            return;
        }

        $.ajax({
            url: '/Processing/Start',
            type: 'POST',
            contentType: 'application/json',
            headers: buildForgeryHeaders(),
            data: JSON.stringify({ targets: targets })
        })
            .done(function (response) {
                if (!response.success || !response.data) {
                    showMessage(response.message || 'Unable to start payroll processing.', false);
                    return;
                }

                state.currentJobId = response.data;
                startPolling();
                showMessage(response.message || 'Payroll processing started successfully.', true);
            })
            .fail(function (xhr) {
                showMessage(readErrorMessage(xhr, 'Unable to start payroll processing.'), false);
            });
    }

    function startPolling() {
        stopPolling();
        pollJobStatus();
        state.pollingHandle = window.setInterval(pollJobStatus, 2000);
    }

    function stopPolling() {
        if (state.pollingHandle) {
            window.clearInterval(state.pollingHandle);
            state.pollingHandle = null;
        }
    }

    function pollJobStatus() {
        if (!state.currentJobId) {
            return;
        }

        $.get('/Processing/JobStatus', { jobId: state.currentJobId })
            .done(function (response) {
                if (!response.success || !response.data) {
                    return;
                }

                renderJob(response.data);
                if (isTerminalStatus(response.data.status)) {
                    stopPolling();
                    refreshReadinessIfActive();
                }
            })
            .fail(function () {
                stopPolling();
            });
    }

    function renderEmployees() {
        const $tbody = $(selectors.employeeTableBody);
        const searchText = (($(selectors.employeeSearch).val() || '').toString().trim()).toLowerCase();
        const employees = state.employees.filter(function (employee) {
            if (!searchText) {
                return true;
            }

            return employee.employeeCode.toLowerCase().indexOf(searchText) >= 0
                || employee.employeeName.toLowerCase().indexOf(searchText) >= 0;
        });

        if (!state.employees.length) {
            $tbody.html('<tr class="transaction-workspace-empty-row"><td colspan="3">Load employees for the active pay group to manage selection.</td></tr>');
            updateEmployeeCounts();
            return;
        }

        if (!employees.length) {
            $tbody.html('<tr class="transaction-workspace-empty-row"><td colspan="3">No employees match the current search text.</td></tr>');
            updateEmployeeCounts();
            return;
        }

        const rows = employees.map(function (employee) {
            return '<tr>'
                + '<td><input type="checkbox" class="form-check-input processing-employee-check" data-employee-code="' + escapeHtml(employee.employeeCode) + '"' + (employee.isSelected ? ' checked' : '') + ' /></td>'
                + '<td>' + escapeHtml(employee.employeeCode) + '</td>'
                + '<td>' + escapeHtml(employee.employeeName) + '</td>'
                + '</tr>';
        });

        $tbody.html(rows.join(''));
        updateEmployeeCounts();
    }

    function renderReadiness(readiness) {
        $(selectors.activeEmployeeCount).text(readiness ? readiness.activeEmployeeCount.toString() : '0');
        $(selectors.savedSelectionCount).text(readiness ? readiness.selectedEmployeeCount.toString() : '0');
        $(selectors.tempPayrollCount).text(readiness ? readiness.temporaryPayrollRows.toString() : '0');
        $(selectors.tempTaxCount).text(readiness ? readiness.temporaryTaxRows.toString() : '0');

        if (!readiness) {
            $(selectors.runningWarning).addClass('d-none').text('');
            $(selectors.latestStatus).text('No process status observed yet.');
            $(selectors.latestStatusMeta).text('');
            return;
        }

        if (readiness.processAlreadyRunning) {
            $(selectors.runningWarning)
                .removeClass('d-none')
                .text('A payroll process job is currently running. Launch requests are serialized conservatively until the job completes.');
        } else {
            $(selectors.runningWarning).addClass('d-none').text('');
        }

        if (readiness.latestStatus && readiness.latestStatus.processName) {
            $(selectors.latestStatus).text(readiness.latestStatus.processName);
            $(selectors.latestStatusMeta).text(readiness.latestStatus.statusState
                + ' | '
                + (readiness.latestStatus.statusMessage || 'Latest ProcessStatus row observed.')
                + ' | Observed ' + formatUtc(readiness.latestStatus.observedOnUtc)
                + (readiness.latestStatus.startTime ? ' | Start ' + formatUtc(readiness.latestStatus.startTime) : ''));
        } else if (readiness.latestStatus && readiness.latestStatus.statusState) {
            $(selectors.latestStatus).text(readiness.latestStatus.statusState);
            $(selectors.latestStatusMeta).text(readiness.latestStatus.statusMessage || '');
        } else {
            $(selectors.latestStatus).text('No process status observed yet.');
            $(selectors.latestStatusMeta).text('');
        }
    }

    function renderJob(job) {
        $(selectors.jobSummary).text(job.status + ': ' + job.message);
        $(selectors.jobMetrics).text(
            'Pay groups ' + job.metrics.completedPayGroups + '/' + job.metrics.totalPayGroups
            + ' completed'
            + (job.metrics.failedPayGroups ? ' | Failed ' + job.metrics.failedPayGroups : '')
            + ' | Duration ' + job.metrics.durationSeconds + 's');

        if (job.latestStatus && job.latestStatus.processName) {
            $(selectors.latestStatus).text(job.latestStatus.processName);
            $(selectors.latestStatusMeta).text(job.latestStatus.statusState
                + ' | '
                + (job.latestStatus.statusMessage || 'Latest ProcessStatus row observed.')
                + ' | Observed ' + formatUtc(job.latestStatus.observedOnUtc)
                + (job.latestStatus.startTime ? ' | Start ' + formatUtc(job.latestStatus.startTime) : ''));
        } else if (job.latestStatus && job.latestStatus.statusState) {
            $(selectors.latestStatus).text(job.latestStatus.statusState);
            $(selectors.latestStatusMeta).text(job.latestStatus.statusMessage || '');
        }

        if (!job.items || !job.items.length) {
            $(selectors.jobItemsBody).html('<tr class="transaction-workspace-empty-row"><td colspan="5">Start payroll processing to view job progress.</td></tr>');
            return;
        }

        const rows = job.items.map(function (item) {
            return '<tr>'
                + '<td>' + escapeHtml(item.payGroupName) + '</td>'
                + '<td>' + escapeHtml(item.status) + '</td>'
                + '<td>' + escapeHtml(item.message) + '</td>'
                + '<td>' + item.temporaryPayrollRows + '</td>'
                + '<td>' + item.temporaryTaxRows + '</td>'
                + '</tr>';
        });
        $(selectors.jobItemsBody).html(rows.join(''));
    }

    function handleEmployeeSelectionChange() {
        const employeeCode = ($(this).data('employee-code') || '').toString();
        state.employees.forEach(function (employee) {
            if (employee.employeeCode === employeeCode) {
                employee.isSelected = $(this).is(':checked');
            }
        }, this);
        updateEmployeeCounts();
    }

    function updateEmployeeCounts() {
        $(selectors.employeeCount).text(state.employees.length.toString());
        $(selectors.selectedCount).text(getSelectedEmployeeCodes().length.toString());
    }

    function getSelectedEmployeeCodes() {
        return state.employees
            .filter(function (employee) { return employee.isSelected; })
            .map(function (employee) { return employee.employeeCode; });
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

    function clearPayGroupDetails() {
        $(selectors.activePayGroupLabel).text('Select a pay group to load details.');
        $(selectors.wageFrom).val('');
        $(selectors.wageTo).val('');
    }

    function refreshReadinessIfActive() {
        if (state.activePayGroupId) {
            refreshReadiness();
        }
    }

    function buildForgeryHeaders() {
        return {
            RequestVerificationToken: $(selectors.requestToken).val() || ''
        };
    }

    function isTerminalStatus(status) {
        const value = (status || '').toString().toLowerCase();
        return value === 'completed' || value === 'completedwitherrors' || value === 'failed';
    }

    function showMessage(message, isSuccess) {
        const $host = $(selectors.messageHost);
        if (!message) {
            $host.empty();
            return;
        }

        $host.html('<div class="alert ' + (isSuccess ? 'alert-success' : 'alert-danger') + '">' + escapeHtml(message) + '</div>');
    }

    function readErrorMessage(xhr, fallbackMessage) {
        return xhr && xhr.responseJSON && xhr.responseJSON.message
            ? xhr.responseJSON.message
            : fallbackMessage;
    }

    function formatDate(value) {
        if (!value) {
            return '';
        }

        const date = new Date(value);
        if (Number.isNaN(date.getTime())) {
            return value;
        }

        return date.toLocaleDateString('en-GB', {
            day: '2-digit',
            month: 'short',
            year: 'numeric'
        });
    }

    function formatUtc(value) {
        if (!value) {
            return '';
        }

        const date = new Date(value);
        if (Number.isNaN(date.getTime())) {
            return value;
        }

        return date.toLocaleString('en-GB', {
            day: '2-digit',
            month: 'short',
            year: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit'
        });
    }

    function escapeHtml(value) {
        return $('<div />').text((value || '').toString()).html();
    }
})(jQuery);
