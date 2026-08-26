using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Mantenimiento de conductores: registro y listado en una sola pantalla.
/// Campos exactos que pide la guía: Nombre, Licencia y Transporte.
/// </summary>
public class ConductoresViewModel : MantenimientoViewModel<Conductor>
{
    private string _nombre = string.Empty;
    private string _licencia = string.Empty;
    private string? _transporte;

    public override string Titulo => "Mantenimiento de conductores";

    /// <summary>Empresas disponibles, tomadas del mantenimiento de transportistas.</summary>
    public IEnumerable<string> Transportes => Datos.Transportistas.Select(t => t.RazonSocial);

    public ConductoresViewModel() : base(Services.Repositorio.Instancia.Conductores) { }

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    public string Licencia
    {
        get => _licencia;
        set => SetProperty(ref _licencia, value);
    }

    // Nullable a propósito: para deseleccionar un ComboBox hay que
    // asignar null. Con string.Empty el control conserva la selección
    // anterior porque ese valor no existe entre sus items.
    public string? Transporte
    {
        get => _transporte;
        set => SetProperty(ref _transporte, value);
    }

    protected override Conductor Construir() => new()
    {
        Nombre = Nombre.Trim(),
        Licencia = Licencia.Trim(),
        Transporte = Transporte ?? string.Empty
    };

    protected override void VolcarSobre(Conductor destino)
    {
        destino.Nombre = Nombre.Trim();
        destino.Licencia = Licencia.Trim();
        destino.Transporte = Transporte ?? string.Empty;
    }

    protected override void CargarFormulario(Conductor origen)
    {
        Nombre = origen.Nombre;
        Licencia = origen.Licencia;
        Transporte = origen.Transporte;
    }

    protected override void LimpiarCampos()
    {
        Nombre = string.Empty;
        Licencia = string.Empty;
        Transporte = null;
    }

    protected override bool FormularioValido()
        => !string.IsNullOrWhiteSpace(Nombre) && !string.IsNullOrWhiteSpace(Licencia);

    protected override bool CoincideBusqueda(Conductor item, string texto)
        => item.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || item.Licencia.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || item.Transporte.Contains(texto, StringComparison.OrdinalIgnoreCase);
}
