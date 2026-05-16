window.SlabValidation = (function ($) {
    function clear() {
        $('[data-valmsg-for]').text('');
    }

    function setError(fieldName, message) {
        $('[data-valmsg-for="' + fieldName + '"]').text(message || '');
    }

    function validate(payload) {
        clear();

        let isValid = true;

        if (!payload.shortName) {
            setError('ShortName', 'Short name is required.');
            isValid = false;
        }

        if (!payload.slabTypeId || payload.slabTypeId <= 0) {
            setError('SlabTypeId', 'Slab type is required.');
            isValid = false;
        }

        if (!payload.ranges || payload.ranges.length === 0) {
            PayTrakCommon.showMessage('At least one slab range is required.', false);
            return false;
        }

        for (let index = 0; index < payload.ranges.length; index += 1) {
            const range = payload.ranges[index];
            if (range.upper < range.lower) {
                PayTrakCommon.showMessage('Range upper value must be greater than or equal to lower value.', false);
                return false;
            }
        }

        const ordered = payload.ranges
            .slice()
            .sort(function (left, right) { return left.lower - right.lower; });

        for (let index = 0; index < ordered.length - 1; index += 1) {
            if (ordered[index].upper >= ordered[index + 1].lower) {
                PayTrakCommon.showMessage('Slab ranges cannot overlap.', false);
                return false;
            }
        }

        return isValid;
    }

    return {
        clear: clear,
        validate: validate
    };
})(jQuery);
