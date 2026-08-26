# Control de Pesaje

Laboratorio 02 del curso Desarrollo de Aplicaciones Empresariales Avanzado (TECSUP, 6.º ciclo).

Aplicación de escritorio en **WPF** para el control de ingresos y salidas de camiones en una planta de pesaje. Está hecha con **C# sobre .NET 10**, aplicando el patrón **MVVM** y **sin ninguna dependencia externa** (el proyecto no tiene paquetes NuGet).

## Cómo ejecutarla

```bash
dotnet build Lab02.slnx
dotnet run --project Lab02/Lab02.csproj
```

Requiere el SDK de .NET 10 o superior. El ejecutable se genera como `ControlDePesaje.exe`.

### Usuarios de prueba

| Usuario  | Contraseña | Rol           |
|----------|------------|---------------|
| admin    | admin123   | Administrador |
| operador | oper123    | Operador      |
| balanza  | bal123     | Balancero     |

## Qué hace

Al iniciar sesión se abre el menú principal, con las tres opciones que pide la guía del laboratorio:

- **Operaciones:** registro de ingresos (primer pesaje) y de salidas (segundo pesaje, con cálculo de carga neta).
- **Mantenimientos:** conductores, transportistas, camiones y productos, cada uno con alta, edición, eliminación y búsqueda.
- **Reportes:** cargas consolidadas por producto, e ingresos y salidas con cinco filtros (fecha inicio, fecha fin, placa, conductor y producto).

La aplicación arranca con datos de prueba ya cargados para poder revisar todas las pantallas sin capturar información a mano.

## Estructura del proyecto

```
Lab02/
├── Common/       Clases base compartidas (notificación de cambios, comandos)
├── Models/       Entidades del negocio
├── ViewModels/   Toda la lógica de la aplicación
├── Views/        Las once ventanas
├── Services/     Repositorio de datos y navegación
└── Resources/    Estilos de la interfaz
```

### Decisiones de diseño

- **Repositorio único (Singleton).** Como hay varias ventanas abiertas sobre los mismos datos, las colecciones viven fuera de los ViewModels, en `Services/Repositorio.cs`. Así lo que se registra en Mantenimientos se ve de inmediato en Operaciones y en Reportes.
- **Herencia y genéricos para no repetir código.** `MovimientoBase` es la clase abstracta de la que heredan `Ingreso` y `Salida`; `MantenimientoViewModel<T>` y `ReporteMovimientosViewModel<T>` resuelven una sola vez el mantenimiento y el motor de filtros, de modo que cada pantalla concreta solo declara sus campos.
- **Navegación por interfaz.** Los ViewModels dependen de `INavegador` y no de las ventanas concretas.

## Alcance

Los datos se manejan **en memoria**, sin base de datos, de acuerdo con el alcance de la guía del laboratorio. La información registrada durante la ejecución se pierde al cerrar la aplicación.
