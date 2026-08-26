using System.Windows.Input;
using Lab02.Common;
using Lab02.Services;

namespace Lab02.ViewModels;

/// <summary>
/// Pantalla principal. Expone un comando por cada opcion del menu y los
/// indicadores del tablero. Recibe el navegador por constructor, así que
/// no conoce ninguna ventana concreta.
/// </summary>
public class MenuViewModel : ViewModelBase
{
    private readonly INavegador _navegador;

    public override string Titulo => "Menú principal";

    public string NombreUsuario => Datos.UsuarioActual?.NombreCompleto ?? "Invitado";
    public string RolUsuario => Datos.UsuarioActual?.Rol ?? "-";

    // --- Indicadores del tablero -----------------------------------
    public int TotalIngresos => Datos.Ingresos.Count;
    public int TotalSalidas => Datos.Salidas.Count;
    public int TotalPendientes => Datos.IngresosPendientes().Count();
    public int TotalConductores => Datos.Conductores.Count;
    public int TotalCamiones => Datos.Camiones.Count;
    public int TotalProductos => Datos.Productos.Count;
    public double PesoNetoAcumulado => Datos.Salidas.Sum(s => s.PesoNeto);

    // --- Comandos del menu -----------------------------------------
    public ICommand AbrirIngresosCommand { get; }
    public ICommand AbrirSalidasCommand { get; }
    public ICommand AbrirConductoresCommand { get; }
    public ICommand AbrirTransportistasCommand { get; }
    public ICommand AbrirCamionesCommand { get; }
    public ICommand AbrirProductosCommand { get; }
    public ICommand AbrirReporteCargasCommand { get; }
    public ICommand AbrirReporteIngresosCommand { get; }
    public ICommand AbrirReporteSalidasCommand { get; }
    public ICommand CerrarSesionCommand { get; }

    public MenuViewModel(INavegador navegador)
    {
        _navegador = navegador ?? throw new ArgumentNullException(nameof(navegador));

        AbrirIngresosCommand        = Navegar(Pantalla.Ingresos);
        AbrirSalidasCommand         = Navegar(Pantalla.Salidas);
        AbrirConductoresCommand     = Navegar(Pantalla.Conductores);
        AbrirTransportistasCommand  = Navegar(Pantalla.Transportistas);
        AbrirCamionesCommand        = Navegar(Pantalla.Camiones);
        AbrirProductosCommand       = Navegar(Pantalla.Productos);
        AbrirReporteCargasCommand   = Navegar(Pantalla.ReporteCargas);
        AbrirReporteIngresosCommand = Navegar(Pantalla.ReporteIngresos);
        AbrirReporteSalidasCommand  = Navegar(Pantalla.ReporteSalidas);

        CerrarSesionCommand = new RelayCommand(_ => _navegador.CerrarSesion());

        MensajeEstado = $"Sesión iniciada como {NombreUsuario}.";
    }

    /// <summary>
    /// Fabrica de comandos: abre la pantalla y, al volver, refresca los
    /// indicadores porque el usuario pudo haber registrado movimientos.
    /// </summary>
    private ICommand Navegar(Pantalla destino) => new RelayCommand(_ =>
    {
        _navegador.Abrir(destino);
        RefrescarIndicadores();
    });

    /// <summary>
    /// Los indicadores son propiedades calculadas: nadie las notifica
    /// sola, hay que avisarlas a mano cuando los datos cambian.
    /// </summary>
    public void RefrescarIndicadores()
    {
        OnPropertyChanged(nameof(TotalIngresos));
        OnPropertyChanged(nameof(TotalSalidas));
        OnPropertyChanged(nameof(TotalPendientes));
        OnPropertyChanged(nameof(TotalConductores));
        OnPropertyChanged(nameof(TotalCamiones));
        OnPropertyChanged(nameof(TotalProductos));
        OnPropertyChanged(nameof(PesoNetoAcumulado));
        MensajeEstado = $"Actualizado {DateTime.Now:HH:mm:ss}";
    }
}
