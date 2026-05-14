using System.ComponentModel.DataAnnotations.Schema;

namespace libreria_piscinas_LM.entidades
{
    public class Piscinas
    {
        public int Id { get; set; }
        public String? Nombre { get; set; }
        public int Cupo { get; set; }
        public decimal MetrosCuadrados { get; set; }
        public DateTime FechaInauguracion { get; set; }

        [NotMapped] public List<Personas>? Personas { get; set; }
    }
}