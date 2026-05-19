(function (window) {
    if (!window) {
        return;
    }

    window.openLessonModal = function (url, title, width, height) {
        if (typeof TINY === 'undefined' || !TINY.box) {
            window.location.href = url;
            return;
        }

        TINY.box.show({
            iframe: url,
            boxid: 'frameless',
            width: width || 700,
            height: height || 520,
            fixed: false,
            maskopacity: 60,
            close: true
        });
    };

    window.notifyLessonModalSuccess = function (shouldRefresh) {
        if (typeof TINY !== 'undefined' && TINY.box) {
            TINY.box.hide();
        }

        if (shouldRefresh) {
            window.location.reload();
        }
    };
})(window);
