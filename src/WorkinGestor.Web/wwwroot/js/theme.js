// Lê/grava a preferência de tema (claro/escuro) do usuário no localStorage do navegador.
// Sem preferência salva ainda, cai no prefers-color-scheme do sistema operacional.
window.workinTheme = {
    get: () => {
        try {
            const saved = localStorage.getItem('workin-theme');
            if (saved === 'dark' || saved === 'light') return saved;
        } catch { /* localStorage indisponível (modo privado, etc.) */ }
        const systemDark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
        return systemDark ? 'dark' : 'light';
    },
    set: (mode) => {
        try { localStorage.setItem('workin-theme', mode); } catch { /* ignora */ }
    },
};
