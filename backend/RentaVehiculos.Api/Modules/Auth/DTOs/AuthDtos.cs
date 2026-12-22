using System.ComponentModel.DataAnnotations;

namespace RentaVehiculos.Api.Modules.Auth.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}

public record UsuarioResponse(int Id, string NombreCompleto, string Email, string Rol);
