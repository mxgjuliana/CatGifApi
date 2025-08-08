namespace CatGifApi.Modelos
{
    public class DtoGuardarHistorial
    {
        public string DatoGato { get; set; } = string.Empty;
        public string UrlGif { get; set; } = string.Empty;
        public string[]? PalabrasClave { get; set; }
    }
} 