# Sistema de Gestión de Guardería

Proyecto con arquitectura limpia (Clean Architecture): `backend/` (.NET 8 Web API, 4 capas) y `frontend/` (Angular 18, standalone).

## Modelo de datos y relaciones

| Tabla | Campos | Relación |
|---|---|---|
| **Padres** | padre_id, nombre, telefono, email, direccion | 1 padre → muchos niños |
| **Ninos** | nino_id, nombre, edad, alergias, grupo | pertenece a 1 padre (`PadreId`) |
| **Cuidadores** | cuidador_id, nombre, turno, telefono, especialidad | 1 cuidador → muchas actividades |
| **Actividades** | actividad_id, nombre, descripcion, fecha, grupo | pertenece a 1 cuidador (`CuidadorId`) |

El campo **`grupo`** conecta conceptualmente a **Niños** y **Actividades** (los niños de un grupo participan en las actividades de ese mismo grupo), tal como lo pide el enunciado original — sin necesidad de una tabla intermedia adicional.

## Requisitos previos

- .NET SDK 8 → https://dotnet.microsoft.com/download
- Node.js LTS → https://nodejs.org
- SQL Server (Express, LocalDB o Docker)
- VS Code con la extensión **C# Dev Kit**

## 1. Backend

```bash
cd backend
dotnet restore
```

Ajusta `GuarderiaManagement.WebApi/appsettings.json` con tu cadena de conexión (por defecto usa autenticación de Windows contra el servidor local `.`).

Crea las tablas con migraciones:

```bash
dotnet tool install --global dotnet-ef   # solo la primera vez
dotnet ef migrations add InicialCreate --project GuarderiaManagement.Infrastructure --startup-project GuarderiaManagement.WebApi
dotnet ef database update --project GuarderiaManagement.Infrastructure --startup-project GuarderiaManagement.WebApi
```

Ejecuta la API:

```bash
cd GuarderiaManagement.WebApi
dotnet run
```

Anota el puerto (por defecto `https://localhost:7200`) y abre `/swagger` para probar los endpoints.

## 2. Frontend

```bash
cd frontend
npm install
```

Si tu backend corre en otro puerto, ajústalo en `src/environments/environment.ts`.

```bash
npm start
```

Abre `http://localhost:4200`.

## Estructura

```
GuarderiaSystem/
├── backend/
│   ├── GuarderiaManagement.Domain/          → Entidades (Padre, Nino, Cuidador, Actividad)
│   ├── GuarderiaManagement.Application/     → Casos de uso, DTOs, interfaces
│   ├── GuarderiaManagement.Infrastructure/  → EF Core, repositorios, SQL Server
│   └── GuarderiaManagement.WebApi/          → Controladores, Program.cs, Swagger
└── frontend/
    └── src/app/
        ├── core/                            → Interceptor de errores
        └── features/
            ├── padres/
            ├── ninos/
            ├── cuidadores/
            └── actividades/
```

## Endpoints principales

### Padres
`GET /api/padres` · `GET /api/padres/{id}` · `POST /api/padres` · `PUT /api/padres/{id}` · `DELETE /api/padres/{id}`

### Ninos
`GET /api/ninos` · `GET /api/ninos/{id}` · `GET /api/ninos/por-padre/{padreId}` · `GET /api/ninos/por-grupo/{grupo}` · `POST /api/ninos` · `PUT /api/ninos/{id}` · `DELETE /api/ninos/{id}`

### Cuidadores
`GET /api/cuidadores` · `GET /api/cuidadores/{id}` · `POST /api/cuidadores` · `PUT /api/cuidadores/{id}` · `DELETE /api/cuidadores/{id}`

### Actividades
`GET /api/actividades` · `GET /api/actividades/{id}` · `GET /api/actividades/por-grupo/{grupo}` · `POST /api/actividades` · `PUT /api/actividades/{id}` · `DELETE /api/actividades/{id}`

## Ejemplo de flujo de prueba

1. Crea un **Padre** (`POST /api/padres`)
2. Crea un **Niño** usando el `padreId` del padre anterior (`POST /api/ninos`)
3. Verifica la relación con `GET /api/ninos/por-padre/{padreId}`
4. Crea un **Cuidador** (`POST /api/cuidadores`)
5. Crea una **Actividad** usando el `cuidadorId` del cuidador anterior, con el mismo `grupo` que el niño (`POST /api/actividades`)
6. Verifica la relación conceptual con `GET /api/ninos/por-grupo/{grupo}` y `GET /api/actividades/por-grupo/{grupo}` — ambos deben mostrar registros del mismo grupo

## Notas de arquitectura

- El controlador **no conoce** Entity Framework Core; solo llama a servicios de `Application`.
- Los servicios de `Application` validan las reglas de negocio (ej. que el padre o cuidador exista antes de crear un niño/actividad) sin depender de tecnología concreta.
- `Infrastructure` es la única capa que sabe hablar con SQL Server — se puede reemplazar sin tocar el resto del sistema.
- El manejo de errores está centralizado en `ExceptionHandlingMiddleware`.
