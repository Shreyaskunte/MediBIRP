using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using NoteService.Models;
using RabbitMQ.Client;
using Shared.DTO.Notes;
using Shared.Events;

namespace NoteService.Services
{
    public class NoteServiceImpl : INoteService
    {
        private readonly IMongoCollection<Note> _notes;
        private readonly IPdfService _pdfService;

        public NoteServiceImpl(IOptions<MongoDbSettings> settings, IPdfService pdfService)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _notes = database.GetCollection<Note>(settings.Value.CollectionName);
            _pdfService = pdfService;
        }

        public async Task<List<NoteDto>> GetAsync()
        {
            var notes = await _notes.Find(_ => true).ToListAsync();
            return notes.Select(n => new NoteDto(n.Id, n.Title, n.Content, n.CreatedAt)).ToList();
        }

        public async Task<NoteDto?> GetAsync(string id)
        {
            var note = await _notes.Find(x => x.Id == id).FirstOrDefaultAsync();
            return note is null ? null : new NoteDto(note.Id, note.Title, note.Content, note.CreatedAt)
            {
                PdfPath = note.PdfPath
            };
        }

        public async Task<NoteDto> CreateAsync(CreateNoteDto dto, string clinicianId)
        {
            var note = new Note
            {
                ClinicianId = clinicianId,
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            await _notes.InsertOneAsync(note);

            // Publish NoteCreatedEvent to RabbitMQ
            var evt = new NoteCreatedEvent(
                 note.Id,
                 note.ClinicianId,
                 note.Title,
                 note.Content,
                 note.CreatedAt
            );

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evt));

            var factory = new ConnectionFactory
            {
                HostName = "localhost", // or your RabbitMQ host
                UserName = "guest",
                Password = "guest"
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            var exchange = "notes";
            var routingKey = "notes_created";

            channel.ExchangeDeclare(exchange, ExchangeType.Direct, durable: true);
            var queueName = "note_created_queue"; // or from appsettings
            channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
            channel.QueueBind(queue: queueName,
                  exchange: exchange,
                  routingKey: routingKey);
            channel.BasicPublish(exchange, routingKey, null, body);

            return new NoteDto(note.Id, note.Title, note.Content, note.CreatedAt);
        }

        public async Task<NoteDto?> UpdateAsync(string id, UpdateNoteDto dto)
        {
            var note = await _notes.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (note is null) return null;

            // 1️⃣ Delete old PDF
            _pdfService.DeletePdf(note.PdfPath);

            // 2️⃣ Update fields
            note.Title = dto.Title;
            note.Content = dto.Content;

            // 3️⃣ Regenerate PDF
            note.PdfPath = await _pdfService.GeneratePdfAsync(note);

            await _notes.ReplaceOneAsync(x => x.Id == id, note);

            return new NoteDto(note.Id, note.Title, note.Content, note.CreatedAt)
            {
                PdfPath = note.PdfPath
            };
        }

        public async Task UpdatePdfPathAsync(string noteId, string pdfPath)
        {
            var filter = Builders<Note>.Filter.Eq(n => n.Id, noteId);
            var update = Builders<Note>.Update.Set(n => n.PdfPath, pdfPath);

            await _notes.UpdateOneAsync(filter, update);
        }

        public async Task<bool> RemoveAsync(string id)
        {
            var note = await _notes.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (note is null) return false;

            // 1️⃣ Delete PDF
            _pdfService.DeletePdf(note.PdfPath);

            // 2️⃣ Delete DB record
            var result = await _notes.DeleteOneAsync(x => x.Id == id);

            return result.DeletedCount > 0;
        }
    }

    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string CollectionName { get; set; } = string.Empty;
    }
}
