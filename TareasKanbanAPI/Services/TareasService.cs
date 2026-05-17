using MongoDB.Driver; 

using TareasKanbanAPI.Models;
using TareasKanbanAPI.Models.Enums;

namespace TareasKanbanAPI.Services
{
    public class TareasService
    {
        private readonly IMongoCollection<Tarea> _tareasCollection;

        public TareasService(IConfiguration configuration)
        {
            var mongoClient = new MongoClient(configuration["MongoDbSettings:ConnectionString"]);
            var mongoDatabase = mongoClient.GetDatabase(configuration["MongoDbSettings:DatabaseName"]);
            _tareasCollection = mongoDatabase.GetCollection<Tarea>("Tareas");
        }

        public async Task<List<Tarea>> ObtenerTareas() =>
            await _tareasCollection.Find(_ => true).ToListAsync();

        public async Task<Tarea?> ObtenerTareaPorId(string id) =>
            await _tareasCollection.Find(t => t.ID == id).FirstOrDefaultAsync();

        public async Task CrearTarea(Tarea nuevaTarea) =>
            await _tareasCollection.InsertOneAsync(nuevaTarea);

        public async Task ActualizarTarea(string id, Tarea tareaActualizada) =>
            await _tareasCollection.ReplaceOneAsync(t => t.ID == id, tareaActualizada);

        public async Task EliminarTarea(string id) =>
            await _tareasCollection.DeleteOneAsync(t => t.ID == id);

        public async Task<List<Tarea>> ObtenerTareasDeHoy()
        {
            var hoy = DateTime.UtcNow.Date;
            var mañana = hoy.AddDays(1);
            return await _tareasCollection.Find(t => 
                t.fechadescripcion >= hoy && t.fechadescripcion < mañana).ToListAsync();
        }

        public async Task<List<Tarea>> ObtenerTareasSinFecha() =>
            await _tareasCollection.Find(t => t.fechadescripcion == null).ToListAsync();

        public async Task<bool> ActualizarEstadoTarea(string id, TareaEnum nuevoEstado)
        {
            var tarea = await ObtenerTareaPorId(id);
            if (tarea == null) return false;

            tarea.estado = nuevoEstado;
            tarea.fechamodificacion = DateTime.UtcNow;
            await ActualizarTarea(id, tarea);
            return true;
        }
    }
}
