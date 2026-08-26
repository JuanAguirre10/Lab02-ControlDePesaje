using System.Windows;

namespace Lab02.Views;

/// <summary>
/// Mantenimiento de conductores. Reúne el registro y el listado que
/// pide la guía; el botón "Ver listado" abre además la ventana de
/// consulta en solo lectura.
/// </summary>
public partial class ConductoresWindow : Window
{
    public ConductoresWindow() => InitializeComponent();

    private void VerListado_Click(object sender, RoutedEventArgs e)
    {
        var lista = new ListaConductoresWindow { Owner = this };
        lista.ShowDialog();
    }
}
