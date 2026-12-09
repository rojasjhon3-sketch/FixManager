
# Pruebas automatizadas – FixManager

## 1. Descripción

Este proyecto contiene las pruebas automatizadas del sistema FixManager, desarrollado con C# y ASP.NET Core MVC.

El objetivo es verificar el comportamiento de los modelos, las validaciones de las órdenes de servicio y la navegación de la aplicación mediante pruebas automatizadas.

## 2. Herramientas utilizadas

- **xUnit:** framework utilizado para organizar y ejecutar las pruebas automatizadas.
- **Selenium WebDriver:** herramienta utilizada para automatizar la interacción con el navegador.
- **C#:** lenguaje de programación utilizado para implementar las pruebas.
- **.NET 10:** plataforma de desarrollo y ejecución.
- **Google Chrome:** navegador utilizado para la prueba de navegación automatizada.

## 3. Organización de las pruebas

| Archivo | Descripción | Casos |
|---|---|---:|
| ModelValidationTests.cs | Validaciones de clientes, servicios, equipos y técnicos. | 9 |
| OrdenValidationTests.cs | Validaciones de órdenes de servicio e historial. | 10 |
| BrowserNavigationTests.cs | Verificación de navegación y redirección mediante Selenium. | 1 |
| **Total** | | **20** |

## 4. Casos de prueba implementados

### 4.1. ModelValidationTests.cs

1. Cliente con datos válidos.
2. Cliente sin nombre.
3. Cliente con correo inválido.
4. Servicio con precio válido.
5. Servicio con precio negativo.
6. Servicio con precio superior al límite establecido.
7. Equipo sin marca.
8. Técnico con datos válidos.
9. Técnico con correo inválido.

### 4.2. OrdenValidationTests.cs

1. Orden con problema válido.
2. Orden sin problema.
3. Orden con problema superior a 1,000 caracteres.
4. Orden nueva con estado inicial Pendiente.
5. Orden nueva con fecha de recepción asignada.
6. Historial con usuario válido.
7. Historial sin usuario.
8. Historial con usuario superior a 150 caracteres.
9. Historial con observación superior a 1,000 caracteres.
10. Historial nuevo con fecha automática.

### 4.3. BrowserNavigationTests.cs

1. Verificar que la página principal redirija al inicio de sesión cuando el usuario no está autenticado.

La prueba utiliza Selenium WebDriver con Google Chrome en modo headless y comprueba que la URL resultante contenga `/Identity/Account/Login`.

## 5. Procedimiento de ejecución

Para ejecutar las pruebas desde la raíz del repositorio, utilizar:

```bash
dotnet test tests/FixManager.Tests/FixManager.Tests.csproj
```

### Requisito para Selenium

La aplicación FixManager debe estar ejecutándose y disponible en:

`http://localhost:5000`

También se requiere Google Chrome y una configuración compatible con Selenium WebDriver.

## 6. Resultados de ejecución

**Fecha de ejecución:** 9 de diciembre de 2026.

| Indicador | Resultado |
|---|---:|
| Total de pruebas | 20 |
| Pruebas aprobadas | 20 |
| Pruebas fallidas | 0 |
| Pruebas omitidas | 0 |
| Porcentaje de aprobación | 100 % |
| Duración de las pruebas | 7.1 segundos |

**Resultado:** todas las pruebas automatizadas finalizaron correctamente.

La compilación del proyecto también finalizó satisfactoriamente.

## 7. Archivo de resultados

La ejecución genera un archivo de resultados en formato TRX:

`tests/FixManager.Tests/TestResults/resultado-pruebas.trx`

Este archivo permite consultar el registro de la ejecución y los resultados obtenidos.

## 8. Criterios de aceptación

Las pruebas se consideran aprobadas cuando:

- Los modelos aceptan los datos que cumplen las reglas de validación.
- Los modelos rechazan los datos que incumplen las reglas establecidas.
- Las órdenes nuevas presentan los valores iniciales esperados.
- El historial cumple las validaciones correspondientes.
- La aplicación redirige al inicio de sesión cuando un usuario no autenticado intenta acceder a la página principal.

## 9. Conclusión

Las pruebas automatizadas permitieron verificar los casos implementados para la validación de modelos, las órdenes de servicio, el historial y la navegación de FixManager.

Se obtuvo un resultado de 20 pruebas aprobadas, sin fallos ni pruebas omitidas, correspondiente a la ejecución del 9 de diciembre de 2026.
