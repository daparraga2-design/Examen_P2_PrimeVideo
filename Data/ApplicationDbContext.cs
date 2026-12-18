using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Models;

namespace PrimeVideo.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Favorito>(entity =>
        {
            entity.ToTable("favoritos");
            entity.HasKey(favorite => favorite.Id);
            entity.Property(favorite => favorite.Id).HasColumnName("id");
            entity.Property(favorite => favorite.UsuarioId).HasColumnName("usuario_id").IsRequired();
            entity.Property(favorite => favorite.ContenidoId).HasColumnName("contenido_id").IsRequired();
            entity.Property(favorite => favorite.FechaRegistro).HasColumnName("fecha_registro").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(favorite => new { favorite.UsuarioId, favorite.ContenidoId }).IsUnique();
            entity.HasOne(favorite => favorite.Usuario)
                .WithMany(user => user.Favoritos)
                .HasForeignKey(favorite => favorite.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
