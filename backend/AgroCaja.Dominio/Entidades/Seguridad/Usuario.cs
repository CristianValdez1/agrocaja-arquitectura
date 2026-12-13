namespace AgroCaja.Dominio.Entidades;

// Persona que entra al sistema (administrador o cajero).
public class Usuario
{
    // Después de 5 claves malas, la cuenta se bloquea 15 minutos.
    public const int MaximoIntentos = 5;
    public static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(15);

    public int Id { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string NombreCompleto { get; set; } = "";

    // Nunca se guarda la clave: solo su hash.
    public string ClaveHash { get; set; } = "";

    // "Admin" o "Cajero" (ver Roles).
    public string Rol { get; set; } = Roles.Cajero;
    public bool Activo { get; set; } = true;

    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }

    // Sesión larga: el token de refresco se guarda como hash, igual que la clave.
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpira { get; set; }

    public bool EstaBloqueado(DateTime ahora) => BloqueadoHasta is not null && BloqueadoHasta > ahora;

    public void RegistrarIntentoFallido(DateTime ahora)
    {
        IntentosFallidos++;
        if (IntentosFallidos >= MaximoIntentos)
        {
            BloqueadoHasta = ahora.Add(TiempoBloqueo);
            IntentosFallidos = 0;
        }
    }

    public void RegistrarIngresoCorrecto()
    {
        IntentosFallidos = 0;
        BloqueadoHasta = null;
    }
}
