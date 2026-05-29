window.PayTrakUtilitiesViewTaxData = (function ($) {
    $(document).ready(function () {
        bindEmployeeSearch();
        bindEmployeeSelectionDrawer();
    });

    function bindEmployeeSearch() {
        const search = $('#employeeTableSearch');
        const rows = $('#taxEmployeeTable tbody tr');

        search.on('input', function () {
            const term = ($(this).val() || '').toString().trim().toLowerCase();

            rows.each(function () {
                const row = $(this);
                const text = row.text().toLowerCase();
                const isMessageRow = row.find('td').length === 1;
                if (isMessageRow) {
                    row.show();
                    return;
                }

                row.toggle(!term || text.indexOf(term) >= 0);
            });
        });
    }

    function bindEmployeeSelectionDrawer() {
        const table = $('#taxEmployeeTable');
        const employeeInput = $('#selectedEmployeeCode');
        const page = $('.utilities-salary-page');
        const drawer = $('#taxEmployeeDrawer');
        const backdrop = $('#taxEmployeeDrawerBackdrop');
        const toggleButton = $('#btnToggleEmployeeDrawer');
        const hostForm = $('.utilities-salary-form');
        const openResolvedSurfaceButton = $('#btnOpenResolvedSurface');

        table.on('click', '.utilities-salary-select-button', function () {
            const button = $(this);
            const employeeCode = (button.data('employee-code') || '').toString();
            const employeeName = (button.data('employee-name') || '').toString();

            if (!employeeCode) {
                return;
            }

            applyEmployeeSelection(employeeCode, employeeName);
            submitResolvedSurface();
        });

        table.on('click', 'tbody tr[data-employee-code]', function (event) {
            if ($(event.target).closest('button').length > 0) {
                return;
            }

            const row = $(this);
            const employeeCode = (row.data('employee-code') || '').toString();
            const employeeName = (row.data('employee-name') || '').toString();
            if (!employeeCode) {
                return;
            }

            applyEmployeeSelection(employeeCode, employeeName);
        });

        $('#btnToggleEmployeeDrawer').on('click', function () {
            toggleDrawer();
        });

        $('#btnHideEmployeeDrawer, #btnHideEmployeeDrawerSecondary').on('click', function () {
            closeDrawer();
        });

        $('#btnClearSelectedEmployee').on('click', function () {
            applyEmployeeSelection('', '');
        });

        $('#btnLoadEmployees').on('click', function () {
            appendCommandAndSubmit('load-employees');
        });

        openResolvedSurfaceButton.on('click', function () {
            submitResolvedSurface();
        });

        backdrop.on('click', function () {
            closeDrawer();
        });

        $(document).on('keydown', function (event) {
            if (event.key === 'Escape' && drawer.hasClass('is-open')) {
                closeDrawer();
            }
        });

        function appendCommandAndSubmit(command) {
            hostForm.find('input[name="command"][data-drawer-submit="true"]').remove();
            $('<input>')
                .attr({
                    type: 'hidden',
                    name: 'command',
                    value: command
                })
                .attr('data-drawer-submit', 'true')
                .appendTo(hostForm);
            hostForm.trigger('submit');
        }

        function applyEmployeeSelection(employeeCode, employeeName) {
            employeeInput.val(employeeCode);
            const rows = table.find('tbody tr[data-employee-code]');

            rows.removeClass('is-selected');
            if (!employeeCode) {
                return;
            }

            rows.filter(function () {
                return ($(this).data('employee-code') || '').toString() === employeeCode;
            }).addClass('is-selected');
        }

        function submitResolvedSurface() {
            if (!employeeInput.val()) {
                return;
            }

            appendCommandAndSubmit('get-records');
        }

        function openDrawer() {
            drawer.addClass('is-open').attr('aria-hidden', 'false');
            backdrop.prop('hidden', false);
            toggleButton.attr('aria-expanded', 'true');
        }

        function closeDrawer() {
            drawer.removeClass('is-open').attr('aria-hidden', 'true');
            backdrop.prop('hidden', true);
            toggleButton.attr('aria-expanded', 'false');
        }

        function toggleDrawer() {
            if (drawer.hasClass('is-open')) {
                closeDrawer();
                return;
            }

            openDrawer();
        }

        const lastCommand = (page.data('last-command') || '').toString().toLowerCase();
        if (lastCommand === 'load-employees') {
            openDrawer();
        }
    }
})(jQuery);
