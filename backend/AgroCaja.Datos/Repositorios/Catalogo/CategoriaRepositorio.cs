using AgroCaja.Datos.Contexto;
using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgroCaja.Datos.Repositorios;

// El almacenero: cumple la lista del cajero usando EF Core. No decide nada, solo obedece.

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly AppDbContext _contexto;

    public CategoriaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Categoria>> ListarAsync()
        => _contexto.Categorias.OrderBy(C => C.Nombre).ToListAsync();
    public Task<Categoria?> ObtenerAsync(int id)
        => _contexto.Categorias.FirstOrDefaultAsync (c => c.Id == id);
    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
        => _contexto.Categorias.AnyAsync(c => c.Nombre == nombre && (excluirId == null || c.Id != excluirId));

    public async Task AgregarAsync(Categoria categoria) => await _contexto.Categorias.AddAsync(categoria);

    public Task GuardarCambiosAsync() => _contexto.SaveChangesAsync();
}