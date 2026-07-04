# TimeTrack+

Aplicación de escritorio para la gestión de fichajes, vacaciones y personal de una empresa, con tres niveles de acceso (Empleado, Responsable, Administrador).

## Índice

- [Qué hace](#qué-hace)
- [Arquitectura](#arquitectura)
- [Tecnologías](#tecnologías)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Modelo de datos](#modelo-de-datos)
- [Roles y permisos](#roles-y-permisos)
- [Puesta en marcha](#puesta-en-marcha)
- [Decisiones de diseño y limitaciones conocidas](#decisiones-de-diseño-y-limitaciones-conocidas)

## Qué hace

TimeTrack+ cubre el día a día de control horario de una empresa pequeña:

- **Login** con email y contraseña, contraseñas guardadas con hash + salt (PBKDF2), nunca en texto plano.
- **Fichaje**: el empleado marca entrada y salida con un botón; si se supera 12h desde la entrada sin fichar salida, el sistema cierra la jornada automáticamente.
- **Vacaciones**: calendario para solicitar días (20 al año). Las solicitudes de un Empleado las aprueba un Responsable; las de un Responsable las aprueba el Admin. El Admin no puede solicitar vacaciones.
- **Estadísticas**: horas trabajadas y resumen de vacaciones (vista personal); ranking de horas por empleado, vacaciones de toda la empresa y alertas de cierres automáticos por superar las 12h (vista Admin).
- **Administración** (solo Admin): alta y baja de empleados/responsables, con contraseña inicial ya hasheada.
- **Configuración**: datos del usuario y cambio de contraseña mediante un código de un solo uso enviado por email.
- **Inicio**: panel con lo más relevante del día (estado del fichaje, días de vacaciones, avisos de gestión para el Admin).

## Arquitectura

El proyecto sigue una arquitectura en capas para mantener la lógica de negocio, el acceso a datos y la interfaz completamente separados:

```
Presentacion   → formularios y controles (WinForms). Solo llama a Negocio.
Negocio        → reglas de negocio y validaciones. Solo llama a DatosAcceso.
DatosAcceso    → toda la conexión y las consultas SQL. Un repositorio por tabla.
Modelos        → clases de datos puras (POCOs), sin lógica.
Comun          → infraestructura transversal (conexión a BD, envío de email, excepción propia de la app).
```

Regla que se mantiene en todo el proyecto: la capa de Presentación nunca construye una consulta SQL, y la capa de Negocio nunca sabe cómo se guarda un email.

**Manejo de errores:** existe una `AppException` propia para errores "esperados" de negocio (credenciales incorrectas, validaciones, fallos de conexión ya traducidos a un mensaje entendible). La interfaz distingue siempre entre `AppException` (se muestra el mensaje tal cual, con `MessageBoxIcon.Warning`) y cualquier otra excepción no prevista (mensaje genérico + `MessageBoxIcon.Error`, para no filtrar detalles técnicos al usuario).

## Tecnologías

| Categoría | Tecnología |
|---|---|
| Lenguaje / plataforma | C# / .NET 8 |
| Interfaz | Windows Forms |
| Base de datos | SQL Server |
| Acceso a datos | ADO.NET puro (`Microsoft.Data.SqlClient`), sin ORM |
| Gráficos | `WinForms.DataVisualization` (el fork mantenido para .NET moderno) |
| Configuración | `System.Configuration.ConfigurationManager` (`App.config`) |
| Seguridad de contraseñas | PBKDF2 (`Rfc2898DeriveBytes`, SHA-256, 100.000 iteraciones, salt de 16 bytes) |
| Envío de email | `System.Net.Mail.SmtpClient` (código de verificación para cambio de contraseña) |
| Control de versiones | Git / GitHub |

## Estructura del proyecto

```
TimeTrackPlus/
├── Modelos/            Usuario, Fichaje, Vacacion, DTOs de estadísticas...
├── Comun/               ConexionBD, EmailHelper, AppException
├── DatosAcceso/         UsuarioRepositorio, FichajeRepositorio, VacacionRepositorio
├── Negocio/             AutenticacionServicio, FichajeServicio, VacacionServicio,
│                        AdministracionServicio, RecuperacionContrasenaServicio
│   └── Seguridad/       PasswordHelper
├── Presentacion/        FrmLogin, FrmHome, FrmRecuperarContrasena,
│                        UcInicio, UcFichaje, UcVacaciones, UcEstadisticas,
│                        UcAdministracion, UcConfiguracion
├── Recursos/            logo.png
├── App.config
└── Program.cs
```

## Modelo de datos

Cuatro tablas en SQL Server (script completo en `script.sql`):

- **Usuarios**: datos personales, rol, hash+salt de la contraseña, código de recuperación temporal.
- **Fichajes**: entrada/salida por día, horas trabajadas, si el cierre fue automático.
- **Vacaciones**: rango de fechas solicitado y estado (Pendiente / Aprobada / Denegada).
- **Configuracion**: reservada para horarios de empresa configurables (no implementada todavía).

`Fichajes` y `Vacaciones` tienen `FOREIGN KEY ... ON DELETE CASCADE` hacia `Usuarios`: al eliminar un usuario se borra también su historial.

## Roles y permisos

| Acción | Empleado | Responsable | Admin |
|---|:---:|:---:|:---:|
| Fichar entrada/salida | ✅ | ✅ | ✅ |
| Solicitar vacaciones | ✅ | ✅ | ❌ |
| Aprobar vacaciones de Empleados | ❌ | ✅ | ❌ |
| Aprobar vacaciones de Responsables | ❌ | ❌ | ✅ |
| Ver estadísticas de toda la empresa | ❌ | ❌ | ✅ |
| Crear/eliminar usuarios | ❌ | ❌ | ✅ |

## Puesta en marcha

1. Ejecutar `script.sql` en SQL Server (crea la BD, las tablas y un usuario Admin de prueba).
2. Abrir la solución en Visual Studio 2022 y restaurar los paquetes NuGet.
3. Editar `App.config`:
   - `connectionStrings` → apuntar a tu instancia de SQL Server.
   - `appSettings` → credenciales SMTP si quieres probar el cambio de contraseña por email (con Gmail hace falta una "contraseña de aplicación", no la contraseña normal de la cuenta).
4. Compilar y ejecutar. Usuario de prueba: `admin@timetrack.com` / la contraseña indicada en `script.sql`.

## Decisiones de diseño y limitaciones conocidas

- **Cambio de contraseña por código, no por enlace**: al ser una app de escritorio (no hay servidor web que reciba el clic de un enlace de email), el patrón elegido es un código de 6 dígitos de un solo uso, válido 15 minutos.
- **Sin concepto de "equipo"**: cualquier Responsable ve y aprueba las vacaciones de todos los Empleados (no hay una asignación de Empleados a un Responsable concreto). Sería la siguiente mejora natural si la empresa creciera.
- **Compatibilidad temporal con contraseñas en texto plano**: los usuarios de prueba sembrados en `script.sql` (excepto el Admin) tienen la contraseña sin hashear; el login lo detecta y lo acepta, pero en cuanto el usuario cambia su contraseña una vez, queda ya hasheada. Es un atajo deliberado solo para los datos de prueba.
