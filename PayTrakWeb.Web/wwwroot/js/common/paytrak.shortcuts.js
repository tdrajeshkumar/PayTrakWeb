window.PayTrakShortcuts = (function () {
    function register(config) {
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && window.PayTrakCommon && typeof window.PayTrakCommon.dismissActiveMessage === 'function') {
                if (window.PayTrakCommon.dismissActiveMessage()) {
                    e.preventDefault();
                    return;
                }
            }

            if (e.target && ['INPUT', 'TEXTAREA', 'SELECT'].includes(e.target.tagName) && e.key === 'Escape' && config.cancel) {
                $(config.cancel).click();
                return;
            }

            if (e.key === 'F2' && config.add) {
                e.preventDefault();
                $(config.add).click();
            }

            if (e.key === 'F3' && config.edit) {
                e.preventDefault();
                $(config.edit).click();
            }

            if (e.key === 'F4' && config.delete) {
                e.preventDefault();
                $(config.delete).click();
            }

            if (e.key === 'F5' && config.save) {
                e.preventDefault();
                $(config.save).click();
            }

            if (e.key === 'F6' && config.search) {
                e.preventDefault();
                $(config.search).click();
            }

            if (e.key === 'F7' && config.fetch) {
                e.preventDefault();
                $(config.fetch).click();
            }

            if (e.key === 'F8' && config.clear) {
                e.preventDefault();
                $(config.clear).click();
            }

            if (e.key === 'Escape' && config.cancel) {
                e.preventDefault();
                $(config.cancel).click();
            }
        });
    }

    return {
        register: register
    };
})();
