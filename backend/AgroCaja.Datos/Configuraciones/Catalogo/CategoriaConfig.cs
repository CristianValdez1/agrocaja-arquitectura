using AgroCaja.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroCaja.Datos.Configuraciones;

// La puerta hacia PostgreSQL: dice qué tablas existen.
public class CategoriaConfig : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> tabla)
    {
        tabla.ToTable("categoria");
        tabla.HasKey(c => c.Id);

        tabla.Property(c => c.Id).HasColumnName("id");

        tabla.Property(c => c.Nombre)
            .HasColumnName("nombre")
            .IsRequired()
            .HasMaxLength(60);

        tabla.Property(c => c.Activo)
            .HasColumnName("activo")
            .HasDefaultValue(true);
    }
    
}