# CatGifApi

API para obtener datos aleatorios de gatos y buscar GIFs relacionados usando las primeras 3 palabras del dato.

## Endpoints (Requisitos Técnicos)

### 1. GET /api/gato/fact
Obtiene un dato aleatorio desde la API externa https://catfact.ninja/fact.

**Respuesta exitosa:**
```json
{
  "exito": true,
  "respuesta": ["Los gatos pueden saltar hasta 6 veces su longitud corporal."],
  "mensaje": null
}
```

### 2. GET /api/gato/gif?query=...
Recibe como parámetro las primeras 3 palabras del dato aleatorio y realiza una búsqueda en Giphy API.

**Parámetros:**
- `query` (string, requerido): Las palabras para buscar en Giphy

**Ejemplo de uso:**
```
GET /api/gato/gif?query=Los gatos pueden
```

**Respuesta exitosa:**
```json
{
  "exito": true,
  "respuesta": [
    {
      "gifUrl": "https://media.giphy.com/media/example.gif"
    }
  ],
  "mensaje": null
}
```

### 3. GET /api/gato/history
Retorna el historial de búsquedas realizadas almacenadas en MongoDB.

**Respuesta exitosa:**
```json
{
  "exito": true,
  "respuesta": [
    {
      "id": "507f1f77bcf86cd799439011",
      "fecha": "2024-01-15T10:30:00Z",
      "datoGato": "Los gatos pueden saltar hasta 6 veces su longitud corporal.",
      "palabrasClave": ["Los", "gatos", "pueden"],
      "urlGif": "https://media.giphy.com/media/example.gif"
    }
  ],
  "mensaje": null
}
```

### 4. POST /api/gato/guardarhistorial
Recibe datos del frontend y los guarda en el historial (para cuando usas endpoints separados).

**Body de la petición:**
```json
{
  "datoGato": "Los gatos pueden saltar hasta 6 veces su longitud corporal.",
  "urlGif": "https://media.giphy.com/media/example.gif",
  "palabrasClave": ["Los", "gatos", "pueden"]
}
```

**Respuesta exitosa:**
```json
{
  "exito": true,
  "respuesta": [
    {
      "mensaje": "Guardado exitosamente"
    }
  ],
  "mensaje": null
}
```

**Uso desde frontend:**
1. Llamar `GET /api/gato/fact` para obtener el dato
2. Llamar `GET /api/gato/gif?query=palabras` para obtener el GIF
3. Llamar `POST /api/gato/guardarhistorial` con los datos para guardar en historial

## Configuración

### MongoDB
La aplicación requiere MongoDB para almacenar el historial de búsquedas.

**Configuración en appsettings.json:**
```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "Database": "CatGifDB",
    "Collection": "Historial"
  }
}
```

### Giphy API
Se utiliza la API Key: `voaNIOg1u7ONPbckzWK71C48YqCOkhVP`

**Configuración en appsettings.json:**
```json
{
  "GiphyApi": {
    "MaxRetries": 2,
    "BaseDelayMs": 200,
    "TimeoutSeconds": 10
  }
}
```

## Estructura de Datos

### HistorialBusqueda
```csharp
public class HistorialBusqueda
{
    public ObjectId Id { get; set; }
    public DateTime Fecha { get; set; }
    public string DatoGato { get; set; }
    public string[] PalabrasClave { get; set; }
    public string UrlGif { get; set; }
}
```

### RespuestaGenerica<T>
```csharp
public class RespuestaGenerica<T>
{
    public bool Exito { get; set; }
    public T[]? Respuesta { get; set; }
    public string? Mensaje { get; set; }
}
```

## Características

- ✅ **Cumple con requisitos técnicos exactos**
- ✅ **Persistencia en MongoDB**
- ✅ **Rate limiting optimizado** - Permite llamadas rápidas desde frontend
- ✅ **Manejo de errores** robusto
- ✅ **Logging** detallado
- ✅ **CORS** configurado para desarrollo frontend
- ✅ **Retry logic** para APIs externas con delays reducidos
- ✅ **Formato consistente** de respuestas JSON

## Solución de Problemas

### Rate Limiting
El sistema está optimizado para permitir llamadas rápidas desde el frontend:
- **Rate limiting del servidor deshabilitado** para evitar bloqueos innecesarios
- **Retry logic en Giphy** con delays reducidos (200ms base)
- **Máximo 2 reintentos** para evitar esperas largas
- **Timeout reducido** a 10 segundos para respuestas más rápidas

### Flujo Recomendado para Frontend
1. Llamar `/api/gato/fact` para obtener el dato
2. Inmediatamente llamar `/api/gato/gif?query=palabras` con las primeras 3 palabras
3. Llamar `/api/gato/guardarhistorial` para guardar en el historial
4. El sistema manejará automáticamente cualquier rate limiting de Giphy

## Instalación y Ejecución

### Prerrequisitos
- **.NET 7.0 SDK** o superior
- **MongoDB** instalado localmente
- **Visual Studio 2022** o **Visual Studio Code**

### 1. Configurar MongoDB Local

#### Instalar MongoDB Community Edition:
1. **Descargar MongoDB** desde [mongodb.com](https://www.mongodb.com/try/download/community)
2. **Instalar** siguiendo el asistente de instalación
3. **Verificar instalación:**
   ```bash
   mongod --version
   ```

#### Iniciar MongoDB:
1. **Crear directorio de datos** (si no existe):
   ```bash
   mkdir C:\data\db
   ```
2. **Iniciar MongoDB:**
   ```bash
   mongod
   ```
3. **Verificar que esté ejecutándose** en `http://localhost:27017`

#### Crear Base de Datos (Opcional):
```bash
# Conectar a MongoDB
mongosh

# Crear base de datos
use CatGifDB

# Verificar que se creó
show dbs
```

### 2. Configurar el Proyecto

#### Clonar y Restaurar Dependencias:
```bash
# Clonar el repositorio
git clone [URL_DEL_REPOSITORIO]
cd CatGifApi

# Restaurar paquetes NuGet
dotnet restore
```

#### Verificar Configuración:
El archivo `appsettings.json` debe contener:
```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "Database": "CatGifDB",
    "Collection": "Historial"
  }
}
```

### 3. Ejecutar la Aplicación

#### Opción A: Visual Studio
1. Abrir `CatGifApi.sln` en Visual Studio
2. Presionar `F5` o `Ctrl+F5` para ejecutar
3. La aplicación se abrirá en `https://localhost:7147`

#### Opción B: Línea de Comandos
```bash
# Navegar al directorio del proyecto
cd CatGifApi

# Ejecutar la aplicación
dotnet run

# O ejecutar en modo desarrollo
dotnet run --environment Development
```

### 4. Verificar Funcionamiento

#### Acceder a Swagger UI:
- **URL:** `https://localhost:7147/swagger`
- **Verificar endpoints disponibles**

#### Probar Endpoints:
1. **Obtener fact:** `GET /api/gato/fact`
2. **Buscar GIF:** `GET /api/gato/gif?query=test`
3. **Ver historial:** `GET /api/gato/history`

### 5. Verificar Base de Datos

#### Conectar a MongoDB:
```bash
mongosh
use CatGifDB
show collections
```

#### Ver Datos del Historial:
```javascript
// Ver todas las entradas
db.Historial.find()

// Ver la última entrada
db.Historial.find().sort({fecha: -1}).limit(1)

// Contar entradas
db.Historial.countDocuments()
```

### 6. Solución de Problemas

#### MongoDB no inicia:
- Verificar que el puerto 27017 esté libre
- Verificar permisos de escritura en `C:\data\db`
- Revisar logs de MongoDB

#### Error de conexión:
- Verificar que MongoDB esté ejecutándose
- Verificar la cadena de conexión en `appsettings.json`
- Verificar que la base de datos exista

#### Error de compilación:
- Verificar que .NET 7.0 esté instalado
- Ejecutar `dotnet restore`
- Limpiar y reconstruir: `dotnet clean && dotnet build`

### 7. Estructura del Proyecto

```
CatGifApi/
├── Controllers/
│   └── GatoController.cs          # Endpoints de la API
├── Modelos/
│   ├── RespuestaGenerica.cs       # Modelo de respuesta
│   ├── DtoGif.cs                  # DTO para GIF
│   ├── DtoFactConGif.cs           # DTO para fact + GIF
│   ├── DtoGuardarHistorial.cs     # DTO para guardar historial
│   ├── HistorialBusqueda.cs       # Modelo de historial
│   └── ResultadoGiphy.cs          # Resultado de Giphy API
├── Servicios/
│   ├── ServicioGato.cs            # Servicio para catfact.ninja
│   ├── ServicioGiphy.cs           # Servicio para Giphy API
│   └── ServicioHistorial.cs       # Servicio para MongoDB
├── Middleware/
│   └── RateLimitingMiddleware.cs  # Rate limiting (deshabilitado)
├── appsettings.json               # Configuración
├── Program.cs                     # Configuración de la aplicación
└── README.md                      # Esta documentación
```

## Para Pruebas Técnicas

### Información del Desarrollador
- **Tecnologías utilizadas:** .NET 7, ASP.NET Core, MongoDB, C#
- **Patrones implementados:** Repository Pattern, Dependency Injection, DTOs
- **APIs externas:** catfact.ninja, Giphy API
- **Base de datos:** MongoDB Community Edition

### Criterios de Evaluación Cumplidos

#### ✅ **Requisitos Técnicos Exactos**
- `GET /api/gato/fact` - Retorna dato desde catfact.ninja
- `GET /api/gato/gif?query=...` - Búsqueda en Giphy API
- `GET /api/gato/history` - Historial desde MongoDB

#### ✅ **Persistencia de Datos**
- Fecha de búsqueda automática
- Dato completo de catfact
- Tres palabras usadas como query
- URL del gif retornado

#### ✅ **Características Adicionales**
- **Manejo de errores** robusto con logging
- **Rate limiting** optimizado para frontend
- **Retry logic** para APIs externas
- **CORS** configurado para desarrollo
- **Swagger UI** para documentación automática
- **Formato consistente** de respuestas JSON

### Comandos de Verificación

#### Verificar Instalación:
```bash
# Verificar .NET
dotnet --version

# Verificar MongoDB
mongod --version

# Verificar proyecto
dotnet build
```

#### Verificar Funcionamiento:
```bash
# Ejecutar aplicación
dotnet run

# Probar endpoints
curl https://localhost:7147/api/gato/fact
curl https://localhost:7147/api/gato/gif?query=test
curl https://localhost:7147/api/gato/history
```

#### Verificar Base de Datos:
```bash
# Conectar a MongoDB
mongosh

# Verificar datos
use CatGifDB
db.Historial.find().pretty()
```

### Notas Importantes
- **MongoDB debe estar ejecutándose** en localhost:27017
- **API Key de Giphy** incluida en el código (para pruebas)
- **Logs detallados** para debugging
- **CORS configurado** para localhost:3000 y 5173
- **Rate limiting deshabilitado** para permitir llamadas rápidas

### Contacto
Para cualquier pregunta sobre la implementación, revisar los logs de la aplicación o consultar la documentación de Swagger UI en `https://localhost:7147/swagger`. 
