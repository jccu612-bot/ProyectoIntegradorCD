using _3API.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _3API.Controllers
{
    public class DentaCareController : Controller
    {
   
        public ActionResult Inicio()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        // POST: DentaCare/Login
        // Usuario y contraseña fijos, solo para practicar (sin base de datos).
        [HttpPost]
        public ActionResult Login(string correo, string contrasena)
        {
            if (correo == "doctor@clinica.mx" && contrasena == "1234")
            {
                Session["UsuarioNombre"] = "Dr. Pérez";
                Session["UsuarioRol"] = "Administrador";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Correo o contraseña incorrectos";
            return View();
        }

        // GET: DentaCare/Registro
        public ActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registro(string nombre, string especialidad, string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Completa todos los campos obligatorios";
                return View();
            }

            var nuevoDoctor = new Doctor
            {
                Id = "D-01" + (DatosClinica.Doctores.Count + 1).ToString("00"),
                Nombre = nombre,
                Especialidad = string.IsNullOrWhiteSpace(especialidad) ? "Odontología general" : especialidad,
                Calificacion = 5.0,
                NumeroPacientes = 0,
                Telefono = "",
                Email = correo,
                Foto = "https://images.unsplash.com/photo-1622253692010-333f2da6031d?w=128&h=128&fit=crop&auto=format"
            };
            DatosClinica.Doctores.Add(nuevoDoctor);

            Session["UsuarioNombre"] = nombre;
            Session["UsuarioRol"] = "Administrador";
            return RedirectToAction("Dashboard");
        }

        public ActionResult Paciente()
        {
            return View();
        }

        // POST: DentaCare/Paciente
        [HttpPost]
        public ActionResult Paciente(string idOTelefono)
        {
            idOTelefono = (idOTelefono ?? "").Trim();

            var paciente = DatosClinica.Pacientes.FirstOrDefault(p =>
                p.Id.Equals(idOTelefono, StringComparison.OrdinalIgnoreCase) ||
                p.Telefono.Replace(" ", "") == idOTelefono.Replace(" ", ""));

            if (paciente == null)
            {
                ViewBag.Error = "No encontramos un paciente con ese ID o teléfono";
                return View();
            }

            var citas = DatosClinica.Citas
                .Where(c => c.Paciente == paciente.Nombre)
                .OrderBy(c => c.Fecha)
                .ToList();

            ViewBag.Paciente = paciente;
            return View("MisCitas", citas);
        }

        // GET: DentaCare/Salir
        public ActionResult Salir()
        {
            Session.Clear();
            return RedirectToAction("Inicio");
        }

        [RequiereLogin]
        public ActionResult Dashboard()
        {
            var hoy = new DateTime(2026, 6, 12); // fecha "de hoy" para la demo
            var textoFecha = hoy.ToString("dddd, d 'de' MMMM 'de' yyyy", new CultureInfo("es-MX"));
            ViewBag.FechaHoy = char.ToUpper(textoFecha[0]) + textoFecha.Substring(1);

            ViewBag.ProximaCita = DatosClinica.Citas
                .Where(c => c.Estado == EstadoCita.Confirmada)
                .OrderBy(c => c.Fecha)
                .ThenBy(c => c.Hora)
                .FirstOrDefault();

            return View();
        }

        // GET: DentaCare/Citas
        [RequiereLogin]
        public ActionResult Citas()
        {
            return View(DatosClinica.Citas);
        }

        [RequiereLogin]
        public ActionResult NuevaCita(bool urgencia = false)
        {
            ViewBag.Pacientes = DatosClinica.Pacientes;
            ViewBag.Doctores = DatosClinica.Doctores;
            ViewBag.EsUrgencia = urgencia;
            return View();
        }

        [HttpPost]
        [RequiereLogin]
        public ActionResult NuevaCita(string paciente, string doctor, string fecha, string hora, int duracion, string tipo, string notas, bool esUrgencia)
        {
            if (duracion <= 0) duracion = 30;

            if (!TimeSpan.TryParse(hora, out var horaInicio))
            {
                ViewBag.Error = "La hora ingresada no es válida.";
                ViewBag.Pacientes = DatosClinica.Pacientes;
                ViewBag.Doctores = DatosClinica.Doctores;
                ViewBag.EsUrgencia = esUrgencia;
                return View();
            }
            var horaFin = horaInicio.Add(TimeSpan.FromMinutes(duracion));

            var citaEnConflicto = DatosClinica.Citas.FirstOrDefault(c =>
                c.Doctor == doctor &&
                c.Fecha == fecha &&
                c.Estado != EstadoCita.Cancelada &&
                TimeSpan.TryParse(c.Hora, out var otraInicio) &&
                horaInicio < otraInicio.Add(TimeSpan.FromMinutes(c.DuracionMinutos)) &&
                otraInicio < horaFin);

            if (citaEnConflicto != null)
            {
                ViewBag.Error = $"{doctor} ya tiene una cita de {citaEnConflicto.Hora} a {citaEnConflicto.HoraFin()} " +
                                 $"ese día (con {citaEnConflicto.Paciente}). Elige otro horario.";
                ViewBag.Pacientes = DatosClinica.Pacientes;
                ViewBag.Doctores = DatosClinica.Doctores;
                ViewBag.EsUrgencia = esUrgencia;
                return View();
            }

            var pacienteObj = DatosClinica.Pacientes.FirstOrDefault(p => p.Nombre == paciente);

            var nuevaCita = new Cita
            {
                Id = "C-0" + (DatosClinica.Citas.Count + 1).ToString("00"),
                Paciente = paciente,
                FotoPaciente = pacienteObj != null ? pacienteObj.Foto : "",
                Doctor = doctor,
                Fecha = fecha,
                Hora = hora,
                DuracionMinutos = duracion,
                Tipo = tipo,
                Estado = esUrgencia ? EstadoCita.Confirmada : EstadoCita.EnEspera,
                Notas = notas,
                EsUrgencia = esUrgencia
            };
            DatosClinica.Citas.Add(nuevaCita);

            return RedirectToAction("Citas");
        }
        // GET: DentaCare/Pacientes
        [RequiereLogin]
        public ActionResult Pacientes()
        {
            return View(DatosClinica.Pacientes);
        }

        // GET: DentaCare/NuevoPaciente
        [RequiereLogin]
        public ActionResult NuevoPaciente()
        {
            return View();
        }

        // POST: DentaCare/NuevoPaciente
        [HttpPost]
        [RequiereLogin]
        public ActionResult NuevoPaciente(string nombre, int edad, string telefono, string email)
        {
            var nuevoPaciente = new Paciente
            {
                Id = "P-00" + (40 + DatosClinica.Pacientes.Count + 1),
                Nombre = nombre,
                Edad = edad,
                Telefono = telefono,
                Email = email,
                UltimaVisita = "Sin visitas todavía",
                ProximaCita = "Sin programar",
                Foto = "https://images.unsplash.com/photo-1633332755192-727a05c4013d?w=128&h=128&fit=crop&auto=format"
            };
            DatosClinica.Pacientes.Add(nuevoPaciente);

            return RedirectToAction("Pacientes");
        }

        // GET: DentaCare/Doctores
        [RequiereLogin]
        public ActionResult Doctores()
        {
            return View(DatosClinica.Doctores);
        }

        // GET: DentaCare/Ubicacion
        [RequiereLogin]
        public ActionResult Ubicacion()
        {
            return View(DatosClinica.InfoClinica);
        }

        // GET: DentaCare/Configuracion
        [RequiereLogin]
        public ActionResult Configuracion()
        {
            return View(DatosClinica.InfoClinica);
        }

        // POST: DentaCare/Configuracion
        [HttpPost]
        [RequiereLogin]
        public ActionResult Configuracion(string nombreClinica, string direccion, string telefono, string email, string horario)
        {
            DatosClinica.InfoClinica.Nombre = nombreClinica;
            DatosClinica.InfoClinica.Direccion = direccion;
            DatosClinica.InfoClinica.Telefono = telefono;
            DatosClinica.InfoClinica.Email = email;
            DatosClinica.InfoClinica.Horario = horario;

            ViewBag.Guardado = true;
            return View(DatosClinica.InfoClinica);
        }
    }
}
