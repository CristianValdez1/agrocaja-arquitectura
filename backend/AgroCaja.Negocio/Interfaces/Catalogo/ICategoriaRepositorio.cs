using AgroCaja.Dominio.Entidades;

namespace AgroCaja.Negocio.Interfaces;

// Lo que el servicio necesita de la base de datos. Negocio define la lista y Datos la cumple
// (inversión de dependencias): así Negocio no conoce a EF Core ni a PostgreSQL.
public interface ICategoriaRepositorio
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> ObtenerAsync(int id);

    // Sin importar mayúsculas. excluirId sirve al renombrar: la categoría no choca consigo misma.
    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);

    Task AgregarAsync(Categoria categoria);

    // Devuelve false si la base rechazó el cambio por un nombre repetido
    // (pasa cuando dos personas crean el mismo nombre al mismo tiempo).
    Task<bool> GuardarCambiosAsync();
}
