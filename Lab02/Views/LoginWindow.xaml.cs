using System.Windows;
using Lab02.ViewModels;

namespace Lab02.Views;

/// <summary>
/// Ventana de acceso. El único código aquí es el que WPF obliga a
/// escribir: PasswordBox no permite enlazar Password por seguridad, y
/// abrir la ventana siguiente es responsabilidad de la vista.
/// </summary>
public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        if (DataContext is LoginViewModel vm)
        {
            vm.AccesoConcedido += (_, _) => AbrirMenu();
            vm.SalidaSolicitada += (_, _) => Close();
        }

        Loaded += (_, _) => CajaUsuario.Focus();
    }

    private void CajaClave_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Clave = CajaClave.Password;
    }

    private void AbrirMenu()
    {
        var menu = new MenuWindow();
        menu.Show();
        Close();
    }
}
