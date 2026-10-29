
window.googleAuth = {
    renderButton: function (clientId, dotNetReference) {
        function render() {
            if (!window.google?.accounts?.id) {
                setTimeout(render, 200);
                return;
            }

            const button = document.getElementById("googleButton");

            if (!button) {
                console.error("No se encontró el contenedor googleButton.");
                return;
            }

            window.google.accounts.id.initialize({
                client_id: clientId,

                callback: function (response) {
                    if (response && response.credential) {
                        dotNetReference.invokeMethodAsync(
                            "GoogleLoginCallback",
                            response.credential
                        ).catch(error => {
                            console.error("Error al iniciar sesión con Google:", error);
                        });
                    }
                }
            });

            button.innerHTML = "";

            window.google.accounts.id.renderButton(button, {
                theme: "outline",
                size: "large",
                text: "continue_with",
                shape: "rectangular",
                width: 300
            });
        }

        render();
    }
};
