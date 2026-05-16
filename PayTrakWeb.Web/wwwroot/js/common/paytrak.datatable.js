window.PayTrakDataTable = (function () {
    const registry = {};

    function create(selector, options) {
        const $table = $(selector);

        if ($.fn.DataTable) {
            return $table.DataTable($.extend({
                paging: false,
                info: false,
                searching: false,
                ordering: true,
                autoWidth: false,
                scrollX: true
            }, options || {}));
        }

        return {
            clear: function () {
                $table.find('tbody').empty();
                return this;
            },
            rows: {
                add: function (rows) {
                    const tbody = $table.find('tbody');
                    rows.forEach(function (row) {
                        tbody.append(row);
                    });
                    return this;
                }
            },
            draw: function () {
                return this;
            },
            destroy: function () {
                return this;
            }
        };
    }

    function initialize(config) {
        const tableId = config.tableId;
        const selector = tableId.startsWith('#') ? tableId : '#' + tableId;
        const $table = $(selector);
        const columns = config.columns || [];
        const data = config.data || [];
        const options = $.extend({
            paging: true,
            info: false,
            searching: true,
            ordering: true,
            autoWidth: false,
            scrollX: true,
            data: data,
            columns: columns,
            destroy: true,
            createdRow: function (row, rowData) {
                if (config.rowIdField && rowData && rowData[config.rowIdField] !== undefined) {
                    $(row).attr('data-id', rowData[config.rowIdField]);
                }

                if (typeof config.createdRow === 'function') {
                    config.createdRow(row, rowData);
                }
            }
        }, config.options || {});

        if ($.fn.DataTable) {
            if ($.fn.DataTable.isDataTable(selector)) {
                $table.DataTable().destroy();
            }

            const instance = $table.DataTable(options);
            registry[selector] = instance;
            return instance;
        }

        $table.find('tbody').empty();
        data.forEach(function (rowData) {
            const row = $('<tr/>');

            if (config.rowIdField && rowData && rowData[config.rowIdField] !== undefined) {
                row.attr('data-id', rowData[config.rowIdField]);
            }

            columns.forEach(function (column) {
                const rawValue = typeof column.render === 'function'
                    ? column.render(rowData[column.data], null, rowData)
                    : rowData[column.data];
                row.append($('<td/>').html(rawValue ?? ''));
            });

            $table.find('tbody').append(row);
        });

        registry[selector] = {
            clear: function () {
                $table.find('tbody').empty();
                return this;
            },
            rows: {
                add: function (rows) {
                    rows.forEach(function (row) {
                        $table.find('tbody').append(row);
                    });
                    return this;
                }
            },
            draw: function () {
                return this;
            },
            search: function () {
                return this;
            }
        };

        return registry[selector];
    }

    return {
        create: create,
        initialize: initialize
    };
})();
