using libreria_piscinas_LM.entidades;

namespace libreria_piscinas_LM.interfaces
{
    public interface IPiscinasNegocio
    {
        List<Piscinas> Consultar();
        Piscinas Guardar(Piscinas entidad);
        Piscinas Eliminar(int Id);
        Piscinas Modificar(Piscinas entidad);
    }
}