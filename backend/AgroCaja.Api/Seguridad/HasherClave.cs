using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AgroCaja.Api.Seguridad;

// Cumple IHasherClave con el hasher de ASP.NET Core Identity (PBKDF2 con sal).
public class HasherClave : IHasherClave
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Hashear(string clave) => _hasher.HashPassword(null!, clave);

    public bool Verificar(string hash, string clave)
        => _hasher.VerifyHashedPassword(null!, hash, clave) != PasswordVerificationResult.Failed;
}
