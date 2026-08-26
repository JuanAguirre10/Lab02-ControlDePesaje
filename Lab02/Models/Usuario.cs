namespace Lab02.Models;

/// <summary>Credencial de acceso al sistema.</summary>
public class Usuario : ModeloBase
{
    private string _nombreUsuario = string.Empty;
    private string _clave = string.Empty;
    private string _nombreCompleto = string.Empty;
    private string _rol = "Operador";

    public string NombreUsuario
    {
        get => _nombreUsuario;
        set => SetProperty(ref _nombreUsuario, value);
    }

    public string Clave
    {
        get => _clave;
        set => SetProperty(ref _clave, value);
    }

    public string NombreCompleto
    {
        get => _nombreCompleto;
        set => SetProperty(ref _nombreCompleto, value);
    }

    public string Rol
    {
        get => _rol;
        set => SetProperty(ref _rol, value);
    }

    public override string Descripcion => $"{NombreCompleto} ({Rol})";

    /// <summary>
    /// Comparación de credenciales. Vive en el modelo, no en la ventana:
    /// la regla de negocio pertenece al dominio.
    /// </summary>
    public bool Coincide(string usuario, string clave)
        => string.Equals(NombreUsuario, usuario?.Trim(), StringComparison.OrdinalIgnoreCase)
           && Clave == clave;
}
