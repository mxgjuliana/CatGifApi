// Servicios/ServicioHistorial.cs
using CatGifApi.Modelos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CatGifApi.Servicios
{
    public class ServicioHistorial
    {
        private readonly IMongoCollection<HistorialBusqueda> _coleccion;
        private readonly ILogger<ServicioHistorial> _logger;

        public ServicioHistorial(IConfiguration config, ILogger<ServicioHistorial> logger)
        {
            _logger = logger;
            try
            {
                var connectionString = config["MongoDB:ConnectionString"];
                var database = config["MongoDB:Database"];
                var collection = config["MongoDB:Collection"];
                
                _logger.LogInformation("Conectando a MongoDB: {ConnectionString}, DB: {Database}, Collection: {Collection}", 
                    connectionString, database, collection);
                
                var cliente = new MongoClient(connectionString);
                var db = cliente.GetDatabase(database);
                _coleccion = db.GetCollection<HistorialBusqueda>(collection);
                
                _logger.LogInformation("Conexión a MongoDB establecida correctamente");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error al conectar con MongoDB");
                throw;
            }
        }

        public async Task GuardarAsync(HistorialBusqueda entrada)
        {
            try
            {
                _logger.LogInformation("Guardando entrada en historial: {DatoGato}", entrada.DatoGato);
                await _coleccion.InsertOneAsync(entrada);
                _logger.LogInformation("Entrada guardada exitosamente en historial");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error al guardar en historial");
                throw;
            }
        }

        public async Task<List<HistorialBusqueda>> ObtenerTodoAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo todo el historial");
                var resultado = await _coleccion
                    .Find(_ => true)
                    .SortByDescending(h => h.Fecha)
                    .ToListAsync();
                
                _logger.LogInformation("Historial obtenido: {Count} entradas", resultado.Count);
                return resultado;
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error al obtener historial");
                throw;
            }
        }
    }
}
