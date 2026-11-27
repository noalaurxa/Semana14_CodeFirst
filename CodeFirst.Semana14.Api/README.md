# CodeFirst.Semana14.Api

ASP.NET Core Web API en .NET 10 con EF Core Code First, SQL Server y JWT. Las tablas se crean mediante migraciones; el contexto usa `DefaultConnection` hacia la base `sem14_api`.

## Requisitos y ejecución

- .NET 10 SDK y una instancia de SQL Server accesible según `appsettings.json`.
- Restaurar paquetes: `dotnet restore`.
- Crear la base de datos desde la consola de Administrador de paquetes de Visual Studio:

```powershell
Add-Migration InitialCreate
Update-Database
```

También puede usarse `dotnet ef migrations add InitialCreate` y `dotnet ef database update`.
- Ejecutar con `dotnet run` o perfil HTTPS de `Properties/launchSettings.json` (https://localhost:7107).
- Configura el servidor SQL local si la instancia `DESKTOP-C49ACRB\SQLEXPRESS` no coincide con tu equipo. No guardar secretos reales en configuración versionada.
- Pruebas completas en `CodeFirst.Semana14.Api.http`; actualiza `@host` con el puerto HTTPS de launchSettings y reemplaza `@token` con el valor de login.

## Autenticación

`POST /api/auth/login` acepta `Username` y `Password`. Usuario demo: `admin` / `123456`. Devuelve `{ "token": "..." }`. El JWT usa HS256 y expira en 60 minutos. `Jwt:Key`, issuer y audience están en `appsettings.json`. Todos los endpoints de negocio requieren `Authorization: Bearer <token>`; una credencial de login incorrecta devuelve 401.

Ejemplos CURL (ajusta el puerto local):

```bash
curl -k -X POST https://localhost:7107/api/auth/login -H "Content-Type: application/json" -d '{"username":"admin","password":"123456"}'
curl -k -X POST https://localhost:7107/api/grades -H "Authorization: Bearer TU_TOKEN" -H "Content-Type: application/json" -d '{"name":"Ciclo 1","description":"Primer ciclo"}'
```

## Endpoints

| Método | Ruta | Descripción | Body |
|---|---|---|---|
| POST | `/api/auth/login` | Login anónimo | `Username`, `Password` |
| POST | `/api/grades` | Insertar grado | `Name`, `Description` |
| DELETE | `/api/grades` | Eliminar grado (409 si tiene estudiantes) | `Id` |
| POST | `/api/courses` | Insertar curso | `Name`, `Credit` |
| DELETE | `/api/courses` | Eliminar curso (409 si tiene matrículas) | `Id` |
| POST | `/api/students` | Insertar estudiante; `Grade` es IdGrade | `Grade`, `FirstName`, `LastName`, `Phone`, `Email` |
| PUT | `/api/students/contact` | Actualizar contacto | `Id`, `Phone`, `Email` |
| PUT | `/api/students/personal` | Actualizar datos personales | `Id`, `FirstName`, `LastName` |
| POST | `/api/students/by-grade` | Insertar lista de estudiantes | `IdGrade`, `List` |
| DELETE | `/api/courses/list` | Eliminar lista de cursos (409 con dependencias) | `List` de `{IdCourse}` |
| POST | `/api/enrollments` | Matricular en cursos | `IdStudent`, `List` de `{IdCourse}` |

Se validan campos con DataAnnotations, las relaciones usan `Restrict`, y las operaciones de lista usan transacciones. La matrícula duplicada estudiante/curso se impide con validación y un índice único. CORS `AllowAll` permite cualquier origen, encabezado y método.

## Organización Git sugerida

Mantener `main` para entregas estables, `develop` para integración y ramas `feature/<alcance>` para cada cambio; hacer commits pequeños y enfocados. `.gitignore` excluye `bin/`, `obj/`, `.vs/` y `Migrations/` según el requerimiento (añade las migraciones al control de versiones solo si el equipo decide conservarlas).

Commits Conventional Commits sugeridos:

- `feat: add EF Core entities and SQL Server context`
- `feat: add JWT login and CORS policy`
- `feat: implement course, grade and student endpoints`
- `feat: add transactional enrollments and bulk operations`
- `docs: add API usage and HTTP examples`
- `chore: configure gitignore and remove OpenAPI template`
