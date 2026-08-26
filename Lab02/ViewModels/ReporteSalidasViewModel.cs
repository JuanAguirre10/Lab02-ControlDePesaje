using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>Reporte de salidas, mismo motor de filtros que el de ingresos.</summary>
public class ReporteSalidasViewModel : ReporteMovimientosViewModel<Salida>
{
    public override string Titulo => "Reporte de salidas";

    public ReporteSalidasViewModel() : base(Services.Repositorio.Instancia.Salidas) { }
}
