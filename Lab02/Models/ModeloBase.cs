using Lab02.Common;

namespace Lab02.Models;

/// <summary>
/// Base de toda entidad del dominio. Aporta identidad (Id) y, al
/// heredar de NotificadorBase, notificación de cambios: por eso las
/// grillas de este proyecto SI reflejan la edición de una fila
/// (el demo no podia porque su modelo era un POCO plano).
/// </summary>
public abstract class ModeloBase : NotificadorBase
{
    private static int _siguienteId = 1;

    protected ModeloBase() => Id = _siguienteId++;

    public int Id { get; }

    /// <summary>Texto con el que la entidad se muestra en combos y listas.</summary>
    public abstract string Descripcion { get; }

    public override string ToString() => Descripcion;
}
