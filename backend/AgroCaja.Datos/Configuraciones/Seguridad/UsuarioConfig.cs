using AgroCaja.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroCaja.Datos.Configuraciones;

// Cómo se guarda Usuario en la base: tabla "usuario".
public class UsuarioConfig : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> tabla)
    {
        tabla.ToTable("usuario");
        tabla.HasKey(u => u.Id);

        tabla.Property(u => u.Id).HasColumnName("id");
        tabla.Property(u => u.NombreUsuario).HasColumnName("nombre_usuario").IsRequired().HasMaxLength(40);
        tabla.Property(u => u.NombreCompleto).HasColumnName("nombre_completo").IsRequired().HasMaxLength(100);
        tabla.Property(u => u.ClaveHash).HasColumnName("clave_hash").IsRequired();
        tabla.Property(u => u.Rol).HasColumnName("rol").IsRequired().HasMaxLength(20);
        tabla.Property(u => u.Activo).HasColumnName("activo").HasDefaultValue(true);
        tabla.Property(u => u.IntentosFallidos).HasColumnName("intentos_fallidos");
        tabla.Property(u => u.BloqueadoHasta).HasColumnName("bloqueado_hasta");
        tabla.Property(u => u.RefreshTokenHash).HasColumnName("refresh_token_hash").HasMaxLength(100);
        tabla.Property(u => u.RefreshTokenExpira).HasColumnName("refresh_token_expira");

        tabla.HasIndex(u => u.NombreUsuario).IsUnique();
        tabla.HasIndex(u => u.RefreshTokenHash);
    }
}
