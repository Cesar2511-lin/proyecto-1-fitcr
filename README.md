# Fit.CR - Plataforma Integral de Gimnasio (v2)

Sistema de informacion web para gestion de acondicionamiento fisico, control de rutinas adaptativas, administracion de aforos en clases colectivas, gamificacion con incentivos, seguimiento antropometrico, control de mensualidades y facturacion desarrollado para el curso **Tecnicas de Programacion** de la **Universidad Politecnica Internacional**.

---

## Ficha Tecnica del Proyecto

* **Institucion:** Universidad Politecnica Internacional (UPI)
* **Facultad y Sede:** Facultad de Ingenieria y Tecnologias de Informacion - Campus Heredia
* **Carrera:** Bachillerato en Ingenieria Informatica
* **Curso:** Tecnicas de Programacion
* **Estudiante:** Julio Cesar Garcia Serrano
* **Docente:** Prof. Luis Felipe Mora Umaña
* **Repositorio Oficial:** https://github.com/Cesar2511-lin/proyecto-1-fitcr.git
* **Tablero Jira Oficial (Iteracion 2):** https://edu-team-ygfq61ur.atlassian.net/jira/software/projects/FIT/boards/2

---

## Arquitectura de Software y Buenas Practicas

El sistema evoluciono de Windows Forms hacia una aplicacion web sobre el lenguaje **C# y la plataforma .NET 8.0 (Blazor Server)**, manteniendo la organizacion por capas y patrones de diseno:

1. **Patron Arquitectonico Modelo-Vista-Controlador (MVC) en Solucion Modular (`src/FitCR.sln`):**
   * **Modelos (`FitCR.Core/Models`):** Entidades de dominio independientes (una clase por archivo, sin clases anidadas): `Persona`, `UsuarioBasico`, `Entrenador`, `EntrenadorPersonal`, `EntrenadorGimnasio`, `Administrador`, `Rutina`, `Ejercicio`, `Medicion`, `ClaseGrupal`, `InscripcionClase`, `Insignia`, `Notificacion`, `Asistencia` (con hora y origen de registro), `PagoMensualidad`, `Factura`, `MetricasDashboard`, `MetricasGlobalesGimnasio` y `TopUsuarioReporte`.
   * **Servicios (`FitCR.Core/Services`):** `ServicioHoraPublica` consulta la fecha y hora oficial de Costa Rica mediante API publica (`timeapi.io`, configurada en `appsettings.json`) con respaldo automatico al reloj local si no hay conexion; `IPasarelaPagos` (`PasarelaPagosLista`) deja desacoplada la integracion futura con pasarelas externas de pago sin almacenar tarjetas ni CVV; y `PoliticasPago` centraliza las 11 clausulas legales vigentes para pagos en linea de Fit.CR.
   * **Estrategias (`FitCR.Core/Strategies`):** Patron de diseno **Strategy + Factory** (`IEstrategiaRutina`, `FabricaEstrategiasRutina`) para variar automaticamente rutinas segun el objetivo fisico del miembro (*Hipertrofia*, *PerdidaGrasa*, *Fuerza*, *Resistencia*, *Adaptacion*).
   * **Controladores (`FitCR.Core/Controllers`):** Orquestacion de logica de negocio, validaciones de integridad y reglas de calculo (`UsuarioController`, `RutinaController`, `ClaseController`, `GamificacionController`, `DashboardController`, `PagoController`).
   * **Vistas Web Blazor (`FitCR.Web/Components/Pages`):** Interfaz web interactiva sustituyendo Windows Forms (`Home.razor`, `Miembros.razor`, `Rutinas.razor`, `Clases.razor`, `Historial.razor`, `Pagos.razor`, `Gamificacion.razor`, `Notificaciones.razor`).
   * **Pruebas Automatizadas (`FitCR.Tests`):** Suite **xUnit + Coverlet** sobre controladores, reglas de negocio, estrategias y repositorio relacional.

2. **Programacion Orientada a Objetos (POO):**
   * Jerarquia con clase base abstracta `Persona` y especializacion de roles mediante herencia y polimorfismo real en `Entrenador` (`ObtenerDescripcionRol`, `PuedeProgramarClasesGrupales`, `PuedePersonalizarMetasCliente`, `ObtenerResumenOperativo`).
   * Encapsulamiento riguroso de colecciones y metricas de salud (`DiasDesdeUltimoEntrenamiento` inicia en 0 dias para miembros nuevos, `CalcularVolumenRealLevantadoKg` inicia en 0 kg hasta registrar sesiones reales).

3. **Patron de Persistencia Repository (`IFitRepository`) sobre Base de Datos Relacional:**
   * En esta segunda iteracion todos los archivos planos (`datos_iniciales.json`) fueron sustituidos por una base de datos relacional **SQLite gestionada con Entity Framework Core 8** (`FitDbContext` y `FitEfRepository`).
   * Al iniciar por primera vez, `FitDatabaseSeeder` genera `fitcr.db` con **40 miembros base** (cada uno con 5 rutinas diferenciadas por grupo muscular, asistencias, mediciones y pagos mensuales), **5 entrenadores**, **1 administrador** y **7 clases grupales**.

4. **Analisis Estatico de Codigo:**
   * Integracion de `SonarAnalyzer.CSharp` en todos los proyectos (`FitCR.Core`, `FitCR.Web`, `FitCR.Tests`) compilando con **0 advertencias y 0 errores**.

---

## Control de Acceso y Matriz de Permisos (RBAC)

El sistema implementa una matriz formal de control de acceso basada en roles (RBAC) que protege la privacidad de los datos personales y de salud:

| Rol de Usuario | Acceso a Gestion de Usuarios | Modificacion de Roles / Estados / Pagos | Prescripcion y Variacion de Rutinas | Clases Grupales y Aforo | Privacidad de Identidad (Cedula) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Administrador** | Gestion total de miembros y entrenadores (alta, baja, edicion, asignacion de entrenador). | Si (activar/desactivar, reset de clave con cambio obligatorio al primer inicio, cobro de mensualidades y facturas). | Audita, asigna, edita y varia rutinas segun objetivo. | Programa y edita clases, administra aforos. | Acceso completo a cedula y datos sensibles. |
| **Entrenador Personal** | Monitoreo de clientes asignados ("Solo mi ambito" / vista general) e historial de mediciones. | No (sin privilegios administrativos ni cobros). | Si (adapta metas por usuario y varia rutinas segun objetivo con Strategy; edita cargas/series/reps). | Inscribe miembros y consulta horarios/rutinas de clase. | **Dato Protegido (enmascarado)** para evitar sustraccion de PII. |
| **Entrenador de Gimnasio** | Evaluacion fisica basica en sala (sin sobrescribir metas privadas de clientes con entrenador personal). | No (sin privilegios administrativos ni cobros). | Si (rutinas generales de adaptacion y planta). | Si (programa y edita clases colectivas, rangos horarios, rutina de leccion y aforos). | **Dato Protegido (enmascarado)** para evitar sustraccion de PII. |
| **Miembro (Usuario Basico)** | **Exclusivamente "Mi Perfil y Mediciones" (no ve a otros miembros ni reportes Top 10).** | No (roles ocultos; consulta sus propios pagos y facturas). | Visualiza ultimas 5 / todas sus rutinas y registra lo que realmente ejecuto en su sesion. | Revisa rutina del instructor y rango horario antes de reservar o cancelar su cupo. | Solo visualiza su propia cedula. |

### Principio de Aislamiento, Privacidad (PII) y Mejoras v2
1. **Aislamiento para Miembros:**
   * La lista general de usuarios y los reportes Top 10 quedan restringidos exclusivamente para Administradores y Entrenadores.
   * La seccion de usuarios se transforma en **"Mi Perfil y Mediciones"** con identificacion en solo lectura y edicion exclusiva de medidas propias e IMC.

2. **Proteccion de Cedula ante Entrenadores:**
   * Los entrenadores visualizan la cedula enmascarada como `"Dato Protegido"` y trabajan unicamente con las metricas antropometricas necesarias (peso, altura, edad, IMC, % grasa y % musculo).

3. **Panel Ejecutivo, Pagos, Facturacion y Mantenimiento (Administrador):**
   * **Dashboard Global (Consola Ejecutiva Desplegable):** Indicadores consolidados del gimnasio (miembros activos/inactivos/bloqueados, entrenadores, cobros por vencer/vencidos y ocupacion de aforo en clases) con detalle desplegable al hacer clic en cada tarjeta y redaccion/envio de recordatorios personalizados para cobros pendientes o vencidos.
   * **Control de Mensualidades y Facturacion (`Pagos y Facturas`):** Administracion de cobros mensuales, generacion automatica de **notificaciones al menos 5 dias antes del vencimiento**, registro de pago (Sinpe Movil, Tarjeta o Efectivo) y emision de **Factura** con desglose de Subtotal, IVA (13%) y Total imprimible.
   * **Mantenimiento de Cuentas:** Activacion y desactivacion de miembros/entrenadores, y **restablecimiento de contraseñas** que activa el cambio obligatorio al primer inicio de sesion.
   * **Auditoria de Gamificacion y Asistencia:** Identificacion de sedentarismo (*"El Fantasma del Gym"*), Top 10 Visitantes / Top 10 Ausentes filtrables por fecha, historial de visitas y turnos de entrenadores.

4. **Gestion de Autenticacion y Cambio Obligatorio al Primer Inicio:**
   * La clave predeterminada de los perfiles iniciales es `FitCR2026!`.
   * Todo registro de usuario nuevo exige ingresar **contraseña y confirmacion**.
   * Cuando un usuario es creado por administracion o su clave es restablecida (`RequiereCambioContrasena = true`), al iniciar sesion por primera vez el sistema exige definir y confirmar su nueva clave personal antes de habilitar el acceso.
   * Cuentas en estado `Inactivo` o `Bloqueado` tienen bloqueado el acceso.

5. **Flujo Diferenciado para Entrenadores y Registro Real de Rutinas:**
   * **Entrenador Personal:** Administra su cartera 1 a 1, adapta metas objetivo individuales (peso, % grasa, % musculo, frecuencia semanal), registra mediciones historicas y varia rutinas por objetivo (*Hipertrofia, PerdidaGrasa, Fuerza, Resistencia, Adaptacion*). Recibe alertas automaticas cuando una rutina vence en <= 5 dias o se acerca una medicion.
   * **Entrenador de Gimnasio:** Administra clases grupales, define rango horario y rutina asignada visible antes de la inscripcion, controla aforos y recibe notificaciones de cupos y reservas.
   * **Ejecucion Real del Miembro:** El miembro puede ajustar en su rutina las series, repeticiones y kilos reales levantados en su entrenamiento del dia para calcular su tonelaje real y calorias quemadas.

---

## Guia de Instalacion y Ejecucion para el Docente

### Requisitos del Sistema
* Sistema Operativo: Windows 10 o Windows 11.
* SDK: .NET 8.0 SDK (version 8.0.400 o superior).

### Metodo 1: Ejecucion Directa mediante Script (Recomendado)
1. Descargue o clone el repositorio en su equipo (rama `master`).
2. Haga doble clic en el archivo `iniciar_fitcr.bat` ubicado en la raiz de la carpeta.
3. El script compila el proyecto web, levanta el servidor Blazor y abre automaticamente `http://localhost:5200` en el navegador.

### Metodo 2: Mediante Linea de Comandos (.NET CLI)
Abra PowerShell o CMD en la raiz del proyecto y ejecute:
```powershell
dotnet build "src/FitCR.sln"
dotnet test "src/FitCR.Tests/FitCR.Tests.csproj" --collect:"XPlat Code Coverage"
dotnet run --project "src/FitCR.Web/FitCR.Web.csproj" --launch-profile http
```

### Metodo 3: Mediante Visual Studio 2022
Abra la solucion `src/FitCR.sln`, establezca `FitCR.Web` como proyecto de inicio y presione `F5`.

---

## Perfiles de Demostracion para Evaluacion Rapida

La pantalla de inicio (`Home.razor`) cuenta con un selector **"Acceso rapido de demostracion por rol"** que autocompleta credenciales (`FitCR2026!`):

1. **Perfil Administrador:** `admin@fitcr.com` | Clave: `FitCR2026!`
2. **Perfil Entrenador Personal:** `marcos.valverde@fitcr.com` | Clave: `FitCR2026!`
3. **Perfil Entrenador de Gimnasio:** `roberto.castillo@fitcr.com` | Clave: `FitCR2026!`
4. **Perfil Miembro Regular:** `1-1111-0001` (`carlos.rodriguez@fitcr.com`) | Clave: `FitCR2026!`
5. **Registro de Nuevos Miembros:** Boton **"Registrarse como Nuevo Miembro"** con validacion de contraseña, confirmacion, calculo automatico de IMC e inicio con **0 dias inactivos** y **0 kg de tonelaje real**.

---

## Modulos Funcionales de la Aplicacion (v2)

* **Panel Principal / Dashboard:** Para miembros, tarjetas KPI filtrables por rango de fechas (`Desde` / `Hasta`), boton separado **"Marcar Asistencia Ahora (Hora Real)"** conectado a la API publica de hora de Costa Rica (`ObtenerRutinaDelDia` toma automaticamente la rutina correspondiente al dia actual para registrar volumen, duracion y calorias), tonelaje real vs. planificado, dias inactivos, metas y diagnostico preventivo. Para Administracion, **Consola Ejecutiva con 4 tarjetas desplegables al clic** que muestran el detalle completo de miembros, entrenadores, ocupacion en clases y **cobros por vencer/vencidos**, manteniendo fijos los datos reales del miembro y cobro (`ConstruirEncabezadoFijoCobro`) mientras el administrador adapta o agrega el texto adicional y envia notificaciones individuales o masivas (`EnviarNotificacionCobroPersonalizada`).
* **Gestion de Usuarios / Mi Perfil / Entrenadores:** Control RBAC completo; en **Mi Perfil**, el miembro visualiza su **entrenador asignado actual** (o sala), puede **cambiar de entrenador** notificando al anterior, al nuevo y al propio miembro (`AsignarEntrenadorAUsuario`), e indicar su objetivo deseado, horario preferido, meta y comentarios en un formulario con **advertencias previas** para enviarlo **directamente a un entrenador especifico o de forma Global** a todos los entrenadores (`SolicitarRutinaPersonalizada`); mientras que **cada entrenador configura su disponibilidad** (*Acepta nuevos usuarios* / *Acepta rutinas personalizadas*), su **limite de clientes particulares** (`LimiteClientesParticulares`), su **horario laboral** (`HoraEntradaTrabajo`, `HoraSalidaTrabajo`, `DiasLaborales`) y puede **aceptar o rechazar** solicitudes particulares con motivo (`ResponderSolicitudParticular`).
* **Rutinas y Ejercicios:** Vista de ultimas 5 rutinas con **activacion automatica de la rutina correspondiente al dia real de la semana** (segun la hora de Costa Rica, permitiendo consultar otras rutinas con el boton **"Ver"**), control de aumentos de carga y registro de entrenamiento real ejecutado para el miembro; mientras que para **Entrenadores** presenta una vista simplificada con dos pestañas (**Rutinas Personales** en 2 pasos con horario `HoraInicio`-`HoraFin`, advertencia solo si choca con una **Clase Grupal** (sin bloquear coincidencias entre rutinas personales de distintos usuarios), panel global de **Solicitudes Pendientes** con botones **Aceptar / Rechazar**, seguimiento semanal y **trazabilidad de quien creo, modifico o dio seguimiento a cada rutina**, notificando a todos los involucrados, y **Rutinas de Clases Grupales**), sin limitacion por dia ni asignacion.
* **Clases Grupales y Aforo:** Vista previa obligatoria de la **rutina asignada por el instructor** y del **rango horario completo** antes de confirmar inscripcion. Un mismo entrenador puede actuar como entrenador personal 1 a 1 y tambien impartir clases grupales (`ImparteClasesGrupales`). Al programar o editar una clase grupal, `VerificarConflictosHorario` revisa en vivo si choca con la **jornada laboral del instructor**, con **otra clase grupal** o con **rutinas personalizadas con horario de los usuarios**, mostrando advertencias y exigiendo confirmacion antes de guardar.
* **Historial de Visitas:** Selector de fechas (`Desde` / `Hasta` y botones rapidos como *Hoy*, *7 dias*, *30 dias*, *60 dias*) tanto para miembros como en auditoria global, con **desglose detallado de actividades** por sesion (rutina ejecutada, ejercicio por ejercicio con series, repeticiones y carga, hora oficial, origen, clases grupales inscritas y turnos de entrenadores).
* **Pagos, Pasarela y Facturas:** Mensualidades con **desglose individual al seleccionar un Miembro activo** (Total pagado, Subtotal, IVA 13%, saldo pendiente, metodo, referencia y facturas), alertas automaticas >= 5 dias antes del cobro, **factura electronica imprimible con logotipo institucional (`fitcr-logo.svg`) y campos del Anexo Tecnico v4.4 de Hacienda Costa Rica** (Clave Numerica de 50 digitos, consecutivo oficial, emisor con cedula juridica, actividad economica CIIU 4, proveedor de sistemas, codigo CABYS de 13 digitos, condicion de venta, codigo oficial de medio de pago v4.4, referencia de transaccion, Subtotal e IVA 13%) y **blindaje previo por rol**: el miembro selecciona su forma de pago digital (**Tarjeta** por pasarela o **Transferencia / SINPE Movil** con numero de comprobante obligatorio), revisa el resumen *Total / Por Cancelar*, lee y acepta expresamente las 11 clausulas de **"Politicas para Pago en Linea - Fit.CR Centro de Entrenamiento S.A."** (`PoliticasPago`) antes de pulsar **"Formalizar Pago"** (`IPasarelaPagos`), mientras los pagos de contado (`Efectivo`) quedan restringidos exclusivamente a Administracion tras revisar el pago.
* **Insignias, Gamificacion y Top 10:** Insignias por metas de asistencia, grasa y musculo; alertas de descanso tras 5 visitas semanales; *"El Fantasma del Gym"* y reportes Top 10 (exclusivos para Administracion/Entrenadores).
* **Notificaciones:** Bandeja cronologica para miembros y entrenadores (el entrenador visualiza primero sus propias alertas tecnicas sin exponer avisos financieros privados de clientes) con opcion de marcar leida y **eliminar individualmente o todas las leidas**.

---

## Pruebas Unitarias y Cobertura

* Proyecto `src/FitCR.Tests/` implementado con **xUnit** y **Coverlet** (**30 pruebas aprobadas**, **88.19% de cobertura** en `FitCR.Core`) sobre todos los controladores, estrategias de rutina, servicio de hora publica, conector de pasarela, politicas de pago y repositorio SQLite (`FitEfRepository`), superando el **80% de cobertura** requerido.

---

## Estructura del Repositorio

* `/src/FitCR.Core/`: Modelos, estrategias, contexto EF Core SQLite (`FitDbContext`, `FitDatabaseSeeder`, `FitEfRepository`) y controladores.
* `/src/FitCR.Web/`: Aplicacion Web en **Blazor Server (.NET 8)**.
* `/src/FitCR.Tests/`: Suite de pruebas unitarias y de integracion (**xUnit**).
* `/documentacion/`:
  * `Entregable_1_Planificacion_FitCR.pdf`
  * `Documentacion_Tecnica_FitCR.pdf` (Version 1)
  * `Documentacion_Tecnica_FitCR_v2.pdf` (Version 2 con Diagrama ER, arquitectura web, pruebas y manual de ejecucion).
* `iniciar_fitcr.bat` y `README.md`.
