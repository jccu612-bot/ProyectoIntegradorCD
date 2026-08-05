using System.Collections.Generic;

namespace _3API.Models
{
    public static class DatosClinica
    {
        public static List<Paciente> Pacientes = new List<Paciente>
        {
            new Paciente { Id="P-0041", Nombre="María González", Edad=34, Telefono="+52 55 1234 5678", Email="maria.g@email.com", UltimaVisita="08 Jun 2026", ProximaCita="22 Jun 2026", Foto="https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=128&h=128&fit=crop&auto=format", Tratamientos = new List<string>{"Ortodoncia","Limpieza"} },
            new Paciente { Id="P-0042", Nombre="Carlos Ruiz", Edad=27, Telefono="+52 55 9876 5432", Email="carlos.r@email.com", UltimaVisita="05 Jun 2026", ProximaCita="19 Jun 2026", Foto="https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=128&h=128&fit=crop&auto=format", Tratamientos = new List<string>{"Blanqueamiento"} },
            new Paciente { Id="P-0043", Nombre="Laura Méndez", Edad=45, Telefono="+52 55 5555 1234", Email="laura.m@email.com", UltimaVisita="01 Jun 2026", ProximaCita="15 Jun 2026", Foto="https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=128&h=128&fit=crop&auto=format", Tratamientos = new List<string>{"Implante","Consulta"} },
            new Paciente { Id="P-0044", Nombre="Roberto Silva", Edad=52, Telefono="+52 55 3333 9090", Email="roberto.s@email.com", UltimaVisita="28 May 2026", ProximaCita="12 Jun 2026", Foto="https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=128&h=128&fit=crop&auto=format", Tratamientos = new List<string>{"Endodoncia"} },
            new Paciente { Id="P-0045", Nombre="Patricia Flores", Edad=31, Telefono="+52 55 7777 4444", Email="patricia.f@email.com", UltimaVisita="25 May 2026", ProximaCita="10 Jul 2026", Foto="https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=128&h=128&fit=crop&auto=format", Tratamientos = new List<string>{"Limpieza","Empaste"} },
            new Paciente { Id="P-0046", Nombre="Andrés Castro", Edad=38, Telefono="+52 55 2222 8888", Email="andres.c@email.com", UltimaVisita="20 May 2026", ProximaCita="08 Jun 2026", Foto="https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=128&h=128&fit=crop&auto=format", Tratamientos = new List<string>{"Extracción"} },
        };

        public static List<Doctor> Doctores = new List<Doctor>
        {
            new Doctor { Id="D-0101", Nombre="Dra. Ana López", Especialidad="Ortodoncia", Calificacion=4.9, NumeroPacientes=124, Telefono="+52 55 1111 2222", Email="ana.lopez@clinica.mx", Foto="https://images.unsplash.com/photo-1559839734-2b71ea197ec2?w=128&h=128&fit=crop&auto=format" },
            new Doctor { Id="D-0102", Nombre="Dr. Carlos Mendoza", Especialidad="Endodoncia", Calificacion=4.8, NumeroPacientes=97, Telefono="+52 55 3333 4444", Email="carlos.m@clinica.mx", Foto="https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?w=128&h=128&fit=crop&auto=format" },
            new Doctor { Id="D-0103", Nombre="Dra. Sofía Herrera", Especialidad="Implantología", Calificacion=4.9, NumeroPacientes=148, Telefono="+52 55 5555 6666", Email="sofia.h@clinica.mx", Foto="https://images.unsplash.com/photo-1527613426441-4da17471b66d?w=128&h=128&fit=crop&auto=format" },
            new Doctor { Id="D-0104", Nombre="Dr. Luis Torres", Especialidad="Periodoncia", Calificacion=4.7, NumeroPacientes=86, Telefono="+52 55 7777 8888", Email="luis.t@clinica.mx", Foto="https://images.unsplash.com/photo-1582750433449-648ed127bb54?w=128&h=128&fit=crop&auto=format" },
            new Doctor { Id="D-0105", Nombre="Dra. Carmen Vega", Especialidad="Odontopediatría", Calificacion=5.0, NumeroPacientes=203, Telefono="+52 55 9999 0000", Email="carmen.v@clinica.mx", Foto="https://images.unsplash.com/photo-1651008376811-b90baee60c1f?w=128&h=128&fit=crop&auto=format" },
            new Doctor { Id="D-0106", Nombre="Dr. Miguel Ángel Ríos", Especialidad="Cirugía Oral", Calificacion=4.8, NumeroPacientes=112, Telefono="+52 55 1234 5678", Email="miguel.r@clinica.mx", Foto="https://images.unsplash.com/photo-1537368910025-700350fe46c7?w=128&h=128&fit=crop&auto=format" },
        };

        public static List<Cita> Citas = new List<Cita>
        {
            new Cita { Id="C-001", Paciente="María González", FotoPaciente="https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=64&h=64&fit=crop&auto=format", Doctor="Dra. Ana López", Fecha="2026-06-12", Hora="08:30", Tipo="Ortodoncia - Revisión", Estado=EstadoCita.Confirmada, Notas="" },
            new Cita { Id="C-002", Paciente="Carlos Ruiz", FotoPaciente="https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=64&h=64&fit=crop&auto=format", Doctor="Dr. Carlos Mendoza", Fecha="2026-06-12", Hora="09:00", Tipo="Limpieza Dental", Estado=EstadoCita.EnEspera, Notas="Paciente sensible al frío" },
            new Cita { Id="C-003", Paciente="Laura Méndez", FotoPaciente="https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=64&h=64&fit=crop&auto=format", Doctor="Dra. Sofía Herrera", Fecha="2026-06-12", Hora="10:00", Tipo="Blanqueamiento", Estado=EstadoCita.Confirmada, Notas="" },
            new Cita { Id="C-004", Paciente="Roberto Silva", FotoPaciente="https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=64&h=64&fit=crop&auto=format", Doctor="Dr. Luis Torres", Fecha="2026-06-13", Hora="10:30", Tipo="Endodoncia", Estado=EstadoCita.EnEspera, Notas="Segunda sesión" },
            new Cita { Id="C-005", Paciente="Patricia Flores", FotoPaciente="https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=64&h=64&fit=crop&auto=format", Doctor="Dra. Ana López", Fecha="2026-06-13", Hora="11:00", Tipo="Empaste", Estado=EstadoCita.Confirmada, Notas="" },
            new Cita { Id="C-006", Paciente="Andrés Castro", FotoPaciente="https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=64&h=64&fit=crop&auto=format", Doctor="Dr. Carlos Mendoza", Fecha="2026-06-14", Hora="12:00", Tipo="Extracción", Estado=EstadoCita.Cancelada, Notas="Muela del juicio" },
            new Cita { Id="C-007", Paciente="Valentina Mora", FotoPaciente="https://images.unsplash.com/photo-1517841905240-472988babdf9?w=64&h=64&fit=crop&auto=format", Doctor="Dra. Sofía Herrera", Fecha="2026-06-14", Hora="14:00", Tipo="Consulta general", Estado=EstadoCita.Confirmada, Notas="" },
            new Cita { Id="C-008", Paciente="Diego Herrera", FotoPaciente="https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=64&h=64&fit=crop&auto=format", Doctor="Dr. Luis Torres", Fecha="2026-06-15", Hora="15:00", Tipo="Radiografía", Estado=EstadoCita.EnEspera, Notas="" },
        };

        // Datos de contacto de la clínica (usados en Ubicación y Configuración).
        // Es un solo objeto "en memoria": si se edita en Configuración, cambia
        // para toda la aplicación mientras siga corriendo.
        public static InfoClinica InfoClinica = new InfoClinica
        {
            Nombre = "Clínica Dental",
            Direccion = "Av. Reforma 123, Col. Centro",
            Ciudad = "Reynosa, Tamaulipas, México",
            Telefono = "+52 899 123 4567",
            Email = "contacto@clinica.mx",
            Horario = "Lunes a Viernes, 8:00 - 18:00 hrs"
        };
    }
}
