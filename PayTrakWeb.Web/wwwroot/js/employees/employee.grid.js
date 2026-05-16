window.PayTrakEmployee = window.PayTrakEmployee || {};

(function (ns, $) {
    ns.grid = {
        loadAllEmployees: loadAllEmployees,
        loadEmployee: loadEmployee,
        highlightGridRow: highlightGridRow,
        clearSelection: clearSelection,
        bindTypeahead: bindTypeahead
    };

    function loadAllEmployees(selectId) {
        return $.get('/Employees/GetAll')
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load employees', false);
                    return;
                }

                ns.state.employeeMasterData = response.data || [];
                bindGrid(ns.state.employeeMasterData);
                bindTypeahead(ns.state.employeeMasterData);

                if (selectId) {
                    highlightGridRow(selectId);
                }
            })
            .fail(function () {
                PayTrakCommon.showMessage('Unable to load employees', false);
            });
    }

    function bindGrid(data) {
        ns.state.table = PayTrakDataTable.initialize({
            tableId: '#employeeTable',
            data: data,
            rowIdField: 'id',
            columns: [
                { data: 'employeeCode', title: 'Code' },
                { data: 'employeeName', title: 'Name' },
                { data: 'departmentName', title: 'Department' },
                { data: 'statusName', title: 'Status' }
            ],
            options: {
                paging: true,
                pageLength: 10,
                searching: true,
                ordering: true,
                info: false,
                dom: 't<"employee-table-footer"p>'
            }
        });
    }

    function bindTypeahead(data) {
        const $box = $('#employeeTypeahead');
        const term = ($('#txtSearch').val() || '').toString().trim().toLowerCase();

        if (!term) {
            $box.addClass('d-none').empty();
            return;
        }

        const matches = data
            .filter(function (item) {
                return (item.employeeCode || '').toLowerCase().includes(term)
                    || (item.employeeName || '').toLowerCase().includes(term);
            })
            .slice(0, 10);

        if (!matches.length) {
            $box.addClass('d-none').empty();
            return;
        }

        const html = matches.map(function (item) {
            return '<button type="button" class="employee-typeahead-item" data-id="' + item.id + '">'
                + '<span class="employee-typeahead-code">' + PayTrakCommon.escapeHtml(item.employeeCode) + '</span>'
                + '<span class="employee-typeahead-name">' + PayTrakCommon.escapeHtml(item.employeeName) + '</span>'
                + '</button>';
        });

        $box.html(html.join('')).removeClass('d-none');
    }

    function loadEmployee(id, switchToViewMode) {
        return $.get('/Employees/Get/' + id)
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load employee', false);
                    return;
                }

                ns.populateForm(response.data || {});
                ns.state.selectedId = id;
                ns.state.previousSnapshot = ns.collectFormData();
                highlightGridRow(id);

                if (switchToViewMode !== false) {
                    ns.setFormState(ns.formStates.view);
                }
            })
            .fail(function () {
                PayTrakCommon.showMessage('Unable to load employee details', false);
            });
    }

    function highlightGridRow(id) {
        ns.state.selectedId = id;
        $('#employeeTable tbody tr').removeClass('selected');
        $('#employeeTable tbody tr[data-id="' + id + '"]').addClass('selected');
    }

    function clearSelection() {
        ns.state.selectedId = 0;
        $('#employeeTable tbody tr').removeClass('selected');
        $('#employeeTypeahead').addClass('d-none').empty();
    }
})(window.PayTrakEmployee, jQuery);
