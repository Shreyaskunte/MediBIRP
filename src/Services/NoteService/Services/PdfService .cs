using System.Text.Json;
using System.Text;
using NoteService.Models;
using RabbitMQ.Client;
using Shared.Events;

namespace NoteService.Services
{
    public class PdfService : IPdfService
    {
        private readonly IConfiguration _config;

        private readonly string _pdfRoot = Path.Combine(
       AppContext.BaseDirectory,
       "GeneratedPdfs"
        );

        public PdfService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> GeneratePdfAsync(Note note)
        {
            if (!Directory.Exists(_pdfRoot))
                Directory.CreateDirectory(_pdfRoot);

            var fileName = $"{note.Title}_{note.Id}.pdf";
            var fullPath = Path.Combine(_pdfRoot, fileName);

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

            return Path.Combine("GeneratedPdfs", fileName);
        }

        public void DeletePdf(string? pdfPath)
        {
            // Read base path from config
            var basePath = _config["PdfStorage:DeleteBasePath"];
            if (string.IsNullOrWhiteSpace(basePath)) return;

            // Combine safely
            var fullPath = Path.Combine(basePath, pdfPath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

    }
}
