using libreria_piscinas_LM.implementaciones;
using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.entidades;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PersonasController : ControllerBase
    {
        private IPersonasNegocio? IPersonasNegocio;

        public PersonasController()
        {
            this.IPersonasNegocio = new PersonasNegocio();
        }

        [HttpGet]
        public List<Personas> Consultar()
        {
            if (this.IPersonasNegocio == null)
                throw new Exception("No implementado");
            return this.IPersonasNegocio!.Consultar();
        }

        [HttpPost]
        public Personas Guardar(Personas entidad)
        {
            if (this.IPersonasNegocio == null)
                throw new Exception("No implementado");
            return this.IPersonasNegocio!.Guardar(entidad);
        }

        [HttpDelete("{Id}")]
        public Personas Eliminar(int Id)
        {
            if (this.IPersonasNegocio == null)
                throw new Exception("No implementado");
            return this.IPersonasNegocio!.Eliminar(Id);
        }

        [HttpPut]
        public Personas Modificar(Personas entidad)
        {
            if (this.IPersonasNegocio == null)
                throw new Exception("No implementado");
            return this.IPersonasNegocio!.Modificar(entidad);
        }
    }
}
