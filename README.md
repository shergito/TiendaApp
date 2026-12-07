# TiendaApp — La Económica
Requisitos: SDK .NET 8, PostgreSQL y terminal. Crear la base TiendaDb (CREATE DATABASE "TiendaDb"; en psql) y configurar la contraseña real en appsettings.json o mediante la variable ConnectionStrings__DefaultConnection. No publicar contraseñas reales en GitHub.

Desde la carpeta TiendaApp:

```sh
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.4
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run --urls http://localhost:5000
```
Si dotnet-ef ya está instalado, omitir su instalación. Abrir http://localhost:5000. Registrar productos, editar y eliminar. La base empieza vacía.

Para Moodle: capturar estructura de carpetas, lista y formulario funcionando, comentario SOLID y enlace público de GitHub. No se incluyen evidencias ficticias.
