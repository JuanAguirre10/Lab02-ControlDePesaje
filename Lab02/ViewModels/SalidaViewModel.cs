using System.Collections.ObjectModel;
using System.Windows.Input;
using Lab02.Common;
using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Registro de salidas (segundo pesaje). Se enlaza al ingreso pendiente
/// del mismo camión para poder calcular la carga neta.
/// </summary>
public class SalidaViewModel : ViewModelBase
{
    private Ingreso? _ingresoPendiente;
    private string _peso = string.Empty;
    private DateTime _fecha = DateTime.Today;
    private string _hora = DateTime.Now.ToString("HH:mm");
    private Salida? _seleccionada;

    public override string Titulo => "Registro de salidas";

    public ObservableCollection<Salida> Salidas => Datos.Salidas;

    /// <summary>Ingresos que aun no tienen salida. Se recarga tras cada registro.</summary>
    public ObservableCollection<Ingreso> Pendientes { get; } = new();

    public ICommand RegistrarCommand { get; }
    public ICommand LimpiarCommand { get; }
    public ICommand EliminarCommand { get; }

    public SalidaViewModel()
    {
        RegistrarCommand = new RelayCommand(_ => Registrar(), _ => FormularioValido());
        LimpiarCommand = new RelayCommand(_ => Limpiar());
        EliminarCommand = new RelayCommand(_ => Eliminar(), _ => Seleccionada is not null);
        RecargarPendientes();
        MensajeEstado = $"{Pendientes.Count} camión(es) en planta sin salida registrada.";
    }

    public Ingreso? IngresoPendiente
    {
        get => _ingresoPendiente;
        set
        {
            if (!SetProperty(ref _ingresoPendiente, value)) return;
            OnPropertyChanged(nameof(PlacaSeleccionada));
            OnPropertyChanged(nameof(ConductorSeleccionado));
            OnPropertyChanged(nameof(ProductoSeleccionado));
            OnPropertyChanged(nameof(ClienteSeleccionado));
            OnPropertyChanged(nameof(PesoIngresoRegistrado));
            OnPropertyChanged(nameof(PesoNeto));
        }
    }

    // --- Datos que se autocompletan desde el ingreso elegido ---------
    public string PlacaSeleccionada => IngresoPendiente?.Placa ?? "-";
    public string ConductorSeleccionado => IngresoPendiente?.NombreConductor ?? "-";
    public string ProductoSeleccionado => IngresoPendiente?.Producto ?? "-";
    public string ClienteSeleccionado => IngresoPendiente?.NombreCliente ?? "-";
    public double PesoIngresoRegistrado => IngresoPendiente?.PesoIngreso ?? 0;

    public string Peso
    {
        get => _peso;
        set { if (SetProperty(ref _peso, value)) OnPropertyChanged(nameof(PesoNeto)); }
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

    public Salida? Seleccionada
    {
        get => _seleccionada;
        set
        {
            if (SetProperty(ref _seleccionada, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    private double PesoNumerico => double.TryParse(Peso, out var v) ? v : 0;

    /// <summary>Carga neta calculada en vivo mientras se escribe el peso.</summary>
    public double PesoNeto => Math.Abs(PesoNumerico - PesoIngresoRegistrado);

    public int TotalSalidas => Salidas.Count;
    public double NetoAcumulado => Salidas.Sum(s => s.PesoNeto);

    private bool FormularioValido() => IngresoPendiente is not null && PesoNumerico > 0;

    private DateTime ArmarFechaHora()
    {
        if (TimeSpan.TryParse(Hora, out var h)) return Fecha.Date + h;
        return Fecha.Date + DateTime.Now.TimeOfDay;
    }

    private void Registrar()
    {
        if (IngresoPendiente is null) return;
        var ing = IngresoPendiente;

        var salida = new Salida
        {
            IngresoId = ing.Id,
            TipoDocumento = ing.TipoDocumento,
            NumeroDocumento = ing.NumeroDocumento,
            Placa = ing.Placa,
            Turno = ing.Turno,
            NombreConductor = ing.NombreConductor,
            NombreCliente = ing.NombreCliente,
            Producto = ing.Producto,
            Transporte = ing.Transporte,
            FechaHora = ArmarFechaHora(),
            PesoIngresoReferencia = ing.PesoIngreso,
            PesoSalida = PesoNumerico
        };

        Salidas.Add(salida);
        MensajeEstado = $"Salida de {salida.Placa} registrada. Carga neta: {salida.PesoNeto:N0} kg.";
        Limpiar();
        RecargarPendientes();
        Actualizar();
    }

    private void Eliminar()
    {
        if (Seleccionada is null) return;
        var placa = Seleccionada.Placa;
        Salidas.Remove(Seleccionada);
        Seleccionada = null;
        MensajeEstado = $"Salida de {placa} anulada.";
        RecargarPendientes();
        Actualizar();
    }

    private void Limpiar()
    {
        IngresoPendiente = null;
        Peso = string.Empty;
        Fecha = DateTime.Today;
        Hora = DateTime.Now.ToString("HH:mm");
    }

    private void RecargarPendientes()
    {
        Pendientes.Clear();
        foreach (var i in Datos.IngresosPendientes()) Pendientes.Add(i);
        OnPropertyChanged(nameof(Pendientes));
    }

    private void Actualizar()
    {
        OnPropertyChanged(nameof(TotalSalidas));
        OnPropertyChanged(nameof(NetoAcumulado));
    }
}
