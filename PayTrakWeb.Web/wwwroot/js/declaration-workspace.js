window.PayTrakDeclarationWorkspace = (function () {
    const selectors = {
        workspace: '.declaration-workspace',
        payGroup: '#declarationPayGroupId',
        employeeCode: '#declarationEmployeeCode',
        employeeName: '#declarationEmployeeName',
        drawer: '#declarationEmployeeDrawer',
        backdrop: '#declarationEmployeeDrawerBackdrop',
        search: '#declarationEmployeeSearch',
        tableBody: '#declarationEmployeeTableBody',
        totalCount: '#declarationEmployeeTotalCount',
        openDrawer: '#btnOpenDeclarationEmployeeDrawer',
        hideDrawer: '#btnHideDeclarationEmployeeDrawer',
        addLicRow: '#btnAddLicRow',
        licTableBody: '#licDetailsTableBody',
        licRowCount: '#licRowCount',
        amountInput: '.declaration-amount-input'
    };

    const state = {
        employees: []
    };

    document.addEventListener('DOMContentLoaded', () => {
        bindEvents();
        syncSearchState();
        updateRentTotals();
    });

    function bindEvents() {
        document.querySelector(selectors.openDrawer)?.addEventListener('click', loadEmployees);
        document.querySelector(selectors.hideDrawer)?.addEventListener('click', closeDrawer);
        document.querySelector(selectors.backdrop)?.addEventListener('click', closeDrawer);
        document.querySelector(selectors.search)?.addEventListener('input', renderEmployees);
        document.querySelector(selectors.search)?.addEventListener('keydown', event => {
            if (event.key === 'Escape') {
                event.preventDefault();
                event.stopPropagation();
                event.currentTarget.value = '';
                renderEmployees();
            }
        });
        document.addEventListener('keydown', event => {
            if (event.key === 'Escape' && !event.target.matches(selectors.search) && isDrawerOpen()) {
                closeDrawer();
            }
        });
        document.querySelector(selectors.tableBody)?.addEventListener('click', event => {
            const button = event.target.closest('[data-select-employee]');
            if (!button) {
                return;
            }

            document.querySelector(selectors.employeeCode).value = button.dataset.employeeCode || '';
            document.querySelector(selectors.employeeName).value = button.dataset.employeeName || '';
            closeDrawer();
        });
        document.querySelector(selectors.addLicRow)?.addEventListener('click', addLicRow);
        document.querySelectorAll(selectors.amountInput).forEach(input => input.addEventListener('input', updateRentTotals));
    }

    async function loadEmployees() {
        const payGroupId = parseInt(document.querySelector(selectors.payGroup)?.value || '0', 10);
        if (!payGroupId) {
            showLocalMessage('Please select a pay group first.', false);
            return;
        }

        const workspace = document.querySelector(selectors.workspace);
        const url = workspace?.dataset.employeeUrl;
        if (!url) {
            showLocalMessage('Employee lookup is not configured for this workspace.', false);
            return;
        }

        const response = await fetch(`${url}?payGroupId=${encodeURIComponent(payGroupId)}`);
        const result = await response.json();
        if (!response.ok || !result.success) {
            showLocalMessage(result.message || 'Unable to load employees.', false);
            return;
        }

        state.employees = (result.data || []).map(employee => ({
            employeeCode: employee.employeeCode || '',
            employeeName: employee.employeeName || ''
        }));
        renderEmployees();
        openDrawer();
    }

    function renderEmployees() {
        const body = document.querySelector(selectors.tableBody);
        if (!body) {
            return;
        }

        const searchText = (document.querySelector(selectors.search)?.value || '').trim().toLowerCase();
        const visibleEmployees = state.employees.filter(employee => {
            if (!searchText) {
                return true;
            }

            return employee.employeeCode.toLowerCase().includes(searchText)
                || employee.employeeName.toLowerCase().includes(searchText);
        });

        document.querySelector(selectors.totalCount).textContent = state.employees.length.toString();
        syncSearchState();

        if (!state.employees.length) {
            body.innerHTML = '<tr class="transaction-workspace-empty-row"><td colspan="3">Use Select Employee to load employees.</td></tr>';
            return;
        }

        if (!visibleEmployees.length) {
            body.innerHTML = '<tr class="transaction-workspace-empty-row"><td colspan="3">No employees match the current search text.</td></tr>';
            return;
        }

        body.innerHTML = visibleEmployees.map(employee => {
            return `<tr>
                <td>${escapeHtml(employee.employeeCode)}</td>
                <td>${escapeHtml(employee.employeeName)}</td>
                <td class="text-end"><button type="button" class="btn btn-sm btn-outline-primary" data-select-employee data-employee-code="${escapeHtml(employee.employeeCode)}" data-employee-name="${escapeHtml(employee.employeeName)}">Select</button></td>
            </tr>`;
        }).join('');
    }

    function addLicRow() {
        const body = document.querySelector(selectors.licTableBody);
        if (!body) {
            return;
        }

        const index = body.querySelectorAll('tr').length;
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>
                <input type="hidden" name="Rows[${index}].Id" value="0" />
                <input class="form-control form-control-sm" name="Rows[${index}].PolicyNumber" />
            </td>
            <td><input class="form-control form-control-sm" type="date" name="Rows[${index}].CommencementDate" /></td>
            <td><input class="form-control form-control-sm" type="date" name="Rows[${index}].MaturityDate" /></td>
            <td><input class="form-control form-control-sm text-end" type="number" step="0.001" min="0" name="Rows[${index}].PremiumAmount" value="0" /></td>
            <td><input class="form-control form-control-sm text-end" type="number" step="0.001" min="0" name="Rows[${index}].SumAssuredValue" value="0" /></td>
            <td class="text-center"><input class="form-check-input" type="checkbox" name="Rows[${index}].Monthly" value="true" /></td>
            <td class="text-center"><input class="form-check-input" type="checkbox" name="Rows[${index}].Quarterly" value="true" /></td>
            <td class="text-center"><input class="form-check-input" type="checkbox" name="Rows[${index}].HalfYearly" value="true" /></td>
            <td class="text-center"><input class="form-check-input" type="checkbox" name="Rows[${index}].Yearly" value="true" /></td>
            <td>No</td>`;
        body.appendChild(row);
        document.querySelector(selectors.licRowCount).textContent = body.querySelectorAll('tr').length.toString();
    }

    function updateRentTotals() {
        document.querySelectorAll('[data-total-target]').forEach(row => {
            const total = Array.from(row.querySelectorAll(selectors.amountInput))
                .reduce((sum, input) => sum + (parseFloat(input.value || '0') || 0), 0);
            row.querySelector('.row-total').textContent = formatAmount(total);
            const targetId = row.dataset.totalTarget;
            const target = targetId ? document.getElementById(targetId) : null;
            if (target) {
                target.textContent = formatAmount(total);
            }
        });
    }

    function openDrawer() {
        document.querySelector(selectors.drawer)?.classList.add('is-open');
        document.querySelector(selectors.drawer)?.setAttribute('aria-hidden', 'false');
        document.querySelector(selectors.backdrop).hidden = false;
    }

    function closeDrawer() {
        document.querySelector(selectors.drawer)?.classList.remove('is-open');
        document.querySelector(selectors.drawer)?.setAttribute('aria-hidden', 'true');
        document.querySelector(selectors.backdrop).hidden = true;
    }

    function isDrawerOpen() {
        return document.querySelector(selectors.drawer)?.classList.contains('is-open');
    }

    function syncSearchState() {
        const search = document.querySelector(selectors.search);
        if (!search) {
            return;
        }

        search.disabled = state.employees.length === 0;
        if (state.employees.length === 0) {
            search.value = '';
        }
    }

    function showLocalMessage(message, success) {
        if (window.PayTrakCommon && window.PayTrakCommon.showMessage) {
            window.PayTrakCommon.showMessage(message, success);
            return;
        }

        window.alert(message);
    }

    function escapeHtml(value) {
        const div = document.createElement('div');
        div.textContent = value || '';
        return div.innerHTML;
    }

    function formatAmount(value) {
        return value.toLocaleString(undefined, { maximumFractionDigits: 2 });
    }
})();
