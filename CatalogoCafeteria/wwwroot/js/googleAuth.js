window.googleAuth = {
    estado: {
        clientId: null,
        dotNetReference: null,
        inicializadoGsi: false,
        escuchandoTema: false
    },

    renderButton: function (clientId, dotNetReference) {
        if (this.estado.clientId !== clientId) {
            this.estado.inicializadoGsi = false;
        }

        this.estado.clientId = clientId;
        this.estado.dotNetReference = dotNetReference;

        this.intentarRender();

        if (!this.estado.escuchandoTema) {
            this.estado.escuchandoTema = true;

            // Cuando cambia el tema claro/oscuro, se vuelve a dibujar el botón
            // con el estilo correcto de Google (outline / filled_black).
            window.addEventListener('cafe-tema-cambiado', () => {
                if (document.getElementById("googleButton")) {
                    this.intentarRender();
                }
            });
        }
    },

    intentarRender: function () {
        var self = this;

        function render() {
            var button = document.getElementById("googleButton");

            if (!button) {
                return;
            }

            if (!window.google?.accounts?.id) {
                setTimeout(render, 200);
                return;
            }

            if (!self.estado.inicializadoGsi) {
                window.google.accounts.id.initialize({
                    client_id: self.estado.clientId,

                    callback: function (response) {
                        if (response && response.credential && self.estado.dotNetReference) {
                            self.estado.dotNetReference.invokeMethodAsync(
                                "GoogleLoginCallback",
                                response.credential
                            ).catch(function (error) {
                                console.error("Error al iniciar sesión con Google:", error);
                            });
                        }
                    }
                });

                self.estado.inicializadoGsi = true;
            }

            button.innerHTML = "";

            // Tema visual acorde al tema activo de la aplicación.
            var temaOscuro = document.documentElement
                .getAttribute('data-bs-theme') === 'dark';

            // Ancho adaptable al contenedor (con límites razonables).
            var anchoContenedor = button.parentElement ? button.parentElement.clientWidth : 300;
            var ancho = Math.round(Math.max(200, Math.min(320, anchoContenedor || 300)));

            window.google.accounts.id.renderButton(button, {
                theme: temaOscuro ? 'filled_black' : 'outline',
                size: 'large',
                text: 'continue_with',
                shape: 'rectangular',
                width: ancho
            });
        }

        render();
    }
};
