using libreria_piscinas_LM.entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using libreria_presentaciones_piscinas_LM.implementaciones;
using libreria_presentaciones_piscinas_LM.interfaces;
using System.Collections;

namespace presentacion_aspnetcore.Pages
{
    public class PiscinasModel : PageModel
    {
        private IPiscinasNegocio? iPiscinaNegocio;
        [BindProperty] public List<Piscinas>? ListaPiscinas { get; set; }
        [BindProperty] public Piscinas? Piscina { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public PiscinasModel()
        {
            iPiscinaNegocio = new PiscinasNegocio();
        }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                if (iPiscinaNegocio == null)
                    return;
                ListaPiscinas = iPiscinaNegocio!.Consultar();
                Piscina = null;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtNuevo()
        {
            Piscina = new Piscinas()
            {
                FechaInauguracion = DateTime.Now
            };
            Borrando = false;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Piscina = ListaPiscinas!.FirstOrDefault(x => x.Id == data);
                ListaPiscinas = null;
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
                if (Piscina == null)
                    return;
                if (Piscina!.Id == 0)
                    Piscina = iPiscinaNegocio!.Guardar(Piscina);
                else
                    Piscina = iPiscinaNegocio!.Modificar(Piscina);
                if (Piscina!.Id == 0)
                    return;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtEliminar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Piscina = ListaPiscinas!.FirstOrDefault(x => x.Id == data);
                ListaPiscinas = null;
                Borrando = true;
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
                if (Piscina == null)
                    return;
                Piscina = iPiscinaNegocio!.Eliminar(Piscina!);
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtCerrar()
        {
            try
            {
                OnPostBtRefrescar();
                Borrando = false;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }
    }
}