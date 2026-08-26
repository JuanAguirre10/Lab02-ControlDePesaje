using System.Collections.ObjectModel;
using Lab02.Models;

namespace Lab02.Services;

/// <summary>
/// Almacen único en memoria, compartido por todas las ventanas.
///
/// Es la pieza que el demo no tenía: allí la coleccion vivía dentro del
/// ViewModel de la única ventana. Aquí hay varias ventanas y lo que se
/// registra en Mantenimientos tiene que verse en Operaciones y en
/// Reportes, así que los datos viven fuera de los ViewModels.
///
/// Patron Singleton: una sola instancia para toda la aplicación.
/// </summary>
public sealed class Repositorio
{
    private static readonly Lazy<Repositorio> _instancia = new(() => new Repositorio());

    public static Repositorio Instancia => _instancia.Value;

    public ObservableCollection<Usuario> Usuarios { get; } = new();
    public ObservableCollection<Conductor> Conductores { get; } = new();
    public ObservableCollection<Transportista> Transportistas { get; } = new();
    public ObservableCollection<Camion> Camiones { get; } = new();
    public ObservableCollection<Producto> Productos { get; } = new();
    public ObservableCollection<Ingreso> Ingresos { get; } = new();
    public ObservableCollection<Salida> Salidas { get; } = new();

    /// <summary>Catálogos fijos que alimentan los combos de la interfaz.</summary>
    public string[] TiposDocumento { get; } = { "Guía de Remisión", "Factura", "Boleta", "Orden de Compra" };
    public string[] Turnos { get; } = { "Mañana", "Tarde", "Noche" };

    /// <summary>Usuario que inicio sesión. Lo escribe el login y lo lee el menu.</summary>
    public Usuario? UsuarioActual { get; set; }

    private Repositorio() => CargarDatosBase();

    /// <summary>
    /// Datos base para que el sistema se pueda revisar sin tener que
    /// capturar nada a mano.
    /// </summary>
    private void CargarDatosBase()
    {
        Usuarios.Add(new Usuario { NombreUsuario = "admin", Clave = "admin123", NombreCompleto = "Juan Aguirre", Rol = "Administrador" });
        Usuarios.Add(new Usuario { NombreUsuario = "operador", Clave = "oper123", NombreCompleto = "Lucía Fernández", Rol = "Operador" });
        Usuarios.Add(new Usuario { NombreUsuario = "balanza", Clave = "bal123", NombreCompleto = "Marco Salas", Rol = "Balancero" });

        Transportistas.Add(new Transportista { RazonSocial = "Transportes Andinos SAC", Ruc = "20481234567", Telefono = "01-4567890" });
        Transportistas.Add(new Transportista { RazonSocial = "Logística del Sur EIRL", Ruc = "20559876543", Telefono = "01-3216548" });
        Transportistas.Add(new Transportista { RazonSocial = "Carga Pesada Perú SA", Ruc = "20601122334", Telefono = "01-7778899" });
        Transportistas.Add(new Transportista { RazonSocial = "Rutas Norte SRL", Ruc = "20633445566", Telefono = "044-224466" });

        Conductores.Add(new Conductor { Nombre = "Carlos Mendoza", Licencia = "Q-45871236", Transporte = "Transportes Andinos SAC" });
        Conductores.Add(new Conductor { Nombre = "Rosa Palacios", Licencia = "Q-77412589", Transporte = "Logística del Sur EIRL" });
        Conductores.Add(new Conductor { Nombre = "Miguel Huamán", Licencia = "Q-32659874", Transporte = "Carga Pesada Perú SA" });
        Conductores.Add(new Conductor { Nombre = "Elena Vargas", Licencia = "Q-98741023", Transporte = "Rutas Norte SRL" });
        Conductores.Add(new Conductor { Nombre = "Pedro Quiroz", Licencia = "Q-11223344", Transporte = "Transportes Andinos SAC" });
        Conductores.Add(new Conductor { Nombre = "Sofía Aguilar", Licencia = "Q-55667788", Transporte = "Logística del Sur EIRL" });

        Camiones.Add(new Camion { Placa = "V2K-841", Marca = "Volvo", Transporte = "Transportes Andinos SAC", CapacidadKg = 30000 });
        Camiones.Add(new Camion { Placa = "T7B-329", Marca = "Scania", Transporte = "Logística del Sur EIRL", CapacidadKg = 32000 });
        Camiones.Add(new Camion { Placa = "M4C-517", Marca = "Mercedes-Benz", Transporte = "Carga Pesada Perú SA", CapacidadKg = 28000 });
        Camiones.Add(new Camion { Placa = "H9D-602", Marca = "Hino", Transporte = "Rutas Norte SRL", CapacidadKg = 18000 });
        Camiones.Add(new Camion { Placa = "F3E-748", Marca = "Freightliner", Transporte = "Transportes Andinos SAC", CapacidadKg = 35000 });

        Productos.Add(new Producto { Nombre = "Maíz amarillo duro", Unidad = "KG", Detalle = "Granel" });
        Productos.Add(new Producto { Nombre = "Harina de pescado", Unidad = "KG", Detalle = "Sacos de 50 kg" });
        Productos.Add(new Producto { Nombre = "Cemento portland", Unidad = "KG", Detalle = "Bolsas de 42.5 kg" });
        Productos.Add(new Producto { Nombre = "Fertilizante urea", Unidad = "KG", Detalle = "Granel" });
        Productos.Add(new Producto { Nombre = "Azúcar rubia", Unidad = "KG", Detalle = "Sacos de 50 kg" });
        Productos.Add(new Producto { Nombre = "Arroz pilado", Unidad = "KG", Detalle = "Sacos de 49 kg" });

        var hoy = DateTime.Today;
        AgregarIngresoBase("Guía de Remisión", "G001-004512", "V2K-841", "Mañana", "Carlos Mendoza", "Molinos del Centro SA", "Maíz amarillo duro", hoy.AddDays(-6).AddHours(7).AddMinutes(20), 14350);
        AgregarIngresoBase("Factura", "F002-000188", "T7B-329", "Tarde", "Rosa Palacios", "Pesquera Costa Azul", "Harina de pescado", hoy.AddDays(-5).AddHours(14).AddMinutes(45), 15900);
        AgregarIngresoBase("Guía de Remisión", "G001-004530", "M4C-517", "Mañana", "Miguel Huamán", "Constructora Vega SAC", "Cemento portland", hoy.AddDays(-4).AddHours(8).AddMinutes(5), 13780);
        AgregarIngresoBase("Orden de Compra", "OC-2026-0091", "H9D-602", "Noche", "Elena Vargas", "Agroindustrias del Norte", "Fertilizante urea", hoy.AddDays(-3).AddHours(21).AddMinutes(10), 9420);
        AgregarIngresoBase("Guía de Remisión", "G001-004566", "F3E-748", "Mañana", "Pedro Quiroz", "Distribuidora Central", "Azúcar rubia", hoy.AddDays(-2).AddHours(6).AddMinutes(55), 16240);
        AgregarIngresoBase("Boleta", "B003-001204", "T7B-329", "Tarde", "Sofía Aguilar", "Comercial San Martín", "Arroz pilado", hoy.AddDays(-1).AddHours(15).AddMinutes(30), 12110);
        AgregarIngresoBase("Guía de Remisión", "G001-004588", "V2K-841", "Mañana", "Carlos Mendoza", "Molinos del Centro SA", "Maíz amarillo duro", hoy.AddHours(7).AddMinutes(40), 14980);
        AgregarIngresoBase("Factura", "F002-000203", "M4C-517", "Tarde", "Miguel Huamán", "Constructora Vega SAC", "Cemento portland", hoy.AddHours(13).AddMinutes(15), 13320);

        RegistrarSalidaBase(0, hoy.AddDays(-6).AddHours(11).AddMinutes(5), 32400);
        RegistrarSalidaBase(1, hoy.AddDays(-5).AddHours(18).AddMinutes(20), 34150);
        RegistrarSalidaBase(2, hoy.AddDays(-4).AddHours(12).AddMinutes(40), 30260);
        RegistrarSalidaBase(3, hoy.AddDays(-3).AddHours(23).AddMinutes(50), 25980);
        RegistrarSalidaBase(4, hoy.AddDays(-2).AddHours(10).AddMinutes(35), 36700);
    }

    private void AgregarIngresoBase(string tipoDoc, string numDoc, string placa, string turno,
                                    string conductor, string cliente, string producto,
                                    DateTime fecha, double peso)
    {
        Ingresos.Add(new Ingreso
        {
            TipoDocumento = tipoDoc,
            NumeroDocumento = numDoc,
            Placa = placa,
            Turno = turno,
            NombreConductor = conductor,
            NombreCliente = cliente,
            Producto = producto,
            Transporte = TransporteDeConductor(conductor),
            FechaHora = fecha,
            PesoIngreso = peso
        });
    }

    private void RegistrarSalidaBase(int indiceIngreso, DateTime fecha, double pesoSalida)
    {
        if (indiceIngreso >= Ingresos.Count) return;
        var ing = Ingresos[indiceIngreso];
        Salidas.Add(new Salida
        {
            IngresoId = ing.Id,
            TipoDocumento = ing.TipoDocumento,
            NumeroDocumento = ing.NumeroDocumento,
            Placa = ing.Placa,
            Turno = ing.Turno,
            NombreConductor = ing.NombreConductor,
            NombreCliente = ing.NombreCliente,
            Producto = ing.Producto,
            Transporte = ing.Transporte,
            FechaHora = fecha,
            PesoIngresoReferencia = ing.PesoIngreso,
            PesoSalida = pesoSalida
        });
    }

    /// <summary>
    /// Deduce la empresa de transporte a partir del conductor.
    /// Evita pedir el dato dos veces: el conductor ya lo trae.
    /// </summary>
    public string TransporteDeConductor(string nombreConductor)
        => Conductores.FirstOrDefault(c => c.Nombre == nombreConductor)?.Transporte ?? string.Empty;

    /// <summary>Valida credenciales contra la lista de usuarios.</summary>
    public Usuario? Autenticar(string usuario, string clave)
        => Usuarios.FirstOrDefault(u => u.Coincide(usuario, clave));

    /// <summary>Ingresos que todavia no tienen salida registrada.</summary>
    public IEnumerable<Ingreso> IngresosPendientes()
        => Ingresos.Where(i => Salidas.All(s => s.IngresoId != i.Id));
}
