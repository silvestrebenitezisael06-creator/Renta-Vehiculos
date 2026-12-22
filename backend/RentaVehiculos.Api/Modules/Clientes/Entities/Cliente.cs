using RentaVehiculos.Api.Modules.Reservas.Entities;

namespace RentaVehiculos.Api.Modules.Clientes.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string LicenciaConducir { get; set; } = string.Empty;
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
