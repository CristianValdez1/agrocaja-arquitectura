using AgroCaja.Api.Infraestructura;
using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Seguridad;
using AgroCaja.Negocio.Interfaces;
using AgroCaja.Negocio.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroCaja.Api.Controllers;

// Entrar, renovar la sesión y salir.
// El token corto viaja en el JSON; el de refresco, en una cookie HttpOnly.
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private const string Cookie = "agrocaja_refresh";
    private readonly IAutenticacion _autenticacion;

    public AuthController(IAutenticacion autenticacion)
    {
        _autenticacion = autenticacion;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
        => Responder(await _autenticacion.IniciarSesionAsync(dto));

    [HttpPost("refrescar")]
    public async Task<IActionResult> Refrescar()
        => Responder(await _autenticacion.RefrescarAsync(Request.Cookies[Cookie] ?? ""));

    [HttpPost("salir")]
    public async Task<IActionResult> Salir()
    {
        await _autenticacion.CerrarSesionAsync(Request.Cookies[Cookie] ?? "");
        Response.Cookies.Delete(Cookie, OpcionesCookie(DateTime.UtcNow));
        return NoContent();
    }

    // Guarda el refresco en la cookie y devuelve solo la sesión (sin el refresco).
    private IActionResult Responder(ResultadoOperacion<SesionCreada> resultado)
    {
        if (!resultado.Exito)
            return this.ARespuesta(ResultadoOperacion<SesionDto>.Fallo(resultado.Mensaje, resultado.Error));

        var creada = resultado.Datos!;
        Response.Cookies.Append(Cookie, creada.RefreshToken, OpcionesCookie(creada.RefreshExpira));
        return Ok(ResultadoOperacion<SesionDto>.Ok(creada.Sesion, resultado.Mensaje));
    }

    // HttpOnly: JavaScript no la puede leer. Strict: el navegador no la manda desde otros sitios.
    private CookieOptions OpcionesCookie(DateTime expira) => new()
    {
        HttpOnly = true,
        Secure = Request.IsHttps,
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth",
        Expires = expira
    };
}
