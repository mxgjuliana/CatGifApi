namespace CatGifApi.Modelos
{
    public class RespuestaGenerica<T>
    {
        public bool Exito { get; set; }
        public T[]? Respuesta { get; set; }
        public string? Mensaje { get; set; }
    }
}