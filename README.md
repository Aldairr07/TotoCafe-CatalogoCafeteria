
# Catálogo Cafetería

> Sistema web para consultar los productos y el menú del día de una cafetería, y administrar su información desde una aplicación instalable (PWA).

[![Build Status](https://dev.azure.com/CuchoDevelopers/CatalogoCafeteria/_apis/build/status%2FCatalogoCafeteria?branchName=dev)](https://dev.azure.com/CuchoDevelopers/CatalogoCafeteria/_build/latest?definitionId=1&branchName=dev)

## Descripción del proyecto

**Catálogo Cafetería** es un sistema desarrollado con **.NET 10** para clientes y administradores de una cafetería.

Los visitantes pueden consultar productos y el menú del día, mientras que los usuarios con rol **Administrador** pueden gestionar la información del sistema.

La interfaz funciona como una **Progressive Web App (PWA)**, por lo que puede instalarse en dispositivos compatibles.

La instalación no implica funcionamiento completamente sin Internet: las consultas dinámicas, la administración y el inicio de sesión requieren conexión con la API.

### Módulos principales

| Módulo | Descripción |
| --- | --- |
| Catálogo público | Consultar productos, categorías, precios, descripciones, imágenes y detalles. |
| Menú del día | Consultar los productos disponibles para una fecha determinada. |
| Administración | Gestionar productos, imágenes, categorías y configuración del menú diario. |
| Autenticación | Inicio de sesión con correo y contraseña o Google, utilizando los roles Cliente y Administrador. |

## Tecnologías utilizadas

- .NET 10 y C#.
- Blazor WebAssembly.
- ASP.NET Core Web API.
- Entity Framework Core.
- SQL Server LocalDB.
- ASP.NET Core Identity.
- Autenticación y autorización JWT.
- Google OAuth.
- Swagger / OpenAPI.
- Azure DevOps Repos y Pipelines.
- Progressive Web App (PWA).

## Requisitos previos

Para ejecutar el proyecto se necesita:

1. Windows con Visual Studio 2026.
2. Carga de trabajo Desarrollo de ASP.NET y web.
3. SDK de .NET 10.
4. SQL Server Express LocalDB.
5. Git y acceso al repositorio.
6. Un navegador actualizado.

Para comprobar que .NET está instalado:

```powershell
dotnet --version
```

## Estructura de la solución

```text
CatalogoCafeteria/
├── README.md
├── azure-pipelines.yml
├── CatalogoCafeteria.slnx
├── CatalogoCafeteria.slnLaunch
│
├── CatalogoCafeteria/
│   ├── Components/
│   ├── Layout/
│   ├── Pages/
│   ├── Services/
│   └── wwwroot/
│
├── CatalogoCafeteria.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   └── Services/
│
└── CatalogoCafeteria.Shared/
```

### Descripción de los proyectos

**CatalogoCafeteria**

Aplicación frontend desarrollada con Blazor WebAssembly. Contiene las páginas, los componentes, los estilos y los recursos necesarios para la PWA.

**CatalogoCafeteria.Api**

Backend desarrollado con ASP.NET Core Web API. Contiene los controladores, servicios, modelos, persistencia, migraciones y autenticación.

**CatalogoCafeteria.Shared**

Proyecto compartido que contiene contratos y DTO utilizados por los demás proyectos.

**Pruebas**

La solución revisada contiene tres proyectos. Si se incorpora un proyecto de pruebas mediante T31, deberá agregarse aquí su nombre y configuración.

## Instalación y ejecución local

### 1. Clonar el repositorio

Obtener la URL desde:

Azure DevOps → Repos → Files → Clone

Ejecutar:

```powershell
git clone <URL_REAL_DEL_REPOSITORIO>
cd CatalogoCafeteria
```

Abrir `CatalogoCafeteria.slnx` en Visual Studio 2026.

Restaurar los paquetes NuGet:

```powershell
dotnet restore CatalogoCafeteria.slnx
```

### Pruebas del proyecto

Actualmente, la solución contiene tres proyectos:

- `CatalogoCafeteria`: cliente Blazor WebAssembly.
- `CatalogoCafeteria.Api`: backend ASP.NET Core Web API.
- `CatalogoCafeteria.Shared`: modelos y contratos compartidos.

No se incluye actualmente un proyecto independiente de pruebas automatizadas.

Las funcionalidades se han verificado mediante pruebas manuales,
Swagger, navegador y consultas a SQL Server.

El pipeline de Azure DevOps restaura dependencias y compila
la solución en Release, pero todavía no ejecuta `dotnet test`.

Si posteriormente se integra un proyecto de pruebas,
esta sección deberá actualizarse.


### 2. Configurar SQL Server LocalDB

Verificar las instancias disponibles:

```powershell
sqllocaldb info
```

Iniciar la instancia:

```powershell
sqllocaldb start MSSQLLocalDB
```

Cadena de conexión local de referencia:

```text
Server=(localdb)\MSSQLLocalDB;Database=CatalogoCafeteriaDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

Comprobar que la configuración utilizada por la API coincida con la cadena definida en `Program.cs` y los archivos `appsettings`.



### 3. Configurar User Secrets de la API

La API utiliza ASP.NET Core Identity y autenticación JWT.

Los valores principales de configuración son:

| Clave | Valor de referencia |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server LocalDB |
| `Jwt:Issuer` | `CatalogoCafeteria.Api` |
| `Jwt:Audience` | `CatalogoCafeteria.Client` |
| `Jwt:ExpirationMinutes` | `60` |
| `SeedAdmin:Email` | `admin@cafeteria.com` |

La clave `Jwt:Key` y la contraseña administrativa deben
configurarse de manera segura mediante User Secrets.

#### Configurar la clave JWT

Desde PowerShell, en la raíz del repositorio:

```powershell
$jwtKey = [Convert]::ToBase64String(
    [Security.Cryptography.RandomNumberGenerator]::GetBytes(64)
)

dotnet user-secrets set "Jwt:Key" "$jwtKey" --project .\CatalogoCafeteria.Api
```

Los valores de `Jwt:Issuer` y `Jwt:Audience` ya están
definidos en `appsettings.json` y no es necesario
duplicarlos en User Secrets, salvo que el entorno requiera
sobrescribirlos.

#### Configurar el administrador inicial

```powershell
dotnet user-secrets set "SeedAdmin:Email" "admin@cafeteria.com" --project .\CatalogoCafeteria.Api

dotnet user-secrets set "SeedAdmin:Password" "<CONTRASENA_SEGURA>" --project .\CatalogoCafeteria.Api
```

Reemplazar `<CONTRASENA_SEGURA>` por una contraseña local
que cumpla las políticas configuradas en Identity.

Las contraseñas deben contener:

- Mínimo 8 caracteres.
- Al menos una letra mayúscula.
- Al menos una letra minúscula.
- Al menos un número.

No es obligatorio utilizar caracteres especiales.

El correo del administrador puede sobrescribirse mediante
User Secrets. Debe utilizarse el mismo correo al iniciar
sesión que el configurado al crear la cuenta.


### Configuración del inicio de sesión con Google

El sistema permite iniciar sesión mediante Google.

La configuración utiliza la clave:

`Google:ClientId`

Este identificador se consulta desde:

- `CatalogoCafeteria.Api/Controllers/AuthController.cs`
- `CatalogoCafeteria/Pages/Login.razor`

El identificador debe corresponder a un cliente OAuth 2.0
configurado en Google Cloud.

Para utilizar esta funcionalidad:

1. Crear o seleccionar un proyecto en Google Cloud.
2. Configurar el consentimiento de OAuth.
3. Crear las credenciales OAuth para una aplicación web.
4. Registrar los orígenes JavaScript autorizados que correspondan
   a las direcciones desde las que se ejecutará Blazor.
5. Configurar `Google:ClientId` tanto en el cliente Blazor
   como en la API, utilizando el mismo identificador.
6. Ejecutar la aplicación y comprobar el inicio de sesión
   mediante el botón "Continuar con Google".

En la configuración revisada no se encontró una referencia
directa a `Google:ClientSecret`.

No agregar secretos de Google al proyecto Blazor WebAssembly,
ya que su configuración se distribuye al navegador.


#### Inicialización de datos

Al iniciar la API se ejecutan:

- `IdentitySeeder`: aplica migraciones, crea roles y
  configura el administrador inicial.
- `CatalogoSeeder`: inicializa los datos del catálogo
  según su implementación.

Si el administrador ya existe, IdentitySeeder comprueba
su contraseña y puede actualizarla cuando sea diferente
de la configurada.

**Seguridad:** no publicar contraseñas, claves JWT ni
secretos de autenticación en el repositorio.




#### Configurar el administrador inicial

El sistema utiliza `IdentitySeeder` para crear los roles
Cliente y Administrador, así como la cuenta administrativa inicial.

Las credenciales se obtienen desde User Secrets o variables
de entorno mediante las siguientes claves:

- `SeedAdmin:Email`
- `SeedAdmin:Password`

Desde PowerShell, en la raíz del repositorio, ejecutar:

```powershell
dotnet user-secrets set "SeedAdmin:Email" "admin@cafeteria.local" --project .\CatalogoCafeteria.Api

dotnet user-secrets set "SeedAdmin:Password" "<CONTRASENA_SEGURA>" --project .\CatalogoCafeteria.Api
```

La contraseña debe tener al menos 8 caracteres y cumplir
las demás políticas de seguridad configuradas en Identity.

Al ejecutarse `IdentitySeeder`:

1. Se aplican las migraciones pendientes de Entity Framework Core.
2. Se crean las categorías iniciales si no existen categorías.
3. Se crean los roles Cliente y Administrador si no existen.
4. Si no existe el usuario administrador configurado, se crea.
5. Si ya existe, se verifica su contraseña y se actualiza
   cuando es diferente de la configurada.
6. Se asigna el rol Administrador si todavía no lo tiene.

Si no se configuran `SeedAdmin:Email` y
`SeedAdmin:Password`, se omite la creación o actualización
del administrador inicial.

**Importante:** la contraseña no debe publicarse en Git.
Modificar `SeedAdmin:Password` puede cambiar la contraseña
del administrador existente al iniciar la API, siempre que
se ejecute el seeder.


#### Autenticación con Google

Cuando el servidor utilice las claves `Authentication:Google:*`, configurar:

```powershell
dotnet user-secrets set "Authentication:Google:ClientId" "<GOOGLE_CLIENT_ID>" --project .\CatalogoCafeteria.Api

dotnet user-secrets set "Authentication:Google:ClientSecret" "<GOOGLE_CLIENT_SECRET>" --project .\CatalogoCafeteria.Api
```

Antes de ejecutar estos comandos, verificar en qué proyecto se configura realmente Google OAuth.

Nunca almacenar secretos de Google en Blazor WebAssembly.

### 4. Aplicar migraciones

En Visual Studio abrir:

Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes.

Ejecutar:

```powershell
Update-Database -Project CatalogoCafeteria.Api -StartupProject CatalogoCafeteria.Api
```

Para consultar las migraciones:

```powershell
Get-Migration -Project CatalogoCafeteria.Api -StartupProject CatalogoCafeteria.Api
```

Las migraciones permiten crear o actualizar las tablas necesarias para:

- Usuarios y roles.
- Productos.
- Categorías.
- Menús diarios.
- Detalles del menú.

No es necesario generar nuevas migraciones cuando las existentes ya contienen las estructuras requeridas.

### 5. Ejecutar API y Blazor

En Visual Studio seleccionar el perfil:

```text
CatalogoCafeteriaTodo
```

Este perfil permite iniciar el backend y el frontend simultáneamente.

Si no aparece, revisar la configuración de inicio múltiple de la solución.

### URLs del proyecto

| Servicio | URL |
| --- | --- |
| Cliente Blazor | https://localhost:7026/ |
| Catálogo | https://localhost:7026/catalogo |
| Administración | https://localhost:7026/admin |
| API | https://localhost:7265/ |
| Swagger | https://localhost:7265/swagger |

Swagger debe estar habilitado en el entorno de desarrollo para utilizar su interfaz.

Los puertos pueden cambiar si se modifican los perfiles de ejecución.

### 6. Iniciar sesión

Acceder a la pantalla de inicio de sesión.

Para pruebas administrativas se utiliza el correo:

```text
admin@cafeteria.local
```

La contraseña debe obtenerse mediante el procedimiento privado de configuración del equipo.

Si el usuario administrador ya existe en SQL Server, modificar la contraseña del seeder no necesariamente cambiará su contraseña actual.

### Consultar los usuarios registrados

Desde SQL Server:

```sql
USE CatalogoCafeteriaDb;
GO

SELECT
    u.Email,
    r.Name AS Rol
FROM AspNetUsers AS u
LEFT JOIN AspNetUserRoles AS ur
    ON ur.UserId = u.Id
LEFT JOIN AspNetRoles AS r
    ON r.Id = ur.RoleId
ORDER BY u.Email;
```

## Integración continua con Azure Pipelines

El proyecto utiliza Azure Pipelines para comprobar que los cambios de código puedan integrarse y compilarse correctamente.

La configuración está definida en:

```text
azure-pipelines.yml
```

### Configuración del pipeline

| Elemento | Configuración |
| --- | --- |
| Sistema operativo | ubuntu-latest |
| SDK | .NET 10 |
| Compilación | Release |
| Solución | CatalogoCafeteria.slnx |
| Ramas CI | dev y main |

### Procesos ejecutados

**1. Instalar .NET 10**

Se utiliza `UseDotNet@2` para instalar el SDK requerido.

**2. Restaurar paquetes NuGet**

```powershell
dotnet restore CatalogoCafeteria.slnx
```

**3. Compilar la solución**

```powershell
dotnet build CatalogoCafeteria.slnx --configuration Release --no-restore
```

Este paso comprueba que los proyectos incluidos en la solución puedan compilarse.

**4. Publicar la API**

En ejecuciones que no corresponden a Pull Requests:

```powershell
dotnet publish CatalogoCafeteria.Api/CatalogoCafeteria.Api.csproj --configuration Release
```

**5. Publicar Blazor**

En ejecuciones que no corresponden a Pull Requests:

```powershell
dotnet publish CatalogoCafeteria/CatalogoCafeteria.csproj --configuration Release
```

**6. Guardar artefactos**

El pipeline genera dos artefactos:

- `api`: archivos de publicación del backend.
- `blazor`: archivos de publicación del frontend.

Los artefactos corresponden a resultados de publicación. No representan un despliegue automático a producción.

### Validación de Pull Requests

Cuando el pipeline se ejecuta para validar un Pull Request:

1. Instala .NET 10.
2. Restaura dependencias.
3. Compila la solución en Release.
4. Omite los pasos de publicación.
5. Omite la generación de artefactos.

Para que se ejecute automáticamente al crear un PR en Azure Repos, debe configurarse una política **Build Validation** en la rama de destino.

La configuración `trigger` del YAML permite ejecutar CI sobre `dev` y `main`, pero no sustituye esa política.

### Pruebas automatizadas

Actualmente, el YAML compartido no incluye la ejecución de:

```powershell
dotnet test
```

Por lo tanto, el pipeline comprueba la restauración y compilación, pero no debe considerarse que ejecuta pruebas automatizadas hasta agregar ese paso.

### Estado del pipeline

Para agregar la insignia de estado:

1. Abrir Azure DevOps.
2. Ir a Pipelines.
3. Seleccionar el pipeline del proyecto.
4. Abrir el menú de tres puntos.
5. Seleccionar Status badge.
6. Copiar el Markdown generado.
7. Pegar la insignia debajo del título principal de este README.

<!-- PENDIENTE: agregar la insignia real del pipeline. -->

## Problemas comunes

| Problema | Causa probable | Solución |
| --- | --- | --- |
| Clave JWT vacía | User Secrets no configurados. | Revisar `Jwt:Key` y reiniciar la API. |
| LocalDB no conecta | Instancia detenida o cadena incorrecta. | Comprobar `sqllocaldb info` e iniciar MSSQLLocalDB. |
| Certificado HTTPS no confiable | Certificado de desarrollo sin confianza. | Ejecutar `dotnet dev-certs https --trust`. |
| Blazor no carga productos | API detenida, URL incorrecta o CORS. | Revisar API, HttpClient y CORS. |
| Archivo DLL bloqueado | Proceso VBCSCompiler usando el archivo. | Detener depuración, cerrar Visual Studio y recompilar. |
| Update-Database no reconocido | Consola incorrecta o herramientas EF Core ausentes. | Abrir consola NuGet y comprobar EF Core Tools. |
| No aparece CatalogoCafeteriaTodo | Configuración de inicio múltiple no disponible. | Revisar configuración de solución y `.slnLaunch`. |
| Acceso denegado en /admin | Usuario sin rol Administrador. | Revisar JWT y roles de Identity. |
| PWA sin datos al desconectarse | Las consultas requieren la API. | Recuperar conexión a Internet. |

### Reparar certificados HTTPS

Si el navegador no confía en el certificado de desarrollo:

```powershell
dotnet dev-certs https --trust
```

### Reparar bloqueo de compilación

Si `VBCSCompiler` mantiene bloqueado un archivo DLL:

1. Detener la ejecución.
2. Cerrar Visual Studio.
3. Finalizar el proceso que bloquea el archivo.
4. Abrir Visual Studio nuevamente.
5. Limpiar la solución.
6. Recompilar la solución.

## Verificación final de instalación

- [ ] .NET 10 instalado.
- [ ] Visual Studio 2026 configurado.
- [ ] SQL Server LocalDB disponible.
- [ ] User Secrets configurados.
- [ ] Migraciones aplicadas correctamente.
- [ ] API funcionando.
- [ ] Swagger disponible en desarrollo.
- [ ] Cliente Blazor funcionando.
- [ ] Catálogo público mostrando productos.
- [ ] Inicio de sesión administrativo funcionando.
- [ ] Acceso administrativo protegido mediante roles.
- [ ] Pipeline compilando la solución en Release.

## Seguridad

No subir al repositorio:

- Contraseñas reales.
- Claves JWT.
- Secretos de Google OAuth.
- Cadenas de conexión con credenciales sensibles.
- Archivos privados de configuración.

User Secrets se utiliza para el desarrollo local. En producción debe emplearse un mecanismo seguro para administrar las credenciales.

## Notas de mantenimiento

Antes de finalizar la documentación, comprobar:

- Los nombres definitivos de las claves de configuración utilizadas por T12 y T16.
- La existencia y el nombre de cualquier proyecto de pruebas incorporado mediante T31.
- La política Build Validation de Azure Repos.
- La insignia real del pipeline.
- Que una instalación limpia pueda ejecutar la API y Blazor siguiendo esta guía.
