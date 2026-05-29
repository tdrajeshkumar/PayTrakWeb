(function () {
    const form = document.getElementById('taxSheetHeaderForm');
    const body = document.getElementById('taxHeaderRows');
    if (!form || !body) {
        return;
    }

    const submitButton = form.querySelector('button[type="submit"]');
    let dirty = false;

    function markDirty() {
        dirty = true;
        form.dataset.dirty = 'true';
    }

    function updateNames() {
        const rows = Array.from(body.querySelectorAll('[data-tax-header-row]'));
        rows.forEach(function (row, index) {
            const order = row.querySelector('[data-tax-header-order]');
            const sequence = row.querySelector('[data-row-name="sequence-order"]');
            const taxColumn = row.querySelector('[data-row-name="tax-column"]');
            const componentType = row.querySelector('[data-row-name="component-type"]');
            const taxSheetCheckbox = row.querySelector('[data-row-check="tax-sheet"]');
            const taxSheetHidden = taxSheetCheckbox.nextElementSibling;
            const oneTimeCheckbox = row.querySelector('[data-row-check="one-time-tax"]');
            const oneTimeHidden = oneTimeCheckbox.nextElementSibling;
            const arrearCheckbox = row.querySelector('[data-row-check="arrear"]');
            const arrearHidden = arrearCheckbox.nextElementSibling;

            order.textContent = String(index + 1);
            sequence.name = 'rows[' + index + '].SequenceOrder';
            taxColumn.name = 'rows[' + index + '].TaxColumnName';
            componentType.name = 'rows[' + index + '].ComponentType';
            taxSheetCheckbox.name = 'rows[' + index + '].TaxSheet';
            taxSheetHidden.name = 'rows[' + index + '].TaxSheet';
            oneTimeCheckbox.name = 'rows[' + index + '].OneTimeTax';
            oneTimeHidden.name = 'rows[' + index + '].OneTimeTax';
            arrearCheckbox.name = 'rows[' + index + '].Arrear';
            arrearHidden.name = 'rows[' + index + '].Arrear';
        });
    }

    function moveRow(row, direction) {
        if (direction === 'up') {
            const previous = row.previousElementSibling;
            if (previous) {
                body.insertBefore(row, previous);
                updateNames();
                markDirty();
            }
            return;
        }

        const next = row.nextElementSibling;
        if (next) {
            body.insertBefore(next, row);
            updateNames();
            markDirty();
        }
    }

    body.addEventListener('click', function (event) {
        const button = event.target.closest('[data-row-move]');
        if (!button) {
            return;
        }

        const row = button.closest('[data-tax-header-row]');
        if (!row) {
            return;
        }

        moveRow(row, button.getAttribute('data-row-move'));
    });

    body.addEventListener('change', function () {
        markDirty();
    });

    form.addEventListener('submit', function () {
        updateNames();
        if (submitButton) {
            submitButton.disabled = true;
            submitButton.textContent = 'Saving...';
        }
    });

    updateNames();
})();
