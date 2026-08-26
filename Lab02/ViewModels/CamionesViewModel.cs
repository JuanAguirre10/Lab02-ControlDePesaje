using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>Mantenimiento de unidades (camiones).</summary>
public class CamionesViewModel : MantenimientoViewModel<Camion>
{
    private string _placa = string.Empty;
    private string _marca = string.Empty;
    private string? _transporte;
    private string _capacidad = string.Empty;

    public override string Titulo => "Mantenimiento de camiones";

    public IEnumerable<string> Transportes => Datos.Transportistas.Select(t => t.RazonSocial);

    public CamionesViewModel() : base(Services.Repositorio.Instancia.Camiones) { }

    public string Placa
    {
        get => _placa;
        set => SetProperty(ref _placa, value);
    }

    public string Marca
    {
        get => _marca;
        set => SetProperty(ref _marca, value);
    }

    // Nullable a propósito: para deseleccionar un ComboBox hay que
    // asignar null. Con string.Empty el control conserva la selección
    // anterior porque ese valor no existe entre sus items.
    public string? Transporte
    {
        get => _transporte;
        set => SetProperty(ref _transporte, value);
    }

    public string Capacidad
    {
        get => _capacidad;
        set => SetProperty(ref _capacidad, value);
    }

    private double CapacidadNumerica
        => double.TryParse(Capacidad, out var v) ? v : 0;

    protected override Camion Construir() => new()
    {
        Placa = Placa.Trim().ToUpperInvariant(),
        Marca = Marca.Trim(),
        Transporte = Transporte ?? string.Empty,
        CapacidadKg = CapacidadNumerica
    };

    protected override void VolcarSobre(Camion destino)
    {
        destino.Placa = Placa.Trim().ToUpperInvariant();
        destino.Marca = Marca.Trim();
        destino.Transporte = Transporte ?? string.Empty;
        destino.CapacidadKg = CapacidadNumerica;
    }

    protected override void CargarFormulario(Camion origen)
    {
        Placa = origen.Placa;
        Marca = origen.Marca;
        Transporte = origen.Transporte;
        Capacidad = origen.CapacidadKg.ToString("0");
    }

    protected override void LimpiarCampos()
    {
        Placa = string.Empty;
        Marca = string.Empty;
        Transporte = null;
        Capacidad = string.Empty;
    }

    protected override bool FormularioValido()
        => !string.IsNullOrWhiteSpace(Placa) && !string.IsNullOrWhiteSpace(Marca);

    protected override bool CoincideBusqueda(Camion item, string texto)
        => item.Placa.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || item.Marca.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || item.Transporte.Contains(texto, StringComparison.OrdinalIgnoreCase);
}
