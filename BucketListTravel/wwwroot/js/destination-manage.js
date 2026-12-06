(function () {
    const selectAll = document.getElementById('selectAll');
    if (!selectAll) {
        return;
    }

    selectAll.addEventListener('change', function () {
        document.querySelectorAll('.row-checkbox').forEach(function (cb) {
            cb.checked = selectAll.checked;
        });
    });
})();

