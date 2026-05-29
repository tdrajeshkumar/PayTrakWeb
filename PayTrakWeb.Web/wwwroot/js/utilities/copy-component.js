(function () {
    const form = document.getElementById('copyComponentForm');
    if (!form) {
        return;
    }

    const available = document.getElementById('availableComponents');
    const selected = document.getElementById('selectedComponents');
    const transferButtons = document.querySelectorAll('[data-copy-transfer]');

    if (!available || !selected || transferButtons.length === 0) {
        return;
    }

    function moveSelected(source, destination) {
        Array.from(source.selectedOptions).forEach(function (option) {
            destination.appendChild(option);
        });
    }

    function moveAll(source, destination) {
        Array.from(source.options).forEach(function (option) {
            destination.appendChild(option);
        });
    }

    transferButtons.forEach(function (button) {
        button.addEventListener('click', function () {
            switch (button.getAttribute('data-copy-transfer')) {
                case 'add':
                    moveSelected(available, selected);
                    break;
                case 'add-all':
                    moveAll(available, selected);
                    break;
                case 'remove':
                    moveSelected(selected, available);
                    break;
                case 'remove-all':
                    moveAll(selected, available);
                    break;
            }
        });
    });

    form.addEventListener('submit', function () {
        Array.from(selected.options).forEach(function (option) {
            option.selected = true;
        });
    });
}());
