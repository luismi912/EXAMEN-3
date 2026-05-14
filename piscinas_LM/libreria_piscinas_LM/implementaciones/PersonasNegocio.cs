using libreria_piscinas_LM.entidades;
using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.nucleo;
using Microsoft.EntityFrameworkCore;

namespace libreria_piscinas_LM.implementaciones
{
    public class PersonasNegocio : IPersonasNegocio
    {
        private IConexion? conexion;

        public List<Personas> Consultar()
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            return this.conexion.Personas!.ToList();
        }

        public Personas Guardar(Personas entidad)
        {
            decimal descuento = 0.0m;

            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            if (entidad.Edad < 18)
            {
                descuento = 0.20m;
            } else if (entidad.Edad < 60)
            {
                descuento = 0.052m;
            } else
            {
                descuento = 0.15m;
            }

            if (entidad.MesIngreso == 6 || entidad.MesIngreso == 7 || entidad.MesIngreso == 11 || entidad.MesIngreso == 12)
            {
                descuento += 0.075m;
            }

            entidad.PrecioPagar = entidad.PrecioPagar - descuento;

            this.conexion.Personas!.Add(entidad!);
            this.conexion.SaveChanges();
            
            var auditoria = new Auditorias()
            {
                Tipo = "Guardar",
                Descripcion = $"El usuario añadio una nueva entidad con nombre {entidad.Nombre}",
                IdEntidad = entidad.Id,
                Tabla = "Personas",
                FechaRegistro = DateTime.Now
            };

            this.conexion!.Auditorias!.Add(auditoria);
            this.conexion.SaveChanges();

            return entidad;
        }

        public Personas Eliminar(int Id)
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            var balon = this.conexion!.Personas!.FirstOrDefault(e => e.Id == Id);

            if (balon == null)
                throw new Exception("No hay ningun registro a eliminar");

            var auditoria = new Auditorias()
            {
                Tipo = "Eliminar",
                Descripcion = $"El usuario elimino una entidad con nombre {balon.Nombre}",
                IdEntidad = balon.Id,
                Tabla = "Personas",
                FechaRegistro = DateTime.Now
            };

            this.conexion!.Auditorias!.Add(auditoria);
            this.conexion.Personas!.Remove(balon!);
            this.conexion.SaveChanges();

            return new Personas();
        }

        public Personas Modificar(Personas entidad)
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
                Tabla = "Personas",
                FechaRegistro = DateTime.Now
            };

            this.conexion!.Auditorias!.Add(auditoria);
            this.conexion!.Entry(entidad).State = EntityState.Modified;
            this.conexion.SaveChanges();

            return entidad;
        }
    }
}