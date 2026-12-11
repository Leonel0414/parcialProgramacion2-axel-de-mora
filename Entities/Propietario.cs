namespace Entities
{
    public class Propietario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Documento { get; set; }
        public string Telefono { get; set; }

        public List<Mascota> mascotas { get; set; }
    }
}
