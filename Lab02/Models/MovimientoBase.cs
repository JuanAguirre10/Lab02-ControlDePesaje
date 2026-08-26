namespace Lab02.Models;

/// <summary>
/// Clase abstracta que concentra lo que Ingreso y Salida tienen en comun.
/// Es el núcleo de la herencia del proyecto: los reportes trabajan contra
/// este tipo y no contra las subclases, de modo que agregar un nuevo
/// movimiento no obliga a tocar los reportes (polimorfismo).
/// </summary>
public abstract class MovimientoBase : ModeloBase
{
    private string _tipoDocumento = "Guía de Remisión";
    private string _numeroDocumento = string.Empty;
    private string _placa = string.Empty;
    private string _turno = "Mañana";
    private string _nombreConductor = string.Empty;
    private string _nombreCliente = string.Empty;
    private string _producto = string.Empty;
    private string _transporte = string.Empty;
    private DateTime _fechaHora = DateTime.Now;

    public string TipoDocumento
    {
        get => _tipoDocumento;
        set => SetProperty(ref _tipoDocumento, value);
    }

    public string NumeroDocumento
    {
        get => _numeroDocumento;
        set => SetProperty(ref _numeroDocumento, value);
    }

    public string Placa
    {
        get => _placa;
        set => SetProperty(ref _placa, value);
    }

    public string Turno
    {
        get => _turno;
        set => SetProperty(ref _turno, value);
    }

    public string NombreConductor
    {
        get => _nombreConductor;
        set => SetProperty(ref _nombreConductor, value);
    }

    public string NombreCliente
    {
        get => _nombreCliente;
        set => SetProperty(ref _nombreCliente, value);
    }

    /// <summary>
    /// El reporte de ingresos exige mostrar Producto, pero la guía no lo
    /// pide en el formulario de registro. Se agrega aquí para que el
    /// reporte tenga de donde leerlo.
    /// </summary>
    public string Producto
    {
        get => _producto;
        set => SetProperty(ref _producto, value);
    }

    /// <summary>Se autocompleta desde el Transporte del conductor elegido.</summary>
    public string Transporte
    {
        get => _transporte;
        set => SetProperty(ref _transporte, value);
    }

    public DateTime FechaHora
    {
        get => _fechaHora;
        set { if (SetProperty(ref _fechaHora, value)) OnPropertyChanged(nameof(Fecha)); }
    }

    /// <summary>Solo la fecha, que es lo que muestran y filtran los reportes.</summary>
    public DateTime Fecha => FechaHora.Date;

    /// <summary>Peso registrado por la balanza. Cada subclase decide cual es el suyo.</summary>
    public abstract double Peso { get; }

    /// <summary>Etiqueta del movimiento para la interfaz.</summary>
    public abstract string TipoMovimiento { get; }

    public override string Descripcion => $"{TipoMovimiento} {NumeroDocumento} - {Placa}";
}
