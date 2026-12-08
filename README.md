# FixManager

Aplicación web MVC para gestionar clientes, equipos, técnicos, servicios y órdenes de reparación.

## Tecnologías
- .NET 10 / ASP.NET Core MVC
- C# 14
- Entity Framework Core 10
- SQL Server
- ASP.NET Core Identity
- CSS responsive

## Requisitos
- Visual Studio 2026 Community con la carga de trabajo **ASP.NET y desarrollo web**.
- .NET 10 SDK.
- SQL Server 2022 o SQL Server 2025 (Developer) y SQL Server Management Studio opcional.

## Configuración y ejecución
1. Abre `FixManager.csproj` en Visual Studio 2026.
2. Comprueba que SQL Server LocalDB esté instalado. La cadena inicial usa `(localdb)\\MSSQLLocalDB`.
3. Si utilizas una instancia distinta, modifica `ConnectionStrings:DefaultConnection` en `appsettings.json`.
4. Restaura los paquetes NuGet y ejecuta el proyecto (F5).
5. En el primer inicio se crea la base de datos `FixManagerDb` y los roles iniciales.

## Usuario inicial de desarrollo
- Correo: `admin@fixmanager.local`
- Contraseña: `FixManager2026!`

**Seguridad:** son credenciales de demostración. Cámbialas antes de cualquier despliegue y no publiques una instancia con esta contraseña. La aplicación se ha preparado para desarrollo local, no para producción.

## Módulos
- Dashboard con indicadores calculados desde SQL Server.
- Clientes: alta, consulta, edición y eliminación con validación de relaciones.
- Equipos: alta, consulta, edición y eliminación protegida por órdenes asociadas.
- Técnicos: alta, consulta, edición y eliminación.
- Servicios: alta, consulta, edición y eliminación protegida por órdenes asociadas.
- Órdenes: creación, asignación, diagnóstico, cambio de estado, costo e historial.
- Identity: autenticación y roles iniciales Administrador, Recepcionista y Técnico.

## Estados de órdenes
Pendiente, Diagnostico, EnReparacion, Terminada, Entregada y Cancelada.

## Notas técnicas
- La base se inicializa con `EnsureCreated` para facilitar el primer arranque. Si posteriormente se adoptan migraciones EF Core, se debe definir una estrategia de transición; `EnsureCreated` no debe mezclarse con `Migrate` sobre la misma base.
- La interfaz utiliza CSS propio. La fuente DM Sans se carga desde Google Fonts cuando hay conexión a Internet; el sistema sigue siendo funcional sin ella.
- Los roles se crean al inicio, pero la asignación granular de permisos por módulo y el flujo de alta de usuarios deben completarse antes de producción.
- El proyecto no incluye aún pruebas automatizadas implementadas ni resultados de ejecución. Esos entregables deben añadirse y ejecutarse como parte del trabajo académico.
