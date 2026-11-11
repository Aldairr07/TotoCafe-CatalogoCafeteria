using Microsoft.JSInterop;

namespace CatalogoCafeteria.Services;

/// <summary>
/// Gestiona el tema visual (claro / oscuro) de la aplicación.
/// La preferencia se persiste en localStorage y se aplica
/// sobre el atributo data-bs-theme de Bootstrap 5.3.
/// </summary>
public class ThemeService
{
    private readonly IJSRuntime _js;
    private bool _inicializado;

    /// <summary>Indica si el tema oscuro está activo.</summary>
    public bool EsOscuro { get; private set; }

    /// <summary>Se dispara cada vez que cambia el tema.</summary>
    public event Action? TemaCambiado;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
    }

    /// <summary>
    /// Sincroniza el estado de C# con el tema guardado en localStorage.
    /// Seguro de llamar varias veces: solo consulta una vez.
    /// </summary>
    public async Task InicializarAsync()
    {
        if (_inicializado)
        {
            return;
        }

        _inicializado = true;

        try
        {
            var tema = await _js.InvokeAsync<string>("cafeTheme.obtenerTema");
            EsOscuro = tema == "oscuro";
        }
        catch (JSException)
        {
            // Si JS no está disponible (pre-render), se usa el tema claro.
            EsOscuro = false;
        }
    }

    /// <summary>Alterna entre el tema claro y el oscuro.</summary>
    public async Task AlternarTemaAsync()
    {
        EsOscuro = !EsOscuro;

        var tema = EsOscuro ? "oscuro" : "claro";

        try
        {
            await _js.InvokeVoidAsync("cafeTheme.establecerTema", tema);
        }
        catch (JSException)
        {
            // Sin interop (pre-render) solo se actualiza el estado en memoria.
        }

        TemaCambiado?.Invoke();
    }
}
