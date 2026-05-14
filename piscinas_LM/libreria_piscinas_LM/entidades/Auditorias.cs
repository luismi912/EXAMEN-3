namespace libreria_piscinas_LM.entidades
{
    public class Auditorias
    {
        public int Id { get; set; }
        public String? Tipo { get; set; }
        public String? Descripcion { get; set; }
        public int IdEntidad { get; set; }
        public String? Tabla { get; set; }
        public DateTime FechaRegistro { get; set; }      
    }
}
