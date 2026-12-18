#!/usr/bin/env bash
set -euo pipefail

command -v dotnet >/dev/null || { echo 'Instala el SDK de .NET 10.' >&2; exit 1; }
command -v python3 >/dev/null || { echo 'Instala Python 3 para centralizar los paquetes NuGet.' >&2; exit 1; }
dotnet --list-sdks | grep -q '^10\.' || { echo 'Se requiere el SDK .NET 10.' >&2; exit 1; }

NAME=${1:?Nombre requerido}
REPO=${2:?Repositorio requerido}
PIPELINE=${3:-azure}
DOCKER=${4:-yes}
OPEN=${5:-yes}
DATABASE=${6:-none}
MEDIATR=${7:-no}
ARCH=${8:-yes}
MODE=${9:-custom}
[[ "$MEDIATR" =~ ^(yes|no)$ ]] || { echo 'MediatR: yes o no.' >&2; exit 1; }
[[ "$ARCH" =~ ^(yes|no)$ ]] || { echo 'Pruebas de arquitectura: yes o no.' >&2; exit 1; }
[[ "$MODE" =~ ^(simple|full|custom)$ ]] || { echo 'Modo: simple, full o custom.' >&2; exit 1; }
[[ "$DATABASE" =~ ^(none|postgres|sqlserver)$ ]] || { echo 'Base de datos no válida: none, postgres o sqlserver.' >&2; exit 1; }
[[ "$NAME" =~ ^[A-Za-z][A-Za-z0-9]*([.][A-Za-z][A-Za-z0-9]*|-[A-Za-z0-9]+)*$ ]] || exit 1
[[ "$REPO" =~ ^[A-Za-z0-9][A-Za-z0-9._-]*$ ]] || exit 1
[[ ! -e "$REPO" ]] || { echo 'La carpeta ya existe.' >&2; exit 1; }
# C# no admite guiones en namespaces: mt-mkt-forms-be -> MtMktFormsBe.
CODE=$(printf '%s' "$NAME" | awk -F. '{for(i=1;i<=NF;i++){n=split($i,p,"-"); if(n>1){$i=""; for(j=1;j<=n;j++) $i=$i toupper(substr(p[j],1,1)) substr(p[j],2)}} print}' OFS=.)
DEFAULT=$(printf '%s' "$NAME" | sed -E 's/([a-z0-9])([A-Z])/\1-\2/g; s/\./-/g' | tr '[:upper:]' '[:lower:]')
DEFAULT=${DEFAULT%-be}-be
DB_NAME=$(printf '%s' "$CODE" | tr '[:upper:].' '[:lower:]_')
DB_PASSWORD_LOCAL='Local_dev_123!'
COMPOSE_PASSWORD='${DB_PASSWORD:-Local_dev_123!}'
VARIANT=memory; USE_PROVIDER=''
if [[ "$MEDIATR" == yes ]]; then
  APP_VARIANT=mediatr; APP_DIR=Features
  APP_FOLDERS='`DTOs`, `Features` (comandos y consultas), `Common` (excepciones, mapeos, behaviors)'
  APP_NAMING='| Comando | `CreateProductCommand` y `CreateProductCommandHandler` |
| Consulta | `GetProductByIdQuery` y `GetProductByIdQueryHandler` |'
else
  APP_VARIANT=services; APP_DIR=Services
  APP_FOLDERS='`DTOs`, `Services`, `Common` (excepciones y mapeos)'
  APP_NAMING='| Servicio | `IProductService` y `ProductService` |'
fi
case "$DATABASE" in
  postgres)
    VARIANT=database
    PROVIDER=Npgsql.EntityFrameworkCore.PostgreSQL; USE_PROVIDER=UseNpgsql
    CONNECTION="Host=localhost;Port=5432;Database=$DB_NAME;Username=postgres;Password=$DB_PASSWORD_LOCAL"
    COMPOSE_CONNECTION="Host=db;Port=5432;Database=$DB_NAME;Username=postgres;Password=$COMPOSE_PASSWORD" ;;
  sqlserver)
    VARIANT=database
    PROVIDER=Microsoft.EntityFrameworkCore.SqlServer; USE_PROVIDER=UseSqlServer
    CONNECTION="Server=localhost,1433;Database=$DB_NAME;User Id=sa;Password=$DB_PASSWORD_LOCAL;TrustServerCertificate=True"
    COMPOSE_CONNECTION="Server=db,1433;Database=$DB_NAME;User Id=sa;Password=$COMPOSE_PASSWORD;TrustServerCertificate=True" ;;
esac
TEMPLATES="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/templates"
mkdir "$REPO"
cd "$REPO"
SDK=$(dotnet --list-sdks | awk '$1 ~ /^10\.[0-9]+\.[0-9]+$/ {v=$1} END {print v}')
[[ -n "$SDK" ]] || { echo 'Se necesita un SDK .NET 10 estable.' >&2; exit 1; }
cat > global.json <<EOF
{"sdk":{"version":"$SDK","rollForward":"latestFeature"}}
EOF

echo 'Creando solución y proyectos...'
dotnet new sln -n "$NAME" --format sln
mkdir -p src tests
for LAYER in Domain Application Infrastructure; do
  dotnet new classlib -n "$CODE.$LAYER" -o "src/$CODE.$LAYER" -f net10.0 --no-restore
done
dotnet new webapi -n "$CODE.Api" -o "src/$CODE.Api" -f net10.0 --no-restore
TEST_PROJECTS=(Domain.UnitTests Application.UnitTests IntegrationTests)
[[ "$ARCH" == yes ]] && TEST_PROJECTS+=(ArchitectureTests)
for TEST in "${TEST_PROJECTS[@]}"; do
  dotnet new xunit -n "$CODE.$TEST" -o "tests/$CODE.$TEST" -f net10.0 --no-restore
done
dotnet sln "$NAME.sln" add src/*/*.csproj tests/*/*.csproj
ref() { dotnet add "$1" reference "$2"; }
ref "src/$CODE.Application" "src/$CODE.Domain"
ref "src/$CODE.Infrastructure" "src/$CODE.Domain"
ref "src/$CODE.Infrastructure" "src/$CODE.Application"
ref "src/$CODE.Api" "src/$CODE.Application"
ref "src/$CODE.Api" "src/$CODE.Infrastructure"
ref "tests/$CODE.Domain.UnitTests" "src/$CODE.Domain"
ref "tests/$CODE.Application.UnitTests" "src/$CODE.Application"
ref "tests/$CODE.IntegrationTests" "src/$CODE.Api"
if [[ "$ARCH" == yes ]]; then
  for LAYER in Domain Application Infrastructure Api; do
    ref "tests/$CODE.ArchitectureTests" "src/$CODE.$LAYER"
  done
fi
# Los paquetes de Microsoft se fijan a la línea 10: el proyecto es net10.0.
add_package() { dotnet add "$1" package "$2" --version "${3:-10.0.*}"; }
add_package "src/$CODE.Application" Microsoft.Extensions.DependencyInjection.Abstractions
add_package "src/$CODE.Infrastructure" Microsoft.Extensions.DependencyInjection.Abstractions
add_package "src/$CODE.Infrastructure" Microsoft.Extensions.Configuration.Abstractions
add_package "src/$CODE.Api" Swashbuckle.AspNetCore.SwaggerUI '10.*'
add_package "tests/$CODE.IntegrationTests" Microsoft.AspNetCore.Mvc.Testing
if [[ "$MEDIATR" == yes ]]; then
  # 12.5.0 es la última versión con licencia Apache 2.0; las posteriores usan licencia comercial.
  add_package "src/$CODE.Application" MediatR 12.5.0
  add_package "src/$CODE.Application" Microsoft.Extensions.Logging.Abstractions
fi
if [[ "$DATABASE" != none ]]; then
  add_package "src/$CODE.Infrastructure" "$PROVIDER"
  add_package "src/$CODE.Infrastructure" Microsoft.EntityFrameworkCore.Relational
  add_package "src/$CODE.Api" Microsoft.EntityFrameworkCore.Design
  dotnet new tool-manifest
  dotnet tool install dotnet-ef --version '10.0.*'
fi
find src -name Class1.cs -delete
find tests -name UnitTest1.cs -delete
find src -name '*.http' -delete
for DIR in Entities ValueObjects Events Exceptions Repositories Common/Guards Services; do mkdir -p "src/$CODE.Domain/$DIR"; done
for DIR in DTOs "$APP_DIR" Common; do mkdir -p "src/$CODE.Application/$DIR"; done
for DIR in Persistence/Configurations Persistence/Repositories Persistence/Migrations Security Caching Services; do mkdir -p "src/$CODE.Infrastructure/$DIR"; done
for DIR in Endpoints Middlewares Extensions Responses; do mkdir -p "src/$CODE.Api/$DIR"; done

echo 'Copiando el código base...'
python3 - "$TEMPLATES" "$CODE" "$USE_PROVIDER" "$ARCH" "$VARIANT" "$APP_VARIANT" <<'PY'
import sys
from pathlib import Path
templates, code, use_provider, arch, *variants = Path(sys.argv[1]), *sys.argv[2:]
# plantilla src/Domain/X.cs -> src/<CODE>.Domain/X.cs
for layer in ('common', *variants):
    for source in sorted((templates / layer).rglob('*.cs')):
        area, project, *rest = source.relative_to(templates / layer).parts
        if project == 'ArchitectureTests' and arch == 'no':
            continue
        target = Path(area, f'{code}.{project}', *rest)
        target.parent.mkdir(parents=True, exist_ok=True)
        text = source.read_text(encoding='utf-8')
        target.write_text(text.replace('__CODE__', code).replace('__USE_PROVIDER__', use_provider), encoding='utf-8')
PY
find src tests -type d -empty -exec touch '{}/.gitkeep' \;

cat > "src/$CODE.Api/Properties/launchSettings.json" <<EOF
{
  "\$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:5080",
      "environmentVariables": { "ASPNETCORE_ENVIRONMENT": "Development" }
    }
  }
}
EOF
if [[ "$DATABASE" != none ]]; then
  # En local arranca en memoria; con Persistence:UseInMemory=false usa la base de datos.
  python3 - "src/$CODE.Api/appsettings.Development.json" "$CONNECTION" <<'SETTINGS'
import json, sys
from pathlib import Path
path = Path(sys.argv[1])
settings = json.loads(path.read_text(encoding='utf-8-sig'))
settings['ConnectionStrings'] = {'Database': sys.argv[2]}
settings['Persistence'] = {'UseInMemory': True}
path.write_text(json.dumps(settings, indent=2) + '\n')
SETTINGS
fi
# Centralize exactly the versions generated by the installed SDK.
echo 'Configurando Central Package Management...'
python3 <<'PY'
from pathlib import Path
import json
import xml.etree.ElementTree as ET
versions = {}
changes = []
for path in sorted(Path('.').glob('*/*/*.csproj')):
    tree = ET.parse(path)
    for ref in tree.getroot().iter('PackageReference'):
        name = ref.get('Include')
        version = ref.get('Version')
        child = ref.find('Version')
        if version is None and child is not None:
            version = child.text
        if not name or not version:
            continue
        if '*' in version:
            # CPM no admite comodines: se usa la versión que resolvió la restauración.
            assets = json.loads((path.parent / 'obj' / 'project.assets.json').read_text())
            version = next(key.split('/')[1] for key in assets['libraries']
                           if key.split('/')[0].lower() == name.lower())
        if name in versions and versions[name] != version:
            raise SystemExit(f'Conflicto de versiones: {name}')
        versions[name] = version
        ref.attrib.pop('Version', None)
        if child is not None:
            ref.remove(child)
    changes.append((path, tree))
root = ET.Element('Project')
props = ET.SubElement(root, 'PropertyGroup')
ET.SubElement(props, 'ManagePackageVersionsCentrally').text = 'true'
group = ET.SubElement(root, 'ItemGroup')
for name, version in sorted(versions.items()):
    ET.SubElement(group, 'PackageVersion', Include=name, Version=version)
for path, tree in changes + [(Path('Directory.Packages.props'), ET.ElementTree(root))]:
    ET.indent(tree, space='  ')
    tree.write(path, encoding='unicode')
    with path.open('a') as f: f.write('\n')
PY
cat > Directory.Build.props <<'EOF'
<Project>
  <PropertyGroup>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <Deterministic>true</Deterministic>
  </PropertyGroup>
</Project>
EOF
dotnet new gitignore
dotnet new editorconfig
cat > Dockerfile <<EOF
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY . .
RUN dotnet restore src/$CODE.Api/$CODE.Api.csproj
RUN dotnet publish src/$CODE.Api/$CODE.Api.csproj -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
USER app
ENTRYPOINT ["dotnet", "$CODE.Api.dll"]
EOF
cat > .dockerignore <<'EOF'
**/bin
**/obj
.git
.vscode
TestResults
EOF
cat > compose.yaml <<EOF
services:
  api:
    build: .
    ports:
      - "8080:8080"
    environment:
      ASPNETCORE_ENVIRONMENT: Development
EOF
if [[ "$DATABASE" != none ]]; then
  # Las primeras líneas continúan el servicio "api".
  cat >> compose.yaml <<EOF
      ConnectionStrings__Database: "$COMPOSE_CONNECTION"
      Persistence__UseInMemory: "false"
    depends_on:
      db:
        condition: service_healthy
  db:
EOF
  if [[ "$DATABASE" == postgres ]]; then
    cat >> compose.yaml <<EOF
    image: postgres:18-alpine
    environment:
      POSTGRES_PASSWORD: "$COMPOSE_PASSWORD"
      POSTGRES_DB: $DB_NAME
    ports:
      - "127.0.0.1:\${DB_PORT:-5432}:5432"
    volumes:
      - db-data:/var/lib/postgresql
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -h 127.0.0.1 -U postgres -d $DB_NAME"]
EOF
  else
    cat >> compose.yaml <<EOF
    image: mcr.microsoft.com/mssql/server:2022-latest
    platform: linux/amd64
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "$COMPOSE_PASSWORD"
    ports:
      - "127.0.0.1:\${DB_PORT:-1433}:1433"
    volumes:
      - db-data:/var/opt/mssql
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools18/bin/sqlcmd -C -b -S localhost -U sa -P \"\$\$MSSQL_SA_PASSWORD\" -Q 'SELECT 1'"]
EOF
  fi
  cat >> compose.yaml <<EOF
      interval: 5s
      timeout: 5s
      retries: 30
volumes:
  db-data:
EOF
fi
cat > azure-pipelines.yml <<EOF
trigger:
  branches:
    include:
      - main
      - develop
pool:
  vmImage: ubuntu-latest
variables:
  buildConfiguration: Release
stages:
  - stage: Build
    jobs:
      - job: BuildAndTest
        steps:
          - task: UseDotNet@2
            inputs:
              packageType: sdk
              useGlobalJson: true
          - script: dotnet restore $NAME.sln
            displayName: Restore
          - script: dotnet build $NAME.sln -c \$(buildConfiguration) --no-restore
            displayName: Build
          - script: dotnet test $NAME.sln -c \$(buildConfiguration) --no-build --logger trx --results-directory \$(Agent.TempDirectory)/test-results
            displayName: Test
          - task: PublishTestResults@2
            condition: succeededOrFailed()
            inputs:
              testResultsFormat: VSTest
              testResultsFiles: '\$(Agent.TempDirectory)/test-results/**/*.trx'
          - script: dotnet publish src/$CODE.Api/$CODE.Api.csproj -c \$(buildConfiguration) --no-build -o \$(Build.ArtifactStagingDirectory)/api
            displayName: Publish API
          - publish: \$(Build.ArtifactStagingDirectory)/api
            artifact: api
          - script: docker build -t $DEFAULT:\$(Build.BuildId) .
            displayName: Validate Docker image
EOF
if [[ "$PIPELINE" == github ]]; then
  mkdir -p .github/workflows
  cat > .github/workflows/ci.yml <<EOF
name: CI
on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          global-json-file: global.json
      - run: dotnet restore $NAME.sln
      - run: dotnet build $NAME.sln -c Release --no-restore
      - run: dotnet test $NAME.sln -c Release --no-build
EOF
fi
if [[ "$PIPELINE" != azure ]]; then rm azure-pipelines.yml; fi
if [[ "$DOCKER" != yes ]]; then
  rm Dockerfile compose.yaml .dockerignore
  if [[ -f azure-pipelines.yml ]]; then
    python3 - <<'REMOVE'
from pathlib import Path
p=Path('azure-pipelines.yml')
s=p.read_text(); p.write_text(s[:s.index('          - script: docker build')])
REMOVE
  fi
fi
mkdir -p .vscode
cat > .vscode/extensions.json <<'EOF'
{"recommendations":["ms-dotnettools.csdevkit","ms-azuretools.vscode-docker","ms-azure-devops.azure-pipelines"]}
EOF
cat > .vscode/tasks.json <<EOF
{"version":"2.0.0","tasks":[{"label":"build","type":"process","command":"dotnet","args":["build","\${workspaceFolder}/$NAME.sln"],"problemMatcher":"\$msCompile","group":{"kind":"build","isDefault":true}}]}
EOF
cat > .vscode/launch.json <<EOF
{"version":"0.2.0","configurations":[{"name":"Launch API","type":"coreclr","request":"launch","preLaunchTask":"build","program":"\${workspaceFolder}/src/$CODE.Api/bin/Debug/net10.0/$CODE.Api.dll","cwd":"\${workspaceFolder}/src/$CODE.Api","env":{"ASPNETCORE_ENVIRONMENT":"Development","ASPNETCORE_URLS":"http://localhost:5080"}}]}
EOF
DB_README='## Base de datos

No se incluyó ninguna. El repositorio en memoria está en `Infrastructure/Persistence/Repositories`.'
if [[ "$DATABASE" != none ]]; then
  DB_README="## Base de datos ($DATABASE)

En local la API usa memoria porque \`Persistence:UseInMemory\` es \`true\` en \`appsettings.Development.json\`. Para usar la base, levántala con \`docker compose up -d db\` (si se incluyó Docker) y pon ese valor en \`false\`. En Development las migraciones se aplican al arrancar; \`docker compose up\` ya usa la base.

Nueva migración:

\`\`\`sh
dotnet tool restore
dotnet ef migrations add NombreDelCambio -p src/$CODE.Infrastructure -s src/$CODE.Api -o Persistence/Migrations
\`\`\`

La contraseña local es solo para desarrollo. \`DB_PASSWORD\` cambia la de los contenedores y \`DB_PORT\` el puerto publicado; si los cambias, ajusta también \`ConnectionStrings__Database\`."
fi
case "$MODE" in simple) MODE_LABEL=Sencillo ;; full) MODE_LABEL=Completo ;; *) MODE_LABEL=Personalizado ;; esac
cat > README.md <<EOF
# $NAME

API .NET 10 con DDD y Clean Architecture. Generado con el modo $MODE_LABEL.

## Ejecutar

\`\`\`sh
dotnet run --project src/$CODE.Api
\`\`\`

No necesita base de datos: los datos se guardan en memoria y se pierden al reiniciar.

- Swagger: http://localhost:5080/swagger
- OpenAPI: http://localhost:5080/openapi/v1.json
- Health: http://localhost:5080/health
- Ejemplo: http://localhost:5080/api/products

Pruebas: \`dotnet test\`. Docker (si se incluyó): \`docker compose up --build\` y luego http://localhost:8080/swagger.

## Capas

| Proyecto | Contenido |
|---|---|
| \`$CODE.Domain\` | \`Entities\`, \`ValueObjects\`, \`Events\`, \`Exceptions\`, \`Repositories\` (interfaces), \`Common/Guards\` |
| \`$CODE.Application\` | $APP_FOLDERS |
| \`$CODE.Infrastructure\` | \`Persistence\` (repositorios y, con base de datos, configuraciones y migraciones) |
| \`$CODE.Api\` | \`Endpoints\`, \`Middlewares\`, \`Extensions\`, \`Responses\` |

Dependencias: Api → Application e Infrastructure; Infrastructure → Application → Domain. Domain no depende de nadie.

## Respuestas de la API

Toda respuesta, de éxito o de error, usa \`ApiResponse<T>\` (\`$CODE.Api/Responses\`):

| Campo | Descripción |
|---|---|
| \`code\` | Código HTTP de la respuesta |
| \`message\` | Resumen corto |
| \`data\` | La carga útil; \`null\` si no hay |
| \`error\` | Opcional: lista de textos, solo cuando hay fallos |

\`\`\`json
{ "code": 200, "message": "OK", "data": { "id": "…", "name": "Teclado" } }
{ "code": 404, "message": "No encontrado", "data": null, "error": ["No existe Product con id '…'."] }
\`\`\`

\`GlobalExceptionHandler\` produce los errores (400 con el motivo, 404 y 500 genérico sin detalles internos). \`DELETE\` responde 200 con \`data: null\`.

## Nomenclatura

| Elemento | Nombre |
|---|---|
| Entidad | \`Product\` |
| Interfaz de repositorio | \`IProductRepository\` (en Domain) |
| Repositorio | \`InMemoryProductRepository\`, \`EfProductRepository\` |
| DTOs | \`ProductDto\`, \`CreateProductRequest\`, \`UpdateProductRequest\` |
$APP_NAMING
| Endpoints | \`ProductEndpoints\` |

\`Product\` es un ejemplo: cópialo para tu primera entidad y bórralo cuando no lo necesites. Los eventos de dominio se registran en la entidad, pero nada los publica todavía.

$DB_README

CI: $PIPELINE. El despliegue no está configurado.
EOF
if command -v git >/dev/null; then git init -b main; fi
printf '\nRestaurando, compilando y probando...\n'
dotnet restore "$NAME.sln"
if [[ "$DATABASE" != none ]]; then
  dotnet ef migrations add Initial -p "src/$CODE.Infrastructure" -s "src/$CODE.Api" -o Persistence/Migrations
  rm -f "src/$CODE.Infrastructure/Persistence/Migrations/.gitkeep"
fi
dotnet build "$NAME.sln" --no-restore
dotnet test "$NAME.sln" --no-build
printf '\nProyecto creado en %s\n' "$PWD"
printf 'Ejecutar: dotnet run --project src/%s.Api\nSwagger:  http://localhost:5080/swagger\n' "$CODE"
if [[ "$OPEN" == yes ]] && command -v code >/dev/null; then code .; else echo 'Abre esta carpeta en VS Code.'; fi
