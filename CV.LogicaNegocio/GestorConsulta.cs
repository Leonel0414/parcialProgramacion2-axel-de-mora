using CV.Repositorios;
using Entities;
using System.Reflection.PortableExecutable;
namespace CV.LogicaNegocio
{
    public class GestorConsulta
    {

        private ConsultaRepositorio repo = new ConsultaRepositorio();

        public bool ValidarConsulta(Consulta consulta)
        {

            if (consulta.Estado == Entities.Enumerators.EstadoConsulta.Finalizada || consulta.Estado == Entities.Enumerators.EstadoConsulta.Cancelada)
                throw new Exception("La consulta ya ha sido finalizada o cancelada con anterioridad");

            if (!consulta.Veterinario.Activo)
                throw new Exception("El veterinario debe estar Activo");

            if (consulta.Mascota == null)
                throw new Exception("Debe ingresar una Mascota valida o existente");


            if (consulta.Fecha > consulta.FechaFinalizacion)
                throw new Exception("La fecha de la consulta es invalida");

            return true;
        }

        public void RegistrarConsulta(Consulta consulta) 
        {
            repo.RegistrarConsulta(consulta);
        }
    }
}
