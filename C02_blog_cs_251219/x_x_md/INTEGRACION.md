# Guía de Integración - Blog App

Esta guía explica cómo ejecutar el proyecto completo (Backend .NET + Frontend Angular).

## Arquitectura del Proyecto

```
C02_blog_cs_251219/
├── servidor/blog/          # Backend - ASP.NET Core 8.0
├── cliente/blog/           # Frontend - Angular 20.2.0
└── x_bd/                   # Scripts de base de datos
```

## Tecnologías

### Backend (ASP.NET Core 8.0)
- **Framework**: ASP.NET Core 8.0
- **Arquitectura**: Clean Architecture (4 capas)
- **Base de Datos**: MySQL 8.0
- **ORM**: Entity Framework Core
- **API**: RESTful con Swagger/OpenAPI
- **Puerto**: http://localhost:8080

### Frontend (Angular 20.2.0)
- **Framework**: Angular 20.2.0 (Standalone Components)
- **UI**: Tailwind CSS
- **HTTP**: HttpClient con Interceptors
- **Auth**: JWT Token (localStorage)
- **Puerto**: http://localhost:4200

## Prerrequisitos

### Para el Backend (.NET)
1. **.NET SDK 8.0** o superior
   - Descargar: https://dotnet.microsoft.com/download
   - Verificar instalación: `dotnet --version`

2. **MySQL 8.0**
   - Servidor MySQL corriendo en localhost
   - Base de datos: `blog_mys`
   - Usuario: `luisblog`
   - Contraseña: `passwordblog`

### Para el Frontend (Angular)
1. **Node.js** 18.x o superior
   - Descargar: https://nodejs.org/
   - Verificar instalación: `node --version`

2. **npm** o **yarn**
   - Verificar instalación: `npm --version`

## Configuración Inicial

### 1. Configurar Base de Datos

```bash
# Conectarse a MySQL
mysql -u root -p

# Crear base de datos
CREATE DATABASE blog_mys;

# Crear usuario
CREATE USER 'luisblog'@'localhost' IDENTIFIED BY 'passwordblog';
GRANT ALL PRIVILEGES ON blog_mys.* TO 'luisblog'@'localhost';
FLUSH PRIVILEGES;

# Ejecutar scripts de la carpeta x_bd/ si existen
```

### 2. Configurar Backend (.NET)

```bash
# Navegar a la carpeta del servidor
cd servidor/blog/blog.API

# Restaurar dependencias
dotnet restore

# Aplicar migraciones (si existen)
dotnet ef database update

# Verificar configuración en appsettings.json
# Asegurarse de que la cadena de conexión sea correcta
```

### 3. Configurar Frontend (Angular)

```bash
# Navegar a la carpeta del cliente
cd cliente/blog

# Instalar dependencias
npm install

# La configuración de API ya está lista en:
# - src/environments/environment.ts (desarrollo)
# - src/environments/environment.prod.ts (producción)
```

## Ejecutar el Proyecto

### Opción 1: Ejecutar por Separado (Recomendado)

#### Terminal 1 - Backend (.NET)
```bash
cd servidor/blog/blog.API
dotnet run
```

El backend estará disponible en:
- **API**: http://localhost:8080
- **Swagger**: http://localhost:8080/swagger

#### Terminal 2 - Frontend (Angular)
```bash
cd cliente/blog
npm start
```

El frontend estará disponible en:
- **App**: http://localhost:4200

### Opción 2: Ejecutar con Scripts

#### Windows (PowerShell)
```powershell
# Backend
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd servidor\blog\blog.API; dotnet run"

# Frontend
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd cliente\blog; npm start"
```

## Verificar Integración

### 1. Verificar Backend
1. Abrir http://localhost:8080/swagger
2. Probar endpoint GET /api/categorias
3. Debe retornar 200 OK con lista de categorías

### 2. Verificar Frontend
1. Abrir http://localhost:4200
2. La aplicación Angular debe cargar correctamente
3. Revisar Console del navegador (F12) - no debe haber errores de CORS

### 3. Probar Comunicación
1. En la aplicación Angular, intentar hacer login o listar datos
2. Verificar en Network (F12) que las peticiones van a http://localhost:8080/api/...
3. Las respuestas deben ser 200 OK (o 401 si no autenticado)

## Estructura de URLs

### Backend API Endpoints
- **Base URL**: http://localhost:8080/api
- **Auth**: /auth/login
- **Usuarios**: /usuarios
- **Categorías**: /categorias
- **Blogs**: /blogs
- **Comentarios**: /comentarios
- **Likes**: /likes
- **Roles**: /roles
- **Tags**: /tags
- **Parámetros**: /parametros

### Frontend Routes
- **Home**: http://localhost:4200/
- **Login**: http://localhost:4200/login
- **(Otras rutas según configuración en app.routes.ts)*

## Configuración CORS

El backend ya tiene CORS configurado para permitir todas las peticiones en desarrollo:

```csharp
// Program.cs (líneas 25-34)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

**IMPORTANTE**: En producción, cambiar la política CORS para permitir solo el dominio específico.

## Configuración de Entornos (Angular)

### Desarrollo (npm start)
- Archivo: `src/environments/environment.ts`
- API URL: http://localhost:8080/api

### Producción (npm run build)
- Archivo: `src/environments/environment.prod.ts`
- API URL: https://tu-api-produccion.com/api (configurar según servidor)

## Build para Producción

### Backend
```bash
cd servidor/blog/blog.API
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd cliente/blog
npm run build

# Los archivos compilados estarán en: dist/blog/
```

## Solución de Problemas Comunes

### Error: "No se puede conectar al backend"
- Verificar que el backend esté corriendo en http://localhost:8080
- Verificar configuración de CORS en Program.cs
- Verificar que environment.ts apunte a http://localhost:8080/api

### Error: "Cannot connect to MySQL"
- Verificar que MySQL esté corriendo
- Verificar credenciales en appsettings.json
- Verificar que la base de datos `blog_mys` exista

### Error: "Puerto ya en uso"
- Backend (8080): Cambiar puerto en launchSettings.json
- Frontend (4200): Usar `ng serve --port XXXX`

### Error de compilación en Angular
```bash
# Limpiar node_modules y reinstalar
rm -rf node_modules package-lock.json
npm install
```

### Error de compilación en .NET
```bash
# Limpiar y reconstruir
dotnet clean
dotnet restore
dotnet build
```

## Comandos Útiles

### Backend (.NET)
```bash
# Ver versión de .NET
dotnet --version

# Listar proyectos en la solución
dotnet sln list

# Ejecutar con watch (auto-reload)
dotnet watch run

# Ver migraciones de EF Core
dotnet ef migrations list

# Crear nueva migración
dotnet ef migrations add NombreMigracion

# Actualizar base de datos
dotnet ef database update
```

### Frontend (Angular)
```bash
# Ver versión de Angular CLI
ng version

# Ejecutar en modo desarrollo
npm start
# o
ng serve

# Build para producción
npm run build
# o
ng build

# Ejecutar tests
npm test
# o
ng test

# Generar componente
ng generate component nombre-componente

# Generar servicio
ng generate service nombre-servicio
```

## Variables de Entorno

### Backend (.NET)
Archivo: `servidor/blog/blog.API/appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=blog_mys;User=luisblog;Password=passwordblog;"
  }
}
```

### Frontend (Angular)
Archivos de entorno ya configurados:
- `cliente/blog/src/environments/environment.ts` (desarrollo)
- `cliente/blog/src/environments/environment.prod.ts` (producción)

## Notas Importantes

1. El backend usa **C# .NET Core**, NO Java/Spring Boot
2. CORS está configurado para permitir todas las peticiones en desarrollo
3. Los servicios de Angular ya usan variables de entorno
4. El puerto del backend se cambió de 5233 a 8080 para coincidir con Angular
5. La autenticación usa JWT tokens almacenados en localStorage
6. El proyecto usa arquitectura limpia (Clean Architecture) en el backend

## Soporte

Para reportar problemas o solicitar ayuda:
1. Revisar la documentación en la carpeta `x_md/`
2. Verificar los scripts de base de datos en `x_bd/`
3. Consultar los pasos documentados en `x_z_pasos/`
