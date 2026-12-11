using Entities.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Consulta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; }
        public string Diagnostico { get; set; }
        public decimal Importe { get; set; }
        public EstadoConsulta Estado { get; set; }

        public DateTime FechaFinalizacion { get; set; }

        public string Observacion { get; set; }
        public decimal ImporteDefinitivo { get; set; }

        public Veterinario Veterinario { get; set; }
        public Mascota Mascota { get; set; }
    }
}
