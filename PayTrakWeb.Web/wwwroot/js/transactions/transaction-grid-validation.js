window.TransactionGridValidation = (function () {
    function readMetadata(input) {
        return {
            editorType: (input.dataset.editorType || 'text').toLowerCase(),
            dataType: (input.dataset.dataType || '').toLowerCase(),
            decimalPrecision: parseInteger(input.dataset.decimalPrecision, 2),
            isRequired: input.dataset.isRequired === 'true',
            minValue: parseNullableNumber(input.dataset.minValue),
            maxValue: parseNullableNumber(input.dataset.maxValue)
        };
    }

    function validateInput(input) {
        const metadata = readMetadata(input);
        const rawValue = readRawValue(input.value);
        const errors = [];

        // TODO Phase 3+: layer async business-rule validation on top of these synchronous structural checks.
        if (metadata.isRequired && !rawValue) {
            errors.push('A value is required.');
        }

        if (rawValue && metadata.editorType === 'number') {
            if (!isDecimal(rawValue)) {
                errors.push('Enter a valid number.');
            } else {
                const numericValue = Number(rawValue);
                const precision = countFractionDigits(rawValue);

                if (precision > metadata.decimalPrecision) {
                    errors.push('Maximum ' + metadata.decimalPrecision + ' decimal places are allowed.');
                }

                if (metadata.minValue !== null && numericValue < metadata.minValue) {
                    errors.push('Value cannot be less than ' + formatNumber(metadata.minValue, metadata.decimalPrecision) + '.');
                }

                if (metadata.maxValue !== null && numericValue > metadata.maxValue) {
                    errors.push('Value cannot be greater than ' + formatNumber(metadata.maxValue, metadata.decimalPrecision) + '.');
                }
            }
        }

        const normalizedValue = normalizeValue(rawValue, metadata);
        return {
            rawValue: rawValue,
            normalizedValue: normalizedValue,
            displayValue: formatForDisplay(rawValue, metadata),
            metadata: metadata,
            validationErrors: errors,
            isValid: errors.length === 0
        };
    }

    function normalizeValue(value, metadata) {
        const rawValue = readRawValue(value);
        if (!rawValue) {
            return '';
        }

        if (metadata.editorType === 'number') {
            if (!isDecimal(rawValue)) {
                return rawValue;
            }

            const factor = Math.pow(10, metadata.decimalPrecision);
            const roundedValue = Math.round(Number(rawValue) * factor) / factor;
            return trimTrailingZeros(formatNumber(roundedValue, metadata.decimalPrecision));
        }

        return rawValue;
    }

    function formatForDisplay(value, metadata) {
        const rawValue = readRawValue(value);
        if (!rawValue) {
            return '';
        }

        if (metadata.editorType === 'number' && isDecimal(rawValue)) {
            return trimTrailingZeros(formatNumber(Number(rawValue), metadata.decimalPrecision));
        }

        return rawValue;
    }

    function formatForBlur(value, metadata) {
        const rawValue = readRawValue(value);
        if (!rawValue) {
            return '';
        }

        if (metadata.editorType === 'number' && isDecimal(rawValue)) {
            return formatNumber(Number(rawValue), metadata.decimalPrecision);
        }

        return rawValue;
    }

    function readRawValue(value) {
        return (value || '').toString().trim();
    }

    function isDecimal(value) {
        return /^-?\d+(\.\d+)?$/.test(value);
    }

    function countFractionDigits(value) {
        const parts = value.split('.');
        return parts.length === 2 ? parts[1].length : 0;
    }

    function formatNumber(value, precision) {
        return Number(value).toFixed(precision);
    }

    function trimTrailingZeros(value) {
        return value.indexOf('.') >= 0
            ? value.replace(/\.?0+$/, '')
            : value;
    }

    function parseInteger(value, fallbackValue) {
        const parsed = parseInt(value || '', 10);
        return Number.isNaN(parsed) ? fallbackValue : parsed;
    }

    function parseNullableNumber(value) {
        if (value === undefined || value === null || value === '') {
            return null;
        }

        const parsed = Number(value);
        return Number.isNaN(parsed) ? null : parsed;
    }

    return {
        readMetadata: readMetadata,
        validateInput: validateInput,
        normalizeValue: normalizeValue,
        formatForDisplay: formatForDisplay,
        formatForBlur: formatForBlur
    };
})();
