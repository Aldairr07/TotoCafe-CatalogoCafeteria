# ☕ Toto Café - Catálogo Interactivo (PWA)

Aplicación Web Progresiva desarrollada con **Blazor WebAssembly (.NET 8/9)** para la consulta del menú, productos y catálogo digital de la cafetería Toto Café. Proyecto gestionado bajo el marco de trabajo **Scrum** y control de versiones con **GitFlow** en **Azure DevOps**.

---

## 🛠️ Tecnologías Utilizadas
* **Frontend:** Blazor WebAssembly (C# / .NET)
* **Capacidades PWA:** Service Workers, `manifest.json`, almacenamiento en caché offline
* **Diseño:** CSS3 responsivo con enfoque Mobile-First
* **Gestión & DevOps:** Azure Boards, Azure Repos y GitFlow

---

## 📋 Requisitos Previos
* [.NET SDK 8.0 o superior](https://dotnet.microsoft.com/download)
* Visual Studio 2026 / Visual Studio Code con extensión C# Dev Kit
* Navegador compatible con Progressive Web Apps (Chrome, Edge)

---

## 🚀 Instalación y Ejecución Local
1. Clonar el repositorio:
   ```bash
   git clone https://dev.azure.com/CuchoDevelopers/CatalogoCafeteria/_git/CatalogoCafeteria
   ```

---

## 🌐 Configuración de la URL de la API por entorno

Blazor WebAssembly carga automáticamente `wwwroot/appsettings.json` y luego `wwwroot/appsettings.{Entorno}.json`. La URL base de la API se controla mediante la clave `Api:BaseUrl`:

* **Desarrollo (`Development`):** en `wwwroot/appsettings.json` el valor `Api:BaseUrl` se mantiene vacío (`""`). Con esto, `Program.cs` conserva la detección automática:
  * En la misma computadora (`localhost` o `127.0.0.1`): apunta a `https://localhost:7265/`.
  * Desde otro dispositivo en la red local (por ejemplo, un celular): apunta a `http://<IP-del-equipo>:5033/`.
* **Producción (`Production`):** al publicar en modo `Release`, Blazor carga automáticamente `wwwroot/appsettings.Production.json`. Antes de desplegar (o como paso del pipeline de despliegue), cambia el valor de `Api:BaseUrl` por la URL real de la API desplegada (con barra `/` al final):

  ```json
  {
    "Api": {
      "BaseUrl": "https://tu-api-en-produccion.com/"
    }
  }
  ```

> No es necesario modificar `Program.cs` al cambiar de entorno.
