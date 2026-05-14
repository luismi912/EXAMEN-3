using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using libreria_piscinas_LM.entidades;

namespace libreria_piscinas_LM.interfaces
{
    public interface IConexion
    {
        string? StringConexion { get; set; }
        DbSet<Personas>? Personas { get; set; }
        DbSet<Piscinas>? Piscinas { get; set; }
        DbSet<Auditorias>? Auditorias { get; set; }
        EntityEntry<T> Entry<T>(T entity) where T : class;
        int SaveChanges();
    }
}