using Lab02.Common;
using Lab02.Services;

namespace Lab02.ViewModels;

/// <summary>
/// Base comun de todos los ViewModels. Hereda la notificación de
/// NotificadorBase y expone el repositorio compartido y un mensaje de
/// estado, que son las dos cosas que absolutamente toda pantalla usa.
/// </summary>
public abstract class ViewModelBase : NotificadorBase
{
    private string _mensajeEstado = string.Empty;

    /// <summary>Acceso al almacen único de datos.</summary>
    protected Repositorio Datos => Repositorio.Instancia;

    /// <summary>Texto que la ventana muestra en su barra inferior.</summary>
    public string MensajeEstado
    {
        get => _mensajeEstado;
        set => SetProperty(ref _mensajeEstado, value);
    }

    /// <summary>Titulo que cada pantalla concreta define.</summary>
    public abstract string Titulo { get; }
}
