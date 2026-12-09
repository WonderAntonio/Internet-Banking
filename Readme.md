# Internet Banking

Aplicación web de banca en línea desarrollada en **ASP.NET Core** (C#) dividida en una API REST backend (`Internet-Banking`) y una aplicación web frontend (`Internet-Banking.Web`) que consume la API mediante `HttpClient`, respaldada por **Entity Framework Core** y migraciones de base de datos.

## Arquitectura del proyecto

La solución (`Internet-Banking.slnx`) está organizada en dos proyectos principales y un script de consultas SQL:

* **`Internet-Banking` (API Backend)**
  * **Controllers:** `ClientesControllers.cs`, `CuentasControllers.cs`, `TransferenciasController.cs`
  * **Data & Migrations:** `AppDbContext.cs` y migración inicial (`20261202203102_initial.cs`)
  * **Models:** `Cliente.cs`, `Cuenta.cs`, `Transaccion.cs`
  * **DTOs:** `ClienteDto.cs`, `CuentaDto.cs`, `SaldoDto.cs`, `TransaccionDto.cs`, `TransferenciaRequest.cs`, `TransferenciaResponse.cs`
  * **Services:** `TransferenciaService.cs`, `ResultadoTransferencia.cs`
* **`Internet-Banking.Web` (Frontend Web)**
  * **Controllers:** `AccountController.cs`, `CuentasController.cs`, `HomeController.cs`, `TransferenciasController.cs`
  * **Helpers:** `RequiereSesionAttribute.cs`, `SesionKeys.cs` (gestión de sesión y protección de rutas)
  * **Services:** `BankingApiClient.cs` (comunicación con la API backend)
  * **ViewModels:** `ClienteViewModel.cs`, `CuentaViewModel.cs`, `DetalleCuentaViewModel.cs`, `LoginViewModel.cs`, `TransaccionViewModel.cs`, `TransferenciaViewModel.cs`
  * **Views & Static Assets:** vistas Razor en `Views/` (`Account`, `Cuentas`, `Home`, `Shared`, `Transferencias`) y estilos en `wwwroot/css/site.css`
* **Base de datos y utilidades**
  * `Consultas.sql`: consultas SQL de apoyo/verificación para el dominio bancario

## Funcionalidades principales

* Inicio de sesión y control de acceso basado en sesión (`AccountController`, `RequiereSesionAttribute`, `SesionKeys`)[cite: 2].
* Gestión y consulta de clientes y cuentas bancarias (`ClientesControllers`, `CuentasControllers`, `CuentasController` web, vistas `Index.cshtml` y `Detalle.cshtml`)[cite: 2].
* Ejecución y registro de transferencias con lógica de servicio y respuesta estructurada (`TransferenciasController`, `TransferenciaService`, `ResultadoTransferencia`, vista `Crear.cshtml`)[cite: 2].
* Consulta de saldos y movimientos/transacciones[cite: 2].

## Estructura de carpetas

```text
Internet-Banking/
├── Consultas.sql
├── Internet-Banking.slnx
├── Internet-Banking/              # Proyecto Web API (.csproj)
│   ├── Controllers/
│   ├── Data/
│   ├── Dtos/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Services/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Internet-Banking.http
└── Internet-Banking.Web/          # Proyecto Web MVC (.csproj)
    ├── Controllers/
    ├── Helpers/
    ├── Models/
    ├── Properties/
    ├── Services/
    ├── Views/
    ├── wwwroot/
    ├── Program.cs
    ├── appsettings.json
    └── appsettings.Development.json
```[cite: 2]

## Configuración y ejecución

### 1. Cadena de conexión y configuración
Revisa los archivos `appsettings.json` y `appsettings.Development.json` tanto en `Internet-Banking` como en `Internet-Banking.Web` para configurar la cadena de conexión a la base de datos y la URL base de la API consumida por `BankingApiClient`[cite: 2].

### 2. Aplicar migraciones de base de datos
Desde la carpeta `Internet-Banking/Internet-Banking`, aplica las migraciones de Entity Framework Core (incluyendo `20261202203102_initial`)[cite: 2]:

```bash
dotnet ef database update