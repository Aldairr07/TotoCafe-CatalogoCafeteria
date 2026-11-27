let dotNetReference = null;

function alConectarse() {
    dotNetReference?.invokeMethodAsync("ActualizarEstadoConexion", true);
}

function alDesconectarse() {
    dotNetReference?.invokeMethodAsync("ActualizarEstadoConexion", false);
}

export function iniciar(reference) {
    detener();

    dotNetReference = reference;

    window.addEventListener("online", alConectarse);
    window.addEventListener("offline", alDesconectarse);

    return navigator.onLine;
}

export function detener() {
    window.removeEventListener("online", alConectarse);
    window.removeEventListener("offline", alDesconectarse);

    dotNetReference = null;
}