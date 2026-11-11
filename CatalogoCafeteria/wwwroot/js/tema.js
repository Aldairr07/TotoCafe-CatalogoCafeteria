/* Gestión del tema claro/oscuro de Catálogo Cafetería.
   El tema se guarda en localStorage con la clave "cafe-theme". */

window.cafeTheme = {
    obtenerTema: function () {
        return localStorage.getItem('cafe-theme') === 'oscuro'
            ? 'oscuro'
            : 'claro';
    },

    aplicarTema: function (tema) {
        var esOscuro = tema === 'oscuro';
        document.documentElement.setAttribute('data-bs-theme', esOscuro ? 'dark' : 'light');

        var meta = document.querySelector('meta[name="theme-color"]');
        if (meta) {
            meta.setAttribute('content', esOscuro ? '#1C1310' : '#FAF6F0');
        }
    },

    establecerTema: function (tema) {
        localStorage.setItem('cafe-theme', tema);
        this.aplicarTema(tema);

        // Notifica a otros scripts (p. ej. el botón de Google) para que
        // se redibujen con el estilo correcto.
        window.dispatchEvent(new CustomEvent('cafe-tema-cambiado', {
            detail: { tema: tema }
        }));
    }
};
