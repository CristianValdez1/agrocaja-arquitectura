namespace AgroCaja.Intercambio.Dtos.Seguridad;

// Lo que recibe el frontend al entrar: el token corto y qué puede hacer el usuario.
// El token de refresco NO viaja aquí: va en una cookie HttpOnly que JavaScript no puede leer.
public class SesionDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiraEn { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Rol { get; set; } = "";
    public List<string> Permisos { get; set; } = [];
}
