using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public class PdfGeneratedListener : BackgroundService
{
    private readonly ILogger<PdfGeneratedListener> _logger;
    private readonly IConfiguration _config;
    private readonly IServiceScopeFactory _scopeFactory;
    private IConnection? _connection;
    private IModel? _channel;

    public PdfGeneratedListener(
        ILogger<PdfGeneratedListener> logger,
        IConfiguration config,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _config = config;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbit = _config.GetSection("RabbitMq");

        var factory = new ConnectionFactory
        {
            HostName = rabbit["HostName"], // rabbitmq
            Port = int.Parse(rabbit["Port"]!),
            UserName = rabbit["UserName"],
            Password = rabbit["Password"],
            DispatchConsumersAsync = true
        };

        // 🔁 Retry loop (IMPORTANT)
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                _channel.ExchangeDeclare(
                    exchange: rabbit["Exchange"],
                    type: ExchangeType.Topic,
                    durable: true);

                _channel.QueueDeclare(
                    queue: rabbit["Queue"],
                    durable: true,
                    exclusive: false,
                    autoDelete: false);

                _channel.QueueBind(
                    queue: rabbit["Queue"],
                    exchange: rabbit["Exchange"],
                    routingKey: rabbit["PdfGeneratedRoutingKey"]);

                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.Received += async (sender, ea) =>
                {
                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
                    _logger.LogInformation("PDF generated event received: {msg}", message);

                    _channel.BasicAck(ea.DeliveryTag, false);
                    await Task.CompletedTask;
                };

                _channel.BasicConsume(
                    queue: rabbit["Queue"],
                    autoAck: false,
                    consumer: consumer);

                _logger.LogInformation("✅ RabbitMQ listener connected");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("RabbitMQ not ready, retrying in 5s...");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
