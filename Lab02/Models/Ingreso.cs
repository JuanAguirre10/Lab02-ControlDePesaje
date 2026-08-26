namespace Lab02.Models;

/// <summary>Pesaje de entrada del camión a planta.</summary>
public class Ingreso : MovimientoBase
{
    private double _pesoIngreso;

    public double PesoIngreso
    {
        get => _pesoIngreso;
        set { if (SetProperty(ref _pesoIngreso, value)) OnPropertyChanged(nameof(Peso)); }
    }

    public override double Peso => PesoIngreso;

    public override string TipoMovimiento => "Ingreso";
}
