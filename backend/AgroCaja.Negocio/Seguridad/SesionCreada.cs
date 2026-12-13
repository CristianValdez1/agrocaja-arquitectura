using AgroCaja.Intercambio.Dtos.Seguridad;

namespace AgroCaja.Negocio.Seguridad;

// Resultado interno de entrar o refrescar: la sesión para el frontend
// y el token de refresco, que la Api guarda en una cookie (no viaja en el JSON).
public class SesionCreada
{
    public SesionDto Sesion { get; set; } = new();
    public string RefreshToken { get; set; } = "";
    public DateTime RefreshExpira { get; set; }
}
