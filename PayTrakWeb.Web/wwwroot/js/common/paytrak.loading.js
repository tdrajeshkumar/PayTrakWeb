window.PayTrakLoading = (function ($) {
    let activeRequests = 0;

    function getBar() {
        return document.getElementById('ajaxLoadingBar');
    }

    function showBar() {
        const bar = getBar();
        if (!bar) {
            return;
        }

        bar.classList.add('is-visible');
    }

    function hideBar() {
        const bar = getBar();
        if (!bar) {
            return;
        }

        bar.classList.remove('is-visible');
    }

    function requestStarted() {
        activeRequests += 1;
        showBar();
    }

    function requestFinished() {
        activeRequests = Math.max(0, activeRequests - 1);
        if (activeRequests === 0) {
            hideBar();
        }
    }

    if ($ && $.fn) {
        $(document).ajaxStart(requestStarted);
        $(document).ajaxSuccess(requestFinished);
        $(document).ajaxError(requestFinished);
    }

    return {
        show: requestStarted,
        hide: requestFinished
    };
})(window.jQuery);
