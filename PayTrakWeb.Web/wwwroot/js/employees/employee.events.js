window.PayTrakEmployee = window.PayTrakEmployee || {};

(function (ns, $) {
    ns.events = {
        bind: bindEvents
    };

    function bindEvents() {
        $('#btnFetchAll').off('click').on('click', function () {
            ns.grid.loadAllEmployees();
        });

        $('#btnAdd').off('click').on('click', function () {
            ns.resetForm();
            ns.state.previousSnapshot = null;
            ns.setFormState(ns.formStates.add);
            $('#EmployeeCode').trigger('focus');
        });

        $('#btnEdit').off('click').on('click', function () {
            if (!ns.state.selectedId) {
                PayTrakCommon.showMessage('Select an employee to edit', false);
                return;
            }

            ns.state.previousSnapshot = ns.collectFormData();
            ns.setFormState(ns.formStates.edit);
        });

        $('#btnCancel').off('click').on('click', function () {
            ns.restorePreviousValues();
        });

        $('#btnClear').off('click').on('click', function () {
            ns.resetForm();
            ns.grid.clearSelection();
            ns.setFormState(ns.formStates.none);
            PayTrakCommon.showMessage('', true);
        });

        $('#btnSave').off('click').on('click', function () {
            ns.save();
        });

        $('#txtSearch').off('input').on('input', function () {
            const searchValue = ($(this).val() || '').toString();

            if (ns.state.table && ns.state.table.search) {
                ns.state.table.search(searchValue).draw();
            }

            ns.grid.bindTypeahead(ns.state.employeeMasterData || []);
        });

        $('#txtSearch').off('keydown').on('keydown', function (event) {
            if (event.key === 'Escape' || event.key === 'Esc') {
                $(this).val('');
                if (ns.state.table && ns.state.table.search) {
                    ns.state.table.search('').draw();
                }

                $('#employeeTypeahead').addClass('d-none').empty();
            }
        });

        $('#employeeTypeahead').off('click', '.employee-typeahead-item').on('click', '.employee-typeahead-item', function () {
            const id = parseInt($(this).attr('data-id') || '0', 10);
            if (!id) {
                return;
            }

            const item = (ns.state.employeeMasterData || []).find(function (row) {
                return row.id === id;
            });

            $('#txtSearch').val(item ? item.employeeName : '');
            $('#employeeTypeahead').addClass('d-none').empty();
            ns.grid.loadEmployee(id);
        });

        $('#employeeTable tbody').off('click', 'tr').on('click', 'tr', function () {
            const id = parseInt($(this).attr('data-id') || '0', 10);
            if (!id) {
                return;
            }

            ns.grid.loadEmployee(id);
        });
    }
})(window.PayTrakEmployee, jQuery);
