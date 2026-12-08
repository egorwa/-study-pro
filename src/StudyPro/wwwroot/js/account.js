window.accountHelpers = {
    toggle(id, button) {
        const el = document.getElementById(id);
        if (!el || !button) return;
        const showing = el.type === 'password';
        el.type = showing ? 'text' : 'password';
        button.setAttribute('aria-label', showing ? 'Hide password' : 'Show password');
        button.setAttribute('title', showing ? 'Hide password' : 'Show password');
        button.setAttribute('aria-pressed', String(showing));
        const showIcon = button.querySelector('[data-password-show-icon]');
        const hideIcon = button.querySelector('[data-password-hide-icon]');
        if (showIcon) showIcon.hidden = showing;
        if (hideIcon) hideIcon.hidden = !showing;
    },
    checkStrength(inputId) {
        const pwd = document.getElementById(inputId);
        const bar = document.getElementById(inputId + '-strength');
        const meter = document.getElementById(inputId + '-strength-meter');
        const status = document.getElementById(inputId + '-strength-text');
        if (!pwd || !bar) return;
        const v = pwd.value;
        let score = 0;
        if (v.length >= 8) score++;
        if (/[A-Z]/.test(v)) score++;
        if (/[0-9]/.test(v)) score++;
        if (/[^A-Za-z0-9]/.test(v)) score++;
        const colors = ['#dc3545', '#fd7e14', '#ffc107', '#198754'];
        const labels = ['Weak', 'Fair', 'Good', 'Strong'];
        const strength = v ? labels[Math.max(score - 1, 0)] : 'No password entered';
        bar.style.width = v ? (score * 25) + '%' : '0';
        bar.style.background = v ? colors[Math.max(score - 1, 0)] : '';
        bar.title = v ? strength : '';
        if (meter) {
            meter.setAttribute('aria-valuenow', String(v ? score : 0));
            meter.setAttribute('aria-valuetext', strength);
        }
        if (status) {
            status.textContent = v ? `Password strength: ${strength}.` : 'No password entered.';
        }
    },
    checkMatch(inputId, confirmId) {
        const pwd = document.getElementById(inputId);
        const confirm = document.getElementById(confirmId);
        const message = document.getElementById(confirmId + '-match-error');
        if (!pwd || !confirm) return;
        if (!confirm.value) {
            confirm.classList.remove('is-invalid', 'is-valid');
            confirm.removeAttribute('aria-invalid');
            if (message) message.textContent = '';
            return;
        }
        const match = pwd.value === confirm.value;
        confirm.classList.toggle('is-invalid', !match);
        confirm.classList.toggle('is-valid', match);
        confirm.setAttribute('aria-invalid', String(!match));
        if (message) message.textContent = match ? '' : 'Passwords do not match.';
    }
};
