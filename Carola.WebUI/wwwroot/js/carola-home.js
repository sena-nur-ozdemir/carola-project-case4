(() => {
    // The template opens the mobile drawer; close it when a navigation link is selected.
    const mobileMenu = document.querySelector('.carola-public-header .mobile-menu');
    if (mobileMenu) {
        mobileMenu.addEventListener('click', event => {
            if (event.target.closest('a[href]')) document.body.classList.remove('mobile-menu-visible');
        });
    }
    const slider = document.querySelector('[data-home-slider]');
    if (slider) {
        const slides = Array.from(slider.querySelectorAll('[data-slide]'));
        const controls = slider.querySelector('[data-slider-controls]');
        if (slides.length > 1 && controls) {
            const dots = Array.from(controls.querySelectorAll('[data-slide-to]'));
            const number = controls.querySelector('[data-slide-number]');
            const pauseButton = controls.querySelector('[data-slide-pause]');
            const motion = window.matchMedia('(prefers-reduced-motion: reduce)');
            let index = 0, paused = motion.matches, hovering = false, focused = false, timer;
            function show(next) {
                index = (next + slides.length) % slides.length;
                slides.forEach((slide, i) => { slide.hidden = i !== index; });
                dots.forEach((dot, i) => dot.setAttribute('aria-pressed', String(i === index)));
                number.textContent = String(index + 1).padStart(2, '0');
            }
            function schedule() {
                clearTimeout(timer);
                if (!paused && !hovering && !focused && !document.hidden) {
                    timer = setTimeout(() => { show(index + 1); schedule(); }, 8000);
                }
            }
            function navigate(next) { show(next); schedule(); }
            function syncPause() {
                pauseButton.setAttribute('aria-label', paused ? 'Play slideshow' : 'Pause slideshow');
                pauseButton.querySelector('i').className = paused ? 'fas fa-play' : 'fas fa-pause';
                schedule();
            }
            dots.forEach(dot => dot.addEventListener('click', () => navigate(Number(dot.dataset.slideTo))));
            controls.querySelector('[data-slide-prev]').addEventListener('click', () => navigate(index - 1));
            controls.querySelector('[data-slide-next]').addEventListener('click', () => navigate(index + 1));
            pauseButton.addEventListener('click', () => { paused = !paused; syncPause(); });
            slider.addEventListener('mouseenter', () => { hovering = true; schedule(); });
            slider.addEventListener('mouseleave', () => { hovering = false; schedule(); });
            slider.addEventListener('focusin', () => { focused = true; schedule(); });
            slider.addEventListener('focusout', e => { focused = slider.contains(e.relatedTarget); schedule(); });
            document.addEventListener('visibilitychange', schedule);
            motion.addEventListener('change', e => { if (e.matches) { paused = true; syncPause(); } });
            controls.hidden = false;
            show(0);
            syncPause();
        }
    }
    const pickup = document.querySelector('#homePickup');
    const dropoff = document.querySelector('#homeReturn');
    if (pickup && dropoff) {
        const initialMin = dropoff.min;
        const update = () => {
            if (pickup.value && /^\d{4}-\d{2}-\d{2}$/.test(pickup.value)) {
                const next = new Date(pickup.value + 'T00:00:00Z');
                next.setUTCDate(next.getUTCDate() + 1);
                dropoff.min = next.toISOString().slice(0, 10);
            } else { dropoff.min = initialMin; }
            if (dropoff.value && dropoff.value < dropoff.min) dropoff.value = '';
        };
        pickup.addEventListener('change', update);
        update();
    }
})();
