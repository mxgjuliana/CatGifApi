using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace CatGifApi.Modelos
{
    public class HistorialBusqueda
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public DateTime Fecha { get; set; }
        public string DatoGato { get; set; }
        public string[] PalabrasClave { get; set; }
        public string UrlGif { get; set; }
    }
}
