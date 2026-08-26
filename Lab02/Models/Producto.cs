namespace Lab02.Models;

/// <summary>Mercaderia que se pesa en balanza.</summary>
public class Producto : ModeloBase
{
    private string _nombre = string.Empty;
    private string _unidad = "KG";
    private string _detalle = string.Empty;

    public string Nombre
    {
        get => _nombre;
        set { if (SetProperty(ref _nombre, value)) OnPropertyChanged(nameof(Descripcion)); }
    }

    public string Unidad
    {
        get => _unidad;
        set => SetProperty(ref _unidad, value);
    }

    public string Detalle
    {
        get => _detalle;
        set => SetProperty(ref _detalle, value);
    }

    public override string Descripcion => Nombre;
}
