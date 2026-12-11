using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Veterinario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public bool Activo { get; set; }

        public List<Consulta> Consultas { get; set; } 
    }
}
