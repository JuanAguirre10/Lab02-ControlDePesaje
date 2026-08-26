using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab02.Common;

/// <summary>
/// Raíz de la jerarquía de notificación. La heredan tanto los modelos
/// como los ViewModels, así que la mecánica de INotifyPropertyChanged
/// se escribe una sola vez en todo el proyecto (principio DRY).
/// </summary>
public abstract class NotificadorBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Asigna el campo solo si el valor cambio y avisa a la vista.
    /// Devuelve true cuando hubo cambio real.
    /// </summary>
    protected bool SetProperty<T>(ref T campo, T valor, [CallerMemberName] string? propiedad = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
        campo = valor;
        OnPropertyChanged(propiedad);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propiedad = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
}
