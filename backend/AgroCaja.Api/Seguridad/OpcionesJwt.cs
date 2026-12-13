namespace AgroCaja.Api.Seguridad;

// Sección "Jwt" de la configuración. La Clave va en secretos de usuario o variables de entorno,
// nunca en appsettings.json.
public class OpcionesJwt
{
    public string Emisor { get; set; } = "AgroCaja";
    public string Audiencia { get; set; } = "AgroCaja";
    public string Clave { get; set; } = "";
    public int MinutosToken { get; set; } = 15;
    public int DiasRefresh { get; set; } = 7;
}
