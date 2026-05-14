using libreria_piscinas_LM.entidades;

namespace libreria_piscinas_LM.interfaces
{
    public interface IPersonasNegocio
    {
        List<Personas> Consultar();
        Personas Guardar(Personas entidad);
        Personas Eliminar(int Id);
        Personas Modificar(Personas entidad);
    }
}