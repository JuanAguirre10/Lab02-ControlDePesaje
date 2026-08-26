using System.Windows.Input;

namespace Lab02.Common;

/// <summary>
/// Implementacion genérica de ICommand: empaqueta la accion a ejecutar
/// y la condicion que decide si el botón esta habilitado.
/// Se engancha a CommandManager.RequerySuggested para que WPF reevalúe
/// CanExecute automáticamente tras cada interaccion del usuario.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action<object?> _ejecutar;
    private readonly Func<object?, bool>? _puedeEjecutar;

    public RelayCommand(Action<object?> ejecutar, Func<object?, bool>? puedeEjecutar = null)
    {
        _ejecutar = ejecutar ?? throw new ArgumentNullException(nameof(ejecutar));
        _puedeEjecutar = puedeEjecutar;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parametro) => _puedeEjecutar?.Invoke(parametro) ?? true;

    public void Execute(object? parametro) => _ejecutar(parametro);
}
