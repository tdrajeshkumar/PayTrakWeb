window.SlabEvents = (function ($) {
    function register(ns) {
        $('#btnRefreshSlabs').off('click').on('click', function () {
            ns.fetchRecords();
        });

        $('#btnAddSlab').off('click').on('click', function () {
            ns.resetForm();
        });

        $('#btnClearSlab').off('click').on('click', function () {
            ns.resetForm();
        });

        $('#btnCancelSlab').off('click').on('click', function () {
            ns.cancelEdit();
        });

        $('#btnSaveSlab').off('click').on('click', function () {
            ns.save();
        });

        $('#addRangeButton').off('click').on('click', function () {
            ns.addRangeRow();
        });

        $('#txtSlabSearch').off('input').on('input', function () {
            SlabGrid.applySearch(ns, $(this).val());
        }).off('keydown').on('keydown', function (event) {
            if (event.key === 'Escape') {
                $(this).val('');
                SlabGrid.applySearch(ns, '');
            }
        });

        $('#existingSlabsTable tbody').off('click').on('click', 'tr', function () {
            const id = parseInt($(this).attr('data-id') || '0', 10);
            if (id > 0) {
                ns.loadSlab(id);
            }
        });

        $('#rangeTableBody').off('click').on('click', '[data-remove-row]', function () {
            ns.removeRangeRow($(this).closest('tr'));
        });

        PayTrakShortcuts.register({
            add: '#btnAddSlab',
            save: '#btnSaveSlab',
            clear: '#btnClearSlab',
            cancel: '#btnCancelSlab',
            fetch: '#btnRefreshSlabs'
        });
    }

    return {
        register: register
    };
})(jQuery);
