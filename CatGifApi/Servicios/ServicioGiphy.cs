using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using CatGifApi.Modelos;

namespace CatGifApi.Servicios
{
    public class ServicioGiphy
    {
        private readonly HttpClient _clienteHttp;
        private readonly ILogger<ServicioGiphy> _logger;
        private readonly IConfiguration _configuration;
        private const string _apiKey = "voaNIOg1u7ONPbckzWK71C48YqCOkhVP";
        private readonly int _maxRetries;
        private readonly int _baseDelayMs;

        public ServicioGiphy(HttpClient clienteHttp, ILogger<ServicioGiphy> logger, IConfiguration configuration)
        {
            _clienteHttp = clienteHttp;
            _logger = logger;
            _configuration = configuration;
            _maxRetries = _configuration.GetValue<int>("GiphyApi:MaxRetries", 3);
            _baseDelayMs = _configuration.GetValue<int>("GiphyApi:BaseDelayMs", 1000);
        }

        public async Task<ResultadoGiphy> BuscarGifAsync(string consulta)
        {
            var encodedQuery = HttpUtility.UrlEncode(consulta);
            var url = $"https://api.giphy.com/v1/gifs/search?api_key={_apiKey}&q={encodedQuery}&limit=1";

            for (int intento = 1; intento <= _maxRetries; intento++)
            {
                try
                {
                    _logger.LogInformation("Intentando buscar GIF para '{Consulta}' (intento {Intento}/{MaxRetries})", consulta, intento, _maxRetries);
                    
                    var respuesta = await _clienteHttp.GetAsync(url);
                    
                    if (respuesta.IsSuccessStatusCode)
                    {
                        var contenido = await respuesta.Content.ReadAsStringAsync();
                        var json = JsonDocument.Parse(contenido);

                        var gifUrl = json.RootElement
                                        .GetProperty("data")
                                        .EnumerateArray()
                                        .FirstOrDefault()
                                        .GetProperty("images")
                                        .GetProperty("original")
                                        .GetProperty("url")
                                        .GetString();

                        _logger.LogInformation("GIF encontrado exitosamente para '{Consulta}'", consulta);
                        return new ResultadoGiphy
                        {
                            Exito = true,
                            UrlGif = gifUrl ?? ""
                        };
                    }
                    else if (respuesta.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        var retryAfterSeconds = ObtenerRetryAfterSegundos(respuesta);
                        _logger.LogWarning("Error 429 (Too Many Requests) para '{Consulta}' en intento {Intento}. Retry-After: {RetryAfter}s", consulta, intento, retryAfterSeconds);
                        
                        if (intento < _maxRetries)
                        {
                            var delay = retryAfterSeconds.HasValue ? retryAfterSeconds.Value * 1000 : _baseDelayMs * (int)Math.Pow(2, intento - 1);
                            _logger.LogInformation("Esperando {Delay}ms antes del siguiente intento", delay);
                            await Task.Delay(delay);
                            continue;
                        }
                        else
                        {
                            _logger.LogError("Se agotaron los intentos para '{Consulta}'. Error 429 persistente", consulta);
                            return new ResultadoGiphy
                            {
                                Exito = false,
                                EstaRateLimited = true,
                                ReintentarEnSegundos = retryAfterSeconds ?? (_baseDelayMs / 1000),
                                Mensaje = "Demasiadas solicitudes a la API de Giphy. Intente más tarde."
                            };
                        }
                    }
                    else
                    {
                        _logger.LogError("Error HTTP {StatusCode} al buscar GIF para '{Consulta}': {ReasonPhrase}", 
                            respuesta.StatusCode, consulta, respuesta.ReasonPhrase);
                        return new ResultadoGiphy
                        {
                            Exito = false,
                            Mensaje = $"Error: {respuesta.StatusCode} - {respuesta.ReasonPhrase}"
                        };
                    }
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, "Error de red al buscar GIF para '{Consulta}' en intento {Intento}", consulta, intento);
                    
                    if (intento < _maxRetries)
                    {
                        var delay = _baseDelayMs * (int)Math.Pow(2, intento - 1);
                        await Task.Delay(delay);
                        continue;
                    }
                    else
                    {
                        return new ResultadoGiphy
                        {
                            Exito = false,
                            Mensaje = "No se pudo conectar con la API de Giphy"
                        };
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error inesperado al buscar GIF para '{Consulta}' en intento {Intento}", consulta, intento);
                    return new ResultadoGiphy
                    {
                        Exito = false,
                        Mensaje = "Ocurrió un error inesperado"
                    };
                }
            }

            return new ResultadoGiphy
            {
                Exito = false,
                Mensaje = "No se pudo obtener el GIF después de múltiples intentos"
            };
        }

        private int? ObtenerRetryAfterSegundos(HttpResponseMessage respuesta)
        {
            // Retry-After puede ser segundos o fecha HTTP
            if (respuesta.Headers.TryGetValues("Retry-After", out var valores))
            {
                var valor = valores.FirstOrDefault();
                if (int.TryParse(valor, out var segundos))
                {
                    return segundos;
                }
                if (DateTimeOffset.TryParse(valor, out var fecha))
                {
                    var diff = fecha - DateTimeOffset.UtcNow;
                    return diff.TotalSeconds > 0 ? (int)diff.TotalSeconds : 1;
                }
            }

            // Algunos proveedores usan X-RateLimit-Reset con epoch seconds
            if (respuesta.Headers.TryGetValues("X-RateLimit-Reset", out var resetVals))
            {
                var raw = resetVals.FirstOrDefault();
                if (long.TryParse(raw, out var epoch))
                {
                    var resetTime = DateTimeOffset.FromUnixTimeSeconds(epoch);
                    var diff = resetTime - DateTimeOffset.UtcNow;
                    return diff.TotalSeconds > 0 ? (int)diff.TotalSeconds : 1;
                }
            }

            return null;
        }
    }
}
