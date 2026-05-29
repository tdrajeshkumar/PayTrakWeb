(function () {
    const form = document.getElementById('paySheetHeaderForm');
    if (!form) {
        return;
    }

    const available = document.getElementById('availableHeaders');
    const availableTemplate = document.getElementById('availableHeaderRowTemplate');
    const selectedContainer = document.getElementById('selectedHeaders');
    const template = document.getElementById('headerSettingRowTemplate');
    const transferButtons = document.querySelectorAll('[data-header-transfer]');

    if (!available || !selectedContainer || !template || !availableTemplate) {
        return;
    }

    function updateNames() {
        const rows = Array.from(selectedContainer.querySelectorAll('[data-header-row]'));
        rows.forEach(function (row, index) {
            row.querySelector('[data-header-order]').textContent = String(index + 1);
            row.querySelector('[data-header-sequence]').value = String(index + 1);
            row.querySelector('[data-header-actual]').name = 'selections[' + index + '].ActualColumn';
            row.querySelector('[data-header-display]').name = 'selections[' + index + '].DisplayColumn';
            row.querySelector('[data-header-sequence]').name = 'selections[' + index + '].SequenceNo';

            const checkbox = row.querySelector('input[type="checkbox"]');
            const hidden = row.querySelector('input[type="hidden"][value="false"]');
            checkbox.name = 'selections[' + index + '].IsRequired';
            hidden.name = 'selections[' + index + '].IsRequired';
        });
    }

    function formatDisplayText(actualColumn, displayColumn) {
        return displayColumn
            ? displayColumn + ' (' + actualColumn + ')'
            : actualColumn;
    }

    function createRow(actualColumn, displayColumn) {
        const fragment = template.content.cloneNode(true);
        const row = fragment.querySelector('[data-header-row]');
        row.querySelector('[data-header-actual]').value = actualColumn;
        row.querySelector('[data-header-display]').value = displayColumn;
        row.querySelector('.header-setting-row-text').textContent = formatDisplayText(actualColumn, displayColumn);
        bindRow(row);
        selectedContainer.appendChild(row);
        updateNames();
    }

    function createAvailableRow(actualColumn, displayColumn) {
        const fragment = availableTemplate.content.cloneNode(true);
        const row = fragment.querySelector('[data-available-row]');
        row.dataset.actual = actualColumn;
        row.dataset.display = displayColumn;
        row.querySelector('.header-setting-row-text').textContent = formatDisplayText(actualColumn, displayColumn);
        bindAvailableRow(row);
        available.appendChild(row);
    }

    function getSelectedAvailableRows() {
        return Array.from(available.querySelectorAll('[data-available-row].is-selected'));
    }

    function clearAvailableSelection() {
        Array.from(available.querySelectorAll('[data-available-row].is-selected')).forEach(function (row) {
            row.classList.remove('is-selected');
            row.setAttribute('aria-selected', 'false');
        });
    }

    function bindAvailableRow(row) {
        row.addEventListener('click', function (event) {
            if (!event.ctrlKey && !event.metaKey) {
                clearAvailableSelection();
            }

            row.classList.toggle('is-selected');
            row.setAttribute('aria-selected', row.classList.contains('is-selected') ? 'true' : 'false');
        });

        row.addEventListener('dblclick', function () {
            createRow(row.dataset.actual || '', row.dataset.display || '');
            row.remove();
        });
    }

    function bindRow(row) {
        row.querySelector('[data-header-remove]').addEventListener('click', function () {
            const actual = row.querySelector('[data-header-actual]').value;
            const display = row.querySelector('[data-header-display]').value;
            createAvailableRow(actual, display);
            row.remove();
            updateNames();
        });

        row.querySelector('[data-header-move="up"]').addEventListener('click', function () {
            const previous = row.previousElementSibling;
            if (previous) {
                selectedContainer.insertBefore(row, previous);
                updateNames();
            }
        });

        row.querySelector('[data-header-move="down"]').addEventListener('click', function () {
            const next = row.nextElementSibling;
            if (next) {
                selectedContainer.insertBefore(next, row);
                updateNames();
            }
        });
    }

    Array.from(available.querySelectorAll('[data-available-row]')).forEach(bindAvailableRow);
    Array.from(selectedContainer.querySelectorAll('[data-header-row]')).forEach(bindRow);
    updateNames();

    function addSelectedOptions() {
        getSelectedAvailableRows().forEach(function (row) {
            createRow(row.dataset.actual || '', row.dataset.display || '');
            row.remove();
        });
    }

    function addAllOptions() {
        Array.from(available.querySelectorAll('[data-available-row]')).forEach(function (row) {
            createRow(row.dataset.actual || '', row.dataset.display || '');
            row.remove();
        });
    }

    transferButtons.forEach(function (button) {
        button.addEventListener('click', function () {
            switch (button.getAttribute('data-header-transfer')) {
                case 'add':
                    addSelectedOptions();
                    break;
                case 'add-all':
                    addAllOptions();
                    break;
                case 'remove-all':
                    Array.from(selectedContainer.querySelectorAll('[data-header-row]')).forEach(function (row) {
                        row.querySelector('[data-header-remove]').click();
                    });
                    break;
                case 'remove':
                    const last = selectedContainer.querySelector('[data-header-row]:last-child');
                    if (last) {
                        last.querySelector('[data-header-remove]').click();
                    }
                    break;
            }
        });
    });
}());
