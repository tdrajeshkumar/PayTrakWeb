(function ($) {
    const state = {
        mode: 'view',
        records: [],
        filteredRecords: [],
        selectedId: 0,
        table: null,
        hasLoadedInitially: false
    };

    let formulaModal;
    let deleteModal;

    $(initializePage);

    function initializePage() {
        formulaModal = new bootstrap.Modal(document.getElementById('taxFormulaModal'));
        deleteModal = new bootstrap.Modal(document.getElementById('deleteConfirmModal'));

        bindEvents();
        initializeTable();
        setFormMode('view');
        loadAll();
        toggleFormulaControls();

        PayTrakShortcuts.register({
            add: '#btnAdd',
            edit: '#btnEdit',
            delete: '#btnDelete',
            save: '#btnSave',
            clear: '#btnClear',
            cancel: '#btnCancel'
        });
    }

    function bindEvents() {
        $('#btnSave').on('click', function () {
            if (state.mode === 'edit') {
                update();
                return;
            }

            save();
        });
        $('#btnAdd').on('click', function () {
            clearForm();
            setFormMode('add');
            $('#ShortName').trigger('focus');
        });
        $('#btnEdit').on('click', function () {
            if (!state.selectedId) {
                showError('Select a record to edit');
                return;
            }

            loadRecord(state.selectedId, true);
        });
        $('#btnDelete').on('click', deleteRecord);
        $('#btnCancel').on('click', function () {
            if (state.selectedId) {
                loadRecord(state.selectedId, false);
                return;
            }

            clearForm();
            setFormMode('view');
        });
        $('#btnClear').on('click', function () {
            clearForm();
            showMessage('');
        });
        $('#btnFormula').on('click', openFormulaModal);
        $('#btnInsertComponent').on('click', insertSelectedComponent);
        $('#btnValidateFormula').on('click', function () {
            validateFormulaText($('#formulaEditor').val());
        });
        $('#btnSaveFormula').on('click', saveFormulaFromModal);
        $('#btnConfirmDelete').on('click', confirmDelete);
        $('#ComponentType').on('change', toggleFormulaControls);
        $('#txtSearch').on('keyup', function (event) {
            if (event.key === 'Escape') {
                $(this).val('');
            }

            search();
        });
        $('#taxComponentTable tbody').on('click', 'tr', function () {
            const id = parseInt($(this).attr('data-id') || '0', 10);
            if (!id) {
                return;
            }

            $('#taxComponentTable tbody tr').removeClass('selected');
            $(this).addClass('selected');
            state.selectedId = id;
            loadRecord(id, false);
        });
    }

    function initializeTable() {
        state.table = PayTrakDataTable.create('#taxComponentTable', {
            scrollY: '360px',
            scrollCollapse: true,
            columnDefs: [
                { targets: 4, className: 'text-end' }
            ]
        });
    }

    function loadAll() {
        $.get('/Setup/GetTaxComponents')
            .done(function (response) {
                if (!response.success) {
                    showError(response.message || 'Unable to load tax components');
                    return;
                }

                state.records = response.data || [];
                state.filteredRecords = state.records.slice();
                bindGrid(state.filteredRecords);
                populateAvailableComponents(state.records);
                if (state.hasLoadedInitially) {
                    showSuccess(response.message || 'Records loaded');
                } else {
                    state.hasLoadedInitially = true;
                }
            })
            .fail(handleAjaxFailure);
    }

    function search() {
        const value = ($('#txtSearch').val() || '').toString().trim().toLowerCase();

        if (!value) {
            state.filteredRecords = state.records.slice();
            bindGrid(state.filteredRecords);
            return;
        }

        state.filteredRecords = state.records.filter(function (record) {
            return (record.shortName || '').toLowerCase().startsWith(value)
                || (record.name || '').toLowerCase().startsWith(value);
        });

        bindGrid(state.filteredRecords);
    }

    function bindGrid(data) {
        const rows = data.map(function (record) {
            return [
                escapeHtml(record.shortName),
                escapeHtml(record.name),
                componentTypeText(record.componentType),
                escapeHtml(record.entryType || ''),
                record.seqOrder || 0
            ];
        });

        if ($.fn.DataTable && $.fn.DataTable.isDataTable('#taxComponentTable')) {
            const table = $('#taxComponentTable').DataTable();
            table.clear();
            table.rows.add(rows);
            table.draw();

            $('#taxComponentTable tbody tr').each(function (index) {
                const item = data[index];
                if (!item) {
                    return;
                }

                $(this).attr('data-id', item.id);
                if (item.id === state.selectedId) {
                    $(this).addClass('selected');
                }
            });

            return;
        }

        const tbody = $('#taxComponentTable tbody');
        tbody.empty();

        data.forEach(function (record) {
            const row = `
                <tr data-id="${record.id}">
                    <td>${escapeHtml(record.shortName)}</td>
                    <td>${escapeHtml(record.name)}</td>
                    <td>${componentTypeText(record.componentType)}</td>
                    <td>${escapeHtml(record.entryType || '')}</td>
                    <td class="text-end">${record.seqOrder || 0}</td>
                </tr>`;
            tbody.append(row);
        });
    }

    function save() {
        if (!validateForm()) {
            return;
        }

        const payload = getPayload();

        $.ajax({
            url: '/Setup/SaveTaxComponent',
            method: 'POST',
            contentType: 'application/json',
            headers: {
                RequestVerificationToken: getRequestVerificationToken()
            },
            data: JSON.stringify(payload)
        }).done(function (response) {
            if (!response.success) {
                showError(response.message || 'Save failed');
                return;
            }

            state.selectedId = response.data ? response.data.id : 0;
            showSuccess(response.message || 'Saved successfully');
            loadAll();
            clearForm();
            setFormMode('view');
        }).fail(handleAjaxFailure);
    }

    function update() {
        if (!validateForm()) {
            return;
        }

        const payload = getPayload();

        $.ajax({
            url: '/Setup/UpdateTaxComponent',
            method: 'POST',
            contentType: 'application/json',
            headers: {
                RequestVerificationToken: getRequestVerificationToken()
            },
            data: JSON.stringify(payload)
        }).done(function (response) {
            if (!response.success) {
                showError(response.message || 'Update failed');
                return;
            }

            showSuccess(response.message || 'Updated successfully');
            loadAll();
            setFormMode('view');
        }).fail(handleAjaxFailure);
    }

    function deleteRecord() {
        if (!state.selectedId) {
            showError('Select a record to delete');
            return;
        }

        deleteModal.show();
    }

    function confirmDelete() {
        $.ajax({
            url: '/Setup/DeleteTaxComponent',
            method: 'POST',
            headers: {
                RequestVerificationToken: getRequestVerificationToken()
            },
            data: {
                id: state.selectedId
            }
        }).done(function (response) {
            if (!response.success) {
                showError(response.message || 'Delete failed');
                return;
            }

            deleteModal.hide();
            showSuccess(response.message || 'Deleted successfully');
            state.selectedId = 0;
            clearForm();
            setFormMode('view');
            loadAll();
        }).fail(handleAjaxFailure);
    }

    function clearForm() {
        $('#taxComponentForm')[0].reset();
        $('#Id').val('0');
        state.selectedId = 0;
        clearValidation();
        toggleFormulaControls();
        $('#taxComponentTable tbody tr').removeClass('selected');
    }

    function setFormMode(mode) {
        state.mode = mode;

        const isView = mode === 'view';
        const isEdit = mode === 'edit';

        $('#taxComponentModeLabel').text(mode.charAt(0).toUpperCase() + mode.slice(1) + ' Mode');
        $('#taxComponentDetailFields, #taxComponentFormulaSection')
            .find('input:not([type=hidden]), textarea, select')
            .prop('readonly', isView)
            .prop('disabled', isView);

        $('#taxComponentDetailChecks')
            .find('input[type=checkbox]')
            .prop('disabled', isView);

        $('#btnSave').prop('disabled', isView);
        $('#btnCancel').prop('disabled', isView && !state.selectedId);

        if (isEdit) {
            $('#ShortName').prop('readonly', true);
        }

        if (mode === 'add') {
            $('#ShortName').prop('readonly', false);
        }

        $('#btnEdit').prop('disabled', !state.selectedId || !isView);
        $('#btnDelete').prop('disabled', !state.selectedId || !isView);
        toggleFormulaControls();
    }

    function loadRecord(id, switchToEditMode) {
        $.get('/Setup/GetTaxComponentById', { id: id })
            .done(function (response) {
                if (!response.success || !response.data) {
                    showError(response.message || 'Record not found');
                    return;
                }

                const data = response.data;

                $('#Id').val(data.id);
                $('#ShortName').val(data.shortName);
                $('#Name').val(data.name);
                $('#ComponentType').val(data.componentType);
                $('#ComponentValue').val(data.componentValue);
                $('#EntryType').val(data.entryType);
                $('#SeqOrder').val(data.seqOrder);
                $('#ShowInTaxReg').prop('checked', data.showInTaxReg);
                $('#Formula').val(data.formula);
                $('#NDeclarationId').val(data.nDeclarationId);
                $('#IsFormulaReq').prop('checked', data.isFormulaReq);
                $('#CalculationSequenceOrder').val(data.calculationSequenceOrder);
                $('#RoundOffTo').val(data.roundOffTo);
                $('#RoundOffValue').val(data.roundOffValue);
                $('#TaxAdjustmentChk').prop('checked', data.taxAdjustmentChk);

                state.selectedId = data.id;
                clearValidation();
                toggleFormulaControls();
                setFormMode(switchToEditMode ? 'edit' : 'view');
            })
            .fail(handleAjaxFailure);
    }

    function toggleFormulaControls() {
        const type = normalizeComponentType($('#ComponentType').val());
        const isFormula = type === 'F';

        $('#btnFormula').prop('disabled', !isFormula);
        $('#IsFormulaReqContainer').toggle(isFormula);
        $('#TaxAdjustmentChk').prop('disabled', state.mode === 'view' || !isFormula);

        if (!isFormula) {
            $('#IsFormulaReq').prop('checked', false);
            $('#TaxAdjustmentChk').prop('checked', false);
        }
    }

    function validateForm() {
        clearValidation();

        let valid = true;
        const shortName = ($('#ShortName').val() || '').toString().trim();
        const name = ($('#Name').val() || '').toString().trim();
        const componentType = ($('#ComponentType').val() || '').toString().trim();
        const formula = ($('#Formula').val() || '').toString().trim();

        if (!shortName) {
            setInvalid('#ShortName', 'Short Name is required');
            valid = false;
        } else if (!/^[A-Za-z_]+$/.test(shortName)) {
            setInvalid('#ShortName', 'Short Name allows letters and underscore only');
            valid = false;
        }

        if (!name) {
            setInvalid('#Name', 'Description is required');
            valid = false;
        } else if (!/^[A-Za-z0-9_ ]+$/.test(name)) {
            setInvalid('#Name', 'Description allows letters, numbers, spaces and underscore only');
            valid = false;
        }

        if (!componentType) {
            setInvalid('#ComponentType', 'Component Type is required');
            valid = false;
        }

        if (normalizeComponentType($('#ComponentType').val()) === 'F' && formula) {
            const formulaMessage = validateFormulaText(formula);
            if (formulaMessage) {
                valid = false;
            }
        }

        return valid;
    }

    function openFormulaModal() {
        if (normalizeComponentType($('#ComponentType').val()) !== 'F') {
            return;
        }

        const isView = state.mode === 'view';
        $('#formulaComponentName').val($('#Name').val());
        $('#formulaEditor').val($('#Formula').val());
        $('#formulaEditor').prop('readonly', isView);
        $('#btnInsertComponent, #btnSaveFormula').prop('disabled', isView);
        $('#formulaModalMessage').text('');
        formulaModal.show();
    }

    function insertSelectedComponent() {
        const selectedText = $('#availableComponents option:selected').text();
        if (!selectedText) {
            return;
        }

        const editor = $('#formulaEditor');
        editor.val((editor.val() || '') + selectedText);
    }

    function saveFormulaFromModal() {
        const value = ($('#formulaEditor').val() || '').toString();
        const message = validateFormulaText(value, '#formulaModalMessage');
        if (message) {
            return;
        }

        $('#Formula').val(value);
        $('#formulaValidationMessage').text('');
        formulaModal.hide();
    }

    function validateFormulaText(value, targetSelector) {
        const target = targetSelector || '#formulaValidationMessage';
        const formula = (value || '').toString().trim();
        let message = '';

        if (formula.length > 2000) {
            message = 'Formula cannot exceed 2000 characters';
        } else if (/<|>/.test(formula)) {
            message = 'Formula contains invalid characters';
        } else if (!/^[A-Za-z0-9_+\-*/() ]*$/.test(formula)) {
            message = 'Formula contains invalid tokens';
        } else if (/[+\-*/]{2,}/.test(formula)) {
            message = 'Formula has invalid operator sequence';
        } else if (!hasBalancedParentheses(formula)) {
            message = 'Formula has unbalanced parentheses';
        }

        $(target).text(message);
        return message;
    }

    function hasBalancedParentheses(text) {
        let balance = 0;

        for (let index = 0; index < text.length; index += 1) {
            if (text[index] === '(') {
                balance += 1;
            } else if (text[index] === ')') {
                balance -= 1;
                if (balance < 0) {
                    return false;
                }
            }
        }

        return balance === 0;
    }

    function populateAvailableComponents(records) {
        const options = records.map(function (record) {
            return `<option value="${record.id}">${escapeHtml(record.shortName)}</option>`;
        });

        $('#availableComponents').html(options.join(''));
    }

    function getPayload() {
        return {
            id: parseInt($('#Id').val() || '0', 10),
            shortName: ($('#ShortName').val() || '').toString().trim(),
            name: ($('#Name').val() || '').toString().trim(),
            componentType: $('#ComponentType').val(),
            componentValue: ($('#ComponentValue').val() || '').toString().trim(),
            entryType: ($('#EntryType').val() || '').toString().trim(),
            seqOrder: parseInt($('#SeqOrder').val() || '0', 10),
            showInTaxReg: $('#ShowInTaxReg').is(':checked'),
            formula: ($('#Formula').val() || '').toString().trim(),
            nDeclarationId: parseNullableDecimal('#NDeclarationId'),
            isFormulaReq: $('#IsFormulaReq').is(':checked'),
            calculationSequenceOrder: parseNullableDecimal('#CalculationSequenceOrder'),
            roundOffTo: ($('#RoundOffTo').val() || '').toString().trim(),
            roundOffValue: parseNullableInteger('#RoundOffValue'),
            taxAdjustmentChk: $('#TaxAdjustmentChk').is(':checked')
        };
    }

    function parseNullableDecimal(selector) {
        const value = ($(selector).val() || '').toString().trim();
        return value ? parseFloat(value) : null;
    }

    function parseNullableInteger(selector) {
        const value = ($(selector).val() || '').toString().trim();
        return value ? parseInt(value, 10) : null;
    }

    function getRequestVerificationToken() {
        return $('input[name="__RequestVerificationToken"]').val();
    }

    function componentTypeText(value) {
        value = normalizeComponentType(value);

        if (value === 'E') {
            return 'Earnings';
        }

        if (value === 'F') {
            return 'Formula';
        }

        if (value === 'S') {
            return 'Static';
        }

        return value || '';
    }

    function normalizeComponentType(value) {
        const normalized = (value || '').toString().trim().toUpperCase();

        if (normalized === 'FORMULA') {
            return 'F';
        }

        if (normalized === 'EARNINGS') {
            return 'E';
        }

        if (normalized === 'STATIC') {
            return 'S';
        }

        return normalized;
    }

    function setInvalid(selector, message) {
        const input = $(selector);
        input.addClass('is-invalid');
        input.closest('.taxcomponent-field, .taxcomponent-formula').find('.invalid-feedback').first().text(message);
    }

    function clearValidation() {
        $('#taxComponentForm .is-invalid').removeClass('is-invalid');
        $('#taxComponentForm .invalid-feedback').text('');
        $('#formulaValidationMessage').text('');
        $('#formulaModalMessage').text('');
    }

    function showSuccess(message) {
        showMessage(message, true);
    }

    function showError(message) {
        showMessage(message, false);
    }

    function showMessage(message, isSuccess) {
        if (!message) {
            $('#alertSuccess, #alertError').addClass('d-none').text('');
            return;
        }

        if (isSuccess) {
            $('#alertSuccess').removeClass('d-none').text(message);
            $('#alertError').addClass('d-none').text('');
            return;
        }

        $('#alertError').removeClass('d-none').text(message);
        $('#alertSuccess').addClass('d-none').text('');
    }

    function handleAjaxFailure(xhr) {
        const response = xhr.responseJSON || {};
        showError(response.message || 'Unexpected error occurred');
    }

    function escapeHtml(value) {
        return $('<div/>').text(value || '').html();
    }
})(jQuery);
