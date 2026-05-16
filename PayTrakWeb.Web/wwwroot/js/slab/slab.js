window.SlabModule = (function ($) {
    const state = {
        mode: 'AddMode',
        records: [],
        table: null,
        currentId: 0,
        lastLoaded: null
    };

    function init() {
        const config = window.slabPageConfig || {};
        bindInitialRanges(config.initialRanges || []);
        SlabGrid.initialize(api, config.initialSlabs || []);
        SlabEvents.register(api);
        setMode('AddMode');

        if (config.initialSuccessMessage) {
            PayTrakCommon.showMessage(config.initialSuccessMessage, true);
        }
    }

    function bindInitialRanges(ranges) {
        const normalized = (ranges && ranges.length ? ranges : [{ lower: 0, upper: 0, value: 0 }]).map(function (range) {
            return {
                lower: range.lower ?? range.Lower ?? 0,
                upper: range.upper ?? range.Upper ?? 0,
                value: range.value ?? range.Value ?? 0
            };
        });

        renderRanges(normalized);
    }

    function renderRanges(ranges) {
        const tbody = $('#rangeTableBody');
        tbody.empty();

        ranges.forEach(function (range) {
            appendRangeRow(range);
        });

        if (ranges.length === 0) {
            appendRangeRow({ lower: 0, upper: 0, value: 0 });
        }
    }

    function appendRangeRow(range) {
        const template = document.getElementById('rangeRowTemplate');
        if (!template) {
            return;
        }

        const $row = $(template.innerHTML.trim());
        $row.find('[data-range-field="lower"]').val(range.lower ?? 0);
        $row.find('[data-range-field="upper"]').val(range.upper ?? 0);
        $row.find('[data-range-field="value"]').val(range.value ?? 0);
        $('#rangeTableBody').append($row);
    }

    function collectRanges() {
        return $('#rangeTableBody tr').map(function () {
            const $row = $(this);
            return {
                lower: parseDecimal($row.find('[data-range-field="lower"]').val()),
                upper: parseDecimal($row.find('[data-range-field="upper"]').val()),
                value: parseDecimal($row.find('[data-range-field="value"]').val())
            };
        }).get().filter(function (range) {
            return range.lower !== 0 || range.upper !== 0 || range.value !== 0;
        });
    }

    function buildPayload() {
        return {
            id: parseInt($('#Id').val() || '0', 10),
            shortName: ($('#ShortName').val() || '').toString().trim(),
            slabTypeId: parseInt($('#SlabTypeId').val() || '0', 10),
            gender: ($('#Gender').val() || '').toString(),
            ranges: collectRanges()
        };
    }

    function save() {
        const payload = buildPayload();
        if (!SlabValidation.validate(payload)) {
            return;
        }

        $.ajax({
            url: '/Setup/SaveSlabAjax',
            type: 'POST',
            contentType: 'application/json',
            headers: {
                RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
            },
            data: JSON.stringify(payload)
        }).done(function (response) {
            PayTrakCommon.showMessage(response.message || 'Slab saved successfully', true);
            const savedId = response && response.data ? response.data.id : payload.id;
            fetchRecords().done(function () {
                if (savedId > 0) {
                    loadSlab(savedId);
                }
                else {
                    resetForm();
                }
            });
        }).fail(function (xhr) {
            const response = xhr.responseJSON || {};
            PayTrakCommon.showMessage(response.message || 'Unable to save slab', false);
        });
    }

    function fetchRecords() {
        return $.get('/Setup/GetSlabRecords', { searchText: '' })
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load slab records', false);
                    return;
                }

                SlabGrid.initialize(api, response.data || []);
                SlabGrid.applySearch(api, $('#txtSlabSearch').val());
            })
            .fail(function () {
                PayTrakCommon.showMessage('Unable to load slab records', false);
            });
    }

    function loadSlab(id) {
        $.get('/Setup/GetSlabRecord', { id: id })
            .done(function (response) {
                if (!response.success || !response.data) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load slab details', false);
                    return;
                }

                const slab = response.data;
                state.currentId = slab.id || 0;
                state.lastLoaded = slab;
                $('#Id').val(slab.id || 0);
                $('#ShortName').val(slab.shortName || '');
                $('#SlabTypeId').val(slab.slabTypeId || '');
                $('#Gender').val(slab.gender || '');
                renderRanges((slab.ranges || []).map(function (range) {
                    return {
                        lower: range.lower ?? 0,
                        upper: range.upper ?? 0,
                        value: range.value ?? 0
                    };
                }));
                setMode('EditMode');
                SlabGrid.highlightSelected(id);
            })
            .fail(function () {
                PayTrakCommon.showMessage('Unable to load slab details', false);
            });
    }

    function resetForm() {
        state.currentId = 0;
        state.lastLoaded = null;
        $('#Id').val(0);
        $('#ShortName').val('');
        $('#SlabTypeId').val('');
        $('#Gender').val('');
        $('#txtSlabSearch').val('');
        SlabValidation.clear();
        renderRanges([{ lower: 0, upper: 0, value: 0 }]);
        SlabGrid.applySearch(api, '');
        $('#existingSlabsTable tbody tr').removeClass('selected-row');
        setMode('AddMode');
    }

    function cancelEdit() {
        if (state.lastLoaded && state.currentId > 0) {
            loadSlab(state.currentId);
            return;
        }

        resetForm();
    }

    function addRangeRow() {
        appendRangeRow({ lower: 0, upper: 0, value: 0 });
    }

    function removeRangeRow($row) {
        if ($('#rangeTableBody tr').length === 1) {
            $row.find('input').val(0);
            return;
        }

        $row.remove();
    }

    function setMode(mode) {
        state.mode = mode;
        $('#slabModeLabel').text(mode === 'EditMode' ? 'Edit Mode' : 'Add Mode');
    }

    function parseDecimal(value) {
        const parsed = parseFloat(value);
        return Number.isNaN(parsed) ? 0 : parsed;
    }

    const api = {
        state: state,
        fetchRecords: fetchRecords,
        loadSlab: loadSlab,
        save: save,
        resetForm: resetForm,
        cancelEdit: cancelEdit,
        addRangeRow: addRangeRow,
        removeRangeRow: removeRangeRow
    };

    $(init);

    return api;
})(jQuery);
