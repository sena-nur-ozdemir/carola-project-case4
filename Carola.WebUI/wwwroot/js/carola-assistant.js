(() => {
    const get = id => document.getElementById('ca-' + id);
    const launch = get('launch'), panel = get('panel'), form = get('form');
    const feed = get('feed'), input = get('question'), send = form.querySelector('[type=submit]');
    const from = get('from'), until = get('until');
    const welcome = feed.firstElementChild.cloneNode(true);
    const money = new Intl.NumberFormat('en-GB', { style: 'currency', currency: 'TRY' });
    let context = '', pending;

    function toggle(open) {
        panel.hidden = !open;
        launch.hidden = open;
        launch.setAttribute('aria-expanded', String(open));
        (open ? input : launch).focus({ preventScroll: true });
    }
    launch.onclick = () => toggle(true);
    get('close').onclick = () => toggle(false);
    panel.addEventListener('keydown', e => { if (e.key === 'Escape') toggle(false); });
    get('reset').onclick = () => {
        pending?.abort();
        pending = null;
        context = '';
        form.reset();
        form.querySelector('details').open = false;
        feed.replaceChildren(welcome.cloneNode(true));
        send.disabled = false;
        input.focus();
    };

    function element(tag, name, value) {
        const el = document.createElement(tag);
        el.className = name;
        if (value != null) el.textContent = value;
        return el;
    }
    function bubble(text, type) {
        const el = element('div', 'ca-bubble ' + type, text);
        feed.append(el);
        feed.scrollTop = feed.scrollHeight;
        return el;
    }
    function card(car) {
        const item = element('article', 'ca-card');
        if (car.image) {
            const img = element('img', '');
            img.alt = car.name;
            img.referrerPolicy = 'no-referrer';
            img.onerror = () => img.remove();
            img.src = car.image;
            item.append(img);
        }
        const body = element('div', 'ca-info');
        body.append(element('h3', '', car.name), element('div', '', car.branch),
            element('div', '', [car.seats + ' seats', car.fuel, car.transmission].join(' · ')),
            element('strong', '', money.format(car.daily) + ' / day'));
        if (car.total != null)
            body.append(element('div', 'ca-total', 'Est. ' + car.days + '-day total ' + money.format(car.total)));
        const links = element('div', 'ca-links');
        for (const [url, label] of [[car.details, 'Details'], [car.booking, 'Book this car']]) {
            const a = element('a', '', label);
            a.href = url;
            links.append(a);
        }
        body.append(links);
        item.append(body);
        return item;
    }
    feed.addEventListener('click', event => {
        if (!pending && event.target.matches('.ca-prompts button')) {
            input.value = event.target.textContent;
            form.requestSubmit();
        }
    });
    form.addEventListener('submit', async event => {
        event.preventDefault();
        if (pending) return;
        let message = input.value.trim();
        if (from.value || until.value) {
            if (!from.value || !until.value || from.value >= until.value) {
                bubble('Select both dates, with return after pickup.', 'ca-error');
                return;
            }
            message = (message || 'Check availability') + ' ' + from.value + ' to ' + until.value;
        }
        if (!message) {
            input.focus();
            return;
        }
        if (/@|https?:|carola-[a-z0-9]{6,}|\d{7}|password|secret|smtp|api.key|my name|passport|birth/i.test(message)) {
            bubble('Please remove personal details, codes or credentials. Only share your rental preferences.', 'ca-error');
            return;
        }
        if (message.length > 400) {
            bubble('Please shorten your message.', 'ca-error');
            return;
        }
        const request = new AbortController();
        pending = request;
        send.disabled = true;
        input.value = '';
        feed.querySelector('.ca-prompts')?.remove();
        bubble(message, 'ca-user');
        const loading = bubble('Checking with Carola AI…', 'ca-loading');
        const timer = setTimeout(() => loading.textContent = 'Still working… The local model may be starting up.', 8000);
        try {
            const data = new URLSearchParams({
                message, context, __RequestVerificationToken: form.elements.__RequestVerificationToken.value
            });
            const res = await fetch(form.action, {method: 'POST', signal: request.signal, body: data});
            if (res.status === 429) throw new Error('Please wait a minute before sending another question.');
            const result = await res.json().catch(() => null);
            if (!res.ok || !result) throw new Error(result?.error || 'Please refresh the page and try again.');
            if (request.signal.aborted) return;
            context = result.context;
            from.value = until.value = '';
            form.querySelector('details').open = false;
            loading.remove();
            const reply = bubble(result.message, 'ca-answer');
            result.cards.forEach(car => feed.append(card(car)));
            feed.scrollTop = reply.offsetTop - 12;
        } catch (error) {
            if (!request.signal.aborted) bubble(error instanceof TypeError ? 'Connection lost. Try again.' : error.message, 'ca-error');
        } finally {
            clearTimeout(timer);
            loading.remove();
            if (pending === request) {
                pending = null;
                send.disabled = false;
            }
        }
    });
})();
