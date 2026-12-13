using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AgroCaja.Api.Seguridad;

// Cumple IGeneradorToken: firma el JWT y crea el token de refresco.
public class GeneradorToken : IGeneradorToken
{
    private readonly OpcionesJwt _opciones;

    public GeneradorToken(IOptions<OpcionesJwt> opciones)
    {
        _opciones = opciones.Value;
    }

    public (string token, DateTime expira) CrearToken(Usuario usuario, IEnumerable<string> permisos)
    {
        var expira = DateTime.UtcNow.AddMinutes(_opciones.MinutosToken);

        // Los "claims" son los datos que viajan dentro del token: quién es y qué puede hacer.
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
            new(ClaimTypes.Role, usuario.Rol)
        };
        claims.AddRange(permisos.Select(p => new Claim("permiso", p)));

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.Clave));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _opciones.Emisor,
            Audience = _opciones.Audiencia,
            Expires = expira,
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expira);
    }

    public (string token, DateTime expira) CrearRefreshToken()
    {
        // 64 bytes aleatorios: imposible de adivinar.
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        return (token, DateTime.UtcNow.AddDays(_opciones.DiasRefresh));
    }

    // SHA-256: en la base se guarda el hash, así un robo de la base no sirve para entrar.
    public string Hash(string valor)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(valor)));
}
