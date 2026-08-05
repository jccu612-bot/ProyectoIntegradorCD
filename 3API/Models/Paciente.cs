using System.Collections.Generic;

namespace _3API.Models
{
    // Representa a un paciente de la clínica.
    public class Paciente
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string UltimaVisita { get; set; }
        public string ProximaCita { get; set; }
        public string Foto { get; set; }
        public List<string> Tratamientos { get; set; }

        public Paciente()
        {
            Tratamientos = new List<string>();
        }
    }
}
