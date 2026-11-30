using AbarrotesHogar.Dtos;
using AbarrotesHogar.Excepciones;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesHogar.Middlewares;

public class ManejoErroresMiddleware(RequestDelegate siguiente, ILogger<ManejoErroresMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await siguiente(contexto);
        }
        catch (Exception ex)
        {
            await ResponderErrorAsync(contexto, ex);
        }
    }

    private async Task ResponderErrorAsync(HttpContext contexto, Exception ex)
    {
        int status;
        string mensaje;

        if (ex is RecursoNoEncontradoException)
        {
            status = 404;
            mensaje = ex.Message;
        }
        else if (ex is ConflictoException)
        {
            status = 409;
            mensaje = ex.Message;
        }
        else if (ex is ArgumentException)
        {
            status = 400;
            mensaje = ex.Message;
        }
        else if (ex is UnauthorizedAccessException)
        {
            status = 401;
            mensaje = ex.Message;
        }
        else if (ex is DbUpdateException or SqlException)
        {
            status = 500;
            mensaje = "No se pudo completar la operación en la base de datos. Intente nuevamente.";
            logger.LogError(ex, "Error de base de datos");
        }
        else
        {
            status = 500;
            mensaje = "Ocurrió un error inesperado. Intente nuevamente.";
            logger.LogError(ex, "Error no controlado");
        }

        ErrorResponse respuesta = new(status, mensaje);
        contexto.Response.StatusCode = status;
        await contexto.Response.WriteAsJsonAsync(respuesta);
    }
}