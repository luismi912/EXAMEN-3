using libreria_piscinas_LM.entidades;
using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.nucleo;
using Microsoft.EntityFrameworkCore;

namespace libreria_piscinas_LM.implementaciones
{
    public class PiscinasNegocio : IPiscinasNegocio
    {
        private IConexion? conexion;

        public List<Piscinas> Consultar()
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            return this.conexion.Piscinas!.ToList();
        }

        public Piscinas Guardar(Piscinas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            this.conexion.Piscinas!.Add(entidad!);
            this.conexion.SaveChanges();

            var auditoria = new Auditorias()
            {
                Tipo = "Guardar",
                Descripcion = $"El usuario añadio una nueva entidad con nombre {entidad.Nombre}",
                IdEntidad = entidad.Id,
                Tabla = "Piscinas",
                FechaRegistro = DateTime.Now
            };

            this.conexion!.Auditorias!.Add(auditoria);
            this.conexion.SaveChanges();
            return entidad;    
        }

        public Piscinas Eliminar(int Id)
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            //ELIMINAMOS PRIMERO LAS Personas RELACIONADAS Y LUEGO EL TIPO
            var piscina = this.conexion.Personas!.Where(x => x.Piscina == Id).ToList();
            this.conexion.Personas!.RemoveRange(piscina);   

            var marca = this.conexion!.Piscinas!.FirstOrDefault(e => e.Id == Id);

            if (marca == null)
                throw new Exception("No hay ningun registro a eliminar");

            var auditoria = new Auditorias()
            {
                Tipo = "Eliminar",
                Descripcion = $"El usuario elimino una entidad con nombre {marca.Nombre}",
                IdEntidad = marca.Id,
                Tabla = "Personas",
                FechaRegistro = DateTime.Now
            };

            this.conexion!.Auditorias!.Add(auditoria);
            this.conexion.Piscinas!.Remove(marca!);
            this.conexion.SaveChanges();
  
            return new Piscinas();
        }

        public Piscinas Modificar(Piscinas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se encuentro ningun registro con ese valor"); 

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            var auditoria = new Auditorias()
            {
                Tipo = "Modificar",
                Descripcion = $"El usuario modifico una entidad con nombre {entidad.Nombre}",
                IdEntidad = entidad.Id,
                Tabla = "Piscinas",
                FechaRegistro = DateTime.Now
            };

            this.conexion!.Auditorias!.Add(auditoria);
            this.conexion!.Entry(entidad).State = EntityState.Modified;
            this.conexion.SaveChanges();

            return entidad;
        }
    }
}