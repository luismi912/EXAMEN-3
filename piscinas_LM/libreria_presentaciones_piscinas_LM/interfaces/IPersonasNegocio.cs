using libreria_piscinas_LM.entidades;

namespace libreria_presentaciones_piscinas_LM.interfaces
{
    public interface IPersonasNegocio
    {
        List<Personas> Consultar();
        Personas Guardar(Personas entidad);
        Personas Eliminar(Personas entidad);
        Personas Modificar(Personas entidad);
    }
}