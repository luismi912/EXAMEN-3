using libreria_piscinas_LM.entidades;
using Newtonsoft.Json;
using libreria_presentaciones_piscinas_LM.Implementaciones;
using libreria_presentaciones_piscinas_LM.interfaces;

namespace libreria_presentaciones_piscinas_LM.implementaciones
{
    public class AuditoriasNegocio : IAuditoriasNegocio
    {
        private IComunicaciones? icomunicaciones;

        public List<Auditorias> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7014/Auditorias/Consultar";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarConsultar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new List<Auditorias>();

            return JsonConvert.DeserializeObject<List<Auditorias>>(
                respuesta["Valor"].ToString()!)!;
        }
    }
}