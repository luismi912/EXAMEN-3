using System.ComponentModel.DataAnnotations.Schema;

namespace libreria_piscinas_LM.entidades
{
    public class Personas
    {
        public int Id { get; set; }
        public String? Nombre { get; set; }
        public String? Cedula { get; set; }
        public int Edad { get; set; }
        public int DiaIngreso { get; set; }
        public int MesIngreso { get; set; }
        public decimal PrecioPagar { get; set; }
        public int Piscina { get; set; }

        [ForeignKey("Piscina")] public Piscinas? _Piscina { get; set; }
    }
}