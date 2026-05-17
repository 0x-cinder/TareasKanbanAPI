namespace TareasKanbanAPI.Models.DTOs
{
    public class CrearTareaDto
    {
        public string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaProgramacion { get; set; }
    }
}
