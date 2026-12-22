using RentaVehiculos.Api.Modules.Usuarios.Entities;

namespace RentaVehiculos.Api.Modules.Auth.Services;

public interface IAuthService
{
    Task<Usuario?> ValidarCredencialesAsync(string email, string password);
    Task<Usuario?> ObtenerPorIdAsync(int id);
}
