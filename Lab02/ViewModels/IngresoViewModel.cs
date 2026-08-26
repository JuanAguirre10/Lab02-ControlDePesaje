using System.Collections.ObjectModel;
using System.Windows.Input;
using Lab02.Common;
using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Registro de ingresos (pesaje de entrada).
///
/// Campos pedidos por la guía: TipoDocumento, Número Documento, Placa,
/// Turno, Nombre Conductor, Nombre Cliente, Fecha y Hora y Peso de
/// Ingreso. Se agrega Producto porque el reporte de ingresos lo exige y
/// ningun formulario de la guía lo captura; el Transporte no se pide al
/// usuario: se deduce del conductor elegido.
/// </summary>
public class IngresoViewModel : ViewModelBase
{
    private string _tipoDocumento = "Guía de Remisión";
    private string _numeroDocumento = string.Empty;
    private string? _placa;
    private string _turno = "Mañana";
    private Conductor? _conductor;
    private string _nombreCliente = string.Empty;
    private string? _producto;
    private DateTime _fecha = DateTime.Today;
    private string _hora = DateTime.Now.ToString("HH:mm");
    private string _peso = string.Empty;
    private Ingreso? _seleccionado;

    public override string Titulo => "Registro de ingresos";

    public ObservableCollection<Ingreso> Ingresos => Datos.Ingresos;

    // --- Catálogos para los combos ----------------------------------
    public string[] TiposDocumento => Datos.TiposDocumento;
    public string[] Turnos => Datos.Turnos;
    public ObservableCollection<Conductor> Conductores => Datos.Conductores;
    public IEnumerable<string> Placas => Datos.Camiones.Select(c => c.Placa);
    public IEnumerable<string> Productos => Datos.Productos.Select(p => p.Nombre);

    public ICommand RegistrarCommand { get; }
    public ICommand LimpiarCommand { get; }
    public ICommand EliminarCommand { get; }

    public IngresoViewModel()
    {
        RegistrarCommand = new RelayCommand(_ => Registrar(), _ => FormularioValido());
        LimpiarCommand = new RelayCommand(_ => Limpiar());
        EliminarCommand = new RelayCommand(_ => Eliminar(), _ => Seleccionado is not null);
        MensajeEstado = $"{Ingresos.Count} ingreso(s) registrado(s).";
    }

    // --- Campos del formulario --------------------------------------

    public string TipoDocumento
    {
        get => _tipoDocumento;
        set => SetProperty(ref _tipoDocumento, value);
    }

    public string NumeroDocumento
    {
        get => _numeroDocumento;
        set { if (SetProperty(ref _numeroDocumento, value)) RecalcularProgreso(); }
    }

    // Nullable a propósito: para deseleccionar un ComboBox hay que
    // asignar null. Con string.Empty el control conserva la selección
    // anterior porque ese valor no existe entre sus items.
    public string? Placa
    {
        get => _placa;
        set { if (SetProperty(ref _placa, value)) RecalcularProgreso(); }
    }

    public string Turno
    {
        get => _turno;
        set => SetProperty(ref _turno, value);
    }

    /// <summary>
    /// Al elegir conductor se autocompleta el transporte: el dato ya
    /// vive en el mantenimiento de conductores, no se pide dos veces.
    /// </summary>
    public Conductor? Conductor
    {
        get => _conductor;
        set
        {
            if (!SetProperty(ref _conductor, value)) return;
            OnPropertyChanged(nameof(Transporte));
            RecalcularProgreso();
        }
    }

    public string Transporte => Conductor?.Transporte ?? "-";

    public string NombreCliente
    {
        get => _nombreCliente;
        set => SetProperty(ref _nombreCliente, value);
    }

    public string? Producto
    {
        get => _producto;
        set => SetProperty(ref _producto, value);
    }

    public DateTime Fecha
    {
        get => _fecha;
        set => SetProperty(ref _fecha, value);
    }

    public string Hora
    {
        get => _hora;
        set => SetProperty(ref _hora, value);
    }

    public string Peso
    {
        get => _peso;
        set { if (SetProperty(ref _peso, value)) RecalcularProgreso(); }
    }

    public Ingreso? Seleccionado
    {
        get => _seleccionado;
        set
        {
            if (SetProperty(ref _seleccionado, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    // --- Indicadores -------------------------------------------------

    private double _progreso;
    public double Progreso
    {
        get => _progreso;
        private set => SetProperty(ref _progreso, value);
    }

    public int TotalIngresos => Ingresos.Count;
    public double PesoAcumulado => Ingresos.Sum(i => i.PesoIngreso);

    // --- Lógica ------------------------------------------------------

    private double PesoNumerico => double.TryParse(Peso, out var v) ? v : 0;

    private bool FormularioValido()
        => !string.IsNullOrWhiteSpace(NumeroDocumento)
        && !string.IsNullOrWhiteSpace(Placa)
        && Conductor is not null
        && PesoNumerico > 0;

    private void RecalcularProgreso()
    {
        var completos = 0;
        if (!string.IsNullOrWhiteSpace(NumeroDocumento)) completos++;
        if (!string.IsNullOrWhiteSpace(Placa)) completos++;
        if (Conductor is not null) completos++;
        if (PesoNumerico > 0) completos++;
        Progreso = completos / 4.0 * 100.0;
    }

    /// <summary>Une la fecha del DatePicker con la hora escrita a mano.</summary>
    private DateTime ArmarFechaHora()
    {
        if (TimeSpan.TryParse(Hora, out var h)) return Fecha.Date + h;
        return Fecha.Date + DateTime.Now.TimeOfDay;
    }

    private void Registrar()
    {
        var ingreso = new Ingreso
        {
            TipoDocumento = TipoDocumento,
            NumeroDocumento = NumeroDocumento.Trim(),
            Placa = (Placa ?? string.Empty).Trim().ToUpperInvariant(),
            Turno = Turno,
            NombreConductor = Conductor?.Nombre ?? string.Empty,
            NombreCliente = NombreCliente.Trim(),
            Producto = Producto ?? string.Empty,
            Transporte = Conductor?.Transporte ?? string.Empty,
            FechaHora = ArmarFechaHora(),
            PesoIngreso = PesoNumerico
        };

        Ingresos.Add(ingreso);
        MensajeEstado = $"Ingreso {ingreso.NumeroDocumento} registrado ({ingreso.PesoIngreso:N0} kg).";
        Actualizar();
        Limpiar();
    }

    private void Eliminar()
    {
        if (Seleccionado is null) return;
        var doc = Seleccionado.NumeroDocumento;
        Ingresos.Remove(Seleccionado);
        Seleccionado = null;
        MensajeEstado = $"Ingreso {doc} eliminado.";
        Actualizar();
    }

    private void Limpiar()
    {
        NumeroDocumento = string.Empty;
        Placa = null;
        Conductor = null;
        NombreCliente = string.Empty;
        Producto = null;
        Peso = string.Empty;
        TipoDocumento = "Guía de Remisión";
        Turno = "Mañana";
        Fecha = DateTime.Today;
        Hora = DateTime.Now.ToString("HH:mm");
    }

    /// <summary>Los totales son calculados: hay que notificarlos a mano.</summary>
    private void Actualizar()
    {
        OnPropertyChanged(nameof(TotalIngresos));
        OnPropertyChanged(nameof(PesoAcumulado));
    }
}
