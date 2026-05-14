namespace libreria_piscinas_LM.nucleo
{
    public class Configuraciones
    {
        public static string obtener(string clave)
        {
            return "server=localhost;database=db_piscinas;Integrated Security=True;TrustServerCertificate=true;";
        }
    }
}