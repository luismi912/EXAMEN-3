using libreria_piscinas_LM.entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using libreria_presentaciones_piscinas_LM.implementaciones;
using libreria_presentaciones_piscinas_LM.interfaces;

namespace presentacion_aspnetcore.Pages
{
    public class PersonaModel : PageModel
    {
        private IPersonasNegocio? iPersonasNegocio;
        private IPiscinasNegocio? iPiscinasNegocio;

        [BindProperty] public List<Personas>? Lista { get; set; }
        [BindProperty] public Personas? persona { get; set; }
        [BindProperty] public bool Borrando { get; set; }
        public List<Piscinas>? ListaPiscina { get; set; }

        public PersonaModel()
        {
            iPersonasNegocio = new PersonasNegocio();
            iPiscinasNegocio = new PiscinasNegocio();
        }

        private void CargarListaPiscina()
        {
            ListaPiscina = iPiscinasNegocio!.Consultar();
        }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                if (iPersonasNegocio == null)
                    return;
                Lista = iPersonasNegocio.Consultar();
                CargarListaPiscina();
                persona = null;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtNuevo()
        {
            CargarListaPiscina();
            persona = new Personas()
            {

            };
            Borrando = false;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                persona = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                CargarListaPiscina();
                Borrando = false;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (persona == null)
                    return;
                if (persona.Id == 0)
                    persona = iPersonasNegocio!.Guardar(persona!);
                else
                    persona = iPersonasNegocio!.Modificar(persona!);
                if (persona.Id == 0)
                    return;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (persona == null)
                    return;
                persona = iPersonasNegocio!.Eliminar(persona!);
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtBorrarVal(int data)
        {
            OnPostBtRefrescar();
            try
            {
                persona = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = true;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtCerrar()
        {
            OnPostBtRefrescar();
            Borrando = false;
        }
    }
}