# LinkUp Pro
## Autores
- Jose Antonio Rincon (2025-1426)
- Gabriel Enmanuel Alcequiez (2025-1062)

## Descripción del Proyecto
LinkUp Pro es una aplicación web de red social interactiva desarrollada para conectar usuarios, gestionar amistades, compartir contenido y jugar en tiempo real. El sistema está estructurado utilizando **Arquitectura Onion** (LinkUpPro.Domain, LinkUpPro.Application, LinkUpPro.Infrastructure.Identity, LinkUpPro.Infrastructure.Persistence, LinkUpPro.Shared y LinkUpPro.Web) y aplica patrones de diseño como Repository y Unit of Work.

## Tecnologías Usadas
- **Framework**: .NET 9.0 (ASP.NET Core MVC)
- **Lenguaje**: C# 13
- **ORM**: Entity Framework Core 9.0.17
- **Base de Datos**: SQL Server
- **Validación**: FluentValidation 12.1.1
- **Mapeo**: AutoMapper 16.1.1
- **Seguridad**: ASP.NET Core Identity, Cookie Authentication
- **Email**: MailKit & MimeKit 4.17.0 (Gmail SMTP)
- **Frontend**: HTML5, CSS3, Bootstrap, JavaScript (Razor Views)

## Requisitos Previos
Para poder compilar y ejecutar este proyecto, necesitas:
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) o superior.
- Una instancia de SQL Server (LocalDB o completa) en funcionamiento.

## Instrucciones para Correr el Proyecto

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/jrc03/LinkUpPro.git
   cd LinkUpPro
   ```

2. **Configurar la cadena de conexión y SMTP**
   Abre el archivo `appsettings.json` dentro de la carpeta `LinkUpPro.Web`. Asegúrate de que la cadena de conexión `DefaultConnection` apunte a tu servidor SQL Server, y que la sección `EmailSettings` contenga los datos de tu servidor SMTP (ej. Gmail):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=LinkUpProDB;User Id=sa;Password=TuPassword;TrustServerCertificate=true"
   },
   "EmailSettings": {
     "SenderName": "LinkUp Pro",
     "SenderEmail": "tu-correo@gmail.com",
     "SmtpHost": "smtp.gmail.com",
     "SmtpPort": 587,
     "SmtpUser": "tu-correo@gmail.com",
     "SmtpPassword": "tu-contraseña-de-aplicacion",
     "UseSsl": true,
     "RequiresAuthentication": true
   }
   ```

3. **Aplicar las migraciones (Base de Datos)**
   Si no tienes la herramienta de comandos de EF Core instalada globalmente, instálala primero:
   ```bash
   dotnet tool install --global dotnet-ef
   ```
   Luego, aplica las migraciones a tu base de datos desde la raíz del proyecto para ambos contextos:

   - **Migración de Identidad (IdentityContext):**
     ```bash
     dotnet ef database update --project LinkUpPro.Infrastructure/LinkUpPro.Infrastructure.Identity --startup-project LinkUpPro.Web --context IdentityContext
     ```

   - **Migración de Persistencia/Dominio (AppDbContext):**
     ```bash
     dotnet ef database update --project LinkUpPro.Infrastructure/LinkUpPro.Infrastructure.Persistence --startup-project LinkUpPro.Web --context AppDbContext
     ```

4. **Ejecutar la aplicación**
   Finalmente, inicia la aplicación ejecutando el siguiente comando:
   ```bash
   dotnet run --project LinkUpPro.Web
   ```
   La consola mostrará la URL local en la que se está ejecutando el proyecto (por ejemplo, `http://localhost:5000` o `https://localhost:5001`). Abre esa URL en tu navegador web. Hay un `LinkUpPro(PDF).md` en el cual te puedes guiar.
