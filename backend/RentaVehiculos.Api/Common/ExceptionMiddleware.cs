using Microsoft.EntityFrameworkCore;

namespace RentaVehiculos.Api.Common;

/// <summary>
/// Manejo centralizado de errores: convierte las excepciones en respuestas JSON { mensaje }
/// con el código HTTP adecuado, para que el frontend siempre reciba un formato uniforme.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (NoEncontradoException ex) { await Escribir(ctx, StatusCodes.Status404NotFound, ex.Message); }
        catch (ReglaNegocioException ex) { await Escribir(ctx, StatusCodes.Status400BadRequest, ex.Message); }
        catch (ConflictoException ex) { await Escribir(ctx, StatusCodes.Status409Conflict, ex.Message); }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar en la base de datos");
            await Escribir(ctx, StatusCodes.Status409Conflict,
                "No se pudo guardar el registro: entra en conflicto con datos existentes.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await Escribir(ctx, StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado en el servidor.");
        }
    }

    private static Task Escribir(HttpContext ctx, int status, string mensaje)
    {
        if (ctx.Response.HasStarted) return Task.CompletedTask;
        ctx.Response.StatusCode = status;
        return ctx.Response.WriteAsJsonAsync(new { mensaje });
    }
}
