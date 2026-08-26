using System.Windows;
using Lab02.Services;
using Lab02.ViewModels;

namespace Lab02.Views;

/// <summary>
/// Menú principal. El DataContext se arma aquí y no en XAML porque el
/// ViewModel recibe el navegador por constructor (inyección de
/// dependencias); el navegador necesita una referencia a esta ventana
/// para usarla como propietaria de los dialogos.
/// </summary>
public partial class MenuWindow : Window
{
    public MenuWindow()
    {
        InitializeComponent();
        DataContext = new MenuViewModel(new NavegadorWpf(this));
    }
}
