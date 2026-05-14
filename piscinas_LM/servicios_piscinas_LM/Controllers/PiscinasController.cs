using libreria_piscinas_LM.implementaciones;
using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.entidades;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PiscinasController : ControllerBase
    {
        private IPiscinasNegocio? IPiscinasNegocio;

        public PiscinasController()
        {
            this.IPiscinasNegocio = new PiscinasNegocio();
        }

        [HttpGet]
        public List<Piscinas> Consultar()
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");
            return this.IPiscinasNegocio!.Consultar();
        }

        [HttpPost]
        public Piscinas Guardar(Piscinas entidad)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");
            return this.IPiscinasNegocio!.Guardar(entidad);
        }

        [HttpDelete("{Id}")]
        public Piscinas Eliminar(int Id)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");
            return this.IPiscinasNegocio!.Eliminar(Id);
        }

        [HttpPut]
        public Piscinas Modificar(Piscinas entidad)
        {
            if (this.IPiscinasNegocio == null)
                throw new Exception("No implementado");
            return this.IPiscinasNegocio!.Modificar(entidad);
        }
    }
}
