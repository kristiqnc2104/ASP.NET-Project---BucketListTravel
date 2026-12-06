(function () {
    const container = document.getElementById('destinationSearchContainer');
    const input = document.getElementById('SearchTerm');
    const suggestionsBox = document.getElementById('searchSuggestions');

    if (!container || !input || !suggestionsBox) {
        return;
    }

    const suggestionsUrl = input.dataset.suggestionsUrl;
    const detailsBaseUrl = input.dataset.detailsUrl;
    let debounceTimer = null;
    let activeController = null;

    function hideSuggestions() {
        suggestionsBox.classList.add('d-none');
    }

    function renderSuggestions(items) {
        suggestionsBox.replaceChildren();

        if (!Array.isArray(items) || items.length === 0) {
            const emptyItem = document.createElement('div');
            emptyItem.className = 'destination-suggestion-empty text-muted small';
            emptyItem.textContent = 'No matching destinations found.';
            suggestionsBox.appendChild(emptyItem);
            suggestionsBox.classList.remove('d-none');
            return;
        }

        items.forEach(function (item) {
            const link = document.createElement('a');
            link.className = 'destination-suggestion-item';
            link.setAttribute('role', 'option');
            link.href = detailsBaseUrl + '/' + encodeURIComponent(item.id);

            const mainInfo = document.createElement('div');
            mainInfo.className = 'd-flex flex-column';

            const nameSpan = document.createElement('span');
            nameSpan.className = 'fw-semibold text-dark';
            nameSpan.textContent = item.name;

            const metaSpan = document.createElement('span');
            metaSpan.className = 'small text-muted';
            metaSpan.textContent = item.country + ' · ' + item.categoryName;

            mainInfo.appendChild(nameSpan);
            mainInfo.appendChild(metaSpan);

            const sideBadge = document.createElement('span');
            if (typeof item.averageRating === 'number' && item.averageRating > 0) {
                sideBadge.className = 'small fw-semibold text-warning-emphasis text-nowrap';
                sideBadge.textContent = '★ ' + item.averageRating.toFixed(1);
            } else {
                sideBadge.className = 'small text-muted text-nowrap';
                sideBadge.textContent = 'Details →';
            }

            link.appendChild(mainInfo);
            link.appendChild(sideBadge);
            suggestionsBox.appendChild(link);
        });

        suggestionsBox.classList.remove('d-none');
    }

    async function fetchSuggestions(term) {
        if (activeController) {
            activeController.abort();
        }

        activeController = new AbortController();

        try {
            const response = await fetch(
                suggestionsUrl + '?term=' + encodeURIComponent(term),
                {
                    method: 'GET',
                    headers: { 'Accept': 'application/json' },
                    signal: activeController.signal
                });

            if (!response.ok) {
                hideSuggestions();
                return;
            }

            const data = await response.json();
            renderSuggestions(data);
        } catch (err) {
            if (err && err.name === 'AbortError') {
                return;
            }
            hideSuggestions();
        }
    }

    input.addEventListener('input', function () {
        clearTimeout(debounceTimer);
        const term = input.value.trim();

        if (term.length < 1) {
            if (activeController) {
                activeController.abort();
            }
            suggestionsBox.replaceChildren();
            hideSuggestions();
            return;
        }

        debounceTimer = setTimeout(function () {
            fetchSuggestions(term);
        }, 200);
    });

    input.addEventListener('focus', function () {
        if (input.value.trim().length >= 1 && suggestionsBox.children.length > 0) {
            suggestionsBox.classList.remove('d-none');
        }
    });

    input.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            hideSuggestions();
        }
    });

    document.addEventListener('click', function (e) {
        if (!container.contains(e.target)) {
            hideSuggestions();
        }
    });
})();

