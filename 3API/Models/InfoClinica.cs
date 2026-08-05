namespace _3API.Models
{
    // Datos de contacto y horario de la clínica.
    // Se usa en las páginas Ubicación y Configuración.
    public class InfoClinica
    {
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Horario { get; set; }
    }
}
