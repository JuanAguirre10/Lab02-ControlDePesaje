using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Reporte de ingresos con los cinco filtros de la guía.
/// Toda la mecánica esta en la clase base; aquí solo se fija el origen.
/// </summary>
public class ReporteIngresosViewModel : ReporteMovimientosViewModel<Ingreso>
{
    public override string Titulo => "Reporte de ingresos";

    public ReporteIngresosViewModel() : base(Services.Repositorio.Instancia.Ingresos) { }
}
