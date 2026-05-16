window.PayTrakCommon = (function ($) {
    const successSelector = '#alertSuccess';
    const errorSelector = '#alertError';
    const alertSelectors = `${successSelector}, ${errorSelector}`;
    const successAutoHideMs = 4000;
    let successHideTimer = null;

    function enableButton(selector) {
        $(selector).prop('disabled', false);
    }

    function disableButton(selector) {
        $(selector).prop('disabled', true);
    }

    function setFormReadOnly(selector, isDisabled) {
        $(selector).prop('disabled', isDisabled);
    }

    function clearAlert($alert) {
        $alert.addClass('d-none')
            .removeClass('show')
            .attr('aria-hidden', 'true')
            .find('.alert-message')
            .text('');
    }

    function clearSuccessTimer() {
        if (successHideTimer) {
            window.clearTimeout(successHideTimer);
            successHideTimer = null;
        }
    }

    function hideMessages() {
        clearSuccessTimer();
        $(alertSelectors).each(function () {
            clearAlert($(this));
        });
    }

    function getVisibleAlert() {
        return $(alertSelectors).filter(function () {
            return !$(this).hasClass('d-none');
        }).first();
    }

    function dismissActiveMessage() {
        const $alert = getVisibleAlert();
        if ($alert.length === 0) {
            return false;
        }

        if ($alert.is(successSelector)) {
            clearSuccessTimer();
        }

        clearAlert($alert);
        return true;
    }

    function renderAlert($alert, message) {
        $alert.removeClass('d-none')
            .addClass('show')
            .attr('aria-hidden', 'false')
            .find('.alert-message')
            .text(message);
    }

    function showMessage(message, isSuccess) {
        if (!message) {
            hideMessages();
            return;
        }

        if (isSuccess) {
            clearAlert($(errorSelector));
            renderAlert($(successSelector), message);
            clearSuccessTimer();
            successHideTimer = window.setTimeout(function () {
                clearAlert($(successSelector));
                successHideTimer = null;
            }, successAutoHideMs);
            return;
        }

        clearSuccessTimer();
        clearAlert($(successSelector));
        renderAlert($(errorSelector), message);
    }

    function escapeHtml(value) {
        return $('<div/>').text(value || '').html();
    }

    $(document)
        .off('click.paytrakAlerts', '[data-alert-close]')
        .on('click.paytrakAlerts', '[data-alert-close]', function () {
            dismissActiveMessage();
        });

    return {
        enableButton: enableButton,
        disableButton: disableButton,
        setFormReadOnly: setFormReadOnly,
        showMessage: showMessage,
        hideMessages: hideMessages,
        dismissActiveMessage: dismissActiveMessage,
        escapeHtml: escapeHtml
    };
})(jQuery);
