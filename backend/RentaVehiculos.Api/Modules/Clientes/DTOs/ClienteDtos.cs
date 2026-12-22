using System.ComponentModel.DataAnnotations;

namespace RentaVehiculos.Api.Modules.Clientes.DTOs;

public class ClienteRequest
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [RegularExpression(@"^\d{3}-\d{7}-\d$", ErrorMessage = "La cédula debe tener el formato 000-0000000-0.")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^[\d\s\-\+\(\)]{7,20}$", ErrorMessage = "El teléfono no es válido.")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La licencia de conducir es obligatoria.")]
    [StringLength(30, ErrorMessage = "La licencia no puede superar los 30 caracteres.")]
    public string LicenciaConducir { get; set; } = string.Empty;
}

public record ClienteResponse(int Id, string NombreCompleto, string Cedula, string Telefono, string Email, string LicenciaConducir);
