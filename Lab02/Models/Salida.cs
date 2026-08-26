namespace Lab02.Models;

/// <summary>
/// Pesaje de salida. Se enlaza al ingreso del mismo camión para poder
/// calcular la carga neta, que es lo que alimenta el reporte de Cargas.
/// </summary>
public class Salida : MovimientoBase
{
    private double _pesoSalida;
    private double _pesoIngresoReferencia;
    private int _ingresoId;

    public double PesoSalida
    {
        get => _pesoSalida;
        set
        {
            if (SetProperty(ref _pesoSalida, value))
            {
                OnPropertyChanged(nameof(Peso));
                OnPropertyChanged(nameof(PesoNeto));
            }
        }
    }

    /// <summary>Peso que tenía el camión al entrar (copiado del Ingreso).</summary>
    public double PesoIngresoReferencia
    {
        get => _pesoIngresoReferencia;
        set { if (SetProperty(ref _pesoIngresoReferencia, value)) OnPropertyChanged(nameof(PesoNeto)); }
    }

    public int IngresoId
    {
        get => _ingresoId;
        set => SetProperty(ref _ingresoId, value);
    }

    /// <summary>Carga neta: diferencia absoluta entre ambos pesajes.</summary>
    public double PesoNeto => Math.Abs(PesoSalida - PesoIngresoReferencia);

    public override double Peso => PesoSalida;

    public override string TipoMovimiento => "Salida";
}
