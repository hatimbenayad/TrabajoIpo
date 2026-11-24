using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CampManager.Models;

namespace CampManager.Services
{
    public class DataService
    {
        private static DataService? _instance;
        public static DataService Instance => _instance ??= new DataService();

        public Usuario? UsuarioLogueado { get; set; }

        public ObservableCollection<Usuario> Usuarios { get; } = new ObservableCollection<Usuario>();
        public ObservableCollection<Alojamiento> Alojamientos { get; } = new ObservableCollection<Alojamiento>();
        public ObservableCollection<Reserva> Reservas { get; } = new ObservableCollection<Reserva>();
        public ObservableCollection<Empleado> Empleados { get; } = new ObservableCollection<Empleado>();
        public ObservableCollection<Actividad> Actividades { get; } = new ObservableCollection<Actividad>();

        public DataService()
        {
            InicializarDatos();
        }

        private void InicializarDatos()
        {
            // --- 1. USUARIOS DEL SISTEMA ---
            var u1 = new Usuario
            {
                Username = "mgarcia",
                Password = "123",
                Nombre = "Marta",
                Apellidos = "García",
                Cargo = "Gestora del complejo",
                UltimoAcceso = new DateTime(2026, 10, 5, 9, 12, 0),
                FotoPerfil = "/Resources/Images/avatar_marta.png"
            };
            var u2 = new Usuario
            {
                Username = "admin",
                Password = "ipo",
                Nombre = "Hatim",
                Apellidos = "Ben Ayad",
                Cargo = "Administrador del complejo",
                UltimoAcceso = DateTime.Now.AddHours(-3),
                FotoPerfil = "/Resources/Images/avatar_marta.png"
            };
            Usuarios.Add(u1);
            Usuarios.Add(u2);
            UsuarioLogueado = u1;

            // --- 2. ALOJAMIENTOS (Parcelas y Bungalows según Bocetos) ---
            var p1 = new Parcela
            {
                Codigo = "P-12",
                Nombre = "Parcela P-12",
                Categoria = "Estándar",
                TamanoM2 = 60,
                Ubicacion = "Zona norte, cerca de los aseos",
                Estado = "Libre",
                TarifaTemporadaBaja = 15m,
                TarifaTemporadaMedia = 25m,
                TarifaTemporadaAlta = 35m,
                TieneElectricidad = true,
                TieneTomaAgua = true,
                TieneDesague = false,
                TieneZonaSombra = true,
                DelimitadaPorSetos = true
            };
            var p2 = new Parcela
            {
                Codigo = "P-07",
                Nombre = "Parcela P-07",
                Categoria = "Deluxe",
                TamanoM2 = 90,
                Ubicacion = "Zona lago, acceso autocaravanas",
                Estado = "En reparación",
                TarifaTemporadaBaja = 25m,
                TarifaTemporadaMedia = 40m,
                TarifaTemporadaAlta = 55m,
                TieneElectricidad = true,
                TieneTomaAgua = true,
                TieneDesague = true,
                TieneZonaSombra = true,
                DelimitadaPorSetos = true
            };
            var p3 = new Parcela
            {
                Codigo = "P-03",
                Nombre = "Parcela P-03",
                Categoria = "Autocaravana",
                TamanoM2 = 80,
                Ubicacion = "Zona entrada oeste",
                Estado = "Libre",
                TarifaTemporadaBaja = 20m,
                TarifaTemporadaMedia = 32m,
                TarifaTemporadaAlta = 45m,
                TieneElectricidad = true,
                TieneTomaAgua = true,
                TieneDesague = true,
                TieneZonaSombra = false,
                DelimitadaPorSetos = false
            };

            var b1 = new Bungalow
            {
                Codigo = "B-04",
                Nombre = "Bungalow B-04",
                Categoria = "Familiar",
                TamanoM2 = 45,
                CapacidadMaxima = 4,
                PrecioPorNoche = 85m,
                EstanciaMinimaNoches = 2,
                Ubicacion = "Sector Cabañas del Bosque",
                Estado = "Ocupado",
                Descripcion = "Acogedora cabaña de madera nórdica equipada con 2 dormitorios, porche exterior y salón.",
                TieneMenaje = true,
                TieneMicroondas = true,
                TieneRopaCama = true,
                TieneToallas = true,
                TieneWiFi = true,
                Fotos = new List<string> { "/Resources/Images/bungalow1.jpg", "/Resources/Images/bungalow2.jpg" }
            };
            var b2 = new Bungalow
            {
                Codigo = "B-02",
                Nombre = "Bungalow B-02",
                Categoria = "Pareja",
                TamanoM2 = 30,
                CapacidadMaxima = 2,
                PrecioPorNoche = 65m,
                EstanciaMinimaNoches = 1,
                Ubicacion = "Sector Cabañas Mirador",
                Estado = "Pendiente de limpieza",
                Descripcion = "Bungalow romántico para parejas con vistas a la sierra y terraza privada.",
                TieneMenaje = true,
                TieneMicroondas = true,
                TieneRopaCama = true,
                TieneToallas = true,
                TieneWiFi = true,
                Fotos = new List<string> { "/Resources/Images/bungalow1.jpg" }
            };
            var b3 = new Bungalow
            {
                Codigo = "B-08",
                Nombre = "Bungalow B-08",
                Categoria = "Deluxe",
                TamanoM2 = 60,
                CapacidadMaxima = 6,
                PrecioPorNoche = 120m,
                EstanciaMinimaNoches = 3,
                Ubicacion = "Sector Premium junto a la piscina",
                Estado = "Libre",
                Descripcion = "Bungalow de gran capacidad con climatización inverter, suite principal y porche amueblado.",
                TieneMenaje = true,
                TieneMicroondas = true,
                TieneRopaCama = true,
                TieneToallas = true,
                TieneWiFi = true,
                Fotos = new List<string> { "/Resources/Images/bungalow2.jpg" }
            };

            Alojamientos.Add(p1);
            Alojamientos.Add(p2);
            Alojamientos.Add(p3);
            Alojamientos.Add(b1);
            Alojamientos.Add(b2);
            Alojamientos.Add(b3);

            // --- 3. RESERVAS (según Bocetos 03 y 04) ---
            Reservas.Add(new Reserva
            {
                Codigo = "R-2026-015",
                NombreCliente = "Ana López",
                Telefono = "600 123 456",
                Email = "ana.lopez@example.com",
                TipoAlojamiento = "Bungalow",
                AlojamientoCodigo = "B-04",
                AlojamientoNombre = "Bungalow B-04",
                FechaEntrada = new DateTime(2026, 10, 6),
                FechaSalida = new DateTime(2026, 10, 9),
                HoraEstimadaEntrada = "12:00",
                HoraEstimadaSalida = "14:00",
                NumeroOcupantes = 4,
                SolicitudesEspeciales = "Cuna de bebé y acceso sin escalones.",
                Estado = "Confirmada"
            });
            Reservas.Add(new Reserva
            {
                Codigo = "R-2026-016",
                NombreCliente = "Diego Ruiz",
                Telefono = "600 234 567",
                Email = "diego.ruiz@example.com",
                TipoAlojamiento = "Parcela",
                AlojamientoCodigo = "P-12",
                AlojamientoNombre = "Parcela P-12",
                FechaEntrada = new DateTime(2026, 10, 6),
                FechaSalida = new DateTime(2026, 10, 8),
                HoraEstimadaEntrada = "11:30",
                HoraEstimadaSalida = "12:00",
                NumeroOcupantes = 2,
                SolicitudesEspeciales = "Parcela próxima a toma de luz para nevera.",
                Estado = "Confirmada"
            });
            Reservas.Add(new Reserva
            {
                Codigo = "R-2026-017",
                NombreCliente = "Lucía Martín",
                Telefono = "600 345 678",
                Email = "lucia.martin@example.com",
                TipoAlojamiento = "Bungalow",
                AlojamientoCodigo = "B-02",
                AlojamientoNombre = "Bungalow B-02",
                FechaEntrada = new DateTime(2026, 10, 7),
                FechaSalida = new DateTime(2026, 10, 11),
                HoraEstimadaEntrada = "16:00",
                HoraEstimadaSalida = "11:00",
                NumeroOcupantes = 3,
                SolicitudesEspeciales = "Llegada tardía estimada después de las 20:00.",
                Estado = "Pendiente"
            });
            Reservas.Add(new Reserva
            {
                Codigo = "R-2026-018",
                NombreCliente = "Carlos Navarro",
                Telefono = "655 889 900",
                Email = "carlos.navarro@example.com",
                TipoAlojamiento = "Parcela",
                AlojamientoCodigo = "P-03",
                AlojamientoNombre = "Parcela P-03",
                FechaEntrada = new DateTime(2026, 10, 15),
                FechaSalida = new DateTime(2026, 10, 18),
                HoraEstimadaEntrada = "14:00",
                HoraEstimadaSalida = "12:00",
                NumeroOcupantes = 2,
                SolicitudesEspeciales = "Estacionamiento de caravana con doble eje.",
                Estado = "Confirmada"
            });

            // --- 4. EMPLEADOS (Guías y Monitores según Boceto 07) ---
            Empleados.Add(new Empleado
            {
                Codigo = "E-001",
                Nombre = "Laura",
                Apellidos = "Sánchez",
                Telefono = "600 123 456",
                TelefonoAdicional = "926 100 200",
                Email = "laura.sanchez@campmanager.es",
                EmailAdicional = "laura.personal@email.com",
                Foto = "/Resources/Images/avatar_laura.png",
                Idiomas = new List<string> { "Español", "Inglés" },
                Formacion = "Graduada en CAFYD. Monitora de Tiempo Libre y Socorrista acuático.",
                RestriccionesDisponibilidad = "Disponible fines de semana completos y tardes de lunes a jueves."
            });
            Empleados.Add(new Empleado
            {
                Codigo = "E-002",
                Nombre = "Marcos",
                Apellidos = "Ruiz",
                Telefono = "600 234 567",
                Email = "marcos.ruiz@campmanager.es",
                Foto = "/Resources/Images/avatar_marcos.png",
                Idiomas = new List<string> { "Español", "Francés" },
                Formacion = "Técnico Superior en Animación Sociocultural y Turística (TASOCT).",
                RestriccionesDisponibilidad = "Turno de mañanas preferente (08:00 a 15:00)."
            });
            Empleados.Add(new Empleado
            {
                Codigo = "E-003",
                Nombre = "Sara",
                Apellidos = "López",
                Telefono = "600 345 678",
                Email = "sara.lopez@campmanager.es",
                Foto = "/Resources/Images/avatar_sara.png",
                Idiomas = new List<string> { "Español", "Inglés", "Alemán" },
                Formacion = "Guía Oficial de Naturaleza y Montaña (TD2 Senderismo). Primeros auxilios.",
                RestriccionesDisponibilidad = "Sin restricciones durante los meses de junio a septiembre."
            });

            // --- 5. ACTIVIDADES (según Boceto 09) ---
            Actividades.Add(new Actividad
            {
                Codigo = "A-001",
                Nombre = "Senderismo interpretado",
                Descripcion = "Ruta guiada por el entorno natural para descubrir flora y fauna autóctona.",
                Destinatarios = "Adultos",
                ZonaCamping = "Entrada",
                Monitores = "Laura Sánchez",
                Dias = "Lunes y Miércoles",
                Horario = "Lun 09:00 - 11:00",
                CupoMinimo = 5,
                CupoMaximo = 15,
                PrecioHora = 5m,
                PrecioMes = 35m,
                Materiales = "Calzado deportivo, agua y protección solar."
            });
            Actividades.Add(new Actividad
            {
                Codigo = "A-002",
                Nombre = "Taller creativo infantil",
                Descripcion = "Manualidades con materiales reciclados, pintura y modelado con arcilla.",
                Destinatarios = "Niños",
                ZonaCamping = "Sala multiusos",
                Monitores = "Marcos Ruiz",
                Dias = "Martes y Jueves",
                Horario = "Mar 10:00 - 11:00",
                CupoMinimo = 4,
                CupoMaximo = 12,
                PrecioHora = 4m,
                PrecioMes = 25m,
                Materiales = "Materiales incluidos por la organización."
            });
            Actividades.Add(new Actividad
            {
                Codigo = "A-003",
                Nombre = "Yoga y estiramientos",
                Descripcion = "Sesión matinal de relajación y yoga al aire libre para todos los niveles.",
                Destinatarios = "Ambos",
                ZonaCamping = "Jardín",
                Monitores = "Sara López",
                Dias = "Miércoles y Viernes",
                Horario = "Mié 08:00 - 09:00",
                CupoMinimo = 3,
                CupoMaximo = 20,
                PrecioHora = 6m,
                PrecioMes = 40m,
                Materiales = "Esterilla o toalla."
            });
        }

        // --- MÉTODOS DE CONSULTA Y ESTADÍSTICAS ---
        public Usuario? ValidarCredenciales(string username, string password)
        {
            return Usuarios.FirstOrDefault(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }

        public int ContarLlegadasHoy()
        {
            return Reservas.Count(r => r.Estado == "Confirmada" && r.FechaEntrada.Date == DateTime.Today);
        }

        public int ContarSalidasHoy()
        {
            return Reservas.Count(r => r.Estado == "Confirmada" && r.FechaSalida.Date == DateTime.Today);
        }

        public int ContarAlojamientosLibres()
        {
            return Alojamientos.Count(a => a.Estado == "Libre");
        }

        public int ContarActividadesHoy()
        {
            return Actividades.Count;
        }

        public IEnumerable<Alojamiento> ObtenerAlojamientosDisponibles(string tipo, DateTime inicio, DateTime fin)
        {
            // Filtra alojamientos del tipo solicitado que estén marcados como libres
            return Alojamientos.Where(a =>
                (string.IsNullOrEmpty(tipo) || tipo == "Todos" || a.Tipo.Equals(tipo, StringComparison.OrdinalIgnoreCase)) &&
                a.Estado == "Libre");
        }
    }
}

