using AgroCaja.Intercambio;
using Microsoft.AspNetCore.Mvc;

namespace AgroCaja.Api.Infraestructura;

// Traduce el ResultadoOperacion al código HTTP correcto, en un solo lugar.
public static class RespuestaHttp
{
    public static IActionResult ARespuesta<T>(this ControllerBase controlador, ResultadoOperacion<T> resultado)
        => resultado.Error switch
        {
            TipoError.Ninguno => controlador.Ok(resultado),
            TipoError.NoEncontrado => controlador.NotFound(resultado),
            TipoError.Conflicto => controlador.Conflict(resultado),
            TipoError.NoAutorizado => controlador.Unauthorized(resultado),
            _ => controlador.BadRequest(resultado)
        };
}
