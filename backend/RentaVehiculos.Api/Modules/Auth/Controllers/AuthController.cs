using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Auth.DTOs;
using RentaVehiculos.Api.Modules.Auth.Services;

namespace RentaVehiculos.Api.Modules.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ITokenService _tokens;

    public AuthController(IAuthService auth, ITokenService tokens)
    {
        _auth = auth;
        _tokens = tokens;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<UsuarioResponse>> Login(LoginRequest request)
    {
        var usuario = await _auth.ValidarCredencialesAsync(request.Email, request.Password);
        if (usuario is null)
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var (token, expira) = _tokens.GenerarToken(usuario);

        // El JWT viaja en una cookie HttpOnly: JavaScript no puede leerla (protege contra XSS).
        Response.Cookies.Append(CookieNames.AccessToken, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = expira,
            Path = "/"
        });

        return Ok(new UsuarioResponse(usuario.Id, usuario.NombreCompleto, usuario.Email, usuario.Rol));
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(CookieNames.AccessToken, new CookieOptions { Path = "/" });
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UsuarioResponse>> Me()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var usuario = await _auth.ObtenerPorIdAsync(id);
        if (usuario is null) return Unauthorized();

        return Ok(new UsuarioResponse(usuario.Id, usuario.NombreCompleto, usuario.Email, usuario.Rol));
    }
}
