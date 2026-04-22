# TaskManager

Aplicacion web para administrar tareas con backend en ASP.NET Core, frontend en React y base de datos SQL Server Express.

## Estructura de directorios

- `backend/TaskManager.Api`: API REST ASP.NET Core.
- `frontend`: aplicacion React (Vite).
- `database`: scripts SQL de creacion de esquema y carga de datos.

## Requisitos previos

- .NET SDK 10
- Node.js 22+
- SQL Server Express
- SQL Server Management Studio (opcional, para ejecutar scripts)

## Configuracion de variables de entorno

### Backend

1. Copiar `backend/.env.example` y crear `backend/.env` (opcional si prefieres variables del sistema).
2. Definir:

```env
ConnectionStrings__DefaultConnection=Server=localhost\\SQLEXPRESS;Database=TaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;
```

### Frontend

1. Copiar `frontend/.env.example` a `frontend/.env`.
2. Definir:

```env
VITE_API_BASE_URL=http://localhost:5135
```

## Creacion de base de datos

Ejecutar en SQL Server Express, en este orden:

1. `database/schema.sql`
2. `database/seed.sql`

Esto crea las tablas `Users` y `Tasks` y carga 3 usuarios y 6 tareas de prueba.

## Ejecutar backend localmente

```bash
dotnet restore backend/TaskManager.Api/TaskManager.Api.csproj
dotnet run --project backend/TaskManager.Api/TaskManager.Api.csproj
```

La API quedara disponible en la URL mostrada por consola (por defecto `http://localhost:5135` en este proyecto).

Swagger:

- `http://localhost:5135/swagger`

## Ejecutar frontend localmente

```bash
npm install --prefix frontend
npm run dev --prefix frontend
```

Frontend:

- `http://localhost:5173`

## Endpoints de la API

- `GET /api/tasks`: listar todas las tareas
- `GET /api/tasks?status={estado}`: filtrar por estado (`pendiente`, `en progreso`, `completada`)
- `GET /api/tasks/{id}`: obtener tarea por ID
- `POST /api/tasks`: crear tarea
- `PUT /api/tasks/{id}`: actualizar tarea
- `DELETE /api/tasks/{id}`: eliminar tarea

## Publicar en GitHub (repositorio publico)

Comandos base para publicar:

```bash
git init
git add .
git commit -m "Initial TaskManager implementation"
git branch -M main
git remote add origin https://github.com/<tu-usuario>/<tu-repo>.git
git push -u origin main
```
