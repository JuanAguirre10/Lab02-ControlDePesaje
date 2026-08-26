using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using Lab02.Common;
using Lab02.Models;

namespace Lab02.ViewModels;

/// <summary>
/// Plantilla genérica para las cuatro pantallas de mantenimiento
/// (Conductores, Transportistas, Camiones y Productos).
///
/// Concentra todo lo que esas pantallas comparten -alta, edición, baja,
/// busqueda y selección- y deja como abstractos solo los cuatro puntos
/// que cambian entre una entidad y otra. Cada mantenimiento concreto
/// termina siendo unas pocas lineas.
/// </summary>
public abstract class MantenimientoViewModel<T> : ViewModelBase where T : ModeloBase
{
    private T? _seleccionado;
    private string _busqueda = string.Empty;

    public ObservableCollection<T> Items { get; }

    /// <summary>Vista filtrable; es a esto a lo que se enlaza la grilla.</summary>
    public ICollectionView Vista { get; }

    public ICommand AgregarCommand { get; }
    public ICommand ActualizarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand LimpiarCommand { get; }

    public int Total => Items.Count;
    public int Mostrados => Vista.Cast<object>().Count();

    protected MantenimientoViewModel(ObservableCollection<T> origen)
    {
        Items = origen;
        Vista = CollectionViewSource.GetDefaultView(Items);
        Vista.Filter = obj => obj is T item &&
            (string.IsNullOrWhiteSpace(Busqueda) || CoincideBusqueda(item, Busqueda.Trim()));

        AgregarCommand    = new RelayCommand(_ => Agregar(),    _ => FormularioValido());
        ActualizarCommand = new RelayCommand(_ => Actualizar(), _ => Seleccionado is not null && FormularioValido());
        EliminarCommand   = new RelayCommand(_ => Eliminar(),   _ => Seleccionado is not null);
        LimpiarCommand    = new RelayCommand(_ => Limpiar());

        MensajeEstado = $"{Total} registro(s) cargado(s).";
    }

    /// <summary>Fila elegida en la grilla; al cambiar, llena el formulario.</summary>
    public T? Seleccionado
    {
        get => _seleccionado;
        set
        {
            if (!SetProperty(ref _seleccionado, value)) return;
            if (value is not null) CargarFormulario(value);
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public string Busqueda
    {
        get => _busqueda;
        set
        {
            if (!SetProperty(ref _busqueda, value)) return;
            Vista.Refresh();
            OnPropertyChanged(nameof(Mostrados));
        }
    }

    // --- Puntos que cada mantenimiento concreto define --------------

    /// <summary>Crea una entidad nueva con lo que hay en el formulario.</summary>
    protected abstract T Construir();

    /// <summary>Copia el formulario sobre una entidad existente.</summary>
    protected abstract void VolcarSobre(T destino);

    /// <summary>Lleva la entidad seleccionada al formulario.</summary>
    protected abstract void CargarFormulario(T origen);

    /// <summary>Deja el formulario en blanco.</summary>
    protected abstract void LimpiarCampos();

    /// <summary>Reglas mínimas para habilitar Agregar/Actualizar.</summary>
    protected abstract bool FormularioValido();

    /// <summary>Criterio del cuadro de búsqueda.</summary>
    protected abstract bool CoincideBusqueda(T item, string texto);

    // --- Operaciones comunes ----------------------------------------

    private void Agregar()
    {
        var nuevo = Construir();
        Items.Add(nuevo);
        MensajeEstado = $"Registrado: {nuevo.Descripcion}";
        Limpiar();
        Refrescar();
    }

    private void Actualizar()
    {
        if (Seleccionado is null) return;
        VolcarSobre(Seleccionado);
        Vista.Refresh();
        MensajeEstado = $"Actualizado: {Seleccionado.Descripcion}";
        Refrescar();
    }

    private void Eliminar()
    {
        if (Seleccionado is null) return;
        var descripcion = Seleccionado.Descripcion;
        Items.Remove(Seleccionado);
        Seleccionado = null;
        LimpiarCampos();
        MensajeEstado = $"Eliminado: {descripcion}";
        Refrescar();
    }

    private void Limpiar()
    {
        Seleccionado = null;
        LimpiarCampos();
    }

    /// <summary>
    /// Total y Mostrados son propiedades calculadas y no se enteran solas
    /// de que la coleccion cambio: hay que notificarlas explicitamente.
    /// </summary>
    protected void Refrescar()
    {
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(Mostrados));
    }
}
