// Apoio à tela de login: Caps Lock (o KeyboardEventArgs do Blazor não expõe getModifierState)
// e "lembrar meu e-mail" no localStorage. Só o e-mail é guardado — nunca a senha.
window.workinLogin = (() => {
    const EMAIL_KEY = 'workin-login-email';
    let capsHandler = null;

    return {
        getRememberedEmail: () => {
            try { return localStorage.getItem(EMAIL_KEY) || ''; } catch { return ''; }
        },
        setRememberedEmail: (email) => {
            try {
                if (email) localStorage.setItem(EMAIL_KEY, email);
                else localStorage.removeItem(EMAIL_KEY);
            } catch { /* localStorage indisponível (modo privado, etc.) */ }
        },
        watchCapsLock: (dotnetRef) => {
            if (capsHandler) return;
            let last = null;
            capsHandler = (e) => {
                if (!e.getModifierState) return;
                const on = e.getModifierState('CapsLock');
                if (on !== last) {
                    last = on;
                    dotnetRef.invokeMethodAsync('SetCapsLock', on);
                }
            };
            document.addEventListener('keydown', capsHandler);
            document.addEventListener('keyup', capsHandler);
        },
        unwatchCapsLock: () => {
            if (!capsHandler) return;
            document.removeEventListener('keydown', capsHandler);
            document.removeEventListener('keyup', capsHandler);
            capsHandler = null;
        },
    };
})();
