MarcasApi - API REST en .NET 8

Proyecto de prueba técnica de backend para gestionar marcas de autos.

Tecnologías:
- .NET 8 / C#
- Entity Framework Core
- PostgreSQL
- XUnit
- Docker / Docker Compose

Funcionalidades:
- API REST:
  GET /api/marcasautos → Devuelve todas las marcas de autos
- Migraciones y seed data para la tabla MarcasAutos
- Pruebas unitarias con base de datos en memoria
- Configuración con Docker y Docker Compose

Estructura del proyecto:
- MarcasApi/         -> Proyecto principal (API)
- MarcasApi.Tests/   -> Pruebas unitarias
- Dockerfile y docker-compose.yml incluidos

Variables de entorno:
- DB_USER, DB_PASSWORD, DB_NAME, DB_PORT, API_PORT

Levantar la aplicación:
1. Crear un archivo .env con las variables de entorno
2. Ejecutar: docker compose up --build
3. API disponible en http://localhost:5000/api/marcasautos

Ejecutar tests:
dotnet test MarcasApi.Tests

Autor:
Benjamin Gil
