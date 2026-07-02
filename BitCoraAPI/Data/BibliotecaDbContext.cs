using BitCoraAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace BitCoraAPI.Data
{
    public class BibliotecaDbContext : DbContext
    {
        public BibliotecaDbContext(
        DbContextOptions<BibliotecaDbContext> options)
        : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Libro> Libros => Set<Libro>();

        public DbSet<Prestamo> Prestamos => Set<Prestamo>();

        public DbSet<Resena> Resenas => Set<Resena>();

        public DbSet<Multa> Multas => Set<Multa>();
        public DbSet<Categoria> Categorias => Set<Categoria>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(x => x.Correo)
                .IsUnique();

            modelBuilder.Entity<Libro>()
                .HasIndex(x => x.ISBN)
                .IsUnique();
            modelBuilder.Entity<Libro>()
    .HasOne(x => x.Categoria)
    .WithMany(x => x.Libros)
    .HasForeignKey(x => x.CategoriaId)
    .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
