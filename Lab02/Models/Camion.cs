namespace Lab02.Models;

/// <summary>Unidad de transporte identificada por placa.</summary>
public class Camion : ModeloBase
{
    private string _placa = string.Empty;
    private string _marca = string.Empty;
    private string _transporte = string.Empty;
    private double _capacidadKg;

    public string Placa
    {
        get => _placa;
        set { if (SetProperty(ref _placa, value)) OnPropertyChanged(nameof(Descripcion)); }
    }

    public string Marca
    {
        get => _marca;
        set => SetProperty(ref _marca, value);
    }

    public string Transporte
    {
        get => _transporte;
        set => SetProperty(ref _transporte, value);
    }

    public double CapacidadKg
    {
        get => _capacidadKg;
        set => SetProperty(ref _capacidadKg, value);
    }

    public override string Descripcion => Placa;
}
