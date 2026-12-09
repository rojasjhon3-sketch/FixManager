# Pruebas automatizadas – FixManager

## 1. Descripción

Este proyecto contiene las pruebas automatizadas del sistema FixManager, desarrollado con C# y ASP.NET Core MVC.

El objetivo es verificar el comportamiento de los modelos, las validaciones de las órdenes de servicio y la navegación de la aplicación mediante pruebas automatizadas.

## 2. Herramientas utilizadas

- **xUnit:** framework utilizado para organizar y ejecutar las pruebas automatizadas.
- **Selenium WebDriver:** herramienta utilizada para automatizar la interacción con el navegador.
- **C#:** lenguaje de programación utilizado para implementar las pruebas.
- **.NET 10:** plataforma de desarrollo y ejecución.
- **Chrome:** navegador utilizado para la prueba de navegación automatizada.

## 3. Organización de las pruebas

| Archivo | Descripción |
|---|---|
| ModelValidationTests.cs | Pruebas relacionadas con la validación de modelos. |
| OrdenValidationTests.cs | Pruebas relacionadas con las validaciones de las órdenes de servicio. |
| BrowserNavigationTests.cs | Prueba automatizada de navegación mediante Selenium WebDriver. |

## 4. Ejecución de las pruebas

Para ejecutar las pruebas, se utiliza el siguiente comando desde la raíz del repositorio:

```bash
dotnet test tests/FixManager.Tests/FixManager.Tests.csproj
```

La prueba de navegación con Selenium requiere que la aplicación FixManager esté disponible en `http://localhost:5000`.

También se necesita tener disponible el navegador Chrome y su configuración compatible con Selenium.

## 5. Resultados de ejecución

**Última ejecución confirmada: 9 de diciembre de 2026.**

| Indicador | Resultado |
|---|---:|
| Total de pruebas | 20 |
| Pruebas aprobadas | 20 |
| Pruebas fallidas | 0 |
| Pruebas omitidas | 0 |
| Porcentaje de aprobación | 100 % |
| Duración | 6.9 segundos |

**Resultado:** todas las pruebas automatizadas finalizaron correctamente.

## 6. Archivo de resultados

La ejecución genera un archivo de resultados en formato TRX:

`tests/FixManager.Tests/TestResults/resultado-pruebas.trx`

Este archivo contiene el registro de la ejecución y permite consultar los resultados obtenidos.

## 7. Conclusión

La ejecución de las pruebas automatizadas permitió comprobar satisfactoriamente los casos implementados para la validación de modelos, las órdenes de servicio y la navegación de la aplicación.

Se obtuvo un resultado de 20 pruebas aprobadas, sin fallos ni pruebas omitidas, correspondiente a la última ejecución confirmada del proyecto.
