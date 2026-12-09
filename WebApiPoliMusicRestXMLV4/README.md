# PoliMusic REST XML

API de canciones con ASP.NET Web API 2 y .NET Framework 4.8. El modelo `Song` representa `dbo.TBL_SONG`. El controlador expone las rutas y el repositorio usa `System.Data.SqlClient` con consultas parametrizadas.

## Ejecutar en Visual Studio

1. Inicia SQL Server en `localhost` y asegúrate de tener la base `BDD_PoliMusic` con la tabla `dbo.TBL_SONG`. La API usa `BDD_PoliMusicConnectionString` de `Web.config`.
2. En el Explorador de soluciones, establece **WebApiPoliMusicRestXMLV4** como proyecto de inicio y pulsa **Ctrl+F5**.
3. Abre [http://localhost:27751/api/song](http://localhost:27751/api/song). Usa el puerto que abra Visual Studio si tu configuración local es distinta. No necesitas iniciar el servicio SOAP.

## Operaciones

| Método | Ruta | Respuesta |
| --- | --- | --- |
| GET | `/api/song` | `200` con la lista XML |
| GET | `/api/song/{id}` | `200` con una canción o `404` |
| POST | `/api/song` | `201` con la canción creada y su URL en `Location` |
| PUT | `/api/song/{id}` | `204` si se actualizó o `404` si no existe |
| DELETE | `/api/song/{id}` | `204` si se eliminó, `404` si no existe o `409` si tiene registros relacionados |

Usa `Accept: application/xml`. Para POST y PUT, envía también `Content-Type: application/xml` y un cuerpo como este:

```xml
<Song>
  <Name>Canción de ejemplo</Name>
  <Path>../SongFiles/ejemplo.mp3</Path>
  <Plays>0</Plays>
</Song>
```

En POST, SQL Server genera el ID. En PUT, usa el ID de la URL y envía todos los campos que quieras guardar. Si omites `Plays`, se guarda `NULL`. Se devuelve `400` si falta `Name` o `Path`, si superan 50 o 255 caracteres respectivamente, o si el ID del cuerpo en PUT no coincide con el de la URL.
