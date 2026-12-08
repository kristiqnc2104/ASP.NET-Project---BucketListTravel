(function () {
    document.addEventListener('submit', function (event) {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        const message = form.dataset.confirm;
        if (message && !window.confirm(message)) {
            event.preventDefault();
        }
    });
    document.addEventListener('click', function (event) {
        const target = event.target;
        if (target instanceof Element && target.closest('[data-go-back]')) {
            window.history.back();
        }
    });
})();
