window.PayTrakEmployee = window.PayTrakEmployee || {};

(function (ns, $) {
    const patterns = {
        pan: /^[A-Z]{5}[0-9]{4}[A-Z]$/,
        email: /^[^\s@]+@[^\s@]+\.[^\s@]+$/,
        ifsc: /^[A-Z]{4}0[A-Z0-9]{6}$/
    };

    ns.validation = {
        clear: clearValidation,
        set: setValidation,
        validateForm: validateForm
    };

    function validateForm(model) {
        clearValidation();
        let valid = true;

        valid = requireValue('#EmployeeCode', model.employeeCode, 'Employee code required') && valid;
        valid = requireValue('#FirstName', model.firstName, 'First name required') && valid;
        valid = requireValue('#PayGroupId', model.payGroupId, 'Pay group required') && valid;
        valid = requireValue('#Dob', model.dob, 'DOB required') && valid;
        valid = requireValue('#Doj', model.doj, 'DOJ required') && valid;
        valid = requireValue('input[name="Gender"]', model.gender, 'Gender required') && valid;
        valid = requireValue('#PayModeId', model.payModeId, 'Pay mode required') && valid;

        if (model.pfNo && !/^[0-9A-Za-z/]+$/.test(model.pfNo)) {
            setValidation('#PfNo', 'PF Number must be alphanumeric');
            valid = false;
        }

        if (model.uanNo && !/^[0-9]+$/.test(model.uanNo)) {
            setValidation('#UanNo', 'UAN must be numeric');
            valid = false;
        }

        if (model.aadhaarNo && !/^[0-9]{12}$/.test(model.aadhaarNo)) {
            setValidation('#AadhaarNo', 'Aadhaar must be 12 digits');
            valid = false;
        }

        if (model.panNo && !patterns.pan.test(model.panNo)) {
            setValidation('#PanNo', 'PAN format is invalid');
            valid = false;
        }

        if (model.email && !patterns.email.test(model.email)) {
            setValidation('#Email', 'Email format is invalid');
            valid = false;
        }

        if (model.ifscCode && !patterns.ifsc.test(model.ifscCode)) {
            setValidation('#IfscCode', 'IFSC format is invalid');
            valid = false;
        }

        if (model.reimbursementIfscCode && !patterns.ifsc.test(model.reimbursementIfscCode)) {
            setValidation('#ReimbursementIfscCode', 'Reimbursement IFSC format is invalid');
            valid = false;
        }

        if (model.doj && model.dor && model.doj > model.dor) {
            setValidation('#Dor', 'Resign date cannot be before DOJ');
            valid = false;
        }

        if (model.doj && model.dol && model.doj > model.dol) {
            setValidation('#Dol', 'Leaving date cannot be before DOJ');
            valid = false;
        }

        return valid;
    }

    function requireValue(selector, value, message) {
        if (value === undefined || value === null || value === '' || value === 0) {
            setValidation(selector, message);
            return false;
        }

        return true;
    }

    function setValidation(selector, message) {
        const $field = $(selector).first();
        const $container = $field.closest('.employee-field');
        $field.addClass('is-invalid');
        $container.find('.validation-message').first().text(message);
    }

    function clearValidation() {
        $('#employeeForm .is-invalid').removeClass('is-invalid');
        $('#employeeForm .validation-message').text('');
    }
})(window.PayTrakEmployee, jQuery);
