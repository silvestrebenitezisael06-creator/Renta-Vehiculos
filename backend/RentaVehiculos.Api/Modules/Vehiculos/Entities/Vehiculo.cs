using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Categorias.Entities;
using RentaVehiculos.Api.Modules.Reservas.Entities;

namespace RentaVehiculos.Api.Modules.Vehiculos.Entities;

public class Vehiculo
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal PrecioPorDia { get; set; }
    public string Estado { get; set; } = EstadoVehiculo.Disponible;

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
