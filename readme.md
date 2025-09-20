# Tienda API - ASP.NET Core 8 Web API

## Descripción del Proyecto

API RESTful desarrollada con ASP.NET Core 8 Web API y Entity Framework Core para la gestión de una tienda en línea. Incluye autenticación JWT, gestión de productos, categorías, pedidos y usuarios.

## Características Principales

- **Autenticación JWT**: Tokens con validez de 1 hora
- **Base de Datos**: 5 tablas relacionadas usando Entity Framework Core
- **Arquitectura REST**: Endpoints siguiendo convenciones REST
- **Documentación**: Swagger/OpenAPI integrado
- **Manejo de Errores**: Middleware global para excepciones
- **Validación**: DataAnnotations en modelos y DTOs

## Estructura de la Base de Datos

### Tablas Implementadas

1. **Usuarios**: Gestión de usuarios con Identity Framework
2. **Categorias**: Clasificación de productos
3. **Productos**: Catálogo de productos
4. **Pedidos**: Órdenes de compra
5. **DetallesPedido**: Tabla intermedia (productos en pedidos)

### Relaciones

- **Usuarios → Pedidos**: 1:N (Un usuario puede tener múltiples pedidos)
- **Categorias → Productos**: 1:N (Una categoría puede tener múltiples productos)
- **Pedidos → DetallesPedido**: 1:N (Un pedido puede tener múltiples detalles)
- **Productos → DetallesPedido**: 1:N (Un producto puede estar en múltiples pedidos)

## Endpoints de la API

### Autenticación (`/api/auth`)
- `POST /api/auth/login` - Iniciar sesión
- `POST /api/auth/register` - Registrar nuevo usuario

### Categorías (`/api/categorias`)
- `GET /api/categorias` - Listar todas las categorías
- `GET /api/categorias/{id}` - Obtener categoría por ID
- `POST /api/categorias` - Crear nueva categoría (🔒 Requiere autenticación)
- `PUT /api/categorias/{id}` - Actualizar categoría (🔒 Requiere autenticación)
- `DELETE /api/categorias/{id}` - Eliminar categoría (🔒 Requiere autenticación)

### Productos (`/api/productos`)
- `GET /api/productos` - Listar productos (con filtros y paginación)
- `GET /api/productos/{id}` - Obtener producto por ID
- `POST /api/productos` - Crear nuevo producto (🔒 Requiere autenticación)
- `PUT /api/productos/{id}` - Actualizar producto (🔒 Requiere autenticación)
- `DELETE /api/productos/{id}` - Eliminar producto (🔒 Requiere autenticación)

### Pedidos (`/api/pedidos`) (🔒 Todos requieren autenticación)
- `GET /api/pedidos` - Listar pedidos del usuario
- `GET /api/pedidos/{id}` - Obtener pedido por ID
- `POST /api/pedidos` - Crear nuevo pedido
- `PUT /api/pedidos/{id}/estado` - Actualizar estado del pedido

### Usuarios (`/api/usuarios`) (🔒 Todos requieren autenticación)
- `GET /api/usuarios/perfil` - Obtener perfil del usuario
- `PUT /api/usuarios/perfil` - Actualizar perfil del usuario

## Instrucciones de Instalación y Ejecución

### Requisitos Previos

- .NET 8.0 SDK
- SQL Server LocalDB o SQL Server
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/usuario/lenguajesvisuales-primerparcial.git
   cd lenguajesvisuales-primerparcial
   ```

2. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

3. **Configurar la cadena de conexión**
   - Editar `appsettings.json` si es necesario
   - Por defecto usa LocalDB

4. **Ejecutar migraciones**
   ```bash
   dotnet ef database update
   ```

5. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

6. **Acceder a la documentación**
   - Swagger UI: `https://localhost:7XXX/swagger/index.html`
   - Reemplazar XXX con el puerto asignado

### Comandos para Migraciones

```bash
# Crear nueva migración
dotnet ef migrations add NombreMigracion

# Aplicar migraciones
dotnet ef database update

# Eliminar última migración
dotnet ef migrations remove
```

## Datos de Prueba

### Usuarios de Prueba

**Usuario Administrador:**
- Email: `admin@tienda.com`
- Password: `Admin123!`

**Usuario Regular:**
- Email: `usuario@test.com`
- Password: `Usuario123!`

### Datos Pre-cargados

La aplicación incluye datos iniciales:
- 5 categorías de productos
- 5 productos de ejemplo
- Usuarios de prueba

## Uso de la API

### 1. Autenticación

**Registro de nuevo usuario:**
```json
POST /api/auth/register
{
  "nombre": "Juan",
  "apellido": "Pérez",
  "email": "juan@email.com",
  "password": "Juan123!"
}
```

**Inicio de sesión:**
```json
POST /api/auth/login
{
  "email": "admin@tienda.com",
  "password": "Admin123!"
}
```

**Respuesta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiration": "2024-01-01T13:00:00Z",
  "email": "admin@tienda.com",
  "nombre": "Administrador Sistema"
}
```

### 2. Usar el Token

Incluir en el header `Authorization`:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### 3. Crear Categoría

```json
POST /api/categorias
Authorization: Bearer [token]
{
  "nombre": "Tecnología",
  "descripcion": "Productos tecnológicos"
}
```

### 4. Crear Producto

```json
POST /api/productos
Authorization: Bearer [token]
{
  "nombre": "iPhone 15",
  "descripcion": "Último modelo de iPhone",
  "precio": 999.99,
  "stock": 25,
  "categoriaId": 1,
  "imagenUrl": "https://example.com/iphone15.jpg"
}
```

### 5. Crear Pedido

```json
POST /api/pedidos
Authorization: Bearer [token]
{
  "observaciones": "Entrega urgente",
  "detalles": [
    {
      "productoId": 1,
      "cantidad": 2
    },
    {
      "productoId": 3,
      "cantidad": 1
    }
  ]
}
```

## Códigos de Estado HTTP

La API utiliza los siguientes códigos de estado:

- **200 OK**: Operación exitosa
- **201 Created**: Recurso creado exitosamente
- **204 No Content**: Operación exitosa sin contenido de respuesta
- **400 Bad Request**: Datos inválidos o error en la solicitud
- **401 Unauthorized**: No autenticado o token inválido
- **403 Forbidden**: Sin permisos para la operación
- **404 Not Found**: Recurso no encontrado
- **500 Internal Server Error**: Error interno del servidor

## Manejo de Errores

La API incluye un middleware global que captura y formatea las excepciones:

```json
{
  "error": {
    "message": "Descripción del error",
    "detail": "Detalles técnicos",
    "timestamp": "2024-01-01T12:00:00Z"
  }
}
```

## Estructura del Proyecto

```
TiendaAPI/
├── Controllers/          # Controladores REST
│   ├── AuthController.cs
│   ├── CategoriasController.cs
│   ├── ProductosController.cs
│   ├── PedidosController.cs
│   └── UsuariosController.cs
├── Data/                 # Contexto de base de datos
│   └── ApplicationDbContext.cs
├── DTOs/                 # Data Transfer Objects
├── Middleware/           # Middleware personalizado
│   └── ExceptionHandlingMiddleware.cs
├── Models/               # Modelos de datos
│   ├── Usuario.cs
│   ├── Categoria.cs
│   ├── Producto.cs
│   ├── Pedido.cs
│   └── DetallePedido.cs
├── Services/             # Servicios
│   └── TokenService.cs
├── Migrations/           # Migraciones de EF Core
├── Program.cs           # Configuración principal
├── appsettings.json     # Configuración
└── TiendaAPI.csproj     # Archivo de proyecto
```

## Validaciones Implementadas

### Modelos
- **Usuario**: Email único, nombre y apellido requeridos
- **Categoría**: Nombre único y requerido
- **Producto**: Nombre, precio y stock requeridos, relación con categoría
- **Pedido**: Usuario requerido, al menos un detalle
- **DetallePedido**: Cantidad y precio requeridos

### Business Rules
- No se pueden eliminar categorías con productos
- No se pueden eliminar productos con pedidos (se desactivan)
- Verificación de stock antes de crear pedidos
- Solo el propietario puede ver/modificar sus pedidos
- Estados de pedido válidos con transiciones controladas

## Seguridad

### JWT Configuration
- **Algoritmo**: HS256
- **Duración**: 1 hora
- **Claims incluidos**: ID, email, nombre, apellido
- **Validación**: Issuer, Audience, Lifetime

### Endpoints Protegidos
- **POST/PUT/DELETE**: Todos los endpoints de modificación
- **Pedidos**: Todos los endpoints requieren autenticación
- **Perfil de usuario**: Requiere autenticación

## Testing con Postman

### Collection Variables
Configurar en Postman:
- `baseUrl`: `https://localhost:7XXX`
- `token`: Se actualiza automáticamente tras login

### Scripts Recomendados

**Post-request para Login:**
```javascript
if (pm.response.code === 200) {
    const response = pm.response.json();
    pm.collectionVariables.set("token", response.token);
}
```

### Casos de Prueba Sugeridos

1. **Autenticación**
   - Login exitoso
   - Login con credenciales incorrectas
   - Registro de nuevo usuario
   - Acceso sin token

2. **Categorías**
   - Listar categorías (público)
   - Crear categoría (autenticado)
   - Intentar eliminar categoría con productos

3. **Productos**
   - Listar con filtros y paginación
   - Crear producto con categoría inválida
   - Actualizar stock

4. **Pedidos**
   - Crear pedido con productos válidos
   - Crear pedido sin stock suficiente
   - Actualizar estado de pedido

## Mejoras Futuras

- [ ] Implementar roles y permisos
- [ ] Añadir logging estructurado
- [ ] Implementar caché
- [ ] Añadir rate limiting
- [ ] Implementar health checks
- [ ] Añadir pruebas unitarias
- [ ] Implementar CORS configurado
- [ ] Añadir versionado de API

## Contacto

**Desarrollador**: [Tu Nombre]  
**Email**: [tu-email@ejemplo.com]  
**GitHub**: [tu-usuario-github]

---

## Notas para el Examen

### Puntos Cumplidos

✅ **Base de Datos (3P)**
- 5 tablas implementadas (Usuarios, Categorias, Productos, Pedidos, DetallesPedido)
- Relaciones 1:N y N:M correctamente definidas
- Migraciones de EF Core implementadas

✅ **Seguridad JWT (3P)**
- Autenticación JWT con validez de 1 hora
- Endpoints POST/PUT/DELETE protegidos
- Middleware de autenticación configurado

✅ **Buenas Prácticas REST (3P)**
- Nombres en plural (/usuarios, /productos, /categorias, /pedidos)
- Códigos de estado HTTP correctos (200, 201, 400, 401, 404, 500)
- Middleware global de manejo de errores

✅ **Control de Versiones (3P)**
- Repositorio GitHub: lenguajesvisuales-primerparcial
- README.md completo con descripción, instalación y datos de prueba
- Código bien estructurado y comentado

### Datos de Prueba para Entrega

**Usuarios:**
- admin@tienda.com / Admin123!
- usuario@test.com / Usuario123!

**Endpoints principales:**
- POST /api/auth/login
- GET /api/productos
- POST /api/categorias (requiere auth)
- POST /api/pedidos (requiere auth)
  