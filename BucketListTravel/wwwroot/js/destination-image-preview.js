(function () {
    const urlInput = document.getElementById('ImageUrl');
    const previewImg = document.getElementById('previewImage');
    const placeholder = document.getElementById('previewPlaceholder');

    if (!urlInput || !previewImg || !placeholder) {
        return;
    }

    function showPlaceholder() {
        placeholder.classList.remove('d-none');
        placeholder.classList.add('d-flex');
        previewImg.hidden = true;
    }

    function showImage() {
        placeholder.classList.remove('d-flex');
        placeholder.classList.add('d-none');
        previewImg.hidden = false;
    }

    previewImg.addEventListener('load', showImage);
    previewImg.addEventListener('error', showPlaceholder);

    if (urlInput.value.trim()) {
        previewImg.src = urlInput.value.trim();
    }

    urlInput.addEventListener('input', function () {
        const url = urlInput.value.trim();

        if (!url) {
            showPlaceholder();
            return;
        }

        previewImg.src = url;
    });
})();

