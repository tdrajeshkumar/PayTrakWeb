let payGroupTable;

$(document).ready(function () {
    initializePayGroupTable();
    loadAll();
    loadAllComponents();

    $('#searchText').on('keyup', function (event) {
        if (event.key === 'Escape' || event.key === 'Esc') {
            $(this).val('');
        }

        const searchValue = ($(this).val() || '').toString();
        payGroupTable.search(searchValue).draw();
    });

    $('#payGroupGrid tbody').on('click', 'tr', function () {
        const id = parseInt($(this).attr('data-id') || '0', 10);
        if (!id) {
            return;
        }

        $('#payGroupGrid tbody tr').removeClass('selected');
        $(this).addClass('selected');
        loadPayGroup(id);
    });
});

function initializePayGroupTable() {
    payGroupTable = PayTrakDataTable.initialize({
        tableId: '#payGroupGrid',
        data: [],
        rowIdField: 'id',
        columns: [
            { data: 'name', title: 'Name' },
            { data: 'shortName', title: 'Short Name' }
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

function loadAll() {
    $.get('/PayGroup/GetAll', function (data) {
        bindGrid(data);
    });
}

function bindGrid(data) {
    payGroupTable = PayTrakDataTable.initialize({
        tableId: '#payGroupGrid',
        data: data,
        rowIdField: 'id',
        columns: [
            {
                data: 'name',
                title: 'Name',
                render: function (value) {
                    return escapeHtml(value);
                }
            },
            {
                data: 'shortName',
                title: 'Short Name',
                render: function (value) {
                    return escapeHtml(value);
                }
            }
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

function loadPayGroup(id) {
    $.get('/PayGroup/GetById',
        { id: id },
        function (data) {
            $('#Id').val(data.id);
            $('#Name').val(data.name);
            $('#ShortName').val(data.shortName);

            $('#WageDateFrom').val(data.wageDateFrom);
            $('#WageDateTo').val(data.wageDateTo);

            $('#AttDateFrom').val(data.attDateFrom);
            $('#AttDateTo').val(data.attDateTo);

            $('#ProcessMonth').val(data.processMonth);

            $('input[name=WageCalType][value=' + data.wageCalType + ']')
                .prop('checked', true);

            $('#FixedDays').val(data.fixedDays);

            loadMappedComponents(id);
        });
}

function loadAllComponents() {
    $.get('/PayGroup/GetAllComponents',
        function (data) {
            let html = '';

            data.forEach(x => {
                html += `
                    <div class="component-item">
                        <input type="checkbox"
                               class="component-checkbox"
                               value="${x.id}" />
                        ${x.name}
                    </div>
                `;
            });

            $('#componentContainer').html(html);
        });
}

function loadMappedComponents(payGroupId) {
    $.get('/PayGroup/GetMappedComponents',
        { payGroupId: payGroupId },
        function (data) {
            $('.component-checkbox').prop('checked', false);

            data.forEach(x => {
                $('.component-checkbox[value="' + x.id + '"]')
                    .prop('checked', true);
            });
        });
}

function savePayGroup() {
    let componentIds = [];

    $('.component-checkbox:checked').each(function () {
        componentIds.push(parseInt($(this).val()));
    });

    let dto = {
        id: parseInt($('#Id').val()) || 0,
        name: $('#Name').val(),
        shortName: $('#ShortName').val(),
        wageDateFrom: $('#WageDateFrom').val(),
        wageDateTo: $('#WageDateTo').val(),
        attDateFrom: $('#AttDateFrom').val(),
        attDateTo: $('#AttDateTo').val(),
        processMonth: $('#ProcessMonth').val(),
        wageCalType: $('input[name=WageCalType]:checked').val(),
        fixedDays: $('#FixedDays').val(),
        componentIds: componentIds
    };

    $.ajax({
        url: '/PayGroup/Save',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(dto),
        success: function (res) {
            alert(res.message);

            if (res.success) {
                loadAll();
                clearForm();
            }
        }
    });
}

function clearForm() {
    $('#Id').val('');
    $('#Name').val('');
    $('#ShortName').val('');
    $('#WageDateFrom').val('');
    $('#WageDateTo').val('');
    $('#AttDateFrom').val('');
    $('#AttDateTo').val('');
    $('#ProcessMonth').val('');
    $('#FixedDays').val('');
    $('input[name=WageCalType]').prop('checked', false);
    $('.component-checkbox').prop('checked', false);
    $('#payGroupGrid tbody tr').removeClass('selected');
}

function escapeHtml(value) {
    return $('<div/>').text(value || '').html();
}
