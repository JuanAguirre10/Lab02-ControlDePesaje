using System.Windows.Input;
using Lab02.Common;
using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Valida credenciales. No abre ventanas: avisa con un evento y es la
/// vista quien navega, de modo que la lógica no depende de WPF.
/// </summary>
public class LoginViewModel : ViewModelBase
{
    private string _usuario = string.Empty;
    private string _clave = string.Empty;
    private string _error = string.Empty;
    private bool _hayError;

    public override string Titulo => "Acceso al sistema";

    public string Usuario
    {
        get => _usuario;
        set { if (SetProperty(ref _usuario, value)) LimpiarError(); }
    }

    /// <summary>
    /// PasswordBox no permite enlazar Password por seguridad, así que la
    /// vista empuja el valor aquí desde su evento PasswordChanged.
    /// </summary>
    public string Clave
    {
        get => _clave;
        set { if (SetProperty(ref _clave, value)) LimpiarError(); }
    }

    public string Error
    {
        get => _error;
        private set => SetProperty(ref _error, value);
    }

    public bool HayError
    {
        get => _hayError;
        private set => SetProperty(ref _hayError, value);
    }

    public ICommand IngresarCommand { get; }
    public ICommand SalirCommand { get; }

    /// <summary>Se dispara solo cuando las credenciales son correctas.</summary>
    public event EventHandler<Usuario>? AccesoConcedido;

    /// <summary>Lo maneja la vista para cerrar la aplicación.</summary>
    public event EventHandler? SalidaSolicitada;

    public LoginViewModel()
    {
        IngresarCommand = new RelayCommand(_ => Ingresar(), _ => PuedeIngresar());
        SalirCommand = new RelayCommand(_ => SalidaSolicitada?.Invoke(this, EventArgs.Empty));
        MensajeEstado = "Ingrese sus credenciales para continuar.";
    }

    private bool PuedeIngresar()
        => !string.IsNullOrWhiteSpace(Usuario) && !string.IsNullOrWhiteSpace(Clave);

    private void LimpiarError()
    {
        if (!HayError) return;
        HayError = false;
        Error = string.Empty;
    }

    private void Ingresar()
    {
        var encontrado = Datos.Autenticar(Usuario, Clave);

        if (encontrado is null)
        {
            HayError = true;
            Error = "Usuario o contraseña incorrectos.";
            MensajeEstado = "Acceso denegado.";
            // Ojo: no se limpia Clave aquí. Su setter llama a LimpiarError(),
            // que apagaría el mensaje que se acaba de encender, y además
            // dejaría el PasswordBox con texto pero el comando deshabilitado.
            // El aviso se borra solo cuando el usuario corrige lo que escribió.
            return;
        }

        Datos.UsuarioActual = encontrado;
        MensajeEstado = $"Bienvenido, {encontrado.NombreCompleto}.";
        AccesoConcedido?.Invoke(this, encontrado);
    }
}
