using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Seguridad;
using AgroCaja.Negocio.Seguridad;

namespace AgroCaja.Negocio.Interfaces;

// Entrar, renovar la sesión y salir.
public interface IAutenticacion
{
    Task<ResultadoOperacion<SesionCreada>> IniciarSesionAsync(LoginDto dto);
    Task<ResultadoOperacion<SesionCreada>> RefrescarAsync(string refreshToken);
    Task CerrarSesionAsync(string refreshToken);
}
