window.PayTrakSalaryWorkspace = (function () {
    function byId(id) {
        return document.getElementById(id);
    }

    function getCurrentContext() {
        const activeModule = document.querySelector('.salary-workspace-module.is-active');
        return {
            moduleKey: activeModule?.dataset.moduleKey || byId('btnLoadHybridContext')?.dataset.moduleKey || 'fixed-salary',
            payGroupId: byId('salaryWorkspacePayGroup')?.value || '',
            wageDateFrom: byId('salaryWorkspaceWageFrom')?.value || '',
            wageDateTo: byId('salaryWorkspaceWageTo')?.value || ''
        };
    }

    function setState(message, isError) {
        const state = byId('hybridContextState');
        if (!state) {
            return;
        }

        state.textContent = message;
        state.classList.toggle('is-error', !!isError);
    }

    function renderPills(containerId, values) {
        const container = byId(containerId);
        if (!container) {
            return;
        }

        container.innerHTML = '';
        values.forEach(function (value) {
            const pill = document.createElement('span');
            pill.className = 'salary-workspace-pill';
            pill.textContent = value;
            container.appendChild(pill);
        });
    }

    function renderSchemaRows(columns) {
        const body = byId('hybridSchemaColumnsBody');
        if (!body) {
            return;
        }

        body.innerHTML = '';
        if (!columns || columns.length === 0) {
            body.innerHTML = '<tr class="salary-workspace-empty-row"><td colspan="7">Load import context to inspect the generated hybrid schema.</td></tr>';
            return;
        }

        columns.forEach(function (column) {
            const row = document.createElement('tr');
            row.innerHTML =
                `<td>${column.headerText || '-'}</td>` +
                `<td>${column.columnKey || '-'}</td>` +
                `<td>${column.componentCode || '-'}</td>` +
                `<td>${column.isRequired ? 'Yes' : 'No'}</td>` +
                `<td>${column.isReviewOnly ? 'Yes' : 'No'}</td>` +
                `<td>${column.allowNegative ? 'Yes' : 'No'}</td>` +
                `<td>${column.decimalPrecision ?? 0}</td>`;
            body.appendChild(row);
        });
    }

    function refreshPageWithContext() {
        const current = getCurrentContext();
        const url = `/SalaryWorkspace?moduleKey=${encodeURIComponent(current.moduleKey)}&payGroupId=${encodeURIComponent(current.payGroupId)}&wageDateFrom=${encodeURIComponent(current.wageDateFrom)}&wageDateTo=${encodeURIComponent(current.wageDateTo)}`;
        window.location.assign(url);
    }

    async function loadHybridContext() {
        const button = byId('btnLoadHybridContext');
        const current = getCurrentContext();
        const payGroupId = current.payGroupId;
        const wageDateFrom = current.wageDateFrom;
        const wageDateTo = current.wageDateTo;

        if (!button || !button.dataset.importType) {
            setState('Hybrid context is not available for this module.', true);
            return;
        }

        if (!payGroupId) {
            setState('Select a pay group before loading import context.', true);
            return;
        }

        setState('Loading import context...', false);
        const url = `/SalaryWorkspace/HybridContext?moduleKey=${encodeURIComponent(current.moduleKey)}&payGroupId=${encodeURIComponent(payGroupId)}&wageDateFrom=${encodeURIComponent(wageDateFrom)}&wageDateTo=${encodeURIComponent(wageDateTo)}`;

        try {
            const response = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
            const result = await response.json();
            if (!response.ok || !result.success) {
                throw new Error(result.message || 'Unable to load hybrid import context.');
            }

            const data = result.data;
            byId('hybridContextEmpty').hidden = true;
            byId('hybridContextContent').hidden = false;
            byId('hybridSchemaBuilder').textContent = data.schemaBuilder || '-';
            byId('hybridSourceShape').textContent = data.sourceShape || '-';
            byId('hybridEmployeeCount').textContent = data.employeeCount || 0;
            byId('hybridComponentCount').textContent = data.componentCount || 0;
            byId('hybridExecutionKey').textContent = data.executionKey || '-';
            byId('hybridChangeMode').textContent = data.changeMode || '-';
            byId('hybridExecutionMode').textContent = data.executionMode || '-';
            byId('hybridSessionScope').textContent = data.sessionScope || '-';
            byId('hybridResolvedFrom').textContent = data.resolvedWageDateFrom || '-';
            byId('hybridResolvedTo').textContent = data.resolvedWageDateTo || '-';
            byId('hybridSupportsEdit').textContent = data.supportsEditMode ? 'Yes' : 'No';
            byId('hybridSupportsRevision').textContent = data.supportsRevisionMode ? 'Yes' : 'No';
            renderPills('hybridRequiredHeaders', data.requiredHeaders || []);
            renderPills('hybridComponents', (data.components || []).map(function (item) { return item.componentCode; }));
            renderSchemaRows(data.columns || []);
            setState('Import context loaded.', false);
        } catch (error) {
            byId('hybridContextEmpty').hidden = false;
            byId('hybridContextContent').hidden = true;
            setState(error.message || 'Unable to load hybrid import context.', true);
        }
    }

    function bind() {
        const button = byId('btnLoadHybridContext');
        if (button) {
            button.addEventListener('click', loadHybridContext);
        }

        const applyButton = byId('btnApplySalaryWorkspaceContext');
        if (applyButton) {
            applyButton.addEventListener('click', refreshPageWithContext);
        }

        document.querySelectorAll('.salary-workspace-module').forEach(function (link) {
            link.addEventListener('click', function (event) {
                event.preventDefault();
                const current = getCurrentContext();
                const target = new URL(link.href, window.location.origin);
                target.searchParams.set('moduleKey', link.dataset.moduleKey || current.moduleKey);
                if (current.payGroupId) {
                    target.searchParams.set('payGroupId', current.payGroupId);
                }
                if (current.wageDateFrom) {
                    target.searchParams.set('wageDateFrom', current.wageDateFrom);
                }
                if (current.wageDateTo) {
                    target.searchParams.set('wageDateTo', current.wageDateTo);
                }
                window.location.assign(target.toString());
            });
        });

        if ((byId('salaryWorkspacePayGroup')?.value || '') && button && button.dataset.importType) {
            loadHybridContext();
        }
    }

    return {
        bind: bind
    };
}());

document.addEventListener('DOMContentLoaded', function () {
    window.PayTrakSalaryWorkspace.bind();
});
