# Mini-SAP ERP UMG

Sistema ERP academico basado en modulos dinamicos, construido con ASP.NET Core MVC, Identity, Entity Framework Core y PostgreSQL.

## Requisitos

- .NET SDK 9
- PostgreSQL activo en `localhost:5432`
- Usuario PostgreSQL con permisos para crear/usar la base de datos

## Cadena de conexion

La cadena esta en `appsettings.json`:

```json
"Host=localhost;Port=5432;Database=mini_sap_erp_umg;Username=postgres;Password=123456"
```

Si tu usuario `postgres` usa otra contrasena, cambia solo el valor de `Password`.

## Crear base de datos

Desde pgAdmin o `psql`, crea la base:

```sql
CREATE DATABASE mini_sap_erp_umg;
```

Si usas `psql`:

```powershell
psql -U postgres -c "CREATE DATABASE mini_sap_erp_umg;"
```

## Migraciones

```powershell
dotnet ef migrations add Inicial
dotnet ef database update
```

La migracion `Inicial` ya fue creada. Si PostgreSQL no estaba activo durante la preparacion, solo ejecuta:

```powershell
dotnet ef database update
```

## Ejecutar

```powershell
dotnet run
```

Luego abre la URL que muestre la consola, normalmente `https://localhost:xxxx` o `http://localhost:xxxx`.

Para ejecutarlo claramente como aplicacion web local en un puerto fijo:

```powershell
dotnet run --urls http://localhost:5107
```

Abre:

```text
http://localhost:5107
```

No abras directamente `bin\Debug\net9.0\MiniSAP_ERP_UMG.exe`; ese archivo es el host compilado de ASP.NET Core y puede mostrar una ventana de error si falta PostgreSQL o si Windows bloquea algun permiso de consola. Para presentacion y despliegue usa siempre `dotnet run` o `dotnet publish`.

## Acceso inicial

- Correo: `admin@umg.com`
- Contrasena: `Admin123*`

## Subir a GitHub

```powershell
git init
git add .
git commit -m "Implementar Mini-SAP ERP UMG"
git branch -M main
git remote add origin https://github.com/TU_USUARIO/TU_REPOSITORIO.git
git push -u origin main
```

## Publicar para despliegue web

Genera una carpeta publicable:

```powershell
dotnet publish -c Release -o .\publicado
```

Esa carpeta `publicado` se puede subir a un hosting compatible con ASP.NET Core. Para una presentacion academica local, basta con:

```powershell
dotnet run --urls http://localhost:5107
```

Opciones comunes para desplegar ASP.NET Core MVC con PostgreSQL:

- IIS en Windows con ASP.NET Core Hosting Bundle
- Azure App Service con Azure Database for PostgreSQL
- Render o Railway usando un servicio web .NET y una base PostgreSQL
- VPS con Nginx como proxy reverso hacia Kestrel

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
- Repository: sube este proyecto o sincroniza desde GitHub
- Hardware: `CPU Basic`

La aplicacion ejecuta migraciones automaticamente al arrancar y crea el usuario inicial:

```text
admin@umg.com
Admin123*
```

## Despliegue en Render

Render free puede quedarse corto para proyectos pesados, pero este ASP.NET MVC es liviano si la base de datos esta fuera del servicio web.

Configuracion sugerida:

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
