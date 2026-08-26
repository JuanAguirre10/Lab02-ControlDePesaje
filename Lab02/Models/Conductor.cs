namespace Lab02.Models;

/// <summary>Conductor habilitado. Campos pedidos por la guía de laboratorio.</summary>
public class Conductor : ModeloBase
{
    private string _nombre = string.Empty;
    private string _licencia = string.Empty;
    private string _transporte = string.Empty;

    public string Nombre
    {
        get => _nombre;
        set { if (SetProperty(ref _nombre, value)) OnPropertyChanged(nameof(Descripcion)); }
    }

    public string Licencia
    {
        get => _licencia;
        set => SetProperty(ref _licencia, value);
    }

    /// <summary>Empresa de transporte a la que pertenece el conductor.</summary>
    public string Transporte
    {
        get => _transporte;
        set => SetProperty(ref _transporte, value);
    }

    public override string Descripcion => Nombre;
}
