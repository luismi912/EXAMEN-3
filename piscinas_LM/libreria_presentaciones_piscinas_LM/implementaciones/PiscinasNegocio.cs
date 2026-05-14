using libreria_piscinas_LM.entidades;
using Newtonsoft.Json;
using libreria_presentaciones_piscinas_LM.Implementaciones;
using libreria_presentaciones_piscinas_LM.interfaces;

namespace libreria_presentaciones_piscinas_LM.implementaciones
{
    public class PiscinasNegocio : IPiscinasNegocio
    {
        private IComunicaciones? icomunicaciones;

        public List<Piscinas> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Piscinas/Consultar";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarConsultar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new List<Piscinas>();

            return JsonConvert.DeserializeObject<List<Piscinas>>(
                respuesta["Valor"].ToString()!)!;
        }

        public Piscinas Guardar(Piscinas entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Piscinas/Guardar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarGuardar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Piscinas();

            return JsonConvert.DeserializeObject<Piscinas>(
                respuesta["Valor"].ToString()!)!;
        }

        public Piscinas Modificar(Piscinas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No existe la entidad a modificar");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Piscinas/Modificar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarModificar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Piscinas();

            return JsonConvert.DeserializeObject<Piscinas>(
                respuesta["Valor"].ToString()!)!;
        }

        public Piscinas Eliminar(Piscinas entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No tiene id para eliminarse");

            var datos = new Dictionary<string, object>();
            datos["Url"] = $"https://localhost:7014/Piscinas/Eliminar/{entidad.Id}";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarEliminar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Piscinas();

            return JsonConvert.DeserializeObject<Piscinas>(
                respuesta["Valor"].ToString()!)!;
        }
    }
}