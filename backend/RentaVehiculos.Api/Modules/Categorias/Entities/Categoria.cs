using RentaVehiculos.Api.Modules.Vehiculos.Entities;

namespace RentaVehiculos.Api.Modules.Categorias.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
