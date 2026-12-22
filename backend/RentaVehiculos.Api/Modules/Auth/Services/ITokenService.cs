using RentaVehiculos.Api.Modules.Usuarios.Entities;

namespace RentaVehiculos.Api.Modules.Auth.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiraEn) GenerarToken(Usuario usuario);
}
