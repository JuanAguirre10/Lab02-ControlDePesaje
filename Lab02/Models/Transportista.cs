namespace Lab02.Models;

/// <summary>Empresa de transporte.</summary>
public class Transportista : ModeloBase
{
    private string _razonSocial = string.Empty;
    private string _ruc = string.Empty;
    private string _telefono = string.Empty;

    public string RazonSocial
    {
        get => _razonSocial;
        set { if (SetProperty(ref _razonSocial, value)) OnPropertyChanged(nameof(Descripcion)); }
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

    public override string Descripcion => RazonSocial;
}
