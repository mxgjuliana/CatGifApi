namespace CatGifApi.Modelos
{
    public class ResultadoGiphy
    {
        public bool Exito { get; set; }
        public string? UrlGif { get; set; }
        public bool EstaRateLimited { get; set; }
        public int? ReintentarEnSegundos { get; set; }
        public string? Mensaje { get; set; }
    }
}