window.PayTrakEmployee = window.PayTrakEmployee || {};

(function (ns, $) {
    ns.lookup = {
        load: loadLookups,
        bindSelect: bindSelect
    };

    const selectMap = {
        activeStatuses: '#ActiveStatusId',
        titles: '#TitleId',
        payModes: '#PayModeId, #ReimbursementPayModeId',
        banks: '#BankId, #ReimbursementBankId',
        processStatuses: '#ProcessStatusId',
        payGroups: '#PayGroupId',
        leaveGroups: '#LeaveGroupId',
        departments: '#DepartmentId',
        designations: '#DesignationId',
        levels: '#LevelGroupId',
        categories: '#CategoryId',
        costCenters: '#CostCenterId',
        locations: '#LocationId',
        divisions: '#DivisionId',
        states: '#StateId',
        ptLocations: '#PtLocationId',
        tdsLocations: '#TdsLocationId',
        maritalStatuses: '#MaritalStatusId',
        grades: '#GradeId'
    };

    function loadLookups() {
        return $.get('/Employees/GetLookups')
            .done(function (response) {
                if (!response.success) {
                    PayTrakCommon.showMessage(response.message || 'Unable to load lookups', false);
                    return;
                }

                ns.state.lookups = response.data || {};
                Object.keys(selectMap).forEach(function (key) {
                    bindSelect(selectMap[key], ns.state.lookups[key] || []);
                });
            })
            .fail(function () {
                PayTrakCommon.showMessage('Unable to load employee lookups', false);
            });
    }

    function bindSelect(selectors, list) {
        selectors.split(',').forEach(function (selector) {
            const $select = $(selector.trim());
            const options = ['<option value="">Select</option>'];

            list.forEach(function (item) {
                options.push('<option value="' + item.id + '">' + PayTrakCommon.escapeHtml(item.name) + '</option>');
            });

            $select.html(options.join(''));
        });
    }
})(window.PayTrakEmployee, jQuery);
