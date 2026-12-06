(function () {
    const completedBadge = document.getElementById('completedCount');

    function updateCompletedCount() {
        if (!completedBadge) {
            return;
        }
        const checkedCount = document.querySelectorAll('.checklist-checkbox:checked').length;
        completedBadge.textContent = checkedCount;
    }

    document.querySelectorAll('.checklist-toggle-form').forEach(function (form) {
        const checkbox = form.querySelector('.checklist-checkbox');
        const title = form.querySelector('.checklist-title');

        if (!checkbox || !title) {
            return;
        }

        checkbox.addEventListener('change', async function () {
            const previousState = !checkbox.checked;
            checkbox.disabled = true;

            try {
                const response = await fetch(form.action, {
                    method: 'POST',
                    body: new FormData(form),
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest'
                    }
                });

                if (!response.ok) {
                    throw new Error('Failed to toggle checklist item.');
                }

                const contentType = response.headers.get('content-type') || '';
                if (contentType.includes('application/json')) {
                    const data = await response.json();
                    if (typeof data.isCompleted === 'boolean') {
                        checkbox.checked = data.isCompleted;
                    }
                }

                title.classList.toggle('text-decoration-line-through', checkbox.checked);
                title.classList.toggle('text-muted', checkbox.checked);
                title.classList.toggle('fw-medium', !checkbox.checked);
                updateCompletedCount();
            } catch {
                checkbox.checked = previousState;
                form.submit();
            } finally {
                checkbox.disabled = false;
            }
        });
    });
})();

