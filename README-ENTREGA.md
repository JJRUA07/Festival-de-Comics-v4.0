# Festival de Cómics - Persistencia y CRUD

Este proyecto amplía el sitio MVC original. Se conserva el registro de personas y se incorpora el catálogo de actividades del festival.

## Relación entre entidades

- `Actividad` tiene como clave primaria `ActividadId`.
- `Persona` tiene como clave primaria `IdPersona`.
- `Persona.ActividadId` es la clave foránea que referencia `Actividad.ActividadId`.
- Una actividad puede tener muchas personas inscritas (relación 1:N).

## Requisitos

- .NET SDK 10
- SQL Server LocalDB (incluido normalmente con Visual Studio) o una instancia SQL Server Express.

La cadena de conexión inicial está en `appsettings.json` y utiliza `(localdb)\\MSSQLLocalDB`. Si se usa otra instancia, se debe ajustar `Server=`.

## Crear la base de datos

Abrir una terminal en la carpeta donde está `FestivalComics3.0.csproj` y ejecutar:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add Inicial
dotnet ef database update
dotnet run
```

Si `dotnet-ef` ya está instalado, no es necesario repetir el comando de instalación.

## Orden de uso

1. Entrar a **Actividades** y registrar al menos una actividad.
2. Entrar a **Inscripciones** y crear una inscripción seleccionando una actividad.
3. Probar Ver, Editar y Eliminar en ambas secciones.
4. En SQL Server Management Studio, conectarse a `(localdb)\\MSSQLLocalDB`, abrir `FestivalComicsDB` y revisar las tablas `Actividades` y `Personas`.

No se incluye una migración generada porque debe crearse en el equipo donde se ejecutará el proyecto, con el SDK y la instancia SQL Server instalados.
