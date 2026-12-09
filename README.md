# Pruebas automatizadas – FixManager

## Estado de las pruebas

Las pruebas automatizadas del proyecto FixManager se implementaron utilizando **xUnit** y **Selenium WebDriver**.

La solución contiene pruebas de validación de modelos y órdenes, además de pruebas de navegación e interacción con la aplicación web.

## Tecnologías utilizadas

- .NET 10
- C#
- xUnit
- Selenium WebDriver
- Microsoft SQL Server

## Ejecución de las pruebas

Desde la raíz del repositorio, ejecutar:

```bash
dotnet test tests/FixManager.Tests/FixManager.Tests.csproj --logger "trx;LogFileName=resultado-pruebas.trx"
```

## Resultado de la última ejecución

| Indicador | Resultado |
|---|---:|
| Total de pruebas | 20 |
| Aprobadas | 20 |
| Fallidas | 0 |
| Omitidas | 0 |
| Porcentaje de aprobación | 100 % |

**Estado:** Ejecución satisfactoria.

La prueba de navegación con Selenium requiere que la aplicación FixManager esté iniciada y disponible en la dirección configurada por la prueba.

## Archivo de resultados

El resultado de la ejecución se genera en:

`tests/FixManager.Tests/TestResults/resultado-pruebas.trx`

Este archivo contiene los resultados detallados de la ejecución.
