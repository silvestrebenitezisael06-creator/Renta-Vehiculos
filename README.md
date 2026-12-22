# 🚗 RentaCar – Proyecto Integrador (Programación Web II)

Sistema de alquiler de vehículos. **Entrega final: Login (JWT + cookie HttpOnly) + CRUD de Categorías, Vehículos, Clientes y Reservas.**

## Estructura

```
renta-vehiculos/
├── backend/RentaVehiculos.Api/        ASP.NET Core Web API (.NET 8)
│   ├── Common/                        Constantes y settings compartidos
│   ├── Infrastructure/Data/           DbContext (EF Core + SQLite) y seeder
│   ├── Modules/
│   │   ├── Usuarios/Entities/         Entidad Usuario
│   │   ├── Auth/                      Login, logout, me
│   │   ├── Categorias/                Entities, DTOs, Services, Controllers (CRUD)
│   │   ├── Vehiculos/                 idem (FK → Categoría)
│   │   ├── Clientes/                  idem
│   │   └── Reservas/                  idem (FK → Cliente y Vehículo)
│   └── Program.cs                     Composición: DI, JWT, CORS, Swagger
└── frontend/                          Vue 3 + Vite + Pinia + Vue Router
    └── src/
        ├── api/                       Cliente Axios + interceptor 401
        ├── router/                    Rutas + guard de autenticación
        └── modules/
            ├── auth/ (services, stores, views)
            ├── dashboard/, categorias/, vehiculos/, clientes/, reservas/  (service + view)
            └── shared/ (useCrud, modales, utilidades)
```
Cada nuevo módulo (Vehiculos, Clientes, Reservas) se agrega como carpeta propia en ambos lados.

## Cómo ejecutar

**Requisitos:** .NET 8 SDK y Node 18+.

```bash
# Terminal 1 – Backend  (http://localhost:5080/swagger)
cd backend/RentaVehiculos.Api
dotnet restore
dotnet run

# Terminal 2 – Frontend (http://localhost:5173)
cd frontend
npm install
npm run dev
```

Usuarios de prueba (se crean automáticamente):

| Correo | Contraseña | Rol |
|---|---|---|
| admin@rentacar.com | Admin123* | Admin |
| empleado@rentacar.com | Empleado123* | Empleado |

## Base de datos
`database/script.sql` crea la estructura y carga los datos iniciales (SQLite). Es opcional: la API crea la misma estructura sola al iniciar.
```bash
cd backend/RentaVehiculos.Api
sqlite3 renta_vehiculos.db < ../../database/script.sql
```


## Endpoints

| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| POST | /api/auth/login | No | Valida credenciales y emite cookie HttpOnly con el JWT |
| GET | /api/auth/me | Sí | Devuelve el usuario de la sesión |
| POST | /api/auth/logout | Sí | Elimina la cookie |
| GET/POST | /api/categorias, /api/vehiculos, /api/clientes, /api/reservas | Sí | Listar / crear |
| GET/PUT/DELETE | /api/{recurso}/{id} | Sí | Consultar / actualizar / eliminar (**DELETE solo rol Admin**) |

## Decisiones técnicas 

1. **Hashing con BCrypt**: las contraseñas nunca se guardan en texto plano; BCrypt incluye *salt* y es lento a propósito, lo que dificulta ataques de fuerza bruta.
2. **JWT en cookie `HttpOnly`** (y no en localStorage): JavaScript no puede leer la cookie, así que un ataque XSS no puede robar el token. `Secure` se activa bajo HTTPS y `SameSite=Lax` mitiga CSRF.
3. **Mensaje de error genérico** en el login: no se revela si falló el correo o la contraseña.
4. **JwtBearer leyendo la cookie** (`OnMessageReceived`): el atributo `[Authorize]` protege los endpoints sin que el frontend maneje el token.
5. **Proxy de Vite + CORS con credenciales**: el frontend envía la cookie con `withCredentials`; el proxy evita problemas entre orígenes en desarrollo.
6. **Guard del router + `/auth/me`**: al recargar la página se restaura la sesión consultando al backend; las rutas con `requiresAuth` redirigen al login.
7. **Validación y errores**: DataAnnotations en los DTOs (400 con lista de mensajes) y `ExceptionMiddleware` que traduce excepciones de negocio a 404/400/409 con formato `{ mensaje }`.
8. **Reglas de negocio**: placa/cédula únicas, sin solapamiento de reservas activas, vehículos en mantenimiento no reservables, no se borran registros con relaciones, precio histórico guardado en cada reserva.
9. **Autorización por rol**: Empleado crea/edita; solo Admin elimina (`[Authorize(Roles = "Admin")]`).
10. **Arquitectura modular**: separación por módulos (controller → service → data) para que el proyecto escale.
11. **Producción**: mover `Jwt:Key` a *User Secrets* o variables de entorno, y reemplazar `EnsureCreated` por migraciones de EF Core.

## Visual Studio Code

1. `File → Open Folder` y selecciona la carpeta raíz `renta-vehiculos`.
2. Acepta instalar las extensiones recomendadas (C# Dev Kit y Vue - Official).
3. Primera vez: ejecuta la tarea `install-frontend` (`Terminal → Run Task`) o `npm install` dentro de `frontend`.
4. En *Run and Debug* (Ctrl+Shift+D) elige **Backend + Frontend** y presiona **F5**.
   - API: http://localhost:5080/swagger
   - Web: http://localhost:5173
