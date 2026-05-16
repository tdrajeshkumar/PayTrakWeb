(function ($) {
    const lookup = window.ComponentMasterConfig || {};
    const ScreenMode = {
        view: 1,
        add: 2,
        edit: 3
    };

    const state = {
        mode: ScreenMode.view,
        table: null,
        componentCache: [],
        selectedId: 0,
        payGroupsLoaded: false,
        hasLoadedInitially: false
    };

    let formulaModal;

    $(initializeComponentScreen);

    function initializeComponentScreen() {
        formulaModal = new bootstrap.Modal(document.getElementById('componentFormulaModal'));
        bindButtons();
        setScreenMode(ScreenMode.view);
        bindPayGroups(0);
        loadAllComponents();

        PayTrakShortcuts.register({
            add: '#btnAdd',
            edit: '#btnEdit',
            save: '#btnSave',
            cancel: '#btnCancel',
            clear: '#btnClear'
        });

        $(document).on('keydown', function (event) {
            if (event.altKey && event.key.toLowerCase() === 'a') {
                event.preventDefault();
                $('#btnAdd').trigger('click');
            }

            if (event.altKey && event.key.toLowerCase() === 'e') {
                event.preventDefault();
                $('#btnEdit').trigger('click');
            }

            if (event.altKey && event.key.toLowerCase() === 's') {
                event.preventDefault();
                $('#btnSave').trigger('click');
            }
        });
    }

    function bindButtons() {
        $('#txtSearchInTable').on('keyup', function (event) {
            if (event.key === 'Escape' || event.key === 'Esc') {
                $(this).val('');
            }

            if (state.table) {
                state.table.search($(this).val() || '').draw();
            }
        });

        $('#btnAdd').on('click', function () {
            resetForm(true);
            setScreenMode(ScreenMode.add);
            $('#ShortName').trigger('focus');
        });

        $('#btnEdit').on('click', function () {
            if (!state.selectedId) {
                showError('Select a record to edit');
                return;
            }

            loadComponentById(state.selectedId, true);
        });

        $('#btnSave').on('click', function () {
            if (state.mode === ScreenMode.edit) {
                updateComponent();
                return;
            }

            saveComponent();
        });

        $('#btnCancel').on('click', function () {
            if (state.selectedId) {
                loadComponentById(state.selectedId, false);
                return;
            }

            resetForm(true);
            setScreenMode(ScreenMode.view);
        });

        $('#btnClear').on('click', function () {
            resetForm(true);
            showMessage('');
        });

        $('#btnDelete').on('click', deleteComponent);
        $('#btnFormula').on('click', openFormulaModal);
        $('#btnInsertComponent').on('click', insertSelectedComponent);
        $('#btnSaveFormula').on('click', saveFormulaFromModal);

        $('#CalculationTypeId, #ComponentTypeId, #DataTypeId').on('change', function () {
            syncLegacyRules();
            toggleFormulaControls();
        });

        $('#componentGrid tbody').on('click', 'tr', function () {
            const id = parseInt($(this).attr('data-id') || '0', 10);
            if (!id) {
                return;
            }

            $('#componentGrid tbody tr').removeClass('selected');
            $(this).addClass('selected');
            state.selectedId = id;
            loadComponentById(id, false);
        });
    }

    function initializeTable() {
        state.table = null;
    }

    function loadAllComponents() {
        $.get('/ComponentMaster/GetAll')
            .done(function (response) {
                if (!response.success) {
                    showError(response.message || 'Unable to load records');
                    return;
                }

                state.componentCache = response.data || [];
                bindGrid(state.componentCache);
                populateAvailableComponents(state.componentCache);

                if (state.hasLoadedInitially) {
                    showSuccess(response.message || 'Records loaded successfully');
                } else {
                    state.hasLoadedInitially = true;
                }
            })
            .fail(handleAjaxFailure);
    }

    function bindGrid(records) {
        state.table = PayTrakDataTable.initialize({
            tableId: '#componentGrid',
            data: records,
            rowIdField: 'id',
            columns: [
                { data: 'name', title: 'Description', render: value => escapeHtml(value) },
                { data: 'shortName', title: 'Short Name', render: value => escapeHtml(value) },
                { data: 'glCode', title: 'GL Code', render: value => escapeHtml(value || '') },
                { data: 'proRata', title: 'Pro-rata', render: value => boolMark(value) },
                { data: 'arrears', title: 'Arrears', render: value => boolMark(value) },
                { data: 'formula', title: 'Formula', render: value => escapeHtml(value || '') },
                { data: 'listValues', title: 'List Values', render: value => escapeHtml(value || '') },
                { data: 'sequenceOrder', title: 'Sequence Order', render: value => formatNumber(value) },
                { data: 'showInPayReg', title: 'Show In Pay Reg', render: value => boolMark(value) },
                { data: 'abstractCtc', title: 'Abstract / CTC', render: value => boolMark(value) },
                { data: 'esi', title: 'ESI', render: value => boolMark(value) },
                { data: 'roundOffTo', title: 'Round Off To', render: value => escapeHtml(value || '') },
                { data: 'roundOffValue', title: 'Round Off Value', render: value => value ?? '' },
                { data: 'carryForward', title: 'Carry Forward', render: value => boolMark(value) },
                { data: 'showInPaySlip', title: 'Show In Payslip', render: value => boolMark(value) },
                { data: 'affectedByUnpaid', title: 'Affected By Unpaid', render: value => boolMark(value) },
                { data: 'affectedByHalfPaid', title: 'Affected By Half Paid', render: value => boolMark(value) },
                { data: 'affectedByQtrPaid', title: 'Affected By Qtr Paid', render: value => boolMark(value) },
                { data: 'takenForEncash', title: 'Taken For Encash', render: value => boolMark(value) },
                { data: 'chkImport', title: 'Chk Import', render: value => boolMark(value) },
                { data: 'isFormulaMultiPayGroup', title: 'Formula Multi Pay Group', render: value => boolMark(value) },
                { data: 'componentType', title: 'Component Type', render: value => escapeHtml(value || '') }
            ],
            options: {
                paging: false,
                info: false,
                ordering: true,
                searching: true,
                dom: 't',
                autoWidth: false
            },
            createdRow: function (row, rowData) {
                if (rowData.id === state.selectedId) {
                    $(row).addClass('selected');
                }
            }
        });
    }

    function loadComponentById(id, switchToEditMode) {
        $.get('/ComponentMaster/GetById', { id: id })
            .done(function (response) {
                if (!response.success || !response.data) {
                    showError(response.message || 'Component not found');
                    return;
                }

                populateForm(response.data);
                bindPayGroups(id, function () {
                    setScreenMode(switchToEditMode ? ScreenMode.edit : ScreenMode.view);
                });
            })
            .fail(handleAjaxFailure);
    }

    function populateForm(data) {
        $('#Id').val(data.id || 0);
        $('#Name').val(data.name || '');
        $('#ShortName').val(data.shortName || '');
        $('#GLCode').val(data.glCode || '');
        $('#ComponentTypeId').val((data.componentTypeId || '').toString());
        $('#DataTypeId').val((data.dataTypeId || '').toString());
        $('#CalculationTypeId').val((data.calculationTypeId || '').toString());
        $('#Formula').val(data.formula || '');
        $('#ListValues').val(data.listValues || '');
        $('#SequenceOrder').val(data.sequenceOrder ?? '');
        $('#RoundOffTo').val(data.roundOffTo || '');
        $('#RoundOffValue').val(data.roundOffValue ?? '');

        $('#ProRata').prop('checked', !!data.proRata);
        $('#Arrears').prop('checked', !!data.arrears);
        $('#ShowInPayReg').prop('checked', !!data.showInPayReg);
        $('#AbstractCtc').prop('checked', !!data.abstractCtc);
        $('#Esi').prop('checked', !!data.esi);
        $('#CarryForward').prop('checked', !!data.carryForward);
        $('#ShowInPaySlip').prop('checked', !!data.showInPaySlip);
        $('#AffectedByUnpaid').prop('checked', !!data.affectedByUnpaid);
        $('#AffectedByHalfPaid').prop('checked', !!data.affectedByHalfPaid);
        $('#AffectedByQtrPaid').prop('checked', !!data.affectedByQtrPaid);
        $('#TakenForEncash').prop('checked', !!data.takenForEncash);
        $('#ChkImport').prop('checked', !!data.chkImport);
        $('#IsFormulaMultiPayGroup').prop('checked', !!data.isFormulaMultiPayGroup);

        state.selectedId = data.id || 0;
        clearValidation();
        syncLegacyRules();
        toggleFormulaControls();
    }

    function collectFormData() {
        return {
            id: parseInt($('#Id').val() || '0', 10),
            name: ($('#Name').val() || '').toString().trim(),
            shortName: ($('#ShortName').val() || '').toString().trim(),
            glCode: ($('#GLCode').val() || '').toString().trim(),
            componentTypeId: parseInt($('#ComponentTypeId').val() || '0', 10),
            dataTypeId: parseInt($('#DataTypeId').val() || '0', 10),
            calculationTypeId: parseInt($('#CalculationTypeId').val() || '0', 10),
            formula: ($('#Formula').val() || '').toString().trim(),
            listValues: ($('#ListValues').val() || '').toString().trim(),
            sequenceOrder: parseNullableDecimal('#SequenceOrder'),
            roundOffTo: ($('#RoundOffTo').val() || '').toString().trim(),
            roundOffValue: parseNullableInteger('#RoundOffValue'),
            proRata: $('#ProRata').is(':checked'),
            arrears: $('#Arrears').is(':checked'),
            showInPayReg: $('#ShowInPayReg').is(':checked'),
            abstractCtc: $('#AbstractCtc').is(':checked'),
            esi: $('#Esi').is(':checked'),
            carryForward: $('#CarryForward').is(':checked'),
            showInPaySlip: $('#ShowInPaySlip').is(':checked'),
            affectedByUnpaid: $('#AffectedByUnpaid').is(':checked'),
            affectedByHalfPaid: $('#AffectedByHalfPaid').is(':checked'),
            affectedByQtrPaid: $('#AffectedByQtrPaid').is(':checked'),
            takenForEncash: $('#TakenForEncash').is(':checked'),
            chkImport: $('#ChkImport').is(':checked'),
            isFormulaMultiPayGroup: $('#IsFormulaMultiPayGroup').is(':checked'),
            payGroupIds: getSelectedPayGroups()
        };
    }

    function validateForm(model) {
        clearValidation();
        let valid = true;

        if (!model.shortName) {
            setInvalid('#ShortName', 'Short Name is required');
            valid = false;
        } else if (model.shortName.indexOf(' ') >= 0) {
            setInvalid('#ShortName', 'Short Name should not contain spaces');
            valid = false;
        }

        if (!model.name) {
            setInvalid('#Name', 'Description is required');
            valid = false;
        }

        if (!model.componentTypeId) {
            setInvalid('#ComponentTypeId', 'Component Type is required');
            valid = false;
        }

        if (!model.dataTypeId) {
            setInvalid('#DataTypeId', 'Data Type is required');
            valid = false;
        }

        if (!model.calculationTypeId) {
            setInvalid('#CalculationTypeId', 'Calculation Type is required');
            valid = false;
        }

        if (model.sequenceOrder === null) {
            setInvalid('#SequenceOrder', 'Sequence Order is required');
            valid = false;
        }

        if (!model.roundOffTo) {
            setInvalid('#RoundOffTo', 'Rounded Off To is required');
            valid = false;
        }

        if (model.roundOffValue === null) {
            setInvalid('#RoundOffValue', 'Round Off Value is required');
            valid = false;
        }

        if (model.payGroupIds.length === 0) {
            $('#payGroupValidationMessage').text('Select at least one Pay Group');
            valid = false;
        }

        const formulaMessage = validateFormulaText(model.formula);
        if (formulaMessage) {
            valid = false;
        }

        return valid;
    }

    function saveComponent() {
        const model = collectFormData();
        if (!validateForm(model)) {
            return;
        }

        $.ajax({
            url: '/ComponentMaster/Save',
            method: 'POST',
            contentType: 'application/json',
            headers: {
                RequestVerificationToken: getRequestVerificationToken()
            },
            data: JSON.stringify(model)
        }).done(function (response) {
            if (!response.success) {
                showError(response.message || 'Save failed');
                return;
            }

            state.selectedId = response.data ? response.data.id : 0;
            showSuccess(response.message || 'Saved successfully');
            loadAllComponents();
            loadComponentById(state.selectedId, false);
        }).fail(handleAjaxFailure);
    }

    function updateComponent() {
        const model = collectFormData();
        if (!validateForm(model)) {
            return;
        }

        $.ajax({
            url: '/ComponentMaster/Update',
            method: 'POST',
            contentType: 'application/json',
            headers: {
                RequestVerificationToken: getRequestVerificationToken()
            },
            data: JSON.stringify(model)
        }).done(function (response) {
            if (!response.success) {
                showError(response.message || 'Update failed');
                return;
            }

            showSuccess(response.message || 'Updated successfully');
            loadAllComponents();
            loadComponentById(model.id, false);
        }).fail(handleAjaxFailure);
    }

    function deleteComponent() {
        if (!state.selectedId) {
            showError('Select a record to delete');
            return;
        }

        $.ajax({
            url: '/ComponentMaster/Delete',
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

            showSuccess(response.message || 'Deleted successfully');
            state.selectedId = 0;
            resetForm(true);
            setScreenMode(ScreenMode.view);
            loadAllComponents();
        }).fail(handleAjaxFailure);
    }

    function resetForm(resetSelection) {
        $('#componentMasterForm')[0].reset();
        $('#Id').val('0');
        $('#Formula').val('');
        if (resetSelection) {
            state.selectedId = 0;
            $('#componentGrid tbody tr').removeClass('selected');
        }

        clearValidation();
        $('.paygroup-check').prop('checked', false);
        syncLegacyRules();
        toggleFormulaControls();
    }

    function toggleEditMode(mode) {
        const isView = mode === ScreenMode.view;
        const isEdit = mode === ScreenMode.edit;

        $('#componentModeLabel').text(mode === ScreenMode.add ? 'Add Mode' : mode === ScreenMode.edit ? 'Edit Mode' : 'View Mode');

        $('#componentMasterForm')
            .find('input:not([type=hidden]), textarea, select, button#btnFormula')
            .not('#txtSearchInTable, #btnAdd, #btnEdit, #btnSave, #btnCancel, #btnClear, #btnDelete')
            .prop('disabled', isView);

        $('#btnSave').prop('disabled', isView);
        $('#btnCancel').prop('disabled', isView && !state.selectedId);
        $('#btnEdit').prop('disabled', !state.selectedId || !isView);
        $('#btnDelete').prop('disabled', !state.selectedId || !isView);
        $('#btnAdd').prop('disabled', !isView);

        if (isEdit) {
            $('#ShortName').prop('readonly', true);
        } else {
            $('#ShortName').prop('readonly', false);
        }

        toggleFormulaControls();
        syncLegacyRules();
    }

    function bindPayGroups(componentId, callback) {
        $.get('/ComponentMaster/GetPayGroups', { componentId: componentId || 0 })
            .done(function (response) {
                if (!response.success) {
                    showError(response.message || 'Unable to load pay groups');
                    return;
                }

                const rows = (response.data || []).map(function (item) {
                    return `
                        <tr>
                            <td class="text-center">
                                <input type="checkbox"
                                       class="form-check-input paygroup-check"
                                       value="${item.id}"
                                       ${item.selected ? 'checked' : ''} />
                            </td>
                            <td>${escapeHtml(item.name)}</td>
                        </tr>`;
                });

                $('#payGroupTable tbody').html(rows.join(''));
                state.payGroupsLoaded = true;

                if (typeof callback === 'function') {
                    callback();
                }
            })
            .fail(handleAjaxFailure);
    }

    function setScreenMode(mode) {
        state.mode = mode;
        toggleEditMode(mode);
    }

    function toggleFormulaControls() {
        const isFormula = $('#CalculationTypeId').val() === String(lookup.formulaCalculationTypeId);
        const isView = state.mode === ScreenMode.view;

        $('#btnFormula').prop('disabled', !isFormula || isView);
        $('#IsFormulaMultiPayGroup').prop('disabled', !isFormula || isView);

        if (!isFormula) {
            $('#IsFormulaMultiPayGroup').prop('checked', false);
            $('#Formula').val('');
            $('#formulaValidationMessage').text('');
        }
    }

    function syncLegacyRules() {
        const calculationTypeId = $('#CalculationTypeId').val();
        const componentTypeId = $('#ComponentTypeId').val();
        const dataTypeId = $('#DataTypeId').val();
        const isView = state.mode === ScreenMode.view;

        if (isView) {
            return;
        }

        const disableProrata =
            calculationTypeId === String(lookup.formulaCalculationTypeId)
            || calculationTypeId === String(lookup.variableCalculationTypeId)
            || dataTypeId === String(lookup.booleanDataTypeId)
            || dataTypeId === String(lookup.stringDataTypeId);
        if (disableProrata) {
            $('#ProRata, #Arrears').prop('checked', false).prop('disabled', true);
        } else {
            $('#ProRata, #Arrears').prop('disabled', false);
        }

        if (calculationTypeId === String(lookup.fixedCalculationTypeId)
            && componentTypeId === String(lookup.earningComponentTypeId)) {
            $('#Esi').prop('disabled', false);
        } else {
            $('#Esi').prop('checked', false).prop('disabled', true);
        }

        const payrollFlagsEnabled =
            calculationTypeId === String(lookup.fixedCalculationTypeId)
            && dataTypeId !== String(lookup.booleanDataTypeId)
            && dataTypeId !== String(lookup.stringDataTypeId);
        $('#ShowInPaySlip, #AffectedByUnpaid, #AffectedByHalfPaid, #AffectedByQtrPaid, #TakenForEncash')
            .prop('disabled', !payrollFlagsEnabled);

        if (!payrollFlagsEnabled) {
            $('#ShowInPaySlip, #AffectedByUnpaid, #AffectedByHalfPaid, #AffectedByQtrPaid, #TakenForEncash')
                .prop('checked', false);
        }
    }

    function openFormulaModal() {
        if ($('#CalculationTypeId').val() !== String(lookup.formulaCalculationTypeId)) {
            return;
        }

        $('#formulaComponentName').val($('#ShortName').val());
        $('#formulaEditor').val($('#Formula').val());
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
        const formula = ($('#formulaEditor').val() || '').toString();
        const message = validateFormulaText(formula, '#formulaModalMessage');
        if (message) {
            return;
        }

        $('#Formula').val(formula);
        $('#formulaValidationMessage').text('');
        formulaModal.hide();
    }

    function validateFormulaText(value, targetSelector) {
        const formula = (value || '').toString().trim();
        const target = targetSelector || '#formulaValidationMessage';
        let message = '';

        if ($('#CalculationTypeId').val() !== String(lookup.formulaCalculationTypeId)) {
            $(target).text('');
            return '';
        }

        if (formula.length > 2000) {
            message = 'Formula cannot exceed 2000 characters';
        } else if (/<|>/.test(formula)) {
            message = 'Formula contains invalid characters';
        } else if (formula && !/^[A-Za-z0-9_+\-*/() ]*$/.test(formula)) {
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

    function getSelectedPayGroups() {
        const selected = [];

        $('.paygroup-check:checked').each(function () {
            selected.push(parseInt($(this).val(), 10));
        });

        return selected;
    }

    function populateAvailableComponents(records) {
        const options = records.map(function (record) {
            return `<option value="${record.id}">${escapeHtml(record.shortName)}</option>`;
        });

        $('#availableComponents').html(options.join(''));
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

    function setInvalid(selector, message) {
        const input = $(selector);
        input.addClass('is-invalid');
        input.closest('.componentmaster-field').find('.invalid-feedback').first().text(message);
    }

    function clearValidation() {
        $('#componentMasterForm .is-invalid').removeClass('is-invalid');
        $('#componentMasterForm .invalid-feedback').text('');
        $('#formulaValidationMessage').text('');
        $('#formulaModalMessage').text('');
        $('#payGroupValidationMessage').text('');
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

    function boolMark(value) {
        return value ? '&#10004;' : '';
    }

    function formatNumber(value) {
        return value === null || value === undefined || value === '' ? '' : value;
    }
})(jQuery);
