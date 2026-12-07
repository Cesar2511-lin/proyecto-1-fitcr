using System.Data;
using System.Globalization;
using FitCR.Models;
using FitCR.Strategies;
using Microsoft.EntityFrameworkCore;

namespace FitCR.Data;

/// <summary>
/// Poblador inicial de la base de datos relacional con 40 miembros, 5 entrenadores, 1 administrador y 7 clases grupales.
/// </summary>
public static class FitDatabaseSeeder
{
    private static readonly (string Nombre, string Apellidos, string Cedula, int Edad, double Peso, double Altura, string Objetivo)[] CatalogoMiembros =
    [
        ("Carlos", "Rodriguez Mora", "1-1111-0001", 28, 75.0, 1.75, "Hipertrofia"),
        ("Maria", "Fernandez Castro", "1-1111-0002", 25, 60.0, 1.63, "PerdidaGrasa"),
        ("Jose", "Ramirez Vargas", "2-2222-0003", 32, 84.0, 1.80, "Fuerza"),
        ("Ana", "Solis Quesada", "1-1111-0004", 29, 58.5, 1.62, "Resistencia"),
        ("Luis", "Gomez Alfaro", "3-3333-0005", 35, 90.0, 1.78, "PerdidaGrasa"),
        ("Sofia", "Chacon Jimenez", "1-1111-0006", 24, 55.0, 1.60, "Adaptacion"),
        ("Andres", "Morales Rojas", "4-4444-0007", 30, 79.0, 1.76, "Hipertrofia"),
        ("Lucia", "Vargas Brenes", "1-1111-0008", 27, 63.0, 1.66, "PerdidaGrasa"),
        ("Felipe", "Umana Perez", "2-2222-0009", 34, 86.0, 1.81, "Fuerza"),
        ("Paula", "Herrera Diaz", "1-1111-0010", 26, 61.5, 1.65, "Resistencia"),
        ("Daniel", "Araya Soto", "3-3333-0011", 31, 77.0, 1.74, "Hipertrofia"),
        ("Elena", "Navarro Mendez", "1-1111-0012", 23, 57.0, 1.61, "Adaptacion"),
        ("Gabriel", "Cordero Salas", "4-4444-0013", 36, 92.0, 1.79, "PerdidaGrasa"),
        ("Valeria", "Salazar Ruiz", "1-1111-0014", 28, 64.0, 1.68, "Resistencia"),
        ("Mateo", "Alpizar Vega", "2-2222-0015", 29, 82.0, 1.77, "Fuerza"),
        ("Rebeca", "Madrigal Leon", "1-1111-0016", 33, 66.0, 1.67, "PerdidaGrasa"),
        ("Sebastian", "Campos Arias", "3-3333-0017", 27, 74.0, 1.73, "Hipertrofia"),
        ("Carolina", "Monge Murillo", "1-1111-0018", 25, 59.0, 1.64, "Resistencia"),
        ("Ricardo", "Quesada Arce", "4-4444-0019", 39, 95.0, 1.82, "PerdidaGrasa"),
        ("Mariana", "Calvo Zamora", "1-1111-0020", 22, 54.5, 1.59, "Adaptacion"),
        ("Alejandro", "Esquivel Ortiz", "2-2222-0021", 31, 80.5, 1.76, "Hipertrofia"),
        ("Fabiola", "Segura Villalobos", "1-1111-0022", 28, 62.0, 1.65, "Resistencia"),
        ("Fernando", "Guerrero Marin", "3-3333-0023", 34, 87.5, 1.80, "Fuerza"),
        ("Daniela", "Pacheco Quiros", "1-1111-0024", 26, 60.5, 1.63, "PerdidaGrasa"),
        ("Oscar", "Loria Guzman", "4-4444-0025", 37, 89.0, 1.78, "Hipertrofia"),
        ("Tatiana", "Chaves Sibaja", "1-1111-0026", 30, 65.0, 1.67, "Resistencia"),
        ("Pablo", "Sancho Aguilar", "2-2222-0027", 29, 76.5, 1.75, "Hipertrofia"),
        ("Irene", "Granados Valverde", "1-1111-0028", 24, 56.0, 1.60, "Adaptacion"),
        ("Jorge", "Acosta Venegas", "3-3333-0029", 35, 91.0, 1.81, "Fuerza"),
        ("Monica", "Nunez Fallas", "1-1111-0030", 27, 63.5, 1.66, "PerdidaGrasa"),
        ("Esteban", "Vargas Chacon", "2-1450-0031", 31, 81.0, 1.78, "Hipertrofia"),
        ("Camila", "Morales Rojas", "3-0912-0032", 24, 58.0, 1.60, "Resistencia"),
        ("Diego", "Quesada Alfaro", "4-0774-0033", 35, 88.5, 1.82, "Fuerza"),
        ("Natalia", "Fonseca Brenes", "1-1623-0034", 28, 65.0, 1.67, "Adaptacion"),
        ("Kevin", "Bolaños Mendez", "1-1710-0035", 26, 73.0, 1.74, "Hipertrofia"),
        ("Laura", "Arias Cespedes", "2-1320-0036", 30, 61.0, 1.64, "PerdidaGrasa"),
        ("Hector", "Zuniga Miranda", "3-1410-0037", 33, 85.0, 1.79, "Fuerza"),
        ("Karla", "Porras Oviedo", "4-1520-0038", 25, 57.5, 1.62, "Resistencia"),
        ("Brayan", "Cascante Ulate", "1-1888-0039", 29, 78.0, 1.75, "Hipertrofia"),
        ("Silvia", "Barrantes Solano", "1-1999-0040", 32, 64.5, 1.66, "Adaptacion")
    ];

    /// <summary>
    /// Crea las tablas si no existen y carga los 40 miembros, entrenadores, administrador, clases y mensualidades iniciales.
    /// </summary>
    public static void InicializarSiVacio(FitDbContext db)
    {
        db.Database.EnsureCreated();
        AsegurarColumnasAsistencia(db);

        if (db.UsuariosBasicos.Any())
        {
            return;
        }

        // 1. Administrador
        db.Administradores.Add(new Administrador
        {
            Id = "ADM-01",
            Cedula = "1-0000-0000",
            Nombre = "Administracion",
            Apellidos = "General Fit.CR",
            Correo = "admin@fitcr.com",
            Edad = 35,
            Estado = "Activo",
            Contrasena = "FitCR2026!",
            RequiereCambioContrasena = false,
            Departamento = "Direccion General"
        });

        // 2. Entrenadores (2 Gimnasio + 3 Personales)
        var entGim1 = new EntrenadorGimnasio
        {
            Id = "ENT-1001",
            Cedula = "2-0450-0123",
            Nombre = "Roberto",
            Apellidos = "Castillo Solis",
            Correo = "roberto.castillo@fitcr.com",
            Edad = 34,
            Especialidad = "Acondicionamiento Funcional y Clases Colectivas",
            Turno = "Matutino (05:00 - 13:00)",
            Certificaciones = new List<string> { "CrossFit Level 1", "Instructor de Planta Certificado" }
        };

        var entGim2 = new EntrenadorGimnasio
        {
            Id = "ENT-1002",
            Cedula = "1-0890-0456",
            Nombre = "Andrea",
            Apellidos = "Montero Mora",
            Correo = "andrea.montero@fitcr.com",
            Edad = 29,
            Especialidad = "Spinning, Yoga, Zumba y Movilidad",
            Turno = "Vespertino (13:00 - 21:00)",
            Certificaciones = new List<string> { "Schwinn Indoor Cycling", "Pilates Mat & Yoga" }
        };

        var entPer1 = new EntrenadorPersonal
        {
            Id = "ENT-1003",
            Cedula = "3-0321-0789",
            Nombre = "Marcos",
            Apellidos = "Valverde Quesada",
            Correo = "marcos.valverde@fitcr.com",
            Edad = 38,
            Especialidad = "Powerlifting y Fuerza Maxima",
            TarifaHora = 18000m,
            Certificaciones = new List<string> { "NSCA-CPT", "FMS Functional Movement" }
        };

        var entPer2 = new EntrenadorPersonal
        {
            Id = "ENT-1004",
            Cedula = "1-1122-0334",
            Nombre = "Gabriela",
            Apellidos = "Rivas Chacon",
            Correo = "gabriela.rivas@fitcr.com",
            Edad = 31,
            Especialidad = "Hipertrofia y Nutricion Deportiva",
            TarifaHora = 20000m,
            Certificaciones = new List<string> { "Precision Nutrition L1", "ACE Personal Trainer" }
        };

        var entPer3 = new EntrenadorPersonal
        {
            Id = "ENT-1005",
            Cedula = "4-0199-0882",
            Nombre = "Mauricio",
            Apellidos = "Gomez Artavia",
            Correo = "mauricio.gomez@fitcr.com",
            Edad = 35,
            Especialidad = "Calistenia y Recomposicion Corporal",
            TarifaHora = 17500m,
            Certificaciones = new List<string> { "WCO Calisthenics L2" }
        };

        var entrenadoresPersonales = new[] { entPer1, entPer2, entPer3 };
        var enfoquesDia = new (string Dia, string Enfoque, (string Nombre, int Series, int Reps, double FactorPeso, int Descanso, int Cal)[] Ejercicios)[]
        {
            ("Lunes", "Pecho y Triceps", new[] { ("Press de banca plano", 4, 10, 0.45, 75, 80), ("Aperturas con mancuernas", 3, 12, 0.20, 60, 55), ("Fondos en paralelas", 3, 12, 0.15, 60, 60) }),
            ("Martes", "Espalda y Biceps", new[] { ("Jalon al pecho en polea", 4, 10, 0.40, 75, 75), ("Remo sentado en polea", 4, 12, 0.35, 60, 70), ("Curl de biceps con barra", 3, 12, 0.22, 60, 45) }),
            ("Miercoles", "Piernas y Gluteos", new[] { ("Sentadilla guiada", 4, 10, 0.65, 90, 95), ("Prensa inclinada", 3, 12, 0.80, 90, 90), ("Curl femoral acostado", 3, 12, 0.35, 60, 55) }),
            ("Jueves", "Hombros y Core", new[] { ("Press militar con mancuernas", 4, 10, 0.25, 75, 65), ("Elevaciones laterales", 3, 15, 0.10, 45, 40), ("Plancha abdominal con lastre", 3, 20, 0.12, 45, 50) }),
            ("Viernes", "Cuerpo Completo Funcional", new[] { ("Peso muerto con mancuernas", 4, 10, 0.45, 90, 85), ("Zancadas alternas", 3, 14, 0.20, 60, 75), ("Remo ergonomico cardio", 3, 15, 0.25, 45, 95) })
        };

        // 3. 40 Usuarios Basicos con 5 rutinas, asistencias, mediciones, pagos y facturas
        var usuarios = new List<UsuarioBasico>();
        var pagos = new List<PagoMensualidad>();
        var facturas = new List<Factura>();

        for (int i = 0; i < CatalogoMiembros.Length; i++)
        {
            var info = CatalogoMiembros[i];
            var usrId = $"USR-{1001 + i}";
            var correo = $"{info.Nombre.ToLower(CultureInfo.InvariantCulture)}.{info.Apellidos.Split(' ')[0].ToLower(CultureInfo.InvariantCulture)}@fitcr.com";
            var entAsignado = i < 30 ? entrenadoresPersonales[i % entrenadoresPersonales.Length] : null;
            var fechaReg = DateTime.Today.AddDays(-45);

            var usuario = new UsuarioBasico
            {
                Id = usrId,
                Cedula = info.Cedula,
                Nombre = info.Nombre,
                Apellidos = info.Apellidos,
                Correo = correo,
                Edad = info.Edad,
                PesoKg = info.Peso,
                AlturaM = info.Altura,
                ObjetivoFitness = info.Objetivo,
                PesoObjetivoKg = Math.Round(info.Peso * (info.Objetivo == "PerdidaGrasa" ? 0.92 : 1.04), 1),
                PorcentajeGrasaActual = 20.0 + (i % 8),
                GrasaObjetivoPct = 17.0,
                PorcentajeMusculoActual = 34.0 + (i % 5),
                MusculoObjetivoPct = 38.0,
                FrecuenciaSemanalObjetivo = 4,
                EntrenadorAsignadoId = entAsignado?.Id,
                FechaRegistro = fechaReg.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Estado = "Activo",
                Contrasena = "FitCR2026!",
                RequiereCambioContrasena = false
            };
            usuario.ActualizarIMC();

            if (entAsignado != null)
            {
                entAsignado.ClientesAsignadosIds.Add(usrId);
            }

            // 5 rutinas diferenciadas por dia y enfoque muscular
            var responsableRutina = (Persona?)entAsignado ?? entGim1;
            for (int r = 0; r < enfoquesDia.Length; r++)
            {
                var plan = enfoquesDia[r];
                var rut = new Rutina
                {
                    Id = $"RUT-{usrId}-{r + 1}",
                    Nombre = $"Rutina {plan.Dia} - {plan.Enfoque}",
                    DiaSemana = plan.Dia,
                    Objetivo = info.Objetivo,
                    DuracionMinutos = 55 + (r % 3) * 5,
                    FechaAsignacion = DateTime.Today.AddDays(-5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    FechaVencimiento = (i % 5 == 0 && r == 0)
                        ? DateTime.Today.AddDays(3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                        : DateTime.Today.AddDays(25).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    CreadaPorId = responsableRutina.Id,
                    CreadaPorNombre = responsableRutina.NombreCompleto,
                    UltimaModificacionPorId = responsableRutina.Id,
                    UltimaModificacionPorNombre = responsableRutina.NombreCompleto,
                    UltimoSeguimiento = $"Asignacion inicial por {responsableRutina.NombreCompleto}",
                    Ejercicios = plan.Ejercicios.Select(e => new Ejercicio
                    {
                        Nombre = e.Nombre,
                        Series = e.Series,
                        Repeticiones = e.Reps,
                        PesoKg = Math.Round(info.Peso * e.FactorPeso, 1),
                        DescansoSeg = e.Descanso,
                        CaloriasEstimadas = e.Cal
                    }).ToList()
                };
                usuario.Rutinas.Add(rut);
            }

            // Asistencias variables (primeros usuarios con buena racha, ultimos con menor frecuencia / inactividad > 7 dias)
            var cantAsistencias = i % 6 == 5 ? 2 : 6 + (i % 7);
            var diasDesdeUltima = i % 6 == 5 ? 11 : (i % 4);
            for (int a = 0; a < cantAsistencias; a++)
            {
                var fechaAsis = DateTime.Today.AddDays(-(diasDesdeUltima + a * 2));
                var rutinaUsada = Controllers.RutinaController.ObtenerRutinaDelDia(usuario, fechaAsis) ?? usuario.Rutinas[a % usuario.Rutinas.Count];
                var horaEjemplo = a % 2 == 0 ? "07:30:00" : "18:15:00";
                usuario.HistorialAsistencias.Add(new Asistencia
                {
                    Fecha = fechaAsis.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    HoraIngreso = horaEjemplo,
                    OrigenRegistro = "Registro Inicial",
                    RutinaNombre = rutinaUsada.Nombre,
                    DetalleActividades = Controllers.RutinaController.FormatearDetalleActividades(rutinaUsada.Ejercicios),
                    MinutosEntrenamiento = 55 + (a % 3) * 10,
                    CaloriasQuemadas = 380 + (a % 4) * 45,
                    VolumenLevantadoKg = Math.Round(rutinaUsada.VolumenTotalKg, 0)
                });
            }

            usuario.HistorialMediciones.Add(new Medicion
            {
                Fecha = DateTime.Today.AddDays(-(i % 3 == 0 ? 27 : 10)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                PesoKg = usuario.PesoKg,
                AlturaM = usuario.AlturaM,
                PorcentajeGrasa = usuario.PorcentajeGrasaActual,
                PorcentajeMusculo = usuario.PorcentajeMusculoActual,
                IMC = usuario.IMC,
                Observaciones = "Control antropometrico mensual"
            });

            usuario.Insignias.Add(new Insignia
            {
                Id = "INS-01",
                Nombre = "Bienvenida a Fit.CR",
                Descripcion = "Registro formal completado en el gimnasio.",
                Tipo = "Logro",
                FechaObtencion = usuario.FechaRegistro
            });

            if (cantAsistencias >= 5)
            {
                usuario.Insignias.Add(new Insignia
                {
                    Id = "INS-02",
                    Nombre = "Racha de Hierro",
                    Descripcion = "Ha completado 5 o mas sesiones de entrenamiento.",
                    Tipo = "Logro",
                    FechaObtencion = DateTime.Today.AddDays(-2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                });
            }

            if (diasDesdeUltima > 7)
            {
                usuario.Insignias.Add(new Insignia
                {
                    Id = "INS-SHAME-01",
                    Nombre = "El Fantasma del Gym",
                    Descripcion = $"Mas de {diasDesdeUltima} dias consecutivos sin registrar asistencia.",
                    Tipo = "Verguenza",
                    FechaObtencion = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                });
            }

            usuario.Notificaciones.Add(new Notificacion
            {
                Titulo = "Bienvenido a Fit.CR v2",
                Mensaje = $"Plan activo enfocado en objetivo: {usuario.ObjetivoFitness}.",
                Fecha = DateTime.Today.ToString("yyyy-MM-dd 08:00", CultureInfo.InvariantCulture)
            });

            // Pago de mensualidad (pares pagados con factura, impares proximos a vencer en 3 dias)
            var estaPagado = i % 3 != 0;
            var pagoId = $"PAG-{1001 + i}";
            var monto = entAsignado != null ? 38000m : 28000m;
            var pago = new PagoMensualidad
            {
                Id = pagoId,
                UsuarioId = usrId,
                PeriodoMes = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                Monto = monto,
                FechaVencimiento = estaPagado
                    ? DateTime.Today.AddDays(25).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    : DateTime.Today.AddDays(3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                FechaPago = estaPagado ? DateTime.Today.AddDays(-5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
                Estado = estaPagado ? "Pagado" : "Pendiente",
                MetodoPago = estaPagado ? "Sinpe Movil" : "Pendiente"
            };

            if (estaPagado)
            {
                var subtotal = Math.Round(monto / 1.13m, 2);
                var iva = monto - subtotal;
                var fechaFac = DateTime.Today.AddDays(-5);
                var refFac = $"PAS-{fechaFac:yyyyMMdd}-{1001 + i}";
                pago.ReferenciaTransaccion = refFac;
                var fac = new Factura
                {
                    Id = $"FAC-{1001 + i}",
                    NumeroFactura = $"0010000101{1001 + i:0000000000}",
                    ClaveNumericaHacienda = Controllers.PagoController.GenerarClaveNumericaHacienda(fechaFac, 1001 + i),
                    PagoId = pagoId,
                    UsuarioId = usrId,
                    NombreCliente = usuario.NombreCompleto,
                    CedulaCliente = usuario.Cedula,
                    Concepto = $"Mensualidad Gimnasio ({pago.PeriodoMes})",
                    MetodoPago = "Sinpe Movil",
                    CodigoMedioPagoHacienda = Controllers.PagoController.ObtenerCodigoMedioPagoHacienda("Sinpe Movil"),
                    ReferenciaTransaccion = refFac,
                    Subtotal = subtotal,
                    ImpuestoIva = iva,
                    Total = monto,
                    FechaEmision = DateTime.Today.AddDays(-5).ToString("yyyy-MM-dd 10:00", CultureInfo.InvariantCulture)
                };
                pago.FacturaId = fac.Id;
                facturas.Add(fac);
            }

            pagos.Add(pago);
            usuarios.Add(usuario);
        }

        // 4. Clases Grupales vinculadas a EntrenadorGimnasio con rango horario y rutina del instructor
        var clases = new List<ClaseGrupal>
        {
            new()
            {
                Id = "CLS-01",
                Nombre = "Spinning Alta Intensidad",
                EntrenadorId = "ENT-1002",
                Dia = "Lunes",
                Hora = "06:30",
                HoraFin = "07:20",
                RutinaDescripcion = "10 min rodaje progresivo en resistencia baja | 30 min intervalos de montaña y sprints 4x4 min | 10 min enfriamiento y estiramiento.",
                CupoMaximo = 20,
                Inscritos = new() { "USR-1001", "USR-1002", "USR-1004" }
            },
            new()
            {
                Id = "CLS-02",
                Nombre = "CrossFit Funcional",
                EntrenadorId = "ENT-1001",
                Dia = "Martes",
                Hora = "18:00",
                HoraFin = "19:00",
                RutinaDescripcion = "10 min movilidad articular | Fuerza: 4x8 Thrusters con mancuerna | WOD AMRAP 18 min: 10 kettlebell swings, 12 saltos al cajon y 200 m remo.",
                CupoMaximo = 18,
                Inscritos = new() { "USR-1001", "USR-1003" }
            },
            new()
            {
                Id = "CLS-03",
                Nombre = "Yoga y Movilidad",
                EntrenadorId = "ENT-1002",
                Dia = "Miercoles",
                Hora = "07:00",
                HoraFin = "08:00",
                RutinaDescripcion = "10 min respiracion diafragmatica | 35 min secuencias Vinyasa de apertura de cadera, espalda y balance | 15 min relajacion guiada.",
                CupoMaximo = 22,
                Inscritos = new() { "USR-1002", "USR-1006" }
            },
            new()
            {
                Id = "CLS-04",
                Nombre = "Circuito de Fuerza en Sala",
                EntrenadorId = "ENT-1001",
                Dia = "Jueves",
                Hora = "19:00",
                HoraFin = "20:00",
                RutinaDescripcion = "Circuito por estaciones (4 rondas x 45s trabajo / 20s descanso): prensa, jalon en polea, press pecho guiado, zancadas y plancha.",
                CupoMaximo = 16,
                Inscritos = new() { "USR-1005", "USR-1007" }
            },
            new()
            {
                Id = "CLS-05",
                Nombre = "HIIT Quema Grasa",
                EntrenadorId = "ENT-1001",
                Dia = "Viernes",
                Hora = "17:30",
                HoraFin = "18:15",
                RutinaDescripcion = "Bloque Tabata 8 rondas (20s esfuerzo / 10s pausa): battle ropes, burpees adaptados, escaladores y saltos de cuerda + core final.",
                CupoMaximo = 20,
                Inscritos = new() { "USR-1008", "USR-1009" }
            },
            new()
            {
                Id = "CLS-06",
                Nombre = "Zumba Fitness",
                EntrenadorId = "ENT-1002",
                Dia = "Sabado",
                Hora = "09:00",
                HoraFin = "10:00",
                RutinaDescripcion = "10 min activacion cardiovascular | 40 min coreografias de intensidad moderada-alta (salsa, merengue, ritmo urbano) | 10 min estiramiento.",
                CupoMaximo = 25,
                Inscritos = new() { "USR-1010", "USR-1012" }
            },
            new()
            {
                Id = "CLS-07",
                Nombre = "Hora de Gimnasio Abierto",
                EntrenadorId = "ENT-1001",
                Dia = "Domingo",
                Hora = "10:00",
                HoraFin = "11:30",
                RutinaDescripcion = "Entrenamiento libre supervisado en sala con asistencia tecnica de postura, carga y uso de maquinas guiadas.",
                CupoMaximo = 35,
                Inscritos = new() { "USR-1011" }
            }
        };

        entGim1.ClasesImpartidasIds.AddRange(new[] { "CLS-02", "CLS-04", "CLS-05", "CLS-07" });
        entGim2.ClasesImpartidasIds.AddRange(new[] { "CLS-01", "CLS-03", "CLS-06" });

        var inscripciones = clases
            .SelectMany(c => c.Inscritos.Select(uId => new InscripcionClase
            {
                ClaseGrupalId = c.Id,
                UsuarioBasicoId = uId,
                FechaInscripcion = DateTime.Today.AddDays(-2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            }))
            .ToList();

        db.Entrenadores.AddRange(entGim1, entGim2, entPer1, entPer2, entPer3);
        db.UsuariosBasicos.AddRange(usuarios);
        db.ClasesGrupales.AddRange(clases);
        db.InscripcionesClases.AddRange(inscripciones);
        db.PagosMensualidad.AddRange(pagos);
        db.Facturas.AddRange(facturas);
        db.SaveChanges();
    }

    private static void AsegurarColumnasAsistencia(FitDbContext db)
    {
        if (!db.Database.IsSqlite())
        {
            return;
        }

        var conn = db.Database.GetDbConnection();
        var estabaCerrada = conn.State != ConnectionState.Open;
        if (estabaCerrada)
        {
            conn.Open();
        }

        try
        {
            AsegurarColumnaSqlite(conn, db, "Asistencias", "RutinaNombre", "ALTER TABLE Asistencias ADD COLUMN RutinaNombre TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Asistencias", "DetalleActividades", "ALTER TABLE Asistencias ADD COLUMN DetalleActividades TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "PagosMensualidad", "ReferenciaTransaccion", "ALTER TABLE PagosMensualidad ADD COLUMN ReferenciaTransaccion TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "MetodoPago", "ALTER TABLE Facturas ADD COLUMN MetodoPago TEXT NOT NULL DEFAULT 'Sinpe Movil';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "ReferenciaTransaccion", "ALTER TABLE Facturas ADD COLUMN ReferenciaTransaccion TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "ClaveNumericaHacienda", "ALTER TABLE Facturas ADD COLUMN ClaveNumericaHacienda TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "EmisorNombre", "ALTER TABLE Facturas ADD COLUMN EmisorNombre TEXT NOT NULL DEFAULT 'Fit.CR Centro de Entrenamiento S.A.';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "EmisorCedulaJuridica", "ALTER TABLE Facturas ADD COLUMN EmisorCedulaJuridica TEXT NOT NULL DEFAULT '3-101-845210';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "ActividadEconomicaEmisor", "ALTER TABLE Facturas ADD COLUMN ActividadEconomicaEmisor TEXT NOT NULL DEFAULT '931101 - Gestion de instalaciones deportivas y gimnasios';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "ProveedorSistemasCedula", "ALTER TABLE Facturas ADD COLUMN ProveedorSistemasCedula TEXT NOT NULL DEFAULT '3-101-845210 (FitCR Software v2.0)';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "CodigoCabys", "ALTER TABLE Facturas ADD COLUMN CodigoCabys TEXT NOT NULL DEFAULT '9652000000100';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "CondicionVenta", "ALTER TABLE Facturas ADD COLUMN CondicionVenta TEXT NOT NULL DEFAULT '01 - Contado';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "CodigoMedioPagoHacienda", "ALTER TABLE Facturas ADD COLUMN CodigoMedioPagoHacienda TEXT NOT NULL DEFAULT '06 - SINPE Movil';");
            AsegurarColumnaSqlite(conn, db, "Facturas", "Moneda", "ALTER TABLE Facturas ADD COLUMN Moneda TEXT NOT NULL DEFAULT 'CRC';");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "ImparteClasesGrupales", "ALTER TABLE Entrenadores ADD COLUMN ImparteClasesGrupales INTEGER NOT NULL DEFAULT 1;");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "AceptaNuevosMiembros", "ALTER TABLE Entrenadores ADD COLUMN AceptaNuevosMiembros INTEGER NOT NULL DEFAULT 1;");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "AceptaRutinasPersonalizadas", "ALTER TABLE Entrenadores ADD COLUMN AceptaRutinasPersonalizadas INTEGER NOT NULL DEFAULT 1;");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "LimiteClientesParticulares", "ALTER TABLE Entrenadores ADD COLUMN LimiteClientesParticulares INTEGER NOT NULL DEFAULT 10;");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "HoraEntradaTrabajo", "ALTER TABLE Entrenadores ADD COLUMN HoraEntradaTrabajo TEXT NOT NULL DEFAULT '06:00';");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "HoraSalidaTrabajo", "ALTER TABLE Entrenadores ADD COLUMN HoraSalidaTrabajo TEXT NOT NULL DEFAULT '21:00';");
            AsegurarColumnaSqlite(conn, db, "Entrenadores", "DiasLaborales", "ALTER TABLE Entrenadores ADD COLUMN DiasLaborales TEXT NOT NULL DEFAULT 'Lunes,Martes,Miercoles,Jueves,Viernes,Sabado';");
            AsegurarColumnaSqlite(conn, db, "UsuariosBasicos", "HorarioPreferidoEntreno", "ALTER TABLE UsuariosBasicos ADD COLUMN HorarioPreferidoEntreno TEXT NOT NULL DEFAULT '07:00 - 08:00';");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "HoraInicio", "ALTER TABLE Rutinas ADD COLUMN HoraInicio TEXT NOT NULL DEFAULT '07:00';");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "HoraFin", "ALTER TABLE Rutinas ADD COLUMN HoraFin TEXT NOT NULL DEFAULT '08:00';");
            AsegurarColumnaSqlite(conn, db, "UsuariosBasicos", "NotaObjetivoCliente", "ALTER TABLE UsuariosBasicos ADD COLUMN NotaObjetivoCliente TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "UsuariosBasicos", "SolicitudRutinaPendiente", "ALTER TABLE UsuariosBasicos ADD COLUMN SolicitudRutinaPendiente INTEGER NOT NULL DEFAULT 0;");
            AsegurarColumnaSqlite(conn, db, "UsuariosBasicos", "EntrenadorSolicitudId", "ALTER TABLE UsuariosBasicos ADD COLUMN EntrenadorSolicitudId TEXT;");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "CreadaPorId", "ALTER TABLE Rutinas ADD COLUMN CreadaPorId TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "CreadaPorNombre", "ALTER TABLE Rutinas ADD COLUMN CreadaPorNombre TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "UltimaModificacionPorId", "ALTER TABLE Rutinas ADD COLUMN UltimaModificacionPorId TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "UltimaModificacionPorNombre", "ALTER TABLE Rutinas ADD COLUMN UltimaModificacionPorNombre TEXT NOT NULL DEFAULT '';");
            AsegurarColumnaSqlite(conn, db, "Rutinas", "UltimoSeguimiento", "ALTER TABLE Rutinas ADD COLUMN UltimoSeguimiento TEXT NOT NULL DEFAULT '';");
        }
        finally
        {
            if (estabaCerrada)
            {
                conn.Close();
            }
        }
    }

    private static void AsegurarColumnaSqlite(
        System.Data.Common.DbConnection conn,
        FitDbContext db,
        string tabla,
        string columna,
        string sqlAlter)
    {
        using var cmdInfo = conn.CreateCommand();
        cmdInfo.CommandText = $"PRAGMA table_info({tabla});";
        var columnas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var reader = cmdInfo.ExecuteReader())
        {
            while (reader.Read())
            {
                columnas.Add(reader.GetString(1));
            }
        }

        if (!columnas.Contains(columna))
        {
            db.Database.ExecuteSqlRaw(sqlAlter);
        }
    }
}
