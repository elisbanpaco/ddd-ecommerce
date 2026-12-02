# DDD Ecommerce

Base de una API de comercio electrónico en C# con ASP.NET Core y .NET 8. El repositorio está en su etapa inicial: contiene la plantilla de Web API con controladores, un endpoint de ejemplo y documentación OpenAPI con Swagger.

El nombre expresa la orientación hacia Domain-Driven Design (DDD). La solución incluye las bibliotecas de dominio, aplicación e infraestructura. El dominio contiene los modelos iniciales de producto, usuario, pedido y pago; las capas de aplicación e infraestructura todavía son esqueletos sin implementación y no están conectadas a la API.

## Requisitos

- SDK de .NET 8 para restaurar y compilar el proyecto (`net8.0`).
- Runtime de ASP.NET Core 8 para ejecutarlo; está incluido en el SDK de .NET 8.
- Git para clonar y gestionar el repositorio.

Verifica la instalación con `dotnet --info`. No se requiere una base de datos ni servicios externos para ejecutar el estado actual.

## Ejecución local

Desde la raíz del repositorio:

```sh
dotnet restore ddd-ecommerce.sln
dotnet build ddd-ecommerce.sln --no-restore
dotnet dev-certs https --trust
dotnet run --project ddd-ecommerce/ECommerce.Api.csproj --launch-profile https
```

El paso de certificados se realiza una vez por entorno local. El perfil `https` configura el entorno `Development` y expone la API en `https://localhost:7286` y `http://localhost:5143`.

Con la aplicación en ejecución:

| Recurso | URL |
| --- | --- |
| Swagger UI | https://localhost:7286/swagger |
| Documento OpenAPI | https://localhost:7286/swagger/v1/swagger.json |
| Endpoint de ejemplo | https://localhost:7286/WeatherForecast |

Swagger se habilita únicamente en el entorno `Development`. La aplicación incluye redirección de HTTP a HTTPS.

## Probar la API

Desde Swagger UI, ejecuta `GET /WeatherForecast`. Devuelve cinco pronósticos generados aleatoriamente, con fecha, temperatura en Celsius y Fahrenheit, y una descripción. Estos datos solo sirven como ejemplo de la plantilla.

También puedes realizar la petición desde una terminal:

```sh
curl https://localhost:7286/WeatherForecast
```

El archivo `ddd-ecommerce/ddd-ecommerce.http` incluye una petición HTTP para clientes compatibles. Su dirección base actual es `http://localhost:5143`; puedes usar `https://localhost:7286` para probar directamente por HTTPS.

## Estructura

```text
.
├── ddd-ecommerce.sln                  # Solución de .NET
├── ddd-ecommerce/
│   ├── Controllers/                  # Controladores HTTP
│   │   └── WeatherForecastController.cs
│   ├── Properties/launchSettings.json # Perfiles y puertos locales
│   ├── Program.cs                    # Servicios y pipeline HTTP
│   ├── WeatherForecast.cs            # Modelo de ejemplo
│   ├── appsettings.json              # Configuración compartida
│   ├── appsettings.Development.json  # Configuración de desarrollo
│   ├── ECommerce.Api.csproj          # Framework y dependencias
│   └── ddd-ecommerce.http            # Petición de ejemplo
├── ECommerce.Domain/                # Modelos iniciales de negocio
├── ECommerce.Application/           # Biblioteca base de aplicación
├── ECommerce.Infrastructure/        # Biblioteca base de infraestructura
├── .gitignore
└── README.md
```

## Configuración y secretos

Mantén en `appsettings.json` y `appsettings.Development.json` solo valores compartidos sin credenciales. Para valores privados, utiliza variables de entorno o configura Secret Manager de .NET. Las claves jerárquicas en variables de entorno se separan con `__`, por ejemplo `Logging__LogLevel__Default`.

El `.gitignore` excluye compilaciones, resultados de pruebas, estado local de los IDE, archivos `.env`, certificados privados y archivos `appsettings.Local.json` o `appsettings.*.Local.json`. Las plantillas `.env.example` y `.env.*.example` pueden versionarse si no contienen secretos.

La aplicación actual no carga archivos `.env` ni archivos `appsettings.*.Local.json` automáticamente; utilizarlos requiere configurar su carga explícitamente. Las exclusiones de Git no cambian la configuración de ASP.NET Core.

## Validación y contribuciones

Antes de crear un commit, compila la solución y revisa los cambios que vas a incluir:

```sh
dotnet build ddd-ecommerce.sln
git diff --check
git diff --cached
```

Todavía no hay proyectos de pruebas automatizadas. La compilación y la petición al endpoint de ejemplo permiten comprobar el arranque básico; añade pruebas junto con las futuras reglas de negocio.

Agrupa cada cambio por propósito y utiliza mensajes de commit en español, por ejemplo `docs: documentar la ejecución local`. Al incorporar funcionalidades de comercio electrónico, define los límites del dominio y su vocabulario antes de introducir nuevas capas o dependencias.
