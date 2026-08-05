namespace _3API.Models
{
    public enum EstadoCita
    {
        Confirmada,
        EnEspera,
        Cancelada,
        Completada
    }

    public class Cita
    {
        public string Id { get; set; }
        public string Paciente { get; set; }
        public string FotoPaciente { get; set; }
        public string Doctor { get; set; }
        public string Fecha { get; set; }  
        public string Hora { get; set; }    
        public string Tipo { get; set; }
        public EstadoCita Estado { get; set; }
        public string Notas { get; set; }
        public bool EsUrgencia { get; set; }

        public string EstadoTexto()
        {
            switch (Estado)
            {
                case EstadoCita.Confirmada: return "Confirmada";
                case EstadoCita.EnEspera: return "En espera";
                case EstadoCita.Cancelada: return "Cancelada";
                case EstadoCita.Completada: return "Completada";
                default: return Estado.ToString();
            }
        }
        public int DuracionMinutos { get; set; } = 30;  

        public string HoraFin()
        {
            if (System.TimeSpan.TryParse(Hora, out var inicio))
            {
                var fin = inicio.Add(System.TimeSpan.FromMinutes(DuracionMinutos));
                return fin.ToString(@"hh\:mm");
            }
            return Hora;
        }
        public string EstadoClaseCss()
        {
            switch (Estado)
            {
                case EstadoCita.Confirmada: return "bg-primary";
                case EstadoCita.EnEspera: return "bg-warning text-dark";
                case EstadoCita.Cancelada: return "bg-danger";
                case EstadoCita.Completada: return "bg-success";
                default: return "bg-secondary";
            }
        }
    }
}
