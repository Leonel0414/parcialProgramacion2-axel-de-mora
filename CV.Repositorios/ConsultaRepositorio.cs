using CV.Repositorios.ConexionDB;
using Entities;
using System.Data.SqlTypes;
namespace CV.Repositorios
{
    public class ConsultaRepositorio
    {
        private readonly ConexionBD conexiondb = new ConexionBD(); 
        public void RegistrarConsulta(Consulta consulta)
        {
            SqlConnection connection = conexiondb.ObtenerConexion();

            string query = @"insert into Consulta(Fecha, Motivo, Diagnostico, Importe, Estado, Observacion, ImporteDef, IdVeterinario, IdMascota) values (@Fecha,@Motivo,@Diagnostico,@Importe,@Estado,@Observacion,@ImporteDef,@IdVeterinario,@IdMascota)";
            
            SqlCommand comando = new SqlCommand(query, connection);

            comando.Parameters.AddWithValue("@Fecha",consulta.Fecha);
            comando.Parameters.AddWithValue("@Motivo",consulta.Motivo);
            comando.Parameters.AddWithValue("@Diagnostico",consulta.Diagnostico);
            comando.Parameters.AddWithValue("@Importe",consulta.Importe);
            comando.Parameters.AddWithValue("@Estado",consulta.Estado);
            comando.Parameters.AddWithValue("@Observacion", null);
            comando.Parameters.AddWithValue("@ImporteDef", null);
            comando.Parameters.AddWithValue("@IdVeterinario", consulta.Veterinario.Id);
            comando.Parameters.AddWithValue("@IdMascota", consulta.Mascota.Id);

            connection.Open();

            comando.ExecuteNonQuery();

            connection.Close();
        }

        public void ModificarConsulta(Consulta consulta)
        {
            SqlConnection connection = conexiondb.ObtenerConexion();

            string query = @"update Consulta set Fecha = @Fecha, Motivo = @Motivo, Diagnostico = @Diagnostico, Importe = @Importe, Estado =  @Estado";

            SqlCommand comando = new SqlCommand(query, connection);

            comando.Parameters.AddWithValue("@Fecha", consulta.Fecha);
            comando.Parameters.AddWithValue("@Motivo", consulta.Motivo);
            comando.Parameters.AddWithValue("@Diagnostico", consulta.Diagnostico);
            comando.Parameters.AddWithValue("@Importe", consulta.Importe);
            comando.Parameters.AddWithValue("@Estado", consulta.Estado);
            comando.Parameters.AddWithValue("@Observacion", null);
            comando.Parameters.AddWithValue("@ImporteDef", null);
            comando.Parameters.AddWithValue("@IdVeterinario", consulta.Veterinario.Id);
            comando.Parameters.AddWithValue("@IdMascota", consulta.Mascota.Id);

            connection.Open();

            comando.ExecuteNonQuery();

            connection.Close();
        }
    }
}
