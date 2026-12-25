(() => {
    const form = document.querySelector('[data-slider-editor]');
    if (!form) return;
    const fields = Object.fromEntries(['Title', 'Description', 'ImageUrl', 'ButtonText', 'ButtonUrl', 'IsActive']
        .map(key => [key, form.querySelector('#' + key)]));
    const image = document.querySelector('[data-preview-image]');
    const current = document.querySelector('[data-preview-status]');
    const gallery = Array.from(document.querySelectorAll('[data-pick-image]'));
    function safeUrl(value) {
        value = value.trim();
        if (!value || /[\s\\]/.test(value) || value.startsWith('//')) return null;
        if (value.startsWith('/')) return value;
        try { const url = new URL(value); return ['http:', 'https:'].includes(url.protocol) ? url.href : null; }
        catch { return null; }
    }
    let previous = null;
    function update() {
        document.querySelector('[data-preview-title]').textContent = fields.Title.value.trim() || 'Slide title';
        document.querySelector('[data-preview-description]').textContent = fields.Description.value;
        document.querySelector('[data-preview-button-text]').textContent = fields.ButtonText.value;
        document.querySelector('[data-preview-button]').hidden = !fields.ButtonText.value.trim() || !safeUrl(fields.ButtonUrl.value);
        current.textContent = fields.IsActive.checked ? 'Published' : 'Inactive';
        const url = safeUrl(fields.ImageUrl.value);
        if (url !== previous) {
            previous = url;
            if (url) { image.hidden = false; image.src = url; }
            else { image.hidden = true; image.removeAttribute('src'); }
        }
        gallery.forEach(button => button.setAttribute('aria-pressed', String(button.dataset.pickImage === fields.ImageUrl.value.trim())));
    }
    image.addEventListener('error', () => { image.hidden = true; });
    image.addEventListener('load', () => { image.hidden = false; });
    gallery.forEach(button => button.addEventListener('click', () => { fields.ImageUrl.value = button.dataset.pickImage; update(); }));
    form.addEventListener('input', update);
    form.addEventListener('change', update);
    update();
})();
