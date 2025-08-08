using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CatGifApi.Servicios
{
    public class ServicioGato
    {
        private readonly HttpClient _clienteHttp;

        public ServicioGato(HttpClient clienteHttp)
        {
            _clienteHttp = clienteHttp;
        }

        public async Task<string> ObtenerDatoAleatorioAsync()
        {
            var respuesta = await _clienteHttp.GetStringAsync("https://catfact.ninja/fact");
            var json = JObject.Parse(respuesta);
            return json["fact"].ToString();
        }
    }
}
