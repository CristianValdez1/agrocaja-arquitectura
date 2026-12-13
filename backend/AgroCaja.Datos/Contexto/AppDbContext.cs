using AgroCaja.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace AgroCaja.Datos.Contexto;

// La conexión con PostgreSQL: dice qué tablas existen.
// Cómo es cada tabla está en la carpeta Configuraciones.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
