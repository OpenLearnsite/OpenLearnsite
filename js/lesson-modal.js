(function (window) {
    if (!window) {
        return;
    }

    function hideLessonModal() {
        if (typeof TINY !== 'undefined' && TINY.box) {
            TINY.box.hide();
        }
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

    window.closeTeacherLessonModal = function () {
        hideLessonModal();
    };

    window.closeLessonModal = function () {
        window.closeTeacherLessonModal();
    };

    window.notifyTeacherLessonModalSuccess = function (shouldRefresh) {
        window.closeTeacherLessonModal();

        if (shouldRefresh) {
            window.location.reload();
        }
    };
})(window);
