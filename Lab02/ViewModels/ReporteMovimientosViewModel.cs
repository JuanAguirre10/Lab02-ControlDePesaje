using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using Lab02.Common;
using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Base genérica de los reportes de movimientos. Funciona contra
/// MovimientoBase, así que sirve igual para Ingresos y para Salidas
/// sin duplicar el motor de filtros (polimorfismo aplicado).
///
/// Los cinco filtros que pide la guía solo se aplican al pulsar Buscar:
/// por eso se guardan aparte en campos "aplicado", y el predicado del
/// ICollectionView lee esos, no los que el usuario esta escribiendo.
/// </summary>
public abstract class ReporteMovimientosViewModel<T> : ViewModelBase where T : MovimientoBase
{
    private DateTime? _fechaInicio;
    private DateTime? _fechaFin;
    private string _placa = string.Empty;
    private string _conductor = string.Empty;
    private string _producto = string.Empty;

    private DateTime? _apInicio;
    private DateTime? _apFin;
    private string _apPlaca = string.Empty;
    private string _apConductor = string.Empty;
    private string _apProducto = string.Empty;

    public ObservableCollection<T> Items { get; }
    public ICollectionView Vista { get; }

    public ICommand BuscarCommand { get; }
    public ICommand LimpiarFiltrosCommand { get; }

    protected ReporteMovimientosViewModel(ObservableCollection<T> origen)
    {
        Items = origen;
        Vista = new CollectionViewSource { Source = Items }.View;
        Vista.Filter = obj => obj is T m && Pasa(m);
        Vista.SortDescriptions.Add(new SortDescription(nameof(MovimientoBase.FechaHora), ListSortDirection.Descending));

        BuscarCommand = new RelayCommand(_ => Buscar());
        LimpiarFiltrosCommand = new RelayCommand(_ => LimpiarFiltros());

        MensajeEstado = $"{Items.Count} registro(s) en total.";
    }

    // --- Filtros que el usuario edita -------------------------------

    public DateTime? FechaInicio
    {
        get => _fechaInicio;
        set => SetProperty(ref _fechaInicio, value);
    }

    public DateTime? FechaFin
    {
        get => _fechaFin;
        set => SetProperty(ref _fechaFin, value);
    }

    public string Placa
    {
        get => _placa;
        set => SetProperty(ref _placa, value);
    }

    public string Conductor
    {
        get => _conductor;
        set => SetProperty(ref _conductor, value);
    }

    public string ProductoFiltro
    {
        get => _producto;
        set => SetProperty(ref _producto, value);
    }

    // --- Resultados --------------------------------------------------

    public int Mostrados => Vista.Cast<T>().Count();
    public double PesoMostrado => Vista.Cast<T>().Sum(m => m.Peso);
    public bool SinResultados => Mostrados == 0;

    private bool Pasa(T m)
    {
        if (_apInicio.HasValue && m.Fecha < _apInicio.Value.Date) return false;
        if (_apFin.HasValue && m.Fecha > _apFin.Value.Date) return false;
        if (!Vacio(_apPlaca) && !Contiene(m.Placa, _apPlaca)) return false;
        if (!Vacio(_apConductor) && !Contiene(m.NombreConductor, _apConductor)) return false;
        if (!Vacio(_apProducto) && !Contiene(m.Producto, _apProducto)) return false;
        return true;
    }

    private static bool Vacio(string s) => string.IsNullOrWhiteSpace(s);

    private static bool Contiene(string campo, string texto)
        => campo.Contains(texto.Trim(), StringComparison.OrdinalIgnoreCase);

    private void Buscar()
    {
        _apInicio = FechaInicio;
        _apFin = FechaFin;
        _apPlaca = Placa;
        _apConductor = Conductor;
        _apProducto = ProductoFiltro;

        Vista.Refresh();
        RefrescarTotales();
        MensajeEstado = SinResultados
            ? "La búsqueda no arrojó resultados."
            : $"{Mostrados} registro(s) encontrado(s).";
    }

    private void LimpiarFiltros()
    {
        FechaInicio = null;
        FechaFin = null;
        Placa = string.Empty;
        Conductor = string.Empty;
        ProductoFiltro = string.Empty;
        Buscar();
        MensajeEstado = "Filtros restablecidos.";
    }

    protected void RefrescarTotales()
    {
        OnPropertyChanged(nameof(Mostrados));
        OnPropertyChanged(nameof(PesoMostrado));
        OnPropertyChanged(nameof(SinResultados));
    }
}
