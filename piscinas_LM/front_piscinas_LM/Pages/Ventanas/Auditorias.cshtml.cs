using libreria_piscinas_LM.entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using libreria_presentaciones_piscinas_LM.implementaciones;
using libreria_presentaciones_piscinas_LM.interfaces;
using System.Collections;

namespace presentacion_aspnetcore.Pages
{
    public class AuditoriasModel : PageModel
    {
        private IAuditoriasNegocio? iAuditoriasNegocio;
        [BindProperty] public List<Auditorias>? Lista { get; set; }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public AuditoriasModel()
        {
            iAuditoriasNegocio = new AuditoriasNegocio();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                Lista = iAuditoriasNegocio!.Consultar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }
    }
}