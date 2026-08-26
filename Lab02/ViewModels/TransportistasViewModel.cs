using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>Mantenimiento de empresas de transporte.</summary>
public class TransportistasViewModel : MantenimientoViewModel<Transportista>
{
    private string _razonSocial = string.Empty;
    private string _ruc = string.Empty;
    private string _telefono = string.Empty;

    public override string Titulo => "Mantenimiento de transportistas";

    public TransportistasViewModel() : base(Services.Repositorio.Instancia.Transportistas) { }

    public string RazonSocial
    {
        get => _razonSocial;
        set => SetProperty(ref _razonSocial, value);
    }

    public string Ruc
    {
        get => _ruc;
        set => SetProperty(ref _ruc, value);
    }

    public string Telefono
    {
        get => _telefono;
        set => SetProperty(ref _telefono, value);
    }

    protected override Transportista Construir() => new()
    {
        RazonSocial = RazonSocial.Trim(),
        Ruc = Ruc.Trim(),
        Telefono = Telefono.Trim()
    };

    protected override void VolcarSobre(Transportista destino)
    {
        destino.RazonSocial = RazonSocial.Trim();
        destino.Ruc = Ruc.Trim();
        destino.Telefono = Telefono.Trim();
    }

    protected override void CargarFormulario(Transportista origen)
    {
        RazonSocial = origen.RazonSocial;
        Ruc = origen.Ruc;
        Telefono = origen.Telefono;
    }

    protected override void LimpiarCampos()
    {
        RazonSocial = string.Empty;
        Ruc = string.Empty;
        Telefono = string.Empty;
    }

    protected override bool FormularioValido()
        => !string.IsNullOrWhiteSpace(RazonSocial) && !string.IsNullOrWhiteSpace(Ruc);

    protected override bool CoincideBusqueda(Transportista item, string texto)
        => item.RazonSocial.Contains(texto, StringComparison.OrdinalIgnoreCase)
        || item.Ruc.Contains(texto, StringComparison.OrdinalIgnoreCase);
}
