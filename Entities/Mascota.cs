using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public DateTime FechaNacimiento { get; set; }

        public int IdPropietario { get; set; }

        public List<Consulta> Consultas { get; set; }
    }
}
