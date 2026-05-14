using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.entidades;
using Microsoft.EntityFrameworkCore;

namespace libreria_piscinas_LM.implementaciones
{
    public class Conexion : DbContext, IConexion
    {
        public string? StringConexion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.StringConexion!, p => { });
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }
        public DbSet<Personas>? Personas { get; set; }
        public DbSet<Piscinas>? Piscinas { get; set; }
        public DbSet<Auditorias>? Auditorias { get; set; }
    }
}
