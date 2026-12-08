(function () {
    const form = document.getElementById('deleteSelectedForm');
    const selectAll = document.getElementById('selectAll');
    const deleteBtn = document.getElementById('deleteSelectedBtn');
    const rowCheckboxes = Array.from(document.querySelectorAll('.row-checkbox'));

    if (!form || rowCheckboxes.length === 0) {
        return;
    }

    function syncSelectionState() {
        const checkedCount = rowCheckboxes.filter(cb => cb.checked).length;

        if (deleteBtn) {
            deleteBtn.disabled = checkedCount === 0;
        }

        if (selectAll) {
            selectAll.checked = checkedCount === rowCheckboxes.length;
            selectAll.indeterminate = checkedCount > 0 && checkedCount < rowCheckboxes.length;
        }
    }

    if (selectAll) {
        selectAll.addEventListener('change', function () {
            rowCheckboxes.forEach(function (cb) {
                cb.checked = selectAll.checked;
            });
            syncSelectionState();
        });
    }

    rowCheckboxes.forEach(function (cb) {
        cb.addEventListener('change', syncSelectionState);
    });

    form.addEventListener('submit', function (event) {
        const checkedCount = rowCheckboxes.filter(cb => cb.checked).length;
        if (checkedCount === 0) {
            event.preventDefault();
            return;
        }

        const promptMessage = checkedCount === 1
            ? 'Delete the selected destination?'
            : `Delete the ${checkedCount} selected destinations?`;

        if (!window.confirm(promptMessage)) {
            event.preventDefault();
        }
    });

    syncSelectionState();
})();
