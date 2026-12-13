using AgroCaja.Datos.Contexto;
using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AgroCaja.Datos.Repositorios;

// Cumple ICategoriaRepositorio usando EF Core. Solo lee y guarda: no decide reglas.
public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly AppDbContext _contexto;

    public CategoriaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Categoria>> ListarAsync()
        => _contexto.Categorias.OrderBy(c => c.Nombre).ToListAsync();

    public Task<Categoria?> ObtenerAsync(int id)
        => _contexto.Categorias.FirstOrDefaultAsync(c => c.Id == id);

    // ToLower() se traduce a lower() en PostgreSQL: "abonos" y "ABONOS" cuentan como iguales,
    // igual que el índice único de la tabla.
    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
    {
        var buscado = nombre.ToLower();
        return _contexto.Categorias.AnyAsync(c => c.Nombre.ToLower() == buscado
                                               && (excluirId == null || c.Id != excluirId));
    }

    public async Task AgregarAsync(Categoria categoria)
        => await _contexto.Categorias.AddAsync(categoria);

    public async Task<bool> GuardarCambiosAsync()
    {
        try
        {
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Dos personas guardaron el mismo nombre a la vez: la base lo frenó con el índice único.
            _contexto.ChangeTracker.Clear();
            return false;
        }
    }
}
