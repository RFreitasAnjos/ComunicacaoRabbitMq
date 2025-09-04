using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using System.Text;

namespace OrderService.Messaging
{
    public class RabbitPublisher
    {
        private IConnection _connection;
        private IModel _channel;
        private readonly ILogger _logger;
        private readonly string _exchange;
        private readonly ConnectionFactory _factory;

        public RabbitPublisher(IConfiguration configuration)
        {
            var _factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMq:Host"],
                UserName = configuration["RabbitMq:User"],
                Password = configuration["RabbitMq:Password"],
            };
            _exchange = configuration["RabbitMq:Exchange"];
        }

        public async Task InitializeAsync()
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            var queueName = "queue-A";
            bool durable = true;
            bool exclusive = true;
            bool autoDelete = true;

            channel.QueueDeclareAsync(queueName, durable, exclusive, autoDelete);

            var message = Console.ReadLine();
            var data = Encoding.UTF8.GetBytes(message);

            var exchangeName = "";
            var routingKey = queueName;

            channel.BasicPublishAsync(exchangeName, routingKey, data);
        }
    }
}
