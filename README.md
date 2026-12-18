# create-dotnet-ddd

Genera una API .NET 10 con **DDD y Clean Architecture**: por capas, con un CRUD de ejemplo, Swagger y pruebas. Arranca sin instalar ninguna base de datos.

```sh
npm create dotnet-ddd@latest
```

```text
Nombre de la solución: mi-app
Modo
❯ Sencillo      capas DDD, en memoria, sin Docker ni CI
  Completo      PostgreSQL, MediatR, Docker y GitHub Actions
  Personalizado eliges cada opción
```

La carpeta del proyecto se llama igual que el nombre.

Al terminar:

```sh
cd mi-app
dotnet run --project src/MiApp.Api
```

Abre http://localhost:5080/swagger y prueba la API.

## Requisitos

- macOS o Linux
- Node.js 22 o superior
- SDK estable de .NET 10
- Python 3.9 o superior y Bash
- Opcionales: Git, Docker y VS Code

La primera generación necesita internet para descargar los paquetes NuGet.

## Modos

| Modo | Qué genera |
|---|---|
| Sencillo | Las cuatro capas con servicios de aplicación y repositorio en memoria. Sin Docker ni CI. Incluye pruebas de dominio, aplicación e integración (sin las de arquitectura). |
| Completo | PostgreSQL, MediatR (CQRS), Docker y Compose, GitHub Actions y todas las pruebas. |
| Personalizado | Te pregunta cada opción, una a una (tabla siguiente). |

## Opciones del modo Personalizado

Escribes el nombre de la solución; lo demás se elige con las flechas y Enter.

| Pregunta | Opciones |
|---|---|
| Base de datos | PostgreSQL, SQL Server, Ninguna (en memoria) |
| MediatR (CQRS) | No: servicios de aplicación. Sí: comandos y consultas |
| CI/CD | Azure DevOps, GitHub Actions, Ninguno |
| Docker y Compose | Sí, No |
| Abrir VS Code al terminar | Sí, No |

## Sin preguntas (flags)

También puedes saltarte el menú, por ejemplo en scripts o CI:

```sh
npm create dotnet-ddd@latest mi-app -- --mode=simple
npm create dotnet-ddd@latest mi-app -- --mode=full --db=sqlserver --open=no
npm create dotnet-ddd@latest mi-app -- --yes
```

| Flag | Valores |
|---|---|
| `--mode` | `simple`, `full`, `custom` |
| `--db` | `none`, `postgres`, `sqlserver` |
| `--mediatr` | `yes`, `no` |
| `--ci` | `azure`, `github`, `none` |
| `--docker` | `yes`, `no` |
| `--open` | `yes`, `no` |
| `--yes` | No pregunta: lo que falte usa los valores base (en memoria, sin MediatR, Docker ni CI) |
| `--dry-run` | Muestra la configuración y no genera nada |

Los flags pisan los valores del modo. Todos usan la forma `--flag=valor`.

El nombre admite puntos y guiones. Con guiones, el archivo `.sln` conserva el nombre y el código usa PascalCase: `mi-app` genera `mi-app.sln` y `MiApp.Domain`.

## Qué genera

```text
mi-app/
├── mi-app.sln
├── src/
│   ├── MiApp.Domain/           Entities, ValueObjects, Events, Exceptions, Repositories, Common/Guards
│   ├── MiApp.Application/      DTOs, Common y Services (o Features con MediatR)
│   ├── MiApp.Infrastructure/   Persistence
│   └── MiApp.Api/              Endpoints, Middlewares, Extensions, Responses
└── tests/
    ├── MiApp.Domain.UnitTests/
    ├── MiApp.Application.UnitTests/
    ├── MiApp.IntegrationTests/
    └── MiApp.ArchitectureTests/
```

Las dependencias apuntan hacia dentro: Api → Application e Infrastructure, Infrastructure → Application → Domain. Las pruebas de arquitectura comprueban que Domain y Application no dependan de las capas exteriores.

Además incluye Central Package Management, respuestas con un contrato único (`code`, `message`, `data` y `error`) y un README propio con la nomenclatura.

## API de ejemplo

`Product` recorre las cuatro capas. Cópialo para tu primera entidad y bórralo cuando no lo necesites.

| Método | Ruta | Qué hace |
|---|---|---|
| `GET` | `/api/products` | Lista los productos |
| `GET` | `/api/products/{id}` | Consulta uno |
| `POST` | `/api/products` | Crea |
| `PUT` | `/api/products/{id}` | Actualiza |
| `DELETE` | `/api/products/{id}` | Elimina |
| `GET` | `/health` | Estado de la API |

```sh
curl -X POST http://localhost:5080/api/products \
  -H 'content-type: application/json' \
  -d '{"name":"Teclado","price":10.5,"currency":"USD"}'
```

Swagger (`/swagger`) y el documento OpenAPI (`/openapi/v1.json`) se publican solo en el entorno Development.

### Contrato de respuesta

Todas las respuestas, de éxito o de error, tienen la misma forma (`ApiResponse<T>`, en `MiApp.Api/Responses`):

| Campo | Tipo | Descripción |
|---|---|---|
| `code` | número | Código HTTP de la respuesta |
| `message` | texto | Resumen corto |
| `data` | objeto, lista o `null` | La carga útil; `null` si no hay |
| `error` | lista de textos | Opcional: solo aparece cuando hay fallos |

```json
{ "code": 200, "message": "OK", "data": { "id": "…", "name": "Teclado", "price": 10.5, "currency": "USD" } }
{ "code": 404, "message": "No encontrado", "data": null, "error": ["No existe Product con id '…'."] }
```

`GlobalExceptionHandler` produce los errores: 400 con el motivo en `error` para las reglas de dominio, 404 para lo que no existe y 500 con un mensaje genérico, sin detalles internos. `DELETE` responde 200 con `data: null`.

## Base de datos

Por defecto los datos se guardan en memoria y se pierden al reiniciar, también si elegiste PostgreSQL o SQL Server.

Con una base de datos se añaden EF Core, la migración inicial y, si incluyes Docker, el servicio en Compose:

- `docker compose up --build` levanta la API y la base; la API queda en http://localhost:8080.
- Para usar la base con `dotnet run`, ejecuta `docker compose up -d db` y pon `Persistence:UseInMemory` en `false` en `appsettings.Development.json`.
- Si el puerto de la base está ocupado, usa la variable `DB_PORT` y ajusta la cadena de conexión.

Las contraseñas incluidas son solo para desarrollo local.

## Lo que no incluye

Autenticación, publicación de los eventos de dominio ni despliegue: los pipelines compilan y prueban.

El generador no sobrescribe carpetas existentes. Si algo falla, deja los archivos para que puedas revisarlos.

## Desarrollo

```sh
npm link            # usa la copia local como create-dotnet-ddd
npm pack --dry-run  # revisa qué se publicaría
npm test            # lógica de modos y CLI
E2E=1 npm test      # además genera proyectos reales (necesita .NET 10 e internet)
```

El código C# generado está en `bin/templates/`: `common/` siempre, más `memory/` o `database/`, y `services/` o `mediatr/`. `__CODE__` se sustituye por el nombre del proyecto.

## Licencia

MIT. Los proyectos generados dependen de paquetes de terceros con sus propias licencias. MediatR se fija en la versión 12.5.0 (Apache 2.0), porque las posteriores usan licencia comercial. La imagen de SQL Server implica aceptar el EULA de Microsoft.
