using Microsoft.AspNetCore.Mvc;
using CatGifApi.Servicios;
using CatGifApi.Modelos;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CatGifApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GatoController : ControllerBase
    {
        private readonly ServicioGato _servicioGato;
        private readonly ServicioGiphy _servicioGiphy;
        private readonly ServicioHistorial _servicioHistorial;
        private readonly ILogger<GatoController> _logger;

        public GatoController(
            ServicioGato servicioGato,
            ServicioGiphy servicioGiphy,
            ServicioHistorial servicioHistorial,
            ILogger<GatoController> logger)
        {
            _servicioGato = servicioGato;
            _servicioGiphy = servicioGiphy;
            _servicioHistorial = servicioHistorial;
            _logger = logger;
        }

        // Endpoint requerido: GET /api/gato/fact
        [HttpGet("fact")]
        public async Task<IActionResult> ObtenerFact()
        {
            try
            {
                _logger.LogInformation("Obteniendo fact aleatorio");
                var dato = await _servicioGato.ObtenerDatoAleatorioAsync();
                
                var res = new RespuestaGenerica<string>
                {
                    Exito = true,
                    Respuesta = new[] { dato },
                    Mensaje = null
                };
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener fact");
                var res = new RespuestaGenerica<string>
                {
                    Exito = false,
                    Respuesta = Array.Empty<string>(),
                    Mensaje = "No se pudo obtener el fact"
                };
                return Ok(res);
            }
        }

        // Endpoint requerido: GET /api/gato/gif?query=...
        [HttpGet("gif")]
        public async Task<IActionResult> ObtenerGif([FromQuery] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    _logger.LogWarning("Query vacía recibida en ObtenerGif");
                    var resInvalido = new RespuestaGenerica<DtoGif>
                    {
                        Exito = false,
                        Respuesta = Array.Empty<DtoGif>(),
                        Mensaje = "Debe enviar el parámetro 'query'"
                    };
                    return Ok(resInvalido);
                }

                _logger.LogInformation("Buscando GIF para query: {Query}", query);
                var resultado = await _servicioGiphy.BuscarGifAsync(query);

                if (resultado.EstaRateLimited)
                {
                    var resRl = new RespuestaGenerica<DtoGif>
                    {
                        Exito = false,
                        Respuesta = Array.Empty<DtoGif>(),
                        Mensaje = $"Se alcanzó el límite de solicitudes. Intente nuevamente en {resultado.ReintentarEnSegundos ?? 1} segundos."
                    };
                    return Ok(resRl);
                }

                if (!resultado.Exito)
                {
                    var resErr = new RespuestaGenerica<DtoGif>
                    {
                        Exito = false,
                        Respuesta = Array.Empty<DtoGif>(),
                        Mensaje = resultado.Mensaje ?? "No se pudo obtener el GIF"
                    };
                    return Ok(resErr);
                }

                var ok = new RespuestaGenerica<DtoGif>
                {
                    Exito = true,
                    Respuesta = new[] { new DtoGif { GifUrl = resultado.UrlGif ?? string.Empty } },
                    Mensaje = null
                };
                return Ok(ok);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en ObtenerGif para query '{Query}'", query);
                var res = new RespuestaGenerica<DtoGif>
                {
                    Exito = false,
                    Respuesta = Array.Empty<DtoGif>(),
                    Mensaje = "Ocurrió un error inesperado al procesar la solicitud"
                };
                return Ok(res);
            }
        }

        // Endpoint requerido: GET /api/gato/history
        [HttpGet("history")]
        public async Task<IActionResult> ObtenerHistorial()
        {
            try
            {
                _logger.LogInformation("Obteniendo historial de búsquedas");
                var historial = await _servicioHistorial.ObtenerTodoAsync();
                var res = new RespuestaGenerica<HistorialBusqueda>
                {
                    Exito = true,
                    Respuesta = historial.ToArray(),
                    Mensaje = null
                };
                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener historial");
                var res = new RespuestaGenerica<HistorialBusqueda>
                {
                    Exito = false,
                    Respuesta = Array.Empty<HistorialBusqueda>(),
                    Mensaje = "No se pudo acceder a la base de datos"
                };
                return Ok(res);
            }
        }

        // Endpoint adicional: POST /api/gato/guardarhistorial
        // Recibe datos del frontend y los guarda en el historial
        [HttpPost("guardarhistorial")]
        public async Task<IActionResult> GuardarEnHistorial([FromBody] DtoGuardarHistorial dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.DatoGato) || string.IsNullOrWhiteSpace(dto.UrlGif))
                {
                    _logger.LogWarning("Datos incompletos recibidos para guardar en historial");
                    var res = new RespuestaGenerica<object>
                    {
                        Exito = false,
                        Respuesta = Array.Empty<object>(),
                        Mensaje = "Debe enviar datoGato y urlGif"
                    };
                    return Ok(res);
                }

                _logger.LogInformation("Guardando en historial: {DatoGato}", dto.DatoGato);

                var historial = new HistorialBusqueda
                {
                    Fecha = DateTime.UtcNow,
                    DatoGato = dto.DatoGato,
                    PalabrasClave = dto.PalabrasClave ?? Array.Empty<string>(),
                    UrlGif = dto.UrlGif
                };

                await _servicioHistorial.GuardarAsync(historial);
                _logger.LogInformation("Entrada guardada exitosamente en historial");

                var okRes = new RespuestaGenerica<object>
                {
                    Exito = true,
                    Respuesta = new[] { new { mensaje = "Guardado exitosamente" } },
                    Mensaje = null
                };
                return Ok(okRes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar en historial");
                var res = new RespuestaGenerica<object>
                {
                    Exito = false,
                    Respuesta = Array.Empty<object>(),
                    Mensaje = "No se pudo guardar en el historial"
                };
                return Ok(res);
            }
        }
    }
}
