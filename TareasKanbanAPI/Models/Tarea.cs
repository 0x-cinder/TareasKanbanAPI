using TareasKanbanAPI.Models.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TareasKanbanAPI.Models
{
    public class Tarea
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ID { get; set; }

        [BsonElement("titulo")]
        public string? titulo { get; set; }

        [BsonElement("descripcion")]
        public string? descripcion { get; set; }

        [BsonElement("fechadescripcion")] 
        public DateTime? fechadescripcion { get; set; }

        [BsonElement("estado")]
        [BsonRepresentation(BsonType.String)]
        public TareaEnum estado {  get; set; } = TareaEnum.ToDo;

        [BsonElement("fechacreacion")]
        public DateTime fechacreacion { get; set; } = DateTime.UtcNow;

        [BsonElement("fechamodificacion")]
        public DateTime fechamodificacion { get; set; } = DateTime.UtcNow;

    }
}
