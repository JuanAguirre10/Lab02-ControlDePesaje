namespace Lab02.Services;

/// <summary>Pantallas que el menu puede abrir.</summary>
public enum Pantalla
{
    Ingresos,
    Salidas,
    Conductores,
    Transportistas,
    Camiones,
    Productos,
    ReporteCargas,
    ReporteIngresos,
    ReporteSalidas
}

/// <summary>
/// Contrato de navegación. Los ViewModels dependen de esta interfaz y
/// no de las ventanas concretas: inversión de dependencias, para que la
/// capa de lógica no sepa nada de WPF.
/// </summary>
public interface INavegador
{
    void Abrir(Pantalla pantalla);
    void CerrarSesion();
}
