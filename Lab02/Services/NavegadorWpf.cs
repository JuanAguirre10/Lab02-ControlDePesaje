using System.Windows;
using Lab02.Views;

namespace Lab02.Services;

/// <summary>
/// Implementacion concreta de INavegador. Es la única clase de la capa
/// de servicios que conoce las ventanas: si mañana se cambia la
/// tecnología de interfaz, solo se reescribe este archivo.
/// </summary>
public class NavegadorWpf : INavegador
{
    private readonly Window _propietario;

    public NavegadorWpf(Window propietario) => _propietario = propietario;

    public void Abrir(Pantalla pantalla)
    {
        Window ventana = pantalla switch
        {
            Pantalla.Ingresos        => new IngresoWindow(),
            Pantalla.Salidas         => new SalidaWindow(),
            Pantalla.Conductores     => new ConductoresWindow(),
            Pantalla.Transportistas  => new TransportistasWindow(),
            Pantalla.Camiones        => new CamionesWindow(),
            Pantalla.Productos       => new ProductosWindow(),
            Pantalla.ReporteCargas   => new ReporteCargasWindow(),
            Pantalla.ReporteIngresos => new ReporteIngresosWindow(),
            Pantalla.ReporteSalidas  => new ReporteSalidasWindow(),
            _ => throw new ArgumentOutOfRangeException(nameof(pantalla))
        };

        ventana.Owner = _propietario;
        ventana.ShowDialog();
    }

    public void CerrarSesion()
    {
        Repositorio.Instancia.UsuarioActual = null;
        var login = new LoginWindow();
        login.Show();
        _propietario.Close();
    }
}
