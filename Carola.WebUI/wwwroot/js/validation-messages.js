// Browsers may show native validation prompts in the device language.
(() => {
    function messageFor(field) {
        const state = field.validity;
        if (state.badInput) return field.type === 'date' ? 'Enter a valid date.' : 'Enter a valid number.';
        if (state.valueMissing) {
            if (field.type === 'file') return 'Choose a licence image.';
            if (field.type === 'checkbox') return 'Confirm your consent to continue.';
            if (field.type === 'date') return 'Select a date.';
            return field.dataset.valRequired || 'Complete this field.';
        }
        if (state.typeMismatch && field.type === 'email') return 'Enter a valid email address.';
        if (state.typeMismatch && field.type === 'url') return 'Enter a valid URL.';
        if (state.rangeUnderflow) return field.type === 'date'
            ? 'Select a date on or after ' + field.min + '.' : 'Enter a value of at least ' + field.min + '.';
        if (state.rangeOverflow) return 'Enter a value no greater than ' + field.max + '.';
        if (state.stepMismatch) return field.step === '0.01'
            ? 'Enter a price with up to two decimal places.' : 'Enter a whole number.';
        if (state.tooLong) return 'Use up to ' + field.maxLength + ' characters.';
        return 'Enter a valid value.';
    }

    document.addEventListener('invalid', event => {
        const field = event.target;
        if (field.validity.customError) return;
        field.setCustomValidity(messageFor(field));
        // Clear the temporary prompt after the browser reports it, even for autofill or a form reset.
        setTimeout(() => field.setCustomValidity(''), 0);
    }, true);
})();
