using BasketballScoreboardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BasketballScoreboardAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Juego> Juegos { get; set; }
        public DbSet<Jugador> Jugadores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Juego>()
                .HasMany(j => j.Jugadores)  
                .WithOne(j => j.Juego)      
                .HasForeignKey(j => j.JuegoId); 
        }
    }
}