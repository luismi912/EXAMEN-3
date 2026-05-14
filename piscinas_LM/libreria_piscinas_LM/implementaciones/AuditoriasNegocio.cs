using libreria_piscinas_LM.entidades;
using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.nucleo;
using Microsoft.EntityFrameworkCore;

namespace libreria_piscinas_LM.implementaciones
{
    public class AuditoriasNegocio : IAuditoriasNegocio
    {
        private IConexion? conexion;

        public List<Auditorias> Consultar()
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            return this.conexion.Auditorias!.ToList();
        }
    }
}