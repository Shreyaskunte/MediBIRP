using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Events;

namespace PDFWorker.Services
{
    public class RabbitListener : BackgroundService
    {
        private readonly ILogger<RabbitListener> _logger;
        private readonly IConfiguration _config;
        private readonly PdfGenerator _pdf;

        private IConnection? _connection;
        private IModel? _channel;

        public RabbitListener(ILogger<RabbitListener> logger, IConfiguration config, PdfGenerator pdf)
        {
            _logger = logger;
            _config = config;
            _pdf = pdf;
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting RabbitListener...");

            _connection = CreateConnectionWithRetry();
            _channel = _connection.CreateModel();

            var section = _config.GetSection("RabbitMq");
            string exchange = section["Exchange"]!;
            string queue = section["Queue"]!;
            string routingKey = section["CreatedRoutingKey"]!;

            _channel.ExchangeDeclare(exchange, type: "direct", durable: true);
            _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queue, exchange, routingKey);

            _logger.LogInformation("RabbitListener connected. Waiting for messages on queue {Queue}", queue);

            return base.StartAsync(cancellationToken);
        }

        private IConnection CreateConnectionWithRetry()
        {
            var section = _config.GetSection("RabbitMq");

            var factory = new ConnectionFactory
            {
                HostName = section["HostName"],
                Port = int.Parse(section["Port"] ?? "5672"),
                UserName = section["UserName"],
                Password = section["Password"],
                AutomaticRecoveryEnabled = true
            };

            int retries = int.Parse(section["RetryCount"] ?? "5");
            int delaySeconds = int.Parse(section["RetryDelaySeconds"] ?? "5");

            while (retries > 0)
            {
                try
                {
                    _logger.LogInformation("Attempting to connect to RabbitMQ...");
                    return factory.CreateConnection();
                }
                catch (RabbitMQ.Client.Exceptions.BrokerUnreachableException)
                {
                    _logger.LogWarning("RabbitMQ not ready. Retrying in {Delay} seconds...", delaySeconds);
                    Thread.Sleep(delaySeconds * 1000);
                    retries--;
                }
            }

            throw new Exception("Could not connect to RabbitMQ after multiple retries.");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (_channel == null)
                throw new InvalidOperationException("RabbitMQ channel not initialized.");

            var section = _config.GetSection("RabbitMq");
            string queue = section["Queue"]!;

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var evt = JsonSerializer.Deserialize<NoteCreatedEvent>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (evt is null)
                    {
                        _logger.LogWarning("Received null or invalid NoteCreatedEvent payload.");
                        _channel.BasicAck(ea.DeliveryTag, false);
                        return;
                    }

                    _logger.LogInformation("Processing NoteCreatedEvent for NoteId={NoteId}", evt.NoteId);

                    var outputFileName = await _pdf.GenerateAsync(evt);

                    _logger.LogInformation("PDF generated: {OutputFileName}", outputFileName);

                    // Publish PdfGeneratedEvent
                    var pdfEvent = new PdfGeneratedEvent
                    {
                        NoteId = evt.NoteId,
                        PdfPath = outputFileName
                    };

                    var pdfEventJson = JsonSerializer.Serialize(pdfEvent);
                    var pdfEventBody = Encoding.UTF8.GetBytes(pdfEventJson);

                    _channel.BasicPublish(
                        exchange: section["Exchange"]!,
                        routingKey: section["PdfGeneratedRoutingKey"]!,
                        basicProperties: null,
                        body: pdfEventBody
                    );

                    _logger.LogInformation("Published PdfGeneratedEvent for NoteId={NoteId}", evt.NoteId);

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message. Nack with requeue=false");
                    _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
                }
            };

            _channel.BasicQos(0, 1, false);
            _channel.BasicConsume(queue: queue, autoAck: false, consumer: consumer);

            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
