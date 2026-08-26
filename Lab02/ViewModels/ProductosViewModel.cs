using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>Mantenimiento de productos que se pesan.</summary>
public class ProductosViewModel : MantenimientoViewModel<Producto>
{
    private string _nombre = string.Empty;
    private string _unidad = "KG";
    private string _detalle = string.Empty;

    public override string Titulo => "Mantenimiento de productos";

    public string[] Unidades { get; } = { "KG", "TN", "SACO", "UNIDAD" };

    public ProductosViewModel() : base(Services.Repositorio.Instancia.Productos) { }

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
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

    protected override Producto Construir() => new()
    {
        Nombre = Nombre.Trim(),
        Unidad = Unidad ?? "KG",
        Detalle = Detalle.Trim()
    };

    protected override void VolcarSobre(Producto destino)
    {
        destino.Nombre = Nombre.Trim();
        destino.Unidad = Unidad ?? "KG";
        destino.Detalle = Detalle.Trim();
    }

    protected override void CargarFormulario(Producto origen)
    {
        Nombre = origen.Nombre;
        Unidad = origen.Unidad;
        Detalle = origen.Detalle;
    }

    protected override void LimpiarCampos()
    {
        Nombre = string.Empty;
        Unidad = "KG";
        Detalle = string.Empty;
    }

    protected override bool FormularioValido() => !string.IsNullOrWhiteSpace(Nombre);

    protected override bool CoincideBusqueda(Producto item, string texto)
        => item.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || item.Detalle.Contains(texto, StringComparison.OrdinalIgnoreCase);
}
