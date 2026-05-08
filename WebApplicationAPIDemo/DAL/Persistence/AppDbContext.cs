using Microsoft.EntityFrameworkCore;
using WebAplicationAPIRestDemo.DAL.Model;

namespace WebAplicationAPIRestDemo.DAL.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Nuestros Traductores de C# a SQL (DbSets)
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Personaje> Personajes { get; set; }
        public DbSet<EstadisticaPersonaje> EstadisticasPersonajes { get; set; }
        public DbSet<EstadisticaGlobal> EstadisticasGlobales { get; set; }

        // Este método es el que pondrá los datos iniciales de los personajes
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Insertamos los 12 personajes
            modelBuilder.Entity<Personaje>().HasData(
                new Personaje { Id = 1, Nombre = "Sharker" },
                new Personaje { Id = 2, Nombre = "Firix" },
                new Personaje { Id = 3, Nombre = "Stcree" },
                new Personaje { Id = 4, Nombre = "Mude" },
                new Personaje { Id = 5, Nombre = "Sparky" },
                new Personaje { Id = 6, Nombre = "Stail" },
                new Personaje { Id = 7, Nombre = "Brice" },
                new Personaje { Id = 8, Nombre = "Beester" },
                new Personaje { Id = 9, Nombre = "Ssoke" },
                new Personaje { Id = 10, Nombre = "Phink" },
                new Personaje { Id = 11, Nombre = "Poisoneight" },
                new Personaje { Id = 12, Nombre = "Rango" }
            );
        }
    }
}