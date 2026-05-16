---
title: Mini-SAP ERP UMG
colorFrom: blue
colorTo: indigo
sdk: docker
app_port: 7860
pinned: false
license: mit
---

# Mini-SAP ERP UMG

Proyecto academico para Ingenieria de Software. Sistema ERP basado en modulos dinamicos, construido con ASP.NET Core MVC, Identity, Entity Framework Core y PostgreSQL.

## Requisitos

- .NET SDK 9
- PostgreSQL activo en `localhost:5432`
- Usuario PostgreSQL con permisos para crear/usar la base de datos

## Cadena de conexion

La cadena local esta en `appsettings.json`:

```json
"Host=localhost;Port=5432;Database=mini_sap_erp_umg;Username=postgres;Password=123456"
```

Si tu usuario `postgres` usa otra contrasena, cambia solo el valor de `Password`.

En despliegue usa variable de entorno:

```text
ConnectionStrings__ConexionPrincipal
```

## Migraciones

La migracion `Inicial` ya fue creada. Para aplicar la base:

```powershell
dotnet ef database update
```

## Ejecutar local

```powershell
dotnet run --no-build --no-launch-profile --urls http://localhost:5107
```

O usa:

```powershell
.\levantar-web.cmd
```

Luego abre:

```text
http://localhost:5107
```

No abras directamente `bin\Debug\net9.0\MiniSAP_ERP_UMG.exe`. Para presentacion y despliegue usa `dotnet run`, `dotnet publish` o Docker.

## Acceso inicial

```text
admin@umg.com
Admin123*
```

## Publicar carpeta

```powershell
dotnet publish -c Release -o .\publicado
```

Probar publicado:

```powershell
cd .\publicado
dotnet MiniSAP_ERP_UMG.dll --urls http://localhost:5107
```

## Despliegue en Hugging Face Spaces

Este proyecto incluye `Dockerfile` para Spaces con SDK Docker. Hugging Face usa el puerto `7860`, ya configurado en el contenedor.

No se recomienda ejecutar PostgreSQL dentro del mismo Space. Usa una base externa como Neon, Supabase, Render PostgreSQL, Railway PostgreSQL o un VPS.

Configura en el Space, en `Settings > Variables and secrets`, un secreto llamado:

```text
ConnectionStrings__ConexionPrincipal
```

Con una cadena parecida a:

```text
Host=TU_HOST;Port=5432;Database=TU_DB;Username=TU_USUARIO;Password=TU_PASSWORD;SSL Mode=Require;Trust Server Certificate=true
```

Luego crea un Space nuevo:

- Space SDK: `Docker`
- Repository: este repo en la rama `Desarrollador`
- Hardware: `CPU Basic`

La aplicacion ejecuta migraciones automaticamente al arrancar y crea el usuario inicial.

## Despliegue en Render

Render free puede quedarse corto para proyectos pesados, pero este ASP.NET MVC es liviano si la base de datos esta fuera del servicio web.

Configuracion sugerida:

- Branch: `Desarrollador`
- Build Command:

```bash
dotnet publish -c Release -o publicado
```

- Start Command:

```bash
dotnet publicado/MiniSAP_ERP_UMG.dll --urls http://0.0.0.0:$PORT
```

- Environment Variable:

```text
ConnectionStrings__ConexionPrincipal=Host=TU_HOST;Port=5432;Database=TU_DB;Username=TU_USUARIO;Password=TU_PASSWORD;SSL Mode=Require;Trust Server Certificate=true
```
