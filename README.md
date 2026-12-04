# newprueba – Gestión de pacientes

Proyecto de práctica con dos partes:

- **WebApiTest**: API REST en .NET 10 que lee pacientes de MySQL.
- **frontendprueba**: aplicación Angular 17 que muestra la lista de pacientes y tiene un formulario para crear pacientes nuevos.

## Estructura

```
newprueba/
├── WebApiTest/          # Backend .NET
│   ├── Controllers/
│   │   └── PacienteController.cs
│   ├── paciente.cs      # Modelo Paciente
│   ├── Program.cs       # Configuración, CORS y conexión a MySQL
│   └── appsettings.Development.json
└── frontendprueba/      # Frontend Angular
    └── src/
        ├── app/
        │   ├── indice-pacientes-component/   # Lista de pacientes (ruta "/")
        │   ├── create-pacientes-component/   # Formulario (ruta "/nuevopaciente")
        │   ├── pacientes-service.service.ts
        │   └── paciente.models.ts
        └── environments/
```

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 18 o superior y npm
- Angular CLI: `npm install -g @angular/cli`
- MySQL (por ejemplo con MAMP, que usa el puerto 8889)

## Base de datos

Crea la base de datos y la tabla:

```sql
CREATE DATABASE dbprueba;
USE dbprueba;

CREATE TABLE paciente (
  id        INT AUTO_INCREMENT PRIMARY KEY,
  documento VARCHAR(50)  NOT NULL,
  nombre    VARCHAR(150) NOT NULL
);
```

Configura la cadena de conexión en `WebApiTest/appsettings.Development.json`:

```json
"ConnectionStrings": {
  "default": "Server=localhost;Port=8889;Database=dbprueba;User=root;Password=TU_PASSWORD;"
}
```

## Ejecutar el backend

```bash
cd WebApiTest
dotnet restore
dotnet run
```

La API queda en `http://localhost:5022`.

| Método | Ruta            | Descripción                 |
|--------|-----------------|-----------------------------|
| GET    | `/api/paciente` | Lista todos los pacientes   |

El documento OpenAPI está en `http://localhost:5022/openapi/v1.json` (solo en Development).

## Ejecutar el frontend

```bash
cd frontendprueba
npm install
npm start
```

Abre `http://localhost:4200`. La URL del backend se configura con `urlbackend` en `src/environments/environment.ts`.

> El backend solo permite peticiones (CORS) desde `http://localhost:4200`.

## Modelo `Paciente`

| Campo       | Tipo   |
|-------------|--------|
| `id`        | int    |
| `documento` | string |
| `nombre`    | string |
