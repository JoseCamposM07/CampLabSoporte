# CampLab Soporte Técnico

Sistema web para la gestión de solicitudes de soporte técnico en un taller de reparación de dispositivos computacionales. Desarrollado con ASP.NET Core Razor Pages como proyecto de aprendizaje y portafolio.

## Funcionalidades

- **Gestión de usuarios** con Identity: roles de Administrador, Técnico y Cliente
- **Registro y autenticación** de usuarios
- **Solicitudes de servicio**: los clientes crean tickets indicando dispositivo y descripción del problema
- **Seguimiento de progreso**: los técnicos agregan notas de avance y actualizan el estado del ticket
- **Servicio final**: los técnicos registran los servicios realizados con detalle de costos
- **Dashboard administrativo**: gestión del catálogo de servicios y registro de técnicos
- **Roles y permisos**: cada rol tiene acceso a las vistas correspondientes

## Tecnologías

- **.NET 10** — ASP.NET Core Razor Pages
- **Entity Framework Core** — ORM para acceso a datos
- **PostgreSQL** — Base de datos relacional
- **ASP.NET Core Identity** — Autenticación y autorización
- **Bootstrap 5** — Diseño responsive
- **jQuery Validation** — Validación client-side

## Estructura del proyecto

```
CampLabSoporte/
├── Data/                    # DbContext y DbInitializer
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── Models/                  # Entidades del dominio
│   ├── Usuario.cs
│   ├── Servicio.cs
│   ├── TicketSolicitud.cs
│   ├── TicketServicio.cs
│   ├── TicketServicioDetalle.cs
│   ├── Progreso.cs
│   └── TicketsStatusEnum.cs
├── Pages/                   # Razor Pages
│   ├── Index.cshtml         # Página de inicio / Dashboard
│   ├── Account/             # Login y registro
│   ├── Servicios/           # CRUD de servicios (Admin)
│   ├── Tecnicos/            # Gestión de técnicos (Admin)
│   ├── TicketSolicitudes/   # Solicitudes, detalle y creación
│   └── TicketServicios/     # Servicios realizados
├── wwwroot/                 # Archivos estáticos
├── Program.cs               # Configuración de la aplicación
└── appsettings.json         # Configuración
```

## Flujo del sistema

1. **Cliente** se registra, inicia sesión y crea una solicitud con el dispositivo y la descripción del problema
2. **Técnico** visualiza todas las solicitudes pendientes, agrega notas de progreso y cambia el estado (Recibido → EnDiagnóstico → EnReparación → ListoParaEntrega → Entregado)
3. **Técnico** da por finalizada la solicitud registrando un servicio con los detalles del trabajo realizado y los costos
4. **Cliente** puede ver el progreso y el servicio final en el detalle de su solicitud
5. **Administrador** gestiona el catálogo de servicios y los técnicos registrados

## Roles del sistema

| Rol | Acceso |
|---|---|
| Administrador | Dashboard, gestión de servicios, gestión de técnicos |
| Técnico | Ver solicitudes, agregar progreso, cambiar status, crear servicio final |
| Cliente | Crear solicitudes, ver sus solicitudes y su progreso |
| Sin sesión | Ver página de inicio con servicios y técnicos |

## Configuración y ejecución local

### Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)

### Pasos

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/tu-usuario/camplab-soporte.git
   cd camplab-soporte
   ```

2. Configurar la conexión a PostgreSQL en `appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "CampLabConnection": "Host=localhost;Port=5432;Database=CampLabSoporte;Username=postgres;Password=tu_password"
     }
   }
   ```
   > Este archivo está en `.gitignore` y no se sube al repositorio.

3. Aplicar las migraciones:
   ```bash
   dotnet ef database update
   ```

4. Ejecutar la aplicación:
   ```bash
   dotnet watch
   ```

5. Abrir `https://localhost:5001` en el navegador.

### Usuario administrador por defecto

Al iniciar la aplicación por primera vez, se crea automáticamente:

- **Email:** `admin@camplab.com`
- **Contraseña:** `JcAdmin_07`

## Mejoras futuras

- Asignación de tickets a técnicos específicos
- Dashboard con gráficos y estadísticas
- Notificaciones por email al cambiar de estado
- Paginación en listados
- Módulo de inventario
- Pruebas unitarias
