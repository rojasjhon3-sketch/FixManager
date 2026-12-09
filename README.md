
# FixManager – Sistema de Gestión de Servicios Técnicos

## 1. Descripción del proyecto

FixManager es un sistema web desarrollado para gestionar los procesos de un negocio de servicios técnicos. Permite administrar clientes, equipos, técnicos, servicios y órdenes de servicio, facilitando el seguimiento de los equipos desde su recepción hasta su entrega.

El sistema busca organizar las operaciones del establecimiento, centralizar la información y mejorar el control de los trabajos técnicos.

## 2. Tecnologías utilizadas

- **Lenguaje:** C#.
- **Framework:** ASP.NET Core MVC.
- **Plataforma:** .NET 10.
- **Base de datos:** SQL Server.
- **ORM:** Entity Framework Core.
- **Interfaz:** HTML, CSS, Bootstrap y Razor.
- **Pruebas automatizadas:** xUnit y Selenium WebDriver.
- **Control de versiones:** Git y GitHub.

## 3. Funcionalidades principales

- Autenticación y gestión de usuarios.
- Administración de clientes.
- Registro y administración de equipos.
- Gestión de técnicos.
- Catálogo de servicios técnicos.
- Creación y administración de órdenes de servicio.
- Asignación de técnicos.
- Registro de diagnósticos.
- Seguimiento de estados de las órdenes.
- Historial de órdenes de servicio.
- Dashboard del sistema.

## 4. Roles de usuario

El sistema contempla tres roles:

- **Administrador:** administración general del sistema.
- **Recepcionista:** gestión de clientes y recepción de equipos y órdenes según los permisos establecidos.
- **Técnico:** consulta y actualización de órdenes según sus permisos.

## 5. Estructura del proyecto

```text
FixManager/
├── Controllers/
├── Data/
├── Models/
├── Views/
├── wwwroot/
├── tests/
│   └── FixManager.Tests/
│       ├── TestResults/
│       ├── ModelValidationTests.cs
│       ├── OrdenValidationTests.cs
│       ├── BrowserNavigationTests.cs
│       ├── FixManager.Tests.csproj
│       └── README.md
├── FixManager.csproj
├── Program.cs
└── README.md
```

## 6. Pruebas automatizadas

El proyecto incluye pruebas automatizadas implementadas con xUnit y Selenium WebDriver.

| Archivo | Casos |
|---|---:|
| ModelValidationTests.cs | 9 |
| OrdenValidationTests.cs | 10 |
| BrowserNavigationTests.cs | 1 |
| **Total** | **20** |

### Última ejecución confirmada

- Fecha: 9 de diciembre de 2026.
- Total de pruebas: 20.
- Aprobadas: 20.
- Fallidas: 0.
- Omitidas: 0.
- Duración: 7.1 segundos.
- Porcentaje de aprobación: 100 %.

Para consultar la organización, los casos y el procedimiento de ejecución, visita la [documentación de pruebas automatizadas](tests/FixManager.Tests/README.md).

## 7. Repositorio

GitHub: https://github.com/rojasjhon3-sketch/FixManager

## 8. Estado del proyecto

FixManager cuenta con módulos de gestión de servicios técnicos y un conjunto de pruebas automatizadas para validar modelos, órdenes de servicio, historial y navegación.

Los resultados de pruebas indicados corresponden a la ejecución confirmada del 9 de diciembre de 2026.
