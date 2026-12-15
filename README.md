# create-dotnet-ddd

Generador interactivo de APIs .NET 10 con DDD y Clean Architecture.

```sh
npm create dotnet-ddd@latest
```

Requisitos: macOS o Linux, Node 22+, Bash, Python 3.9+ y el SDK estable de .NET 10. Git, Docker y VS Code son opcionales. La primera generación necesita conexión a internet para descargar los paquetes NuGet.

## Preguntas

Escribe el nombre de la solución (por ejemplo `FlagCore`, `Acme.Billing` o `mt-mkt-forms-be`) y la carpeta del repositorio (Enter usa el nombre de la solución); elige el resto con flechas y Enter. Con guiones, el archivo `.sln` conserva el nombre y los proyectos y namespaces usan PascalCase (`MtMktFormsBe`).

| Pregunta | Opciones |
|---|---|
| Base de datos | PostgreSQL, SQL Server, Ninguna (en memoria) |
| MediatR (CQRS) | No (servicios de aplicación), Sí (comandos y consultas; versión 12.5.0, Apache 2.0) |
| CI/CD | Azure DevOps, GitHub Actions, Ninguno |
| Docker y Compose | Sí, No |
| Abrir VS Code al terminar | Sí, No |

## Qué genera

- Cuatro capas (Domain, Application, Infrastructure, Api) y cuatro proyectos de pruebas, con Central Package Management.
- Un recurso de ejemplo, `Product`, con CRUD completo: entidad, value object, evento, repositorio, DTOs, servicio o comandos y consultas, y endpoints.
- Swagger (`/swagger`), OpenAPI (`/openapi/v1.json`), health (`/health`) y errores en formato ProblemDetails.
- Funciona en memoria sin instalar ninguna base de datos. Con PostgreSQL o SQL Server añade EF Core, la migración inicial y el servicio en Compose; se activa con `Persistence:UseInMemory=false`.

El proyecto generado incluye su propio README con la nomenclatura y los comandos. CI no despliega. No hay autenticación ni publicación de eventos de dominio. No sobrescribe repositorios existentes; si falla, deja los archivos para diagnóstico.

## Desarrollo

```sh
npm link            # usa la copia local como create-dotnet-ddd
npm pack --dry-run  # revisa qué se publicaría
```

El código C# generado está en `bin/templates/`: `common/` siempre, más `memory/` o `database/`, y `services/` o `mediatr/`. `__CODE__` se sustituye por el nombre del proyecto.

## Licencia

MIT. Los proyectos generados dependen de paquetes de terceros con sus propias licencias; con PostgreSQL o SQL Server, Docker descarga además las imágenes oficiales (la de SQL Server implica aceptar el EULA de Microsoft).
