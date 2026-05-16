window.PayTrakEmployee = window.PayTrakEmployee || {};

(function (ns, $) {
    ns.formStates = {
        none: 'None',
        add: 'AddMode',
        edit: 'EditMode',
        view: 'ViewMode'
    };

    ns.state = {
        table: null,
        formState: 'None',
        selectedId: 0,
        employeeMasterData: [],
        lookups: {},
        previousSnapshot: null
    };

    ns.init = function () {
        ns.events.bind();
        ns.lookup.load().always(function () {
            ns.grid.loadAllEmployees();
        });
        ns.setFormState(ns.formStates.none);

        PayTrakShortcuts.register({
            add: '#btnAdd',
            edit: '#btnEdit',
            save: '#btnSave',
            cancel: '#btnCancel',
            clear: '#btnClear',
            fetch: '#btnFetchAll'
        });
    };

    ns.setFormState = function (formState) {
        ns.state.formState = formState;
        const isEditable = formState === ns.formStates.add || formState === ns.formStates.edit;
        const hasSelection = ns.state.selectedId > 0;
        const labelMap = {
            None: 'Initial',
            AddMode: 'Add Mode',
            EditMode: 'Edit Mode',
            ViewMode: 'View Mode'
        };

        $('#employeeModeLabel').text(labelMap[formState] || formState);
        PayTrakCommon.setFormReadOnly('[data-employee-input]', !isEditable);

        if (formState === ns.formStates.none) {
            PayTrakCommon.enableButton('#btnAdd');
            PayTrakCommon.disableButton('#btnEdit');
            PayTrakCommon.disableButton('#btnSave');
            PayTrakCommon.disableButton('#btnCancel');
            PayTrakCommon.enableButton('#btnClear');
            return;
        }

        if (formState === ns.formStates.view) {
            PayTrakCommon.enableButton('#btnAdd');
            hasSelection ? PayTrakCommon.enableButton('#btnEdit') : PayTrakCommon.disableButton('#btnEdit');
            PayTrakCommon.disableButton('#btnSave');
            PayTrakCommon.disableButton('#btnCancel');
            PayTrakCommon.enableButton('#btnClear');
            return;
        }

        PayTrakCommon.disableButton('#btnAdd');
        PayTrakCommon.disableButton('#btnEdit');
        PayTrakCommon.enableButton('#btnSave');
        PayTrakCommon.enableButton('#btnCancel');
        PayTrakCommon.enableButton('#btnClear');
    };

    ns.collectFormData = function () {
        return {
            id: parseInt($('#Id').val() || '0', 10),
            employeeCode: ($('#EmployeeCode').val() || '').toString().trim(),
            clientCode: ($('#ClientCode').val() || '').toString().trim(),
            activeStatusId: parseInt($('#ActiveStatusId').val() || '0', 10),
            titleId: parseInt($('#TitleId').val() || '0', 10),
            firstName: ($('#FirstName').val() || '').toString().trim(),
            middleName: ($('#MiddleName').val() || '').toString().trim(),
            lastName: ($('#LastName').val() || '').toString().trim(),
            dob: $('#Dob').val() || null,
            doj: $('#Doj').val() || null,
            joiningAppliedFrom: $('#JoiningAppliedFrom').val() || null,
            dol: $('#Dol').val() || null,
            dor: $('#Dor').val() || null,
            dolStatus: $('#DolStatus').is(':checked'),
            dorStatus: $('#DorStatus').is(':checked'),
            gender: $('input[name="Gender"]:checked').val() || '',
            payModeId: parseInt($('#PayModeId').val() || '0', 10),
            bankId: parseInt($('#BankId').val() || '0', 10),
            accountNo: ($('#AccountNo').val() || '').toString().trim(),
            ifscCode: ($('#IfscCode').val() || '').toString().trim().toUpperCase(),
            pfNo: ($('#PfNo').val() || '').toString().trim(),
            uanNo: ($('#UanNo').val() || '').toString().trim(),
            esiNo: ($('#EsiNo').val() || '').toString().trim(),
            panNo: ($('#PanNo').val() || '').toString().trim().toUpperCase(),
            aadhaarNo: ($('#AadhaarNo').val() || '').toString().trim(),
            reimbursementPayModeId: parseInt($('#ReimbursementPayModeId').val() || '0', 10),
            reimbursementBankId: parseInt($('#ReimbursementBankId').val() || '0', 10),
            reimbursementAcNo: ($('#ReimbursementAcNo').val() || '').toString().trim(),
            reimbursementIfscCode: ($('#ReimbursementIfscCode').val() || '').toString().trim().toUpperCase(),
            incEffectiveFrom: $('#IncEffectiveFrom').val() || null,
            incAppliedFrom: $('#IncAppliedFrom').val() || null,
            fatherName: ($('#FatherName').val() || '').toString().trim(),
            email: ($('#Email').val() || '').toString().trim(),
            maritalStatusId: parseInt($('#MaritalStatusId').val() || '0', 10),
            noOfChildren: parseNullableInt('#NoOfChildren'),
            processStatusId: parseInt($('#ProcessStatusId').val() || '0', 10),
            payGroupId: parseInt($('#PayGroupId').val() || '0', 10),
            leaveGroupId: parseInt($('#LeaveGroupId').val() || '0', 10),
            departmentId: parseInt($('#DepartmentId').val() || '0', 10),
            designationId: parseInt($('#DesignationId').val() || '0', 10),
            levelGroupId: parseInt($('#LevelGroupId').val() || '0', 10),
            gradeId: parseInt($('#GradeId').val() || '0', 10),
            categoryId: parseInt($('#CategoryId').val() || '0', 10),
            divisionId: parseInt($('#DivisionId').val() || '0', 10),
            costCenterId: parseInt($('#CostCenterId').val() || '0', 10),
            stateId: parseInt($('#StateId').val() || '0', 10),
            locationId: parseInt($('#LocationId').val() || '0', 10),
            ptLocationId: parseInt($('#PtLocationId').val() || '0', 10),
            tdsLocationId: parseInt($('#TdsLocationId').val() || '0', 10),
            companyAddress1: ($('#CompanyAddress1').val() || '').toString().trim(),
            companyAddress2: ($('#CompanyAddress2').val() || '').toString().trim(),
            companyCity: ($('#CompanyCity').val() || '').toString().trim(),
            companyState: ($('#CompanyState').val() || '').toString().trim(),
            preCompanyPfNo: ($('#PreCompanyPfNo').val() || '').toString().trim(),
            preCompanyUanNo: ($('#PreCompanyUanNo').val() || '').toString().trim(),
            newJoineePensionEligibility: $('#NewJoineePensionEligibility').is(':checked'),
            pfApplicable: $('#PfApplicable').is(':checked'),
            esiApplicable: $('#EsiApplicable').is(':checked'),
            pensionApplicable: $('#PensionApplicable').is(':checked'),
            col1: ($('#Col1').val() || '').toString().trim(),
            col2: ($('#Col2').val() || '').toString().trim(),
            col3: ($('#Col3').val() || '').toString().trim(),
            col4: ($('#Col4').val() || '').toString().trim(),
            col5: ($('#Col5').val() || '').toString().trim(),
            col6: ($('#Col6').val() || '').toString().trim(),
            col7: ($('#Col7').val() || '').toString().trim(),
            col8: ($('#Col8').val() || '').toString().trim(),
            col9: ($('#Col9').val() || '').toString().trim(),
            col10: ($('#Col10').val() || '').toString().trim()
        };
    };

    ns.populateForm = function (data) {
        const personal = data.personal || {};
        const official = data.official || {};
        const statutory = data.statutory || {};
        const common = data.common || {};

        $('#Id').val(data.id || 0);
        $('#EmployeeCode').val(data.employeeCode || '');
        $('#ClientCode').val(data.clientCode || '');
        $('#ActiveStatusId').val((personal.activeStatusId || '').toString());
        $('#TitleId').val((personal.titleId || '').toString());
        $('#FirstName').val(personal.firstName || '');
        $('#MiddleName').val(personal.middleName || '');
        $('#LastName').val(personal.lastName || '');
        $('#Dob').val(toDateInput(personal.dob));
        $('#Doj').val(toDateInput(personal.doj));
        $('#JoiningAppliedFrom').val(toDateInput(personal.joiningAppliedFrom));
        $('#Dol').val(toDateInput(personal.dol));
        $('#Dor').val(toDateInput(personal.dor));
        $('#DolStatus').prop('checked', !!personal.dolStatus);
        $('#DorStatus').prop('checked', !!personal.dorStatus);
        $('input[name="Gender"]').prop('checked', false);
        $('input[name="Gender"][value="' + (personal.gender || '') + '"]').prop('checked', true);
        $('#PayModeId').val((statutory.payModeId || '').toString());
        $('#BankId').val((statutory.bankId || '').toString());
        $('#AccountNo').val(statutory.accountNo || '');
        $('#IfscCode').val(statutory.ifscCode || '');
        $('#PfNo').val(statutory.pfNo || '');
        $('#UanNo').val(statutory.uanNo || '');
        $('#EsiNo').val(statutory.esiNo || '');
        $('#PanNo').val(statutory.panNo || '');
        $('#AadhaarNo').val(statutory.aadhaarNo || '');
        $('#ReimbursementPayModeId').val((statutory.reimbursementPayModeId || '').toString());
        $('#ReimbursementBankId').val((statutory.reimbursementBankId || '').toString());
        $('#ReimbursementAcNo').val(statutory.reimbursementAcNo || '');
        $('#ReimbursementIfscCode').val(statutory.reimbursementIfscCode || '');
        $('#IncEffectiveFrom').val(toDateInput(official.incEffectiveFrom));
        $('#IncAppliedFrom').val(toDateInput(official.incAppliedFrom));
        $('#FatherName').val(personal.fatherName || '');
        $('#Email').val(personal.email || '');
        $('#MaritalStatusId').val((personal.maritalStatusId || '').toString());
        $('#NoOfChildren').val(personal.noOfChildren ?? '');
        $('#ProcessStatusId').val((personal.processStatusId || '').toString());
        $('#PayGroupId').val((official.payGroupId || '').toString());
        $('#LeaveGroupId').val((official.leaveGroupId || '').toString());
        $('#DepartmentId').val((official.departmentId || '').toString());
        $('#DesignationId').val((official.designationId || '').toString());
        $('#LevelGroupId').val((official.levelGroupId || '').toString());
        $('#GradeId').val((official.gradeId || '').toString());
        $('#CategoryId').val((official.categoryId || '').toString());
        $('#DivisionId').val((official.divisionId || '').toString());
        $('#CostCenterId').val((official.costCenterId || '').toString());
        $('#StateId').val((official.stateId || '').toString());
        $('#LocationId').val((official.locationId || '').toString());
        $('#PtLocationId').val((official.ptLocationId || '').toString());
        $('#TdsLocationId').val((official.tdsLocationId || '').toString());
        $('#CompanyAddress1').val(official.companyAddress1 || '');
        $('#CompanyAddress2').val(official.companyAddress2 || '');
        $('#CompanyCity').val(official.companyCity || '');
        $('#CompanyState').val(official.companyState || '');
        $('#PreCompanyPfNo').val(official.preCompanyPfNo || '');
        $('#PreCompanyUanNo').val(official.preCompanyUanNo || '');
        $('#NewJoineePensionEligibility').prop('checked', !!official.newJoineePensionEligibility);
        $('#PfApplicable').prop('checked', !!statutory.pfApplicable);
        $('#EsiApplicable').prop('checked', !!statutory.esiApplicable);
        $('#PensionApplicable').prop('checked', !!statutory.pensionApplicable);
        $('#Col1').val(common.col1 || '');
        $('#Col2').val(common.col2 || '');
        $('#Col3').val(common.col3 || '');
        $('#Col4').val(common.col4 || '');
        $('#Col5').val(common.col5 || '');
        $('#Col6').val(common.col6 || '');
        $('#Col7').val(common.col7 || '');
        $('#Col8').val(common.col8 || '');
        $('#Col9').val(common.col9 || '');
        $('#Col10').val(common.col10 || '');
        ns.validation.clear();
    };

    ns.restorePreviousValues = function () {
        if (ns.state.previousSnapshot) {
            ns.populateForm(ns.state.previousSnapshot);
            ns.setFormState(ns.state.selectedId ? ns.formStates.view : ns.formStates.none);
            return;
        }

        ns.resetForm();
        ns.setFormState(ns.formStates.none);
    };

    ns.resetForm = function () {
        $('#employeeForm')[0].reset();
        $('#Id').val('0');
        ns.validation.clear();
    };

    ns.save = function () {
        const model = ns.collectFormData();
        if (!ns.validation.validateForm(model)) {
            return;
        }

        $.ajax({
            url: '/Employees/Save',
            method: 'POST',
            contentType: 'application/json',
            headers: {
                RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
            },
            data: JSON.stringify(model)
        }).done(function (response) {
            if (!response.success) {
                PayTrakCommon.showMessage(response.message || 'Unable to save employee', false);
                return;
            }

            const savedId = response.data && response.data.id ? response.data.id : model.id;
            PayTrakCommon.showMessage(response.message || 'Employee saved successfully', true);
            ns.grid.loadAllEmployees(savedId).always(function () {
                if (savedId) {
                    ns.grid.loadEmployee(savedId);
                    return;
                }

                ns.resetForm();
                ns.grid.clearSelection();
                ns.setFormState(ns.formStates.none);
            });
        }).fail(function (xhr) {
            const response = xhr.responseJSON || {};
            PayTrakCommon.showMessage(response.message || 'Unable to save employee', false);
        });
    };

    function toDateInput(value) {
        if (!value) {
            return '';
        }

        const date = new Date(value);
        if (Number.isNaN(date.getTime())) {
            return '';
        }

        return date.toISOString().slice(0, 10);
    }

    function parseNullableInt(selector) {
        const value = ($(selector).val() || '').toString().trim();
        return value ? parseInt(value, 10) : null;
    }

    $(function () {
        ns.init();
    });
})(window.PayTrakEmployee, jQuery);
