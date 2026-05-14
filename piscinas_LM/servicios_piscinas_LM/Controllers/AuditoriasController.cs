using libreria_piscinas_LM.implementaciones;
using libreria_piscinas_LM.interfaces;
using libreria_piscinas_LM.entidades;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuditoriasController : ControllerBase
    {
        private IAuditoriasNegocio? IAuditoriasNegocio;

        public AuditoriasController()
        {
            this.IAuditoriasNegocio = new AuditoriasNegocio();
        }

        [HttpGet]
        public List<Auditorias> Consultar()
        {
            if (this.IAuditoriasNegocio == null)
                throw new Exception("No implementado");
            return this.IAuditoriasNegocio!.Consultar();
        }
    }
}
