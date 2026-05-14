using libreria_piscinas_LM.entidades;
using Newtonsoft.Json;
using libreria_presentaciones_piscinas_LM.Implementaciones;
using libreria_presentaciones_piscinas_LM.interfaces;

namespace libreria_presentaciones_piscinas_LM.implementaciones
{
    public class PersonasNegocio : IPersonasNegocio
    {
        private IComunicaciones? icomunicaciones;

        public List<Personas> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Personas/Consultar";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarConsultar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new List<Personas>();

            return JsonConvert.DeserializeObject<List<Personas>>(
                respuesta["Valor"].ToString()!)!;
        }

        public Personas Guardar(Personas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Personas/Guardar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarGuardar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Personas();

            return JsonConvert.DeserializeObject<Personas>(
                respuesta["Valor"].ToString()!)!;
        }

        public Personas Modificar(Personas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No existe la entidad a modificar");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Personas/Modificar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarModificar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Personas();

            return JsonConvert.DeserializeObject<Personas>(
                respuesta["Valor"].ToString()!)!;
        }

        public Personas Eliminar(Personas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No tiene id para eliminarse");

            var datos = new Dictionary<string, object>();
            datos["Url"] = $"https://localhost:7014/Personas/Eliminar/{entidad.Id}";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarEliminar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Personas();

            return JsonConvert.DeserializeObject<Personas>(
                respuesta["Valor"].ToString()!)!;
        }
    }
}