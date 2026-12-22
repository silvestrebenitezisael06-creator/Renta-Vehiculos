using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Clientes.Entities;
using RentaVehiculos.Api.Modules.Vehiculos.Entities;

namespace RentaVehiculos.Api.Modules.Reservas.Entities;

public class Reserva
{
    public int Id { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    /// <summary>Precio por día vigente al momento de reservar (histórico).</summary>
    public decimal PrecioPorDia { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = EstadoReserva.Activa;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int VehiculoId { get; set; }
    public Vehiculo Vehiculo { get; set; } = null!;
}
