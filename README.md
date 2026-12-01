# Fit.CR v2 - Plataforma Web de Gimnasio

Sistema web integral de gestion de acondicionamiento fisico, control de rutinas adaptativas, administracion de aforos en clases colectivas, gamificacion, control de mensualidades y facturacion desarrollado en **C# (.NET 8.0 / Blazor Server)** con persistencia relacional en **SQLite (Entity Framework Core)** para el curso **Tecnicas de Programacion** de la **Universidad Politecnica Internacional (UPI)**.

---

## Ficha Tecnica del Proyecto

* **Institucion:** Universidad Politecnica Internacional (UPI) - Sede Heredia
* **Curso:** Tecnicas de Programacion
* **Estudiante:** Julio Cesar Garcia Serrano
* **Docente:** Prof. Luis Felipe Mora Umana
* **Repositorio Oficial:** https://github.com/Cesar2511-lin/proyecto-1-fitcr.git
* **Tablero Jira (Iteracion 2):** https://edu-team-ygfq61ur.atlassian.net/jira/software/projects/FIT/boards/2

---

## Arquitectura y Buenas Practicas (v2)

La solucion `src/FitCR.sln` separa limpiamente las responsabilidades en tres proyectos:

1. **`FitCR.Core` (Logica de Negocio, Modelos y Persistencia Relacional):**
   * **Modelos (`Models/`):** Entidades independientes (`Persona`, `UsuarioBasico`, `Entrenador`, `EntrenadorPersonal`, `EntrenadorGimnasio`, `Administrador`, `Rutina`, `Ejercicio`, `Medicion`, `Asistencia`, `Insignia`, `Notificacion`, `ClaseGrupal`, `InscripcionClase`, `PagoMensualidad`, `Factura`), sin clases anidadas.
   * **Patrones de Diseno (`Strategies/` y `Data/`):** Patron **Strategy + Factory** (`IEstrategiaRutina`, `FabricaEstrategiasRutina`) para variar rutinas segun objetivo (*Hipertrofia*, *PerdidaGrasa*, *Fuerza*, *Resistencia*, *Adaptacion*) y patron **Repository** (`IFitRepository`, `FitEfRepository`).
   * **Base de Datos Relacional (`FitDbContext` + EF Core SQLite):** Sustituye los archivos anteriores por `fitcr.db`, autogenerada con `FitDatabaseSeeder` (40 miembros con sus 5 rutinas, 5 entrenadores, 1 administrador, 7 clases grupales, mediciones, pagos y facturas).
   * **Controladores (`Controllers/`):** `UsuarioController`, `RutinaController`, `ClaseController`, `GamificacionController`, `DashboardController`, `PagoController`.

2. **`FitCR.Web` (Capa View en Blazor Server .NET 8):**
   * Reemplaza Windows Forms por entorno web interactivo en Blazor (`/`, `/miembros`, `/rutinas`, `/clases`, `/pagos`, `/gamificacion`, `/notificaciones`).
   * Incluye control RBAC diferenciado entre Administrador, Entrenador Personal (1 a 1, metas y rutinas adaptativas), Entrenador de Gimnasio (turno y clases grupales) y Miembro.
   * Exige contraseña y confirmacion al registrar o al iniciar sesion por primera vez tras un reseteo administrativo.
   * Gestiona mensualidades, alertas automaticas con al menos 5 dias de anticipacion, facturacion imprimible, reset de contraseñas y activacion/desactivacion de usuarios.

3. **`FitCR.Tests` (Pruebas Unitarias y Cobertura xUnit + Coverlet):**
   * 24 pruebas unitarias y de integracion ejecutadas sobre los controladores, estrategias y repositorio EF Core SQLite.
   * **Cobertura global verificada en `FitCR.Core`: 86.77%** (todas las clases de controladores entre 87% y 100%).
   * **Calidad estatica:** `SonarAnalyzer.CSharp` habilitado en toda la solucion con **0 advertencias y 0 errores**.

---

## Guia de Ejecucion Rapida

### Requisitos
* Sistema Operativo Windows 10 o 11.
* **.NET 8.0 SDK** instalado.

### Opcion 1: Script Directo (Recomendado)
Ejecute `iniciar_fitcr.bat` ubicado en la raiz del proyecto para levantar Blazor y abrir `http://localhost:5200`.

### Opcion 2: Linea de Comandos (.NET CLI)
```powershell
dotnet build "src/FitCR.sln"
dotnet test "src/FitCR.Tests/FitCR.Tests.csproj" --collect:"XPlat Code Coverage"
dotnet run --project "src/FitCR.Web/FitCR.Web.csproj" --launch-profile http
```

### Perfiles de Prueba (Clave predeterminada: `FitCR2026!`)
* **Administrador:** `admin@fitcr.com`
* **Entrenador Personal:** `marcos.valverde@fitcr.com`
* **Entrenador de Gimnasio:** `roberto.castillo@fitcr.com`
* **Miembro Basico:** `1-1111-0001`

---

## Documentacion Tecnica

* [Documentacion_Tecnica_FitCR_v2.pdf](documentacion/Documentacion_Tecnica_FitCR_v2.pdf): Incluye portada, indice, decisiones de diseno, diagrama Entidad-Relacion (ER), manual web, resultados de pruebas y conclusiones.
