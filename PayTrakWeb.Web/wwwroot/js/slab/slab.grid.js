window.SlabGrid = (function ($) {
    function normalizeRecord(record) {
        return {
            id: record.id ?? record.Id ?? 0,
            shortName: record.shortName ?? record.ShortName ?? '',
            slabTypeName: record.slabTypeName ?? record.SlabTypeName ?? '',
            gender: record.gender ?? record.Gender ?? '',
            rangeCount: record.rangeCount ?? record.RangeCount ?? 0
        };
    }

    function initialize(ns, records) {
        const normalized = (records || []).map(normalizeRecord);
        ns.state.records = normalized;
        ns.state.table = PayTrakDataTable.initialize({
            tableId: '#existingSlabsTable',
            data: normalized,
            rowIdField: 'id',
            columns: [
                { data: 'shortName', title: 'Short Name', render: function (value) { return PayTrakCommon.escapeHtml(value); } },
                { data: 'slabTypeName', title: 'Slab Type', render: function (value) { return PayTrakCommon.escapeHtml(value); } },
                { data: 'gender', title: 'Gender', render: function (value) { return PayTrakCommon.escapeHtml(value || 'All'); } },
                { data: 'rangeCount', title: 'Ranges' }
            ],
            options: {
                paging: false,
                info: false,
                searching: true,
                ordering: true,
                dom: 't',
                scrollY: '360px',
                scrollCollapse: true
            }
        });
    }

    function applySearch(ns, searchText) {
        if (!ns.state.table || typeof ns.state.table.search !== 'function') {
            return;
        }

        ns.state.table.search(searchText || '').draw();
    }

    function highlightSelected(id) {
        $('#existingSlabsTable tbody tr').removeClass('selected-row');
        $('#existingSlabsTable tbody tr[data-id="' + id + '"]').addClass('selected-row');
    }

    return {
        initialize: initialize,
        applySearch: applySearch,
        highlightSelected: highlightSelected,
        normalizeRecord: normalizeRecord
    };
})(jQuery);
