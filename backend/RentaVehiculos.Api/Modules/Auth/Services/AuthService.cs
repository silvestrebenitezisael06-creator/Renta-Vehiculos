using Microsoft.EntityFrameworkCore;
using RentaVehiculos.Api.Infrastructure.Data;
using RentaVehiculos.Api.Modules.Usuarios.Entities;

namespace RentaVehiculos.Api.Modules.Auth.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    public AuthService(AppDbContext db) => _db = db;

    public async Task<Usuario?> ValidarCredencialesAsync(string email, string password)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios
            .FirstOrDefaultAsync(u => u.Email == emailNormalizado && u.Activo);

        // Mismo resultado (null) si el usuario no existe o la contraseña es incorrecta:
        // así no revelamos cuál de los dos datos falló.
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
            return null;

        return usuario;
    }

    public Task<Usuario?> ObtenerPorIdAsync(int id) =>
        _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && u.Activo);
}
