// Shared phone input mask + validation used across the whole project.
// Rule: digits only, maximum 11 characters, must start with 0 (e.g. 01712345678).
// Usage: add the attribute data-phone to any <input> (required inputs are also checked for emptiness).
(function () {
    const PHONE_RE = /^0\d{10}$/;
    const MESSAGE = 'Phone number must start with 0 and be exactly 11 digits.';

    function mask(el) {
        const v = (el.value || '').replace(/\D/g, '').slice(0, 11);
        if (el.value !== v) el.value = v;
        return v;
    }

    function validate(el) {
        const v = (el.value || '').trim();
        const required = el.hasAttribute('required') || el.dataset.phone === 'required';
        if (v.length === 0) {
            el.setCustomValidity(required ? 'Phone number is required.' : '');
        } else if (!PHONE_RE.test(v)) {
            el.setCustomValidity(MESSAGE);
        } else {
            el.setCustomValidity('');
        }
    }

    function attach(el) {
        if (!el || el.dataset.phoneBound === '1') return;
        el.dataset.phoneBound = '1';

        el.setAttribute('inputmode', 'numeric');
        el.setAttribute('maxlength', '11');
        el.setAttribute('pattern', '0[0-9]{10}');
        el.setAttribute('title', '11 digits, starting with 0');
        if (!el.getAttribute('placeholder')) el.setAttribute('placeholder', '01XXXXXXXXX');

        el.addEventListener('input', function () { mask(el); validate(el); });
        el.addEventListener('blur', function () { validate(el); });

        validate(el);
    }

    function init() {
        document.querySelectorAll('input[data-phone], input[type="tel"]').forEach(attach);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
