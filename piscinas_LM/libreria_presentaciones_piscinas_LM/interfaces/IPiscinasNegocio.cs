using libreria_piscinas_LM.entidades;

namespace libreria_presentaciones_piscinas_LM.interfaces
{
    public interface IPiscinasNegocio
    {
        List<Piscinas> Consultar();
        Piscinas Guardar(Piscinas entidad);
        Piscinas Eliminar(Piscinas entidad);
        Piscinas Modificar(Piscinas entidad);
    }
}