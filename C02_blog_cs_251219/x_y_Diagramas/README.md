# Diagramas PlantUML - Subasta.com (Blog System)

Este directorio contiene los diagramas de secuencia y arquitectura del sistema Blog desarrollado con ASP.NET Core 8.0 (Backend) y Angular 20.2.0 (Frontend).

## Diagramas Incluidos

### Backend

1. **01_backend_secuencia.puml**
   - Diagrama de secuencia completo del backend
   - Muestra el flujo de una petición HTTP a través de las 4 capas de la Arquitectura Hexagonal
   - Ejemplo: Crear un Blog
   - Incluye: API -> Application -> Domain -> Infrastructure -> MySQL

2. **02_backend_autenticacion.puml**
   - Flujo detallado del proceso de autenticación
   - Login de usuario con validación de credenciales
   - Generación y validación de tokens JWT
   - Manejo de roles y permisos

### Frontend

3. **03_frontend_autenticacion.puml**
   - Flujo completo de autenticación en Angular
   - Login, almacenamiento de token en LocalStorage
   - Protección de rutas con Guards
   - Interceptores HTTP para agregar JWT
   - Manejo de sesión expirada

4. **04_frontend_crear_blog.puml**
   - Flujo completo de crear un blog desde el frontend
   - Carga de categorías
   - Validación de formularios
   - Petición HTTP autenticada
   - Navegación y actualización de UI

### Arquitectura General

5. **05_fullstack_arquitectura.puml**
   - Diagrama de componentes Full-Stack
   - Muestra la interacción entre Frontend y Backend
   - Arquitectura completa del sistema
   - Capas, componentes y flujo de datos

### Diagramas de Clases (UML)

6. **06_diagrama_clases_usuarios_roles.puml**
   - Diagrama de clases UML detallado
   - Entidades: Usuario, Rol, UsuarioRol
   - Relación muchos-a-muchos con tabla intermedia
   - Atributos completos y métodos principales
   - Incluye enumeraciones y restricciones
   - Sistema RBAC (Role-Based Access Control)

7. **07_diagrama_clases_completo.puml**
   - Diagrama de clases completo del sistema
   - Todas las entidades del dominio (8 clases)
   - Relaciones entre todas las entidades
   - Tablas intermedias (UsuarioRol, BlogTag)
   - Vista general del modelo de datos

8. **08_diagrama_objetos_usuarios_roles.puml**
   - Diagrama de objetos (instancias concretas)
   - Ejemplos reales de usuarios con datos
   - 6 usuarios con diferentes roles
   - 4 roles del sistema (ADMIN, USER, MODERATOR, GUEST)
   - 7 asignaciones de roles a usuarios
   - Muestra relación N:N con datos reales
   - Incluye escenarios: usuario simple, múltiples roles, inactivo

## Cómo Visualizar los Diagramas

### Opción 1: Visual Studio Code (Recomendado)

1. Instalar la extensión **PlantUML** de jebbs:
   ```
   ext install jebbs.plantuml
   ```

2. Instalar Java (requerido para PlantUML):
   - Descargar desde: https://www.java.com/download/

3. Abrir cualquier archivo `.puml` en VS Code

4. Presionar `Alt + D` para ver la vista previa

5. Click derecho en el diagrama > "Export Current Diagram" para guardar como PNG, SVG, etc.

### Opción 2: PlantUML Online

1. Ir a: https://www.plantuml.com/plantuml/uml/

2. Copiar el contenido de cualquier archivo `.puml`

3. Pegar en el editor online

4. El diagrama se renderizará automáticamente

5. Descargar como PNG, SVG o PDF

### Opción 3: IntelliJ IDEA / WebStorm

1. Instalar plugin "PlantUML integration"

2. Abrir archivos `.puml`

3. Vista previa automática en panel lateral

### Opción 4: Generar imágenes con CLI

Si tienes PlantUML instalado localmente:

```bash
# Instalar PlantUML (requiere Java)
# Descargar plantuml.jar desde: https://plantuml.com/download

# Generar PNG
java -jar plantuml.jar 01_backend_secuencia.puml

# Generar SVG
java -jar plantuml.jar -tsvg 01_backend_secuencia.puml

# Generar todos los diagramas
java -jar plantuml.jar *.puml
```

## Estructura de los Diagramas

### Backend - Arquitectura Hexagonal

```
┌─────────────────────────────────────────────┐
│          API Layer (Controllers)            │
│  - Endpoints REST                           │
│  - Validación de JWT                        │
│  - Manejo de excepciones                    │
└─────────────────┬───────────────────────────┘
                  │
┌─────────────────▼───────────────────────────┐
│      Application Layer (Use Cases)          │
│  - Orquestación de lógica                   │
│  - DTOs Request/Response                    │
│  - Mappers DTO <-> Domain                   │
└─────────────────┬───────────────────────────┘
                  │
┌─────────────────▼───────────────────────────┐
│       Domain Layer (Business Logic)         │
│  - Modelos de dominio                       │
│  - Servicios de dominio                     │
│  - Reglas de negocio                        │
│  - Puertos (Interfaces)                     │
└─────────────────┬───────────────────────────┘
                  │
┌─────────────────▼───────────────────────────┐
│   Infrastructure Layer (Persistence)        │
│  - Repositorios                             │
│  - Entity Framework Core                    │
│  - Adaptadores                              │
│  - Mappers Entity <-> Domain                │
└─────────────────┬───────────────────────────┘
                  │
                  ▼
              [MySQL DB]
```

### Frontend - Angular

```
┌─────────────────────────────────────────────┐
│           Components (UI)                   │
│  - Presentación                             │
│  - Binding de datos                         │
│  - Eventos de usuario                       │
└─────────────────┬───────────────────────────┘
                  │
┌─────────────────▼───────────────────────────┐
│            Services                         │
│  - Lógica de negocio                        │
│  - HTTP Requests                            │
│  - Estado compartido                        │
└─────────────────┬───────────────────────────┘
                  │
┌─────────────────▼───────────────────────────┐
│         Guards & Interceptors               │
│  - Protección de rutas                      │
│  - Inyección de JWT                         │
│  - Manejo de errores                        │
└─────────────────┬───────────────────────────┘
                  │
                  ▼
            [HttpClient]
                  │
                  ▼
           [Backend API]
```

## Tecnologías Representadas

- **Backend**: ASP.NET Core 8.0, C#, Entity Framework Core, MySQL
- **Frontend**: Angular 20.2.0, TypeScript, RxJS, Tailwind CSS
- **Seguridad**: JWT, BCrypt
- **Arquitectura**: Hexagonal (Ports & Adapters), DDD
- **Comunicación**: REST API, JSON, HTTP/HTTPS

## Notas

- Los diagramas muestran los flujos principales del sistema
- Incluyen manejo de errores y casos alternativos
- Siguen las convenciones de PlantUML para diagramas de secuencia y componentes
- Diseñados para documentación técnica y presentaciones

## Autor

Proyecto Blog (Subasta.com) - Arquitectura Full-Stack
Fecha: Diciembre 2025
