using System.Collections.ObjectModel;
using System.Windows.Input;
using Lab02.Common;

namespace Lab02.ViewModels;

/// <summary>Una fila del resumen de cargas, agrupada por producto.</summary>
public class ResumenCarga
{
    public string Producto { get; init; } = string.Empty;
    public int Operaciones { get; init; }
    public double PesoNetoTotal { get; init; }
    public double PesoPromedio { get; init; }
    public double MayorCarga { get; init; }
}

/// <summary>
/// Reporte de cargas: consolida las salidas por producto para mostrar
/// cuanto se movio realmente. Se apoya en PesoNeto, que la clase Salida
/// calcula a partir de los dos pesajes.
/// </summary>
public class ReporteCargasViewModel : ViewModelBase
{
    public override string Titulo => "Reporte de cargas";

    public ObservableCollection<ResumenCarga> Resumen { get; } = new();

    public ICommand RecalcularCommand { get; }

    public ReporteCargasViewModel()
    {
        RecalcularCommand = new RelayCommand(_ => Calcular());
        Calcular();
    }

    public int TotalOperaciones => Resumen.Sum(r => r.Operaciones);
    public double TotalNeto => Resumen.Sum(r => r.PesoNetoTotal);
    public int ProductosMovidos => Resumen.Count;

    private void Calcular()
    {
        Resumen.Clear();

        var grupos = Datos.Salidas
            .GroupBy(s => string.IsNullOrWhiteSpace(s.Producto) ? "(sin producto)" : s.Producto)
            .OrderByDescending(g => g.Sum(s => s.PesoNeto));

        foreach (var g in grupos)
        {
            Resumen.Add(new ResumenCarga
            {
                Producto = g.Key,
                Operaciones = g.Count(),
                PesoNetoTotal = g.Sum(s => s.PesoNeto),
                PesoPromedio = g.Average(s => s.PesoNeto),
                MayorCarga = g.Max(s => s.PesoNeto)
            });
        }

        OnPropertyChanged(nameof(TotalOperaciones));
        OnPropertyChanged(nameof(TotalNeto));
        OnPropertyChanged(nameof(ProductosMovidos));
        MensajeEstado = $"{ProductosMovidos} producto(s) - {TotalNeto:N0} kg netos.";
    }
}
